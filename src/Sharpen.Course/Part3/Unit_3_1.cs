namespace Sharpen.Core.Learning.Content;

/// <summary>
/// Unit 3.1, Lists: List&lt;T&gt;, the collection that grows and shrinks. Making and reading a list, adding, inserting,
/// removing, finding and sorting items, changing a list safely while looping over it, how a list grows, and when to
/// choose a list or an array, ending with the hero's inventory. It's for someone who has finished Parts 1 and 2, and
/// uses no delegates or LINQ, which come later in Part 3.
/// </summary>
internal static class Unit_3_1
{
    public static IReadOnlyList<LessonContent> Lessons { get; } =
    [
        ListsArraysThatGrow(),
        MakingAndReadingAList(),
        AddingAndInserting(),
        RemovingItems(),
        FindingItems(),
        SortingAList(),
        ChangingAListWhileLooping(),
        HowAListGrows(),
        ListOrArray(),
        ProjectTheInventory(),
    ];

    private static LessonContent ListsArraysThatGrow() => new()
    {
        LessonId = "3.1.1",
        Concept = """
            An array's length is fixed the moment it's made (lesson 1.8.3). That suits things that never change size, like the five stats on a character sheet. But a hero's bag fills up as they explore and empties at the trader's, and nobody knows in advance how much it will hold. For that, C# has the **list**: a collection that grows and shrinks as you add and remove items. A collection is any value that holds a group of other values, the way an array does.

            **Why you'd want it.** An array can only grow by being replaced. In the bag of lesson 2.13.11, every new item meant `_items = [.. _items, item];`: a whole new array, with every item copied into it, each time something went in. A list does that work for you, and far less often, so all you say is "add this".

            Think of an egg box and a shopping list. The egg box has six cups, fixed when it was made: there's no seventh. The shopping list has as many lines as you write on it, and you add one whenever you think of something.

            **A list in action:**

            ```
            List<string> bag = ["rope", "torch"];
            bag.Add("map");

            foreach (string item in bag)
            {
                Console.WriteLine(item);
            }
            ```

            ```text
            rope
            torch
            map
            ```

            **Piece by piece:**

            - `List<string>` is the list's type: a list of strings. `List<T>` is a generic class that comes with .NET, and the type in the angle brackets fills in its T, just like the generic classes you wrote in unit 2.13. A `List<int>` holds ints, and a `List<Potion>` holds your own Potion records.
            - `["rope", "torch"]` is a collection expression, from lesson 1.15.1. The square brackets that make an array make a list too, when the variable is a list. `[]` makes an empty one.
            - `bag.Add("map")` uses the list's Add method, which puts `"map"` on the end, so the list is one item longer. Add changes the list itself, so there's no `bag =` in front.
            - `foreach` goes through a list exactly as it goes through an array: every item, first to last.

            A list keeps its items in the order they went in. They're often called its elements, as an array's are.

            **Printing a whole list.** `string.Join(", ", bag)` (lesson 1.9.5) works on a list just as on an array, and gives `rope, torch, map`. But `Console.WriteLine(bag);` doesn't print the items. A list has no ToString of its own (lesson 2.15.6), so you get the name of its type:

            ```text
            System.Collections.Generic.List`1[System.String]
            ```

            **Another way to make one.** You'll also see `new List<string>()`, which makes an empty list the way new makes any object (lesson 2.1.3). It does the same as `[]`; the square brackets are the newer, shorter way.

            **The rules:**

            1. Write the item type in angle brackets: `List<string>`, `List<int>`, `List<Potion>`.
            2. Make a list with `[]` to start empty, or `[a, b, c]` to start with items.
            3. `Add` puts an item on the end.
            4. foreach and string.Join work on a list as they do on an array.
            5. A list holds only items of its type.

            **Common mistakes:**

            - Using a list variable before it has a list: `List<string> bag;` and then `bag.Add("map");` is **CS0165**, Use of unassigned local variable 'bag'. Start it with `[]`.
            - Adding the wrong type: `bag.Add(3);` on a list of strings is **CS1503**, Argument 1: cannot convert from 'int' to 'string'.
            - Leaving out the type: `List bag = [];` is **CS0305**, which says the generic type List<T> needs 1 type argument.
            - Printing a list with WriteLine, and getting its type's name instead of its items. Use string.Join or foreach.
            """,
        UnderTheHood = """
            **An array inside.** A List<T> keeps its items in an ordinary array, with spare room at the end. Add drops the new item into the next free place. Only when there's no room left does the list make a bigger array and copy everything across, and it makes it big enough that this doesn't happen often. Lesson 3.1.8 shows exactly how. So a list is as quick to read as an array, and you never manage its size yourself.

            **Where it comes from.** List<T> lives in the namespace System.Collections.Generic, one of the implicit usings (lesson 1.18.6), which is why you can use it with no using directive. That's also the type name WriteLine printed: the namespace, then List, then a mark and a 1 that say it has one type parameter, then the type that fills it in, in square brackets. System.String is .NET's own name for string.

            **A reference type.** List<T> is a class, so a list variable holds a reference, as an array variable does (lesson 1.15.5). `List<string> other = bag;` gives one list two names, and a method you hand a list to can change it.

            **No boxing.** Because it's generic, a List<int> holds real ints, not boxed ones (lesson 2.11.6). Before generics, .NET's ArrayList held everything as object, and you'll still meet it in very old code. Unity code uses List<T> constantly, so it's worth knowing well.
            """,
        Examples =
        [
            new WorkedExample(
                "A bag that grows",
                """
                List<string> bag = ["rope", "torch"];
                bag.Add("map");
                bag.Add("wolf pelt");

                foreach (string item in bag)
                {
                    Console.WriteLine($"- {item}");
                }
                """,
                """
                This prints four lines: `- rope`, `- torch`, `- map` and `- wolf pelt`.

                The list starts with two items, from the collection expression. Each Add puts one more on the end, so the map comes third and the pelt fourth. foreach then visits them in that order.

                **Try this:** add `bag.Add("apple");` between the two Adds. The apple comes out between the map and the pelt, because items stay in the order they went in.
                """),
            new WorkedExample(
                "Starting empty",
                """
                List<string> log = [];
                log.Add("A wolf leaps from the trees.");
                log.Add("Ayla strikes: 14 damage.");
                log.Add("The wolf flees.");

                Console.WriteLine(string.Join(" / ", log));
                """,
                """
                This prints `A wolf leaps from the trees. / Ayla strikes: 14 damage. / The wolf flees.`

                A combat log starts with nothing in it, so the list starts as `[]`. Every line of the fight is added as it happens. string.Join puts ` / ` between the lines, exactly as it would for an array.

                **Try this:** change the last line to `Console.WriteLine(log);`. You get the list's type name instead of its lines, because a list has no ToString of its own.
                """),
            new WorkedExample(
                "Lists of numbers and of your own types",
                """
                List<int> waves = [];
                int wolves = 3;
                for (int wave = 1; wave <= 4; wave++)
                {
                    waves.Add(wolves);
                    wolves += 2;
                }

                Console.WriteLine($"Wolves in each wave: {string.Join(", ", waves)}");

                List<Potion> belt = [new Potion("Minor tonic", 15)];
                belt.Add(new Potion("Troll draught", 60));

                foreach (Potion potion in belt)
                {
                    Console.WriteLine($"{potion.Name} heals {potion.Heal}.");
                }

                record Potion(string Name, int Heal);
                """,
                """
                This prints:

                ```text
                Wolves in each wave: 3, 5, 7, 9
                Minor tonic heals 15.
                Troll draught heals 60.
                ```

                The for loop adds one number each time round, so the list ends up with four. Nobody had to say "four" when the list was made: it grew as the numbers came.

                The belt is a `List<Potion>`, holding records of your own. The collection expression starts it with one potion, and Add puts a second on the end. Inside the foreach, each item is a Potion, so `potion.Name` works with no cast.

                **Try this:** change the loop to run 6 waves. The list holds six numbers, with no other change.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                List<string> party = ["Ayla", "Bram"];
                party.Add("Cole");
                Console.WriteLine(string.Join(", ", party));
                """,
                "What does this print?",
                ["Ayla, Bram, Cole", "Cole, Ayla, Bram", "Ayla, Bram", "System.Collections.Generic.List`1[System.String]"],
                0,
                "Add puts Cole on the end of the list, after the two already there, and string.Join prints a list's items just as it prints an array's."),
            new PredictQuestion(
                """
                List<int> gold = [];
                gold.Add(5);
                gold.Add(12);
                Console.WriteLine(gold);
                """,
                "What does this print?",
                ["System.Collections.Generic.List`1[System.Int32]", "5, 12", "[5, 12]", "17"],
                0,
                "WriteLine prints a value's ToString, and a list has no ToString of its own, so you get its type's name. string.Join(\", \", gold) would print 5, 12."),
            new PredictQuestion(
                """
                List<string> bag = [];
                bag.Add(3);
                Console.WriteLine(string.Join(", ", bag));
                """,
                "What happens when you run this?",
                ["Error CS1503: 3 is an int, and this list holds only strings", "It prints 3", "It prints three empty slots", "It stops while running, on the Add"],
                0,
                "A List<string> holds strings and nothing else, and the compiler checks every Add before anything runs. Add(\"3\") would work, because that's a string."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "3.1.1.e1",
                Tier = ExerciseTier.Core,
                Title = "Your first list",
                Prompt = """
                    Write a program that makes a list of strings called `bag` holding `rope` and `torch`, adds `map` to it with Add, and then prints every item on its own line with foreach:

                    ```text
                    rope
                    torch
                    map
                    ```
                    """,
                ExpectedOutput = "rope\ntorch\nmap",
                MustContain = ["List<string>", ".Add(", "foreach"],
                Hint = "Start with List<string> bag = [\"rope\", \"torch\"];. Then bag.Add(\"map\");, then a foreach that prints each item.",
                Solution = """
                    List<string> bag = ["rope", "torch"];
                    bag.Add("map");

                    foreach (string item in bag)
                    {
                        Console.WriteLine(item);
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.1.1.e2",
                Tier = ExerciseTier.Core,
                Title = "From array to list",
                Prompt = """
                    This program grows an array the old way, by making a new one. Change `party` to a `List<string>`, and put Cole on the end with Add instead of a spread. It should still print:

                    ```text
                    Ayla, Bram, Cole
                    ```
                    """,
                StarterCode = """
                    string[] party = ["Ayla", "Bram"];
                    party = [.. party, "Cole"];
                    Console.WriteLine(string.Join(", ", party));
                    """,
                ExpectedOutput = "Ayla, Bram, Cole",
                MustContain = ["List<string>", "party.Add(\"Cole\")"],
                MustNotContain = [".. party"],
                Hint = "Only the first two lines change. The collection expression on the first line makes a list once the type says List<string>.",
                Solution = """
                    List<string> party = ["Ayla", "Bram"];
                    party.Add("Cole");
                    Console.WriteLine(string.Join(", ", party));
                    """,
            },
            new Exercise
            {
                Id = "3.1.1.e3",
                Tier = ExerciseTier.Core,
                Title = "An empty list of rolls",
                Prompt = """
                    Write a program that starts an empty list of ints called `rolls`, adds the dice rolls 4, 6 and 2 one at a time with Add, and prints them with string.Join:

                    ```text
                    Rolls: 4, 6, 2
                    ```
                    """,
                ExpectedOutput = "Rolls: 4, 6, 2",
                MustContain = ["List<int>", "[]", ".Add("],
                MustNotContain = ["4, 6, 2"],
                Hint = "List<int> rolls = []; makes the empty list. Three Adds, then $\"Rolls: {string.Join(\", \", rolls)}\".",
                Solution = """
                    List<int> rolls = [];
                    rolls.Add(4);
                    rolls.Add(6);
                    rolls.Add(2);
                    Console.WriteLine($"Rolls: {string.Join(", ", rolls)}");
                    """,
            },
            new Exercise
            {
                Id = "3.1.1.e4",
                Tier = ExerciseTier.Core,
                Title = "Print the items, not the type",
                Prompt = """
                    This program should print the loot, but it prints `Loot: System.Collections.Generic.List`, followed by the rest of the list's type name. Fix the last line so it prints:

                    ```text
                    Loot: pelt, fang, claw
                    ```
                    """,
                StarterCode = """
                    List<string> loot = ["pelt", "fang"];
                    loot.Add("claw");
                    Console.WriteLine($"Loot: {loot}");
                    """,
                ExpectedOutput = "Loot: pelt, fang, claw",
                MustContain = ["string.Join"],
                Hint = "Putting a list in {} uses its ToString, which only gives its type. string.Join(\", \", loot) gives its items.",
                Solution = """
                    List<string> loot = ["pelt", "fang"];
                    loot.Add("claw");
                    Console.WriteLine($"Loot: {string.Join(", ", loot)}");
                    """,
            },
            new Exercise
            {
                Id = "3.1.1.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Waves of goblins",
                Prompt = """
                    The siege comes in waves, and each wave has 4 more goblins than the one before. The first has 5. Write a program that uses a for loop to add the sizes of the first five waves to a `List<int>`, then prints them:

                    ```text
                    Goblins: 5, 9, 13, 17, 21
                    ```
                    """,
                ExpectedOutput = "Goblins: 5, 9, 13, 17, 21",
                MustContain = ["List<int>", ".Add(", "for ("],
                MustNotContain = ["13", "17", "21"],
                Hint = "Keep the current wave's size in a variable that starts at 5. Each time round the loop, Add it, then add 4 to it.",
                Solution = """
                    List<int> waves = [];
                    int goblins = 5;
                    for (int wave = 1; wave <= 5; wave++)
                    {
                        waves.Add(goblins);
                        goblins += 4;
                    }

                    Console.WriteLine($"Goblins: {string.Join(", ", waves)}");
                    """,
            },
            new Exercise
            {
                Id = "3.1.1.e6",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the combat log",
                Prompt = """
                    Without looking back, write a program that keeps a combat log in a list of strings. Start it empty, add these three lines one at a time, then print each with its number in front:

                    ```text
                    1. A bandit blocks the road.
                    2. Bram raises his shield.
                    3. The bandit flees.
                    ```
                    """,
                ExpectedOutput = "1. A bandit blocks the road.\n2. Bram raises his shield.\n3. The bandit flees.",
                MustContain = ["List<string>", ".Add("],
                Hint = "Three Adds onto an empty list. For the numbers, keep a counter that starts at 1 and goes up by one inside the foreach.",
                Solution = """
                    List<string> log = [];
                    log.Add("A bandit blocks the road.");
                    log.Add("Bram raises his shield.");
                    log.Add("The bandit flees.");

                    int number = 1;
                    foreach (string line in log)
                    {
                        Console.WriteLine($"{number}. {line}");
                        number++;
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.1.1.e7",
                Tier = ExerciseTier.Stretch,
                Title = "A belt of potions",
                Prompt = """
                    Write a record `Potion(string Name, int Heal)`. Make a `List<Potion>` for the hero's belt, starting with a Minor tonic that heals 15, then add a Troll draught (60) and a Moss salve (25) with Add. Print each potion, then how much they heal between them:

                    ```text
                    Minor tonic heals 15.
                    Troll draught heals 60.
                    Moss salve heals 25.
                    Total: 100
                    ```
                    """,
                ExpectedOutput = "Minor tonic heals 15.\nTroll draught heals 60.\nMoss salve heals 25.\nTotal: 100",
                MustContain = ["List<Potion>", ".Add("],
                MustNotContain = ["100"],
                Hint = "Keep a running total (lesson 1.5.5) that starts at 0, and add each potion's Heal to it inside the foreach.",
                Solution = """
                    List<Potion> belt = [new Potion("Minor tonic", 15)];
                    belt.Add(new Potion("Troll draught", 60));
                    belt.Add(new Potion("Moss salve", 25));

                    int total = 0;
                    foreach (Potion potion in belt)
                    {
                        Console.WriteLine($"{potion.Name} heals {potion.Heal}.");
                        total += potion.Heal;
                    }

                    Console.WriteLine($"Total: {total}");

                    record Potion(string Name, int Heal);
                    """,
            },
            new Exercise
            {
                Id = "3.1.1.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Picking up loot",
                Prompt = """
                    Write a program that lets the player fill a bag. It asks `Pick up what? (done to stop)` again and again. Anything typed goes on the end of a list and the program says so, except `done`, which stops, and nothing at all, which picks nothing up. At the end it prints the bag.

                    If the player types `wolf pelt`, nothing, `iron key`, `apple` and then `done`, it prints:

                    ```text
                    Pick up what? (done to stop)
                    You pick up the wolf pelt.
                    Pick up what? (done to stop)
                    There's nothing there.
                    Pick up what? (done to stop)
                    You pick up the iron key.
                    Pick up what? (done to stop)
                    You pick up the apple.
                    Pick up what? (done to stop)
                    Your bag: wolf pelt, iron key, apple
                    ```
                    """,
                ExpectedOutput = "Pick up what? (done to stop)\nYou pick up the wolf pelt.\nPick up what? (done to stop)\nThere's nothing there.\nPick up what? (done to stop)\nYou pick up the iron key.\nPick up what? (done to stop)\nYou pick up the apple.\nPick up what? (done to stop)\nYour bag: wolf pelt, iron key, apple",
                Input = ["wolf pelt", "", "iron key", "apple", "done"],
                MustContain = ["List<string>", ".Add("],
                MustNotContain = ["wolf pelt"],
                Hint = "A while (true) loop: ask, read with ?? \"done\" so the loop ends when input runs out, break on done, and otherwise either say there's nothing there or Add the item.",
                Solution = """
                    List<string> bag = [];

                    while (true)
                    {
                        Console.WriteLine("Pick up what? (done to stop)");
                        string item = Console.ReadLine() ?? "done";
                        if (item == "done")
                        {
                            break;
                        }

                        if (item == "")
                        {
                            Console.WriteLine("There's nothing there.");
                        }
                        else
                        {
                            bag.Add(item);
                            Console.WriteLine($"You pick up the {item}.");
                        }
                    }

                    Console.WriteLine($"Your bag: {string.Join(", ", bag)}");
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "3.1.1.d1",
                Prompt = """
                    This program won't run. The compiler reports **CS0165**, Use of unassigned local variable 'quests'. Fix it so it prints:

                    ```text
                    Clear the wolf den, Find the lost ring
                    ```
                    """,
                BrokenCode = """
                    List<string> quests;
                    quests.Add("Clear the wolf den");
                    quests.Add("Find the lost ring");
                    Console.WriteLine(string.Join(", ", quests));
                    """,
                ExpectedOutput = "Clear the wolf den, Find the lost ring",
                Hint = "The variable is declared, but no list was ever made for it to hold. What does an empty list look like?",
                Solution = """
                    List<string> quests = [];
                    quests.Add("Clear the wolf den");
                    quests.Add("Find the lost ring");
                    Console.WriteLine(string.Join(", ", quests));
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Why keep a hero's bag in a list instead of an array?",
                null,
                ["A list grows and shrinks as items come and go; an array's length is fixed when it's made", "A list can hold more than one type of item at once", "A list prints its items with WriteLine", "Arrays can't hold strings"],
                0,
                "That's the whole difference that matters here. A bag's contents change all game long, and a list changes size with them."),
            new QuizQuestion(
                "In List<T>, what is T?",
                null,
                ["The type of the items the list holds, filled in when you use it", "The number of items the list can hold", "A method that adds items", "The name of the list"],
                0,
                "List<T> is a generic class, and T is its type parameter. List<string> fills it in with string, so the list holds strings."),
            new QuizQuestion(
                "What does this line make?",
                "List<int> rolls = [];",
                ["An empty list of ints, ready for Add", "A list of ints holding one 0", "An array of ints with no elements", "Nothing yet: rolls is unassigned"],
                0,
                "The empty collection expression makes a list with nothing in it. Each Add will put an item on the end."),
            new QuizQuestion(
                "Where does Add put the new item?",
                "bag.Add(\"map\");",
                ["On the end, after the items already there", "At the front", "In alphabetical order", "In the first empty slot of a fixed size"],
                0,
                "Add always puts the item on the end, so a list keeps its items in the order they were added."),
            new QuizQuestion(
                "Which line prints every item of a list called bag, separated by commas?",
                null,
                ["Console.WriteLine(string.Join(\", \", bag));", "Console.WriteLine(bag);", "Console.WriteLine($\"{bag}\");", "Console.WriteLine(bag.Add(\", \"));"],
                0,
                "string.Join works on a list as on an array. WriteLine on the list itself, or in {}, prints its type's name, and Add gives nothing back to print."),
        ],
        RecapCards =
        [
            new RecapCard("3.1.1.c1", "What is a list?", "A collection that grows and shrinks as you add and remove items. List<T> holds items of type T."),
            new RecapCard("3.1.1.c2", "How do you make an empty list of strings?", "List<string> bag = []; or the older new List<string>()."),
            new RecapCard("3.1.1.c3", "What does bag.Add(\"map\") do?", "It puts \"map\" on the end of the list, which grows by one."),
            new RecapCard("3.1.1.c4", "Why does Console.WriteLine(bag) print a type name?", "A list has no ToString of its own. Print its items with string.Join or foreach."),
        ],
    };

    private static LessonContent MakingAndReadingAList() => new()
    {
        LessonId = "3.1.2",
        Concept = """
            A list keeps its items in order, numbered from 0, like an array's elements. You read them and change them the same way, with square brackets and an index. What's different is the size. An array's size is its Length, which never changes. A list's size is its **Count**: how many items it holds right now, which goes up and down as items come and go.

            **Why you'd want it.** The party screen shows the leader first and the rear guard last, numbers every hero, and says how many there are. All of that needs reading by position, and knowing the size, while heroes join and leave.

            Think of a numbered queue at the inn's counter. Everyone has a place, starting from the front, and the innkeeper can call any place by its number. How many are waiting changes all evening.

            **Reading, changing and counting:**

            ```
            List<string> bag = ["rope", "torch", "map"];

            Console.WriteLine(bag[0]);
            Console.WriteLine($"{bag.Count} items");

            bag[1] = "lantern";
            bag.Add("apple");

            for (int i = 0; i < bag.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {bag[i]}");
            }
            ```

            ```text
            rope
            3 items
            1. rope
            2. lantern
            3. map
            4. apple
            ```

            **Piece by piece:**

            - `bag[0]` reads the item at index 0, the first, exactly as with an array.
            - `bag.Count` is a property of the list: how many items it holds. Here it's 3.
            - `bag[1] = "lantern"` replaces the item at index 1. The torch is gone, the lantern is in its place, and Count is still 3.
            - After the Add, Count is 4, so the for loop, which runs while `i < bag.Count`, visits all four. A loop written with Count always fits the list, however many items it has by then.

            **The last item.** `bag[^1]` is the last item of a list, as it is of an array (lesson 1.15.2). It means the same as `bag[bag.Count - 1]`.

            **Ways to make a list.** `[]` for an empty one; `["rope", "torch"]` to start with items; and `[.. names]` to copy the items of an array called names into a new list, with the spread from lesson 1.15.1. Spreads and items mix, too: `[.. names, "Wren"]`.

            **Staying in bounds.** The indexes go from 0 to Count - 1. Any other index stops the program with an ArgumentOutOfRangeException, whose message starts Index was out of range. It's a different exception from an array's IndexOutOfRangeException (lesson 1.8.3), but it means the same: there's no item there. An empty list has no items at all, so even index 0 is out of range.

            **The rules:**

            1. Items are numbered from 0 to Count - 1.
            2. `list[i]` reads an item, and `list[i] = value` replaces it. Replacing doesn't change Count.
            3. Count says how many items there are now. Loop with `i < list.Count`.
            4. `list[^1]` is the last item.
            5. To make the list longer, use Add. An index can only replace an item that's already there.

            **Common mistakes:**

            - Writing Length, as for an array: `bag.Length` is **CS1061**, which says the list does not contain a definition for 'Length'. Lists use Count.
            - `i <= bag.Count` in a loop. On the last turn i is Count, one past the end: ArgumentOutOfRangeException.
            - Adding with an index: `bag[3] = "apple";` on a list of three doesn't add a fourth. It stops with ArgumentOutOfRangeException, because index 3 doesn't exist yet. Use Add.
            - Reading `bag[0]` from an empty list. Check `bag.Count > 0` first.
            - `bag.Count()` with brackets. It works, but it's a LINQ method from unit 3.8, which does a roundabout job of reading the same property. Use `bag.Count`.
            """,
        UnderTheHood = """
            **Count is kept, not counted.** The list keeps the number of items it holds in a field, and adds or takes one each time an item goes in or comes out. Reading Count just reads that number, so it's instant, whether the list holds three items or three million.

            **The indexer checks the index.** The square brackets on a list are an indexer, like the ones you wrote in lesson 2.14.4. Before it reads the hidden array, the indexer checks the index against Count, and throws the ArgumentOutOfRangeException itself if it's out of range. That's why the exception isn't an array's: the check is the list's own code, not the runtime's. It's also why you can never read the spare room at the end of the hidden array: as far as the indexer is concerned, it isn't there.

            **^1 needs only two things.** C# lets `^1` work on any type with a Count (or a Length) and an indexer that takes an int. It turns `bag[^1]` into `bag[bag.Count - 1]` for you.

            **A spread makes a copy.** `List<string> party = [.. names];` makes a new list and copies each element of the array into it. After that they're separate: adding to the list leaves the array as it was. It's a shallow copy, as in lesson 1.15.5, so for objects both hold references to the same objects.
            """,
        Examples =
        [
            new WorkedExample(
                "Reading and changing",
                """
                List<string> party = ["Ayla", "Bram", "Cole"];
                Console.WriteLine($"Leader: {party[0]}");
                Console.WriteLine($"Last in line: {party[^1]}");

                party[1] = "Wren";
                Console.WriteLine($"{party.Count} heroes: {string.Join(", ", party)}");
                """,
                """
                This prints:

                ```text
                Leader: Ayla
                Last in line: Cole
                3 heroes: Ayla, Wren, Cole
                ```

                `party[0]` is the first item, and `party[^1]` the last. `party[1] = "Wren"` puts Wren where Bram was, so there are still three heroes: replacing never changes Count.

                **Try this:** change `party[1]` to `party[3]`. The program stops with an ArgumentOutOfRangeException, because the indexes only go up to 2.
                """),
            new WorkedExample(
                "Count changes as it grows",
                """
                List<int> damage = [];
                Console.WriteLine($"Hits so far: {damage.Count}");

                damage.Add(14);
                damage.Add(9);
                damage.Add(21);

                int total = 0;
                for (int i = 0; i < damage.Count; i++)
                {
                    Console.WriteLine($"Hit {i + 1}: {damage[i]}");
                    total += damage[i];
                }

                Console.WriteLine($"Hits: {damage.Count}, total damage: {total}");
                """,
                """
                This prints:

                ```text
                Hits so far: 0
                Hit 1: 14
                Hit 2: 9
                Hit 3: 21
                Hits: 3, total damage: 44
                ```

                The list starts empty, so its Count is 0. After three Adds it's 3, and the for loop runs exactly three times, adding each hit to a running total. The `i + 1` turns each index into a number for people, who count from 1.

                **Try this:** add a fourth hit of 6 before the loop. The loop runs four times without any other change, and the total becomes 50.
                """),
            new WorkedExample(
                "From an array to a list",
                """
                string[] starters = ["Ayla", "Bram"];
                List<string> party = [.. starters];
                party.Add("Cole");

                Console.WriteLine($"Array: {starters.Length} names");
                Console.WriteLine($"List: {party.Count} names");
                """,
                """
                This prints `Array: 2 names` and then `List: 3 names`.

                The spread copies the array's two names into a new list. Adding Cole changes only the list: the array still holds two names, because they're separate collections. Notice the two different words: Length for the array, Count for the list.

                **Try this:** make the list with `[.. starters, "Wren"]` instead. It starts with three names, and has four after the Add.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                List<int> rolls = [3, 6, 2];
                rolls.Add(5);
                Console.WriteLine($"{rolls.Count} {rolls[1]} {rolls[^1]}");
                """,
                "What does this print?",
                ["4 6 5", "3 6 5", "4 3 2", "4 6 2"],
                0,
                "After the Add there are four rolls, so Count is 4. Index 1 is the second item, 6, and ^1 is the last, the 5 that was just added."),
            new PredictQuestion(
                """
                List<string> bag = ["rope", "torch"];
                bag[2] = "map";
                Console.WriteLine(bag.Count);
                """,
                "What happens when you run this?",
                ["It stops with an ArgumentOutOfRangeException: there's no item at index 2 to replace", "It prints 3", "It prints 2", "Error CS1061 before it runs"],
                0,
                "An index can only replace an item that's already there, and with two items the indexes are 0 and 1. To put the map on the end, use bag.Add(\"map\")."),
            new PredictQuestion(
                """
                List<string> bag = ["rope", "torch", "map"];
                bag[0] = "lantern";
                Console.WriteLine($"{bag.Count}: {bag[0]}");
                """,
                "What does this print?",
                ["3: lantern", "4: lantern", "3: rope", "4: rope"],
                0,
                "Setting bag[0] replaces the rope with the lantern. Nothing was added, so Count stays 3."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "3.1.2.e1",
                Tier = ExerciseTier.Core,
                Title = "First, last and how many",
                Prompt = """
                    Write a program that makes a list of the party, Ayla, Bram and Cole, then prints the first hero, the last hero (with `^1`) and how many there are (with Count):

                    ```text
                    First: Ayla
                    Last: Cole
                    Party of 3
                    ```
                    """,
                ExpectedOutput = "First: Ayla\nLast: Cole\nParty of 3",
                MustContain = ["List<string>", "[^1]", ".Count"],
                MustNotContain = ["of 3"],
                Hint = "party[0] is the first, party[^1] the last, and party.Count how many.",
                Solution = """
                    List<string> party = ["Ayla", "Bram", "Cole"];

                    Console.WriteLine($"First: {party[0]}");
                    Console.WriteLine($"Last: {party[^1]}");
                    Console.WriteLine($"Party of {party.Count}");
                    """,
            },
            new Exercise
            {
                Id = "3.1.2.e2",
                Tier = ExerciseTier.Core,
                Title = "Count, not Length",
                Prompt = """
                    This program won't run. The compiler reports **CS1061**: the list does not contain a definition for 'Length'. Fix it so it prints:

                    ```text
                    Quests: 3
                    ```
                    """,
                StarterCode = """
                    List<string> quests = ["Wolves at the mill", "The lost ring"];
                    quests.Add("Herbs for the healer");
                    Console.WriteLine($"Quests: {quests.Length}");
                    """,
                ExpectedOutput = "Quests: 3",
                MustContain = [".Count"],
                Hint = "Arrays have Length. What does a list call how many items it holds?",
                Solution = """
                    List<string> quests = ["Wolves at the mill", "The lost ring"];
                    quests.Add("Herbs for the healer");
                    Console.WriteLine($"Quests: {quests.Count}");
                    """,
            },
            new Exercise
            {
                Id = "3.1.2.e3",
                Tier = ExerciseTier.Core,
                Title = "Number the list",
                Prompt = """
                    Write a program that makes a list holding `sword`, `shield` and `bow`, adds `dagger`, and then prints every item with its number, using a for loop that runs while the index is less than Count:

                    ```text
                    1. sword
                    2. shield
                    3. bow
                    4. dagger
                    ```
                    """,
                ExpectedOutput = "1. sword\n2. shield\n3. bow\n4. dagger",
                MustContain = ["for (", ".Count", ".Add("],
                Hint = "for (int i = 0; i < gear.Count; i++), printing i + 1 and gear[i].",
                Solution = """
                    List<string> gear = ["sword", "shield", "bow"];
                    gear.Add("dagger");

                    for (int i = 0; i < gear.Count; i++)
                    {
                        Console.WriteLine($"{i + 1}. {gear[i]}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.1.2.e4",
                Tier = ExerciseTier.Core,
                Title = "A new face in the line-up",
                Prompt = """
                    Bram gives up his place in the line-up to Wren. Add one line that replaces the second hero using an index, without making a new list, so the program prints:

                    ```text
                    Ayla, Wren, Cole
                    ```
                    """,
                StarterCode = """
                    List<string> lineUp = ["Ayla", "Bram", "Cole"];

                    Console.WriteLine(string.Join(", ", lineUp));
                    """,
                ExpectedOutput = "Ayla, Wren, Cole",
                MustContain = ["lineUp[1] = \"Wren\""],
                Hint = "The second hero is at index 1. Setting an index replaces the item that's there.",
                Solution = """
                    List<string> lineUp = ["Ayla", "Bram", "Cole"];
                    lineUp[1] = "Wren";

                    Console.WriteLine(string.Join(", ", lineUp));
                    """,
            },
            new Exercise
            {
                Id = "3.1.2.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the hits",
                Prompt = """
                    Without looking back, write a program that makes an empty list of ints, adds the hits 12, 7 and 18, then uses a for loop to print each hit and, at the end, how many hits there were and their total:

                    ```text
                    Hit 1: 12
                    Hit 2: 7
                    Hit 3: 18
                    3 hits for 37 damage
                    ```
                    """,
                ExpectedOutput = "Hit 1: 12\nHit 2: 7\nHit 3: 18\n3 hits for 37 damage",
                MustContain = ["List<int>", ".Count"],
                MustNotContain = ["37"],
                Hint = "A running total that starts at 0. The loop runs while i < hits.Count, and the last line prints hits.Count and the total.",
                Solution = """
                    List<int> hits = [];
                    hits.Add(12);
                    hits.Add(7);
                    hits.Add(18);

                    int total = 0;
                    for (int i = 0; i < hits.Count; i++)
                    {
                        Console.WriteLine($"Hit {i + 1}: {hits[i]}");
                        total += hits[i];
                    }

                    Console.WriteLine($"{hits.Count} hits for {total} damage");
                    """,
            },
            new Exercise
            {
                Id = "3.1.2.e6",
                Tier = ExerciseTier.Stretch,
                Title = "The biggest hit",
                Prompt = """
                    Write a program that starts with `List<int> hits = [8, 15, 6, 22, 11];` and finds the biggest hit with a for loop, keeping the index of the best so far (lesson 1.8.6). Print the hit and which number it was:

                    ```text
                    Biggest hit: 22 (hit 4)
                    ```
                    """,
                ExpectedOutput = "Biggest hit: 22 (hit 4)",
                MustContain = ["for (", ".Count"],
                MustNotContain = ["22 ("],
                Hint = "Start with best = 0, the index of the first hit. Loop from 1 while i < hits.Count, and whenever hits[i] is bigger than hits[best], set best to i.",
                Solution = """
                    List<int> hits = [8, 15, 6, 22, 11];

                    int best = 0;
                    for (int i = 1; i < hits.Count; i++)
                    {
                        if (hits[i] > hits[best])
                        {
                            best = i;
                        }
                    }

                    Console.WriteLine($"Biggest hit: {hits[best]} (hit {best + 1})");
                    """,
            },
            new Exercise
            {
                Id = "3.1.2.e7",
                Tier = ExerciseTier.Stretch,
                Title = "An array into a list",
                Prompt = """
                    The two starting heroes are in an array. Make a list called `party` from it with a spread, add Cole and Wren to the list, and print both. The array must stay as it is:

                    ```text
                    Starters: 2
                    Party: Ayla, Bram, Cole, Wren (4)
                    ```
                    """,
                StarterCode = """
                    string[] starters = ["Ayla", "Bram"];

                    // Make a list called party from starters here, then add Cole and Wren.

                    Console.WriteLine($"Starters: {starters.Length}");
                    """,
                ExpectedOutput = "Starters: 2\nParty: Ayla, Bram, Cole, Wren (4)",
                MustContain = ["[.. starters]", ".Count"],
                Hint = "List<string> party = [.. starters]; copies the names into a new list. Print the party with string.Join, and its Count in brackets.",
                Solution = """
                    string[] starters = ["Ayla", "Bram"];

                    List<string> party = [.. starters];
                    party.Add("Cole");
                    party.Add("Wren");

                    Console.WriteLine($"Starters: {starters.Length}");
                    Console.WriteLine($"Party: {string.Join(", ", party)} ({party.Count})");
                    """,
            },
            new Exercise
            {
                Id = "3.1.2.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Signing up the party",
                Prompt = """
                    Write a program that asks `Who joins? (done to stop)` again and again, adding each name to a list, until the player types `done`. Then print the party with numbers, its leader (the first) and its rear guard (the last, with `^1`). If nobody joined, print `Nobody signed up.` instead.

                    If the player types `Ayla`, `Bram`, `Cole` and then `done`, it prints:

                    ```text
                    Who joins? (done to stop)
                    Who joins? (done to stop)
                    Who joins? (done to stop)
                    Who joins? (done to stop)
                    Party of 3:
                    1. Ayla
                    2. Bram
                    3. Cole
                    Leader: Ayla
                    Rear guard: Cole
                    ```
                    """,
                ExpectedOutput = "Who joins? (done to stop)\nWho joins? (done to stop)\nWho joins? (done to stop)\nWho joins? (done to stop)\nParty of 3:\n1. Ayla\n2. Bram\n3. Cole\nLeader: Ayla\nRear guard: Cole",
                Input = ["Ayla", "Bram", "Cole", "done"],
                MustContain = [".Count", "[^1]"],
                MustNotContain = ["Ayla"],
                Hint = "Read names in a while (true) loop that breaks on done. Afterwards, check party.Count == 0 before reading party[0], because an empty list has no first item.",
                Solution = """
                    List<string> party = [];

                    while (true)
                    {
                        Console.WriteLine("Who joins? (done to stop)");
                        string name = Console.ReadLine() ?? "done";
                        if (name == "done")
                        {
                            break;
                        }

                        party.Add(name);
                    }

                    if (party.Count == 0)
                    {
                        Console.WriteLine("Nobody signed up.");
                    }
                    else
                    {
                        Console.WriteLine($"Party of {party.Count}:");
                        for (int i = 0; i < party.Count; i++)
                        {
                            Console.WriteLine($"{i + 1}. {party[i]}");
                        }

                        Console.WriteLine($"Leader: {party[0]}");
                        Console.WriteLine($"Rear guard: {party[^1]}");
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "3.1.2.d1",
                Prompt = """
                    This program prints the three slots, then stops with an ArgumentOutOfRangeException: Index was out of range. Fix it so it prints just the three slots:

                    ```text
                    Slot 1: rope
                    Slot 2: torch
                    Slot 3: map
                    ```
                    """,
                BrokenCode = """
                    List<string> bag = ["rope", "torch", "map"];

                    for (int i = 0; i <= bag.Count; i++)
                    {
                        Console.WriteLine($"Slot {i + 1}: {bag[i]}");
                    }
                    """,
                ExpectedOutput = "Slot 1: rope\nSlot 2: torch\nSlot 3: map",
                Hint = "The indexes go from 0 to Count - 1. What is i on the last turn of this loop?",
                Solution = """
                    List<string> bag = ["rope", "torch", "map"];

                    for (int i = 0; i < bag.Count; i++)
                    {
                        Console.WriteLine($"Slot {i + 1}: {bag[i]}");
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "3.1.2.d2",
                Prompt = """
                    This program should put an apple in the bag, but it stops with an ArgumentOutOfRangeException. Fix it so it prints:

                    ```text
                    4 items: rope, torch, map, apple
                    ```
                    """,
                BrokenCode = """
                    List<string> bag = ["rope", "torch", "map"];
                    bag[3] = "apple";
                    Console.WriteLine($"{bag.Count} items: {string.Join(", ", bag)}");
                    """,
                ExpectedOutput = "4 items: rope, torch, map, apple",
                Hint = "An index can only replace an item that's already there. Which method puts a new item on the end?",
                Solution = """
                    List<string> bag = ["rope", "torch", "map"];
                    bag.Add("apple");
                    Console.WriteLine($"{bag.Count} items: {string.Join(", ", bag)}");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does a list's Count tell you?",
                null,
                ["How many items it holds right now", "The biggest index it has", "How many items it could ever hold", "How many times it has been changed"],
                0,
                "Count is the number of items in the list at this moment. It goes up with every Add and down when items are removed."),
            new QuizQuestion(
                "Which index holds the map?",
                "List<string> bag = [\"rope\", \"torch\", \"map\"];",
                ["2", "3", "1", "^0"],
                0,
                "Indexes start at 0, so rope is 0, torch is 1 and map is 2. ^1 would also find it, as the last item."),
            new QuizQuestion(
                "A list holds 3 items. What happens when a program reads index 3?",
                null,
                ["It stops with an ArgumentOutOfRangeException", "It gets the last item", "It gets an empty string", "It gets null"],
                0,
                "The indexes of a list of 3 are 0, 1 and 2. Anything else is out of range, and the list's indexer throws."),
            new QuizQuestion(
                "Which loop visits every item of bag by index?",
                null,
                ["for (int i = 0; i < bag.Count; i++)", "for (int i = 0; i <= bag.Count; i++)", "for (int i = 1; i <= bag.Count; i++)", "for (int i = 0; i < bag.Length; i++)"],
                0,
                "The indexes run from 0 to Count - 1, so the loop stops when i reaches Count. A list has no Length."),
            new QuizQuestion(
                "What does this line do to Count?",
                "bag[0] = \"lantern\";",
                ["Nothing: it replaces the first item, so Count stays the same", "Adds 1", "Sets it to 0", "Takes 1 away"],
                0,
                "Setting an index replaces the item that's there. Only adding and removing change Count."),
        ],
        RecapCards =
        [
            new RecapCard("3.1.2.c1", "What is a list's Count?", "How many items it holds right now. It changes as items are added and removed."),
            new RecapCard("3.1.2.c2", "How do you read the last item of a list?", "list[^1], which means the same as list[list.Count - 1]."),
            new RecapCard("3.1.2.c3", "What happens with an index outside 0 to Count - 1?", "The program stops with an ArgumentOutOfRangeException. To add an item, use Add, not a new index."),
            new RecapCard("3.1.2.c4", "How do you copy an array's items into a new list?", "With a spread: List<string> party = [.. names];"),
        ],
    };

    private static LessonContent AddingAndInserting() => new()
    {
        LessonId = "3.1.3",
        Concept = """
            Add always puts an item on the end. Sometimes the end is the wrong place. To **insert** an item is to put it at a position in a list, moving the items after it along by one to make room. A list's `Insert` method does exactly that, and its `AddRange` adds a whole batch of items at once.

            **Why you'd want it.** The turn order lists who acts next. A hero drinks a haste potion and jumps to the front of it. An urgent quest goes at the top of the quest log, above the old ones. And when the hero opens a chest, everything in it goes into the bag in one go.

            Think of the queue at the inn's counter again. Newcomers join at the back: that's Add. But a friend lets you in at second place, and everyone from there back takes a step back: that's Insert.

            **Inserting:**

            ```
            List<string> turnOrder = ["Ayla", "Bram", "Cole"];
            turnOrder.Insert(0, "Wren");
            turnOrder.Insert(2, "Dara");

            Console.WriteLine(string.Join(", ", turnOrder));
            ```

            ```text
            Wren, Ayla, Dara, Bram, Cole
            ```

            **Piece by piece:**

            - `Insert(0, "Wren")` takes the index first, then the item. Wren goes in at index 0, the front, and Ayla, Bram and Cole each move along one place, to indexes 1, 2 and 3.
            - `Insert(2, "Dara")` is worked out on the list as it is now, after Wren went in. Index 2 holds Bram, so Dara goes there, and Bram and Cole move along.
            - Each Insert makes the list one longer, so Count goes from 3 to 5.

            Afterwards, the new item is at the index you gave, and every item that was at that index or after it has an index one bigger than before.

            **Adding a batch.** `AddRange` adds every item of an array or another list to the end, in their order:

            ```
            List<string> bag = ["rope"];
            string[] chest = ["silver ring", "old map"];
            bag.AddRange(chest);
            ```

            Now the bag holds rope, silver ring and old map. The chest array is unchanged: its items were copied into the list. `InsertRange(index, items)` does the same at a position, the way Insert does for one item.

            **Which index can Insert take?** Any from 0 to Count. 0 is the front. Count is just past the last item, so `Insert(bag.Count, item)` puts the item on the end, the same as Add. Anything bigger stops the program with an ArgumentOutOfRangeException.

            **The rules:**

            1. `Add(item)` puts an item on the end.
            2. `Insert(index, item)` puts an item at an index; everything from there on moves along by one.
            3. `AddRange(items)` adds many items to the end; `InsertRange(index, items)` adds them at an index.
            4. Insert's index can be from 0 to Count.

            **Common mistakes:**

            - The arguments the wrong way round: `Insert("Wren", 0)` is **CS1503**, starting with Argument 1: cannot convert from 'string' to 'int'. The index comes first.
            - An index past the end: `Insert(5, "Wren")` on a list of 3 stops with an ArgumentOutOfRangeException.
            - Add for a batch: `bag.Add(chest);` is **CS1503** too, because chest is an array of strings, not a string. Use AddRange.
            - Remembering an index from before an insert. After `Insert(0, ...)`, every old item is one place further on.
            """,
        UnderTheHood = """
            **Insert moves the items behind.** A list's items sit side by side in its hidden array. To make a gap at index 2, the list moves the item at the end along one place, then the one before it, and so on back to index 2, and only then writes the new item into the gap. Inserting at the front of a list of 10,000 items moves all 10,000. Adding at the end moves nothing. For the lists in a turn order or a quest log, that's no cost worth thinking about; for very long lists, it's why programs add at the end where they can. Lesson 3.1.8 looks at what a list's work costs.

            **AddRange makes room once.** Adding 50 items one at a time with Add might make the list grow more than once along the way. Given an array or another list, AddRange can see how many items are coming, so it makes room for all of them at once and then copies them in. That's usually quicker than a loop of Adds, as well as shorter.

            **Spreads make new lists.** `bag = [.. bag, .. chest];` gives a similar result to `bag.AddRange(chest);`, but it builds a whole new list and points bag at it. Any other variable that referred to the old list still sees the old one, as with arrays in lesson 1.15.5. AddRange changes the list itself, which is what you want when other code shares it.
            """,
        Examples =
        [
            new WorkedExample(
                "Jumping the queue",
                """
                List<string> turnOrder = ["Ayla", "Bram", "Cole"];
                Console.WriteLine(string.Join(" > ", turnOrder));

                turnOrder.Insert(0, "Wren");
                Console.WriteLine(string.Join(" > ", turnOrder));

                turnOrder.Insert(2, "Dara");
                Console.WriteLine(string.Join(" > ", turnOrder));
                """,
                """
                This prints:

                ```text
                Ayla > Bram > Cole
                Wren > Ayla > Bram > Cole
                Wren > Ayla > Dara > Bram > Cole
                ```

                Wren drinks a haste potion and goes in at index 0, so everyone else moves back one. Then Dara goes in at index 2. After the first insert, index 2 is where Bram stands, so Dara goes just in front of him.

                **Try this:** add `turnOrder.Insert(turnOrder.Count, "Edda");` at the end, and print the order again. Edda goes on the end, exactly as Add would put her.
                """),
            new WorkedExample(
                "Looting a chest",
                """
                List<string> bag = ["rope", "torch"];
                string[] chest = ["silver ring", "old map", "apple"];

                bag.AddRange(chest);
                Console.WriteLine($"Bag ({bag.Count}): {string.Join(", ", bag)}");
                Console.WriteLine($"Chest still lists {chest.Length} things.");
                """,
                """
                This prints `Bag (5): rope, torch, silver ring, old map, apple`, then `Chest still lists 3 things.`

                AddRange puts all three things from the chest on the end of the bag, in the chest's order, in one call. The chest is an array, and AddRange only reads it, so it still holds its three names afterwards.

                **Try this:** change AddRange to `bag.InsertRange(0, chest);`. The chest's things go in at the front instead: silver ring, old map, apple, rope, torch.
                """),
            new WorkedExample(
                "Urgent quests go first",
                """
                List<string> quests = ["Herbs for the healer", "Wolves at the mill"];
                quests.Add("Deliver the letter");
                quests.Insert(0, "URGENT: The bridge is burning");

                for (int i = 0; i < quests.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {quests[i]}");
                }
                """,
                """
                This prints:

                ```text
                1. URGENT: The bridge is burning
                2. Herbs for the healer
                3. Wolves at the mill
                4. Deliver the letter
                ```

                An ordinary new quest goes on the end with Add. The urgent one goes in at index 0, at the top, and the others all move down a place. The numbers come from the loop, so they're always right, however the list changes.

                **Try this:** insert the urgent quest at index 1 instead. It appears second, below the herbs.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                List<int> rolls = [4, 6, 2];
                rolls.Insert(1, 9);
                Console.WriteLine(string.Join(", ", rolls));
                """,
                "What does this print?",
                ["4, 9, 6, 2", "9, 4, 6, 2", "4, 6, 9, 2", "4, 9, 2"],
                0,
                "Insert(1, 9) puts 9 at index 1, the second place, and the 6 and the 2 each move along one. Nothing is replaced, so the list now has four items."),
            new PredictQuestion(
                """
                List<string> line = ["Ayla", "Bram"];
                line.Insert(2, "Cole");
                Console.WriteLine(string.Join(", ", line));
                """,
                "What does this print?",
                ["Ayla, Bram, Cole", "Ayla, Cole, Bram", "Cole, Ayla, Bram", "It stops with an ArgumentOutOfRangeException"],
                0,
                "The list has 2 items, so index 2 is its Count: just past the end. Inserting there puts Cole on the end, the same as Add."),
            new PredictQuestion(
                """
                List<string> bag = ["rope"];
                string[] chest = ["map", "apple"];
                bag.AddRange(chest);
                bag.Insert(0, "torch");
                Console.WriteLine($"{bag.Count}: {bag[1]}");
                """,
                "What does this print?",
                ["4: rope", "4: map", "3: rope", "2: rope"],
                0,
                "AddRange makes it rope, map, apple. Inserting the torch at the front makes it torch, rope, map, apple: four items, with rope at index 1."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "3.1.3.e1",
                Tier = ExerciseTier.Core,
                Title = "The urgent quest",
                Prompt = """
                    Write a program that makes a quest log holding `Wolves at the mill` and `The lost ring`, inserts `Bridge on fire` at the front, then prints the quests with numbers:

                    ```text
                    1. Bridge on fire
                    2. Wolves at the mill
                    3. The lost ring
                    ```
                    """,
                ExpectedOutput = "1. Bridge on fire\n2. Wolves at the mill\n3. The lost ring",
                MustContain = [".Insert(0,"],
                Hint = "quests.Insert(0, \"Bridge on fire\"); puts it at index 0. Then a for loop with Count prints the numbers.",
                Solution = """
                    List<string> quests = ["Wolves at the mill", "The lost ring"];
                    quests.Insert(0, "Bridge on fire");

                    for (int i = 0; i < quests.Count; i++)
                    {
                        Console.WriteLine($"{i + 1}. {quests[i]}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.1.3.e2",
                Tier = ExerciseTier.Core,
                Title = "Index first",
                Prompt = """
                    This program won't run. The compiler reports **CS1503**, starting with Argument 1: cannot convert from 'string' to 'int'. Fix it so Wren goes in second place, and it prints:

                    ```text
                    Ayla > Wren > Bram > Cole
                    ```
                    """,
                StarterCode = """
                    List<string> turnOrder = ["Ayla", "Bram", "Cole"];
                    turnOrder.Insert("Wren", 1);
                    Console.WriteLine(string.Join(" > ", turnOrder));
                    """,
                ExpectedOutput = "Ayla > Wren > Bram > Cole",
                MustContain = [".Insert(1, \"Wren\")"],
                Hint = "Insert takes the index first, then the item.",
                Solution = """
                    List<string> turnOrder = ["Ayla", "Bram", "Cole"];
                    turnOrder.Insert(1, "Wren");
                    Console.WriteLine(string.Join(" > ", turnOrder));
                    """,
            },
            new Exercise
            {
                Id = "3.1.3.e3",
                Tier = ExerciseTier.Core,
                Title = "Loot the chest",
                Prompt = """
                    Write a program with a bag list holding `rope` and `torch`, and an array called `chest` holding `silver ring` and `old map`. Put everything from the chest into the bag with one call to AddRange, then print:

                    ```text
                    Bag: rope, torch, silver ring, old map
                    4 items
                    ```
                    """,
                ExpectedOutput = "Bag: rope, torch, silver ring, old map\n4 items",
                MustContain = [".AddRange("],
                MustNotContain = [".Add(\""],
                Hint = "string[] chest = [\"silver ring\", \"old map\"]; then bag.AddRange(chest);. Print the count with bag.Count.",
                Solution = """
                    List<string> bag = ["rope", "torch"];
                    string[] chest = ["silver ring", "old map"];

                    bag.AddRange(chest);

                    Console.WriteLine($"Bag: {string.Join(", ", bag)}");
                    Console.WriteLine($"{bag.Count} items");
                    """,
            },
            new Exercise
            {
                Id = "3.1.3.e4",
                Tier = ExerciseTier.Core,
                Title = "A heading for the log",
                Prompt = """
                    Write a program that starts an empty combat log, adds `You enter the crypt.` and then `A skeleton rises.` with Add, and only then inserts the heading `== Day 3 ==` at the front. Print every line:

                    ```text
                    == Day 3 ==
                    You enter the crypt.
                    A skeleton rises.
                    ```
                    """,
                ExpectedOutput = "== Day 3 ==\nYou enter the crypt.\nA skeleton rises.",
                MustContain = [".Insert(0,", ".Add("],
                Hint = "Two Adds, then log.Insert(0, \"== Day 3 ==\");, then a foreach to print each line.",
                Solution = """
                    List<string> log = [];
                    log.Add("You enter the crypt.");
                    log.Add("A skeleton rises.");
                    log.Insert(0, "== Day 3 ==");

                    foreach (string line in log)
                    {
                        Console.WriteLine(line);
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.1.3.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the turn order",
                Prompt = """
                    Without looking back, write a program that makes the turn order Ayla, Bram, Cole; inserts Wren at the front; inserts Dara just in front of Cole (after the first insert, Cole is at index 3); adds Edda on the end; and prints the order:

                    ```text
                    Wren > Ayla > Bram > Dara > Cole > Edda
                    ```
                    """,
                ExpectedOutput = "Wren > Ayla > Bram > Dara > Cole > Edda",
                MustContain = [".Insert(0,", ".Insert(3,", ".Add("],
                Hint = "Insert(0, ...), then Insert(3, ...), then Add. Print with string.Join(\" > \", ...).",
                Solution = """
                    List<string> turnOrder = ["Ayla", "Bram", "Cole"];
                    turnOrder.Insert(0, "Wren");
                    turnOrder.Insert(3, "Dara");
                    turnOrder.Add("Edda");

                    Console.WriteLine(string.Join(" > ", turnOrder));
                    """,
            },
            new Exercise
            {
                Id = "3.1.3.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Keep it in order",
                Prompt = """
                    The levels of the party are kept lowest first. A new hero of level 7 joins. Find the first index whose level is bigger than 7, with a loop, and insert the 7 there, so the list stays in order:

                    ```text
                    2, 5, 7, 9, 14
                    ```

                    Your loop should also work for a level bigger than all of them, such as 20, which belongs on the end.
                    """,
                StarterCode = """
                    List<int> levels = [2, 5, 9, 14];
                    int newLevel = 7;

                    // Find where newLevel belongs, and insert it there.

                    Console.WriteLine(string.Join(", ", levels));
                    """,
                ExpectedOutput = "2, 5, 7, 9, 14",
                MustContain = [".Insert("],
                MustNotContain = ["Insert(2"],
                Hint = "Start at index 0 and move on while you're still inside the list and the level there is smaller than newLevel. Where you stop is where it goes, and if you run off the end, that's Count, which Insert allows.",
                Solution = """
                    List<int> levels = [2, 5, 9, 14];
                    int newLevel = 7;

                    int at = 0;
                    while (at < levels.Count && levels[at] < newLevel)
                    {
                        at++;
                    }

                    levels.Insert(at, newLevel);

                    Console.WriteLine(string.Join(", ", levels));
                    """,
            },
            new Exercise
            {
                Id = "3.1.3.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Filling the party chest",
                Prompt = """
                    Write a program with a list called `chest` that starts with `gold coins`, and three arrays: Ayla's pack (`arrows`, `wolf pelt`), Bram's pack (`whetstone`) and the relics (`crown`, `sceptre`). Add both packs to the end of the chest with AddRange, Ayla's first, then put the relics at the very front with InsertRange. Print:

                    ```text
                    Chest (6): crown, sceptre, gold coins, arrows, wolf pelt, whetstone
                    ```
                    """,
                ExpectedOutput = "Chest (6): crown, sceptre, gold coins, arrows, wolf pelt, whetstone",
                MustContain = [".AddRange(", ".InsertRange(0,"],
                Hint = "Two AddRange calls in the right order, then chest.InsertRange(0, relics);. InsertRange keeps the relics in their own order.",
                Solution = """
                    List<string> chest = ["gold coins"];
                    string[] aylasPack = ["arrows", "wolf pelt"];
                    string[] bramsPack = ["whetstone"];
                    string[] relics = ["crown", "sceptre"];

                    chest.AddRange(aylasPack);
                    chest.AddRange(bramsPack);
                    chest.InsertRange(0, relics);

                    Console.WriteLine($"Chest ({chest.Count}): {string.Join(", ", chest)}");
                    """,
            },
            new Exercise
            {
                Id = "3.1.3.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Haste!",
                Prompt = """
                    Write a program that builds a turn order from the player's commands. It asks `Command?` each time. `join NAME` puts that hero on the end, `haste NAME` puts them at the front, and `done` stops. After each join or haste, print the turn order; for anything else, print `Try join NAME, haste NAME or done.` At the end, print the final order.

                    If the player types `join Ayla`, `join Bram`, `haste Wren`, `join Cole`, `dance` and `done`, it prints:

                    ```text
                    Command?
                    Turn order: Ayla
                    Command?
                    Turn order: Ayla > Bram
                    Command?
                    Turn order: Wren > Ayla > Bram
                    Command?
                    Turn order: Wren > Ayla > Bram > Cole
                    Command?
                    Try join NAME, haste NAME or done.
                    Command?
                    Final order: Wren > Ayla > Bram > Cole
                    ```
                    """,
                ExpectedOutput = "Command?\nTurn order: Ayla\nCommand?\nTurn order: Ayla > Bram\nCommand?\nTurn order: Wren > Ayla > Bram\nCommand?\nTurn order: Wren > Ayla > Bram > Cole\nCommand?\nTry join NAME, haste NAME or done.\nCommand?\nFinal order: Wren > Ayla > Bram > Cole",
                Input = ["join Ayla", "join Bram", "haste Wren", "join Cole", "dance", "done"],
                MustContain = [".Insert(0,", ".Add("],
                MustNotContain = ["Ayla"],
                Hint = "Split each line into words. Two words starting with join: Add the second. Two starting with haste: Insert it at 0. For anything else, print the help and use continue to skip printing the order.",
                Solution = """
                    List<string> turnOrder = [];

                    while (true)
                    {
                        Console.WriteLine("Command?");
                        string line = Console.ReadLine() ?? "done";
                        if (line == "done")
                        {
                            break;
                        }

                        string[] words = line.Split(' ');
                        if (words.Length == 2 && words[0] == "join")
                        {
                            turnOrder.Add(words[1]);
                        }
                        else if (words.Length == 2 && words[0] == "haste")
                        {
                            turnOrder.Insert(0, words[1]);
                        }
                        else
                        {
                            Console.WriteLine("Try join NAME, haste NAME or done.");
                            continue;
                        }

                        Console.WriteLine($"Turn order: {string.Join(" > ", turnOrder)}");
                    }

                    Console.WriteLine($"Final order: {string.Join(" > ", turnOrder)}");
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "3.1.3.d1",
                Prompt = """
                    This program should put a third quest on the end of the log, but it stops with an ArgumentOutOfRangeException. Fix it so it prints:

                    ```text
                    Wolves at the mill, The lost ring, Herbs for the healer
                    ```
                    """,
                BrokenCode = """
                    List<string> quests = ["Wolves at the mill", "The lost ring"];
                    quests.Insert(3, "Herbs for the healer");
                    Console.WriteLine(string.Join(", ", quests));
                    """,
                ExpectedOutput = "Wolves at the mill, The lost ring, Herbs for the healer",
                Hint = "With two quests, Insert's index can only be 0, 1 or 2. Which method puts an item on the end without any index at all?",
                Solution = """
                    List<string> quests = ["Wolves at the mill", "The lost ring"];
                    quests.Add("Herbs for the healer");
                    Console.WriteLine(string.Join(", ", quests));
                    """,
            },
            new DebugDrill
            {
                Id = "3.1.3.d2",
                Prompt = """
                    This program won't run. The compiler reports **CS1503**, Argument 1: cannot convert from 'string[]' to 'string'. Fix it so it prints:

                    ```text
                    rope, silver ring, old map
                    ```
                    """,
                BrokenCode = """
                    List<string> bag = ["rope"];
                    string[] chest = ["silver ring", "old map"];
                    bag.Add(chest);
                    Console.WriteLine(string.Join(", ", bag));
                    """,
                ExpectedOutput = "rope, silver ring, old map",
                Hint = "Add takes one string, and chest is a whole array of them. Which method adds a batch?",
                Solution = """
                    List<string> bag = ["rope"];
                    string[] chest = ["silver ring", "old map"];
                    bag.AddRange(chest);
                    Console.WriteLine(string.Join(", ", bag));
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does Insert(0, \"Wren\") do to a list?",
                null,
                ["Puts Wren at the front, and moves every other item along by one", "Replaces the first item with Wren", "Puts Wren on the end", "Adds Wren only if the list is empty"],
                0,
                "Inserting never replaces anything. Wren goes in at index 0, and everything that was there moves along a place."),
            new QuizQuestion(
                "What's in the list after this?",
                "List<int> n = [1, 2, 3];\nn.Insert(1, 8);",
                ["1, 8, 2, 3", "8, 1, 2, 3", "1, 8, 3", "1, 2, 8, 3"],
                0,
                "8 goes in at index 1, the second place, and the 2 and the 3 move along one."),
            new QuizQuestion(
                "Which method adds every item of an array to the end of a list, in one call?",
                null,
                ["AddRange", "Add", "Insert", "InsertRange(0, ...)"],
                0,
                "AddRange adds a batch to the end, in order. InsertRange adds a batch at an index, so InsertRange(0, ...) would put them at the front."),
            new QuizQuestion(
                "A list has 4 items. What's the biggest index Insert accepts?",
                null,
                ["4, which puts the item on the end", "3", "5", "Any number: the list grows to fit"],
                0,
                "Insert's index can be from 0 to Count. Count is just past the last item, so inserting there is the same as Add."),
            new QuizQuestion(
                "Why can inserting at the front of a very long list be slow?",
                null,
                ["Every item has to move along one place to make room", "The list has to be sorted again", "Insert searches the list first", "Insert copies the list to a new variable"],
                0,
                "A list's items sit side by side, so making a gap at the front means moving all of them. Adding at the end moves none."),
        ],
        RecapCards =
        [
            new RecapCard("3.1.3.c1", "What does it mean to insert an item into a list?", "To put it at a position, moving the items after it along by one: list.Insert(index, item)."),
            new RecapCard("3.1.3.c2", "Which index can Insert take?", "Any from 0 to Count. Count puts the item on the end, like Add."),
            new RecapCard("3.1.3.c3", "How do you add all of an array's items to a list?", "list.AddRange(array), which adds them to the end in order. InsertRange(index, array) adds them at a position."),
        ],
    };

    private static LessonContent RemovingItems() => new()
    {
        LessonId = "3.1.4",
        Concept = """
            A list shrinks as well as grows. It has two main ways to take an item out: `Remove` takes out a value you name, and `RemoveAt` takes out whatever is at an index. Either way, the items after it move back one place to close the gap, and Count goes down by one.

            **Why you'd want it.** The hero drinks a potion: it comes off the belt, whichever slot it's in. The hero sells the thing in slot 3: it leaves the bag, whatever it is. A fire burns the whole pack: everything goes at once.

            Think of a list written on a whiteboard. Rub out one line, and everyone below it moves up one, so the numbering has no gaps.

            **Removing by value and by index:**

            ```
            List<string> bag = ["rope", "potion", "map", "potion"];

            bag.Remove("potion");
            Console.WriteLine(string.Join(", ", bag));

            bag.RemoveAt(0);
            Console.WriteLine(string.Join(", ", bag));
            ```

            ```text
            rope, map, potion
            map, potion
            ```

            **Piece by piece:**

            - `bag.Remove("potion")` looks for the first item equal to `"potion"` and takes it out. Only the first: the second potion is still there.
            - The map and the last potion move back one place each, and Count goes from 4 to 3.
            - `bag.RemoveAt(0)` takes out whatever is at index 0, the rope, and everything moves back again.

            **Remove tells you whether it worked.** Remove gives back a bool: true if it found the item and took it out, false if there was no such item, in which case the list is left exactly as it was. That makes it its own check:

            ```
            if (belt.Remove("Troll draught"))
            {
                Console.WriteLine("You drink the Troll draught.");
            }
            else
            {
                Console.WriteLine("You have no Troll draught.");
            }
            ```

            **More than one at a time.** `RemoveRange(index, count)` takes out count items, starting at index: `line.RemoveRange(1, 2)` removes the second and third. `Clear()` takes out everything, leaving the list empty, with a Count of 0.

            **Remove or RemoveAt on numbers.** On a `List<int>`, `Remove(0)` doesn't remove the first item. It removes the first item whose value is 0, wherever it is. To remove by position, use RemoveAt.

            **The rules:**

            1. `Remove(item)` takes out the first item equal to it, and gives back true; if there isn't one, it changes nothing and gives back false.
            2. `RemoveAt(index)` takes out the item at that index, which must be from 0 to Count - 1.
            3. `RemoveRange(index, count)` takes out several in a row; `Clear()` takes out everything.
            4. The items after a removed one move back one place, and Count goes down.

            **Common mistakes:**

            - `Remove(0)` on a list of numbers, meant as "remove the first". It removes the value 0. Use `RemoveAt(0)`.
            - `RemoveAt(bag.Count)`, or any index past the end: ArgumentOutOfRangeException. The last item is at `bag.Count - 1`.
            - Ignoring Remove's answer, and telling the player they drank a potion they didn't have.
            - Expecting Remove to take out every match. It takes out only the first; lesson 3.1.7 shows how to remove them all.
            - Using an index you worked out before a removal. After `RemoveAt(1)`, what was at index 3 is now at 2.
            """,
        UnderTheHood = """
            **Removing moves the items behind.** Like Insert, RemoveAt has to close the gap it leaves, so it moves every item after the index back one place. Removing from the front of a long list moves everything; removing the last item moves nothing. Remove does a little more: it first looks for the item, one by one from the start (lesson 3.1.5), then removes it as RemoveAt would.

            **How Remove decides what's equal.** Remove compares with Equals (lesson 2.15.2). Strings are equal when their text is, capitals included, so `Remove("Potion")` won't remove `"potion"`. For your own classes, equal means the very same object, unless the class says otherwise; records compare their values. Lesson 3.1.5 looks at this closely.

            **Clear keeps the room.** Clear sets Count to 0, and for a list of objects it also lets go of the references it held, so the garbage collector can reclaim those objects if nothing else refers to them. The hidden array itself stays, ready for new items; lesson 3.1.8 explains why that's useful.

            **Lists shared with methods.** A list is a reference type, so a method you hand a list to can remove items from it, and the caller sees the change, as with arrays in lesson 1.8.7. A local function can also use a list from the top-level statements directly (lesson 1.13.6), as the first example below does.
            """,
        Examples =
        [
            new WorkedExample(
                "Drinking a potion",
                """
                List<string> belt = ["Minor tonic", "Troll draught", "Minor tonic"];

                Drink("Minor tonic");
                Drink("Fire tonic");
                Console.WriteLine($"Left on the belt: {string.Join(", ", belt)}");

                void Drink(string potion)
                {
                    if (belt.Remove(potion))
                    {
                        Console.WriteLine($"You drink the {potion}.");
                    }
                    else
                    {
                        Console.WriteLine($"You have no {potion}.");
                    }
                }
                """,
                """
                This prints:

                ```text
                You drink the Minor tonic.
                You have no Fire tonic.
                Left on the belt: Troll draught, Minor tonic
                ```

                Drink is a local function that uses the belt from the top of the program. Remove finds the first Minor tonic, takes it out and gives back true, so the first message prints. There's no Fire tonic, so Remove gives back false, the belt doesn't change, and the other message prints. The second Minor tonic is still there, because Remove takes out only the first match.

                **Try this:** add `Drink("Minor tonic");` once more before the last line. Now the belt holds just the Troll draught.
                """),
            new WorkedExample(
                "Selling by slot",
                """
                List<string> bag = ["rope", "wolf pelt", "torch", "old boot"];
                int slot = 4;

                string sold = bag[slot - 1];
                bag.RemoveAt(slot - 1);
                Console.WriteLine($"You sell the {sold}.");

                for (int i = 0; i < bag.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {bag[i]}");
                }
                """,
                """
                This prints `You sell the old boot.`, then the three things left, numbered 1 to 3.

                The player counts slots from 1 and the list counts from 0, so slot 4 is index 3. The program reads the item's name first, because once RemoveAt has taken it out, it's gone from the list.

                **Try this:** set slot to 2. The wolf pelt is sold, and the torch and the boot move up to slots 2 and 3.
                """),
            new WorkedExample(
                "Remove or RemoveAt?",
                """
                List<int> rolls = [3, 0, 5, 0];

                rolls.Remove(0);
                Console.WriteLine(string.Join(", ", rolls));

                rolls.RemoveAt(0);
                Console.WriteLine(string.Join(", ", rolls));
                """,
                """
                This prints `3, 5, 0` and then `5, 0`.

                `Remove(0)` looks for the value 0, finds the first one at index 1, and takes it out. `RemoveAt(0)` takes out whatever is at index 0, which is the 3. On a list of numbers, the two look alike and do quite different jobs.

                **Try this:** change the first call to `rolls.Remove(7);`. There's no 7, so nothing happens, and the first line prints all four rolls.
                """),
            new WorkedExample(
                "Clearing the line",
                """
                List<string> line = ["Ayla", "Bram", "Cole", "Dara", "Edda"];

                line.RemoveRange(1, 2);
                Console.WriteLine($"{line.Count} waiting: {string.Join(", ", line)}");

                line.Clear();
                Console.WriteLine($"After Clear: {line.Count} waiting");
                """,
                """
                This prints `3 waiting: Ayla, Dara, Edda` and then `After Clear: 0 waiting`.

                `RemoveRange(1, 2)` starts at index 1 and takes out two items: Bram and Cole. Clear empties the list, but the list itself is still there, ready for Add.

                **Try this:** change it to `RemoveRange(3, 2)`. Dara and Edda leave instead. `RemoveRange(4, 2)` would stop the program, because there's only one item from index 4 on.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                List<string> bag = ["map", "rope", "map"];
                bag.Remove("map");
                Console.WriteLine(string.Join(", ", bag));
                """,
                "What does this print?",
                ["rope, map", "rope", "map, rope", "map, rope, map"],
                0,
                "Remove takes out only the first item equal to \"map\". The rope and the second map move back one place each."),
            new PredictQuestion(
                """
                List<int> rolls = [5, 2, 1];
                rolls.Remove(1);
                Console.WriteLine(string.Join(", ", rolls));
                """,
                "What does this print?",
                ["5, 2", "5, 1", "2, 1", "5, 2, 1"],
                0,
                "Remove(1) removes the value 1, which is the last item. RemoveAt(1) would have removed the item at index 1, the 2."),
            new PredictQuestion(
                """
                List<string> belt = ["tonic"];
                bool drank = belt.Remove("draught");
                Console.WriteLine($"{drank} {belt.Count}");
                """,
                "What does this print?",
                ["False 1", "True 0", "False 0", "Nothing: it stops, because there's no draught"],
                0,
                "There's no draught on the belt, so Remove gives back false and leaves the list alone. A missing item is never an error for Remove."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "3.1.4.e1",
                Tier = ExerciseTier.Core,
                Title = "Drink the draught",
                Prompt = """
                    Write a program that makes a belt holding `Minor tonic`, `Troll draught` and `Moss salve`, takes the Troll draught off it with Remove, and prints what's left:

                    ```text
                    Belt: Minor tonic, Moss salve
                    ```
                    """,
                ExpectedOutput = "Belt: Minor tonic, Moss salve",
                MustContain = [".Remove(\"Troll draught\")"],
                Hint = "belt.Remove(\"Troll draught\"); finds it wherever it is and takes it out.",
                Solution = """
                    List<string> belt = ["Minor tonic", "Troll draught", "Moss salve"];
                    belt.Remove("Troll draught");
                    Console.WriteLine($"Belt: {string.Join(", ", belt)}");
                    """,
            },
            new Exercise
            {
                Id = "3.1.4.e2",
                Tier = ExerciseTier.Core,
                Title = "Remove or RemoveAt?",
                Prompt = """
                    This program should take the first roll, the 6, off the list, but it prints `6, 2, 5`. Fix it so it prints:

                    ```text
                    2, 0, 5
                    ```
                    """,
                StarterCode = """
                    List<int> rolls = [6, 2, 0, 5];

                    // Remove the first roll, the 6.
                    rolls.Remove(0);

                    Console.WriteLine(string.Join(", ", rolls));
                    """,
                ExpectedOutput = "2, 0, 5",
                MustContain = [".RemoveAt(0)"],
                Hint = "Remove(0) looks for the value 0. Which method removes by position?",
                Solution = """
                    List<int> rolls = [6, 2, 0, 5];

                    // Remove the first roll, the 6.
                    rolls.RemoveAt(0);

                    Console.WriteLine(string.Join(", ", rolls));
                    """,
            },
            new Exercise
            {
                Id = "3.1.4.e3",
                Tier = ExerciseTier.Core,
                Title = "Sell slot 2",
                Prompt = """
                    Write a program with a bag holding `rope`, `wolf pelt` and `torch`. Sell whatever is in slot 2: keep its name in a variable, take it out with RemoveAt, then print:

                    ```text
                    You sell the wolf pelt.
                    Bag: rope, torch
                    ```
                    """,
                ExpectedOutput = "You sell the wolf pelt.\nBag: rope, torch",
                MustContain = [".RemoveAt(1)"],
                MustNotContain = ["the wolf pelt"],
                Hint = "Slot 2 is index 1. Read bag[1] into a variable before RemoveAt(1), because afterwards it's gone.",
                Solution = """
                    List<string> bag = ["rope", "wolf pelt", "torch"];

                    string sold = bag[1];
                    bag.RemoveAt(1);

                    Console.WriteLine($"You sell the {sold}.");
                    Console.WriteLine($"Bag: {string.Join(", ", bag)}");
                    """,
            },
            new Exercise
            {
                Id = "3.1.4.e4",
                Tier = ExerciseTier.Core,
                Title = "Was it there?",
                Prompt = """
                    Write a program with a belt list holding `tonic` and `salve`, and an array of the potions the hero reaches for: `draught`, then `salve`. For each, use Remove's answer in an if to print what happened, then print the belt:

                    ```text
                    You have no draught.
                    You drink the salve.
                    Belt: tonic
                    ```
                    """,
                ExpectedOutput = "You have no draught.\nYou drink the salve.\nBelt: tonic",
                MustContain = ["if (belt.Remove("],
                Hint = "foreach over the array, and inside it if (belt.Remove(potion)) for the drink, else for the missing potion.",
                Solution = """
                    List<string> belt = ["tonic", "salve"];
                    string[] wanted = ["draught", "salve"];

                    foreach (string potion in wanted)
                    {
                        if (belt.Remove(potion))
                        {
                            Console.WriteLine($"You drink the {potion}.");
                        }
                        else
                        {
                            Console.WriteLine($"You have no {potion}.");
                        }
                    }

                    Console.WriteLine($"Belt: {string.Join(", ", belt)}");
                    """,
            },
            new Exercise
            {
                Id = "3.1.4.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: thinning the line",
                Prompt = """
                    Without looking back, write a program that makes the line Ayla, Bram, Cole, Dara, Edda. Remove the second and third with RemoveRange and print the line; remove Edda by name and print it again; then Clear it and print how many are left:

                    ```text
                    3: Ayla, Dara, Edda
                    2: Ayla, Dara
                    After Clear: 0
                    ```
                    """,
                ExpectedOutput = "3: Ayla, Dara, Edda\n2: Ayla, Dara\nAfter Clear: 0",
                MustContain = [".RemoveRange(1, 2)", ".Remove(\"Edda\")", ".Clear()"],
                Hint = "RemoveRange takes the index to start at, then how many to remove. Print with $\"{line.Count}: {string.Join(\", \", line)}\".",
                Solution = """
                    List<string> line = ["Ayla", "Bram", "Cole", "Dara", "Edda"];

                    line.RemoveRange(1, 2);
                    Console.WriteLine($"{line.Count}: {string.Join(", ", line)}");

                    line.Remove("Edda");
                    Console.WriteLine($"{line.Count}: {string.Join(", ", line)}");

                    line.Clear();
                    Console.WriteLine($"After Clear: {line.Count}");
                    """,
            },
            new Exercise
            {
                Id = "3.1.4.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Throw out every boot",
                Prompt = """
                    This program throws away only one old boot, because Remove takes out only the first match. Change it so it keeps calling Remove for as long as Remove finds a boot, counting each one, and prints:

                    ```text
                    Threw away 3 old boots.
                    Bag: rope, torch
                    ```
                    """,
                StarterCode = """
                    List<string> bag = ["old boot", "rope", "old boot", "torch", "old boot"];
                    int thrownAway = 0;

                    bag.Remove("old boot");
                    thrownAway++;

                    Console.WriteLine($"Threw away {thrownAway} old boots.");
                    Console.WriteLine($"Bag: {string.Join(", ", bag)}");
                    """,
                ExpectedOutput = "Threw away 3 old boots.\nBag: rope, torch",
                MustContain = ["while (bag.Remove("],
                Hint = "Remove gives back true each time it takes a boot out, and false once there are none left. That's exactly a while loop's condition.",
                Solution = """
                    List<string> bag = ["old boot", "rope", "old boot", "torch", "old boot"];
                    int thrownAway = 0;

                    while (bag.Remove("old boot"))
                    {
                        thrownAway++;
                    }

                    Console.WriteLine($"Threw away {thrownAway} old boots.");
                    Console.WriteLine($"Bag: {string.Join(", ", bag)}");
                    """,
            },
            new Exercise
            {
                Id = "3.1.4.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Drop the last two",
                Prompt = """
                    The hero's bag holds `rope`, `torch`, `map` and `apple`, and is too heavy. Write a program that drops whatever was packed last, twice, using a loop. Each time, read the last item with `^1`, remove it with `RemoveAt(bag.Count - 1)`, and say what was dropped:

                    ```text
                    You drop the apple.
                    You drop the map.
                    Bag: rope, torch
                    ```
                    """,
                ExpectedOutput = "You drop the apple.\nYou drop the map.\nBag: rope, torch",
                MustContain = ["RemoveAt(bag.Count - 1)", "[^1]"],
                MustNotContain = ["RemoveAt(3)", "RemoveAt(2)"],
                Hint = "A for loop that runs twice. Inside it: string last = bag[^1]; then bag.RemoveAt(bag.Count - 1);. Count is smaller the second time, so the same line removes the new last item.",
                Solution = """
                    List<string> bag = ["rope", "torch", "map", "apple"];

                    for (int i = 0; i < 2; i++)
                    {
                        string last = bag[^1];
                        bag.RemoveAt(bag.Count - 1);
                        Console.WriteLine($"You drop the {last}.");
                    }

                    Console.WriteLine($"Bag: {string.Join(", ", bag)}");
                    """,
            },
            new Exercise
            {
                Id = "3.1.4.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The trader",
                Prompt = """
                    Write a trader's screen. The bag holds `wolf pelt`, `fang` and `old boot`, and the trader pays 4 gold for anything. While the bag isn't empty, print it with numbers, then ask `Sell which? (a number, or done)`. A number for something in the bag sells it; anything else gets `The trader shakes her head.`; `done` stops. At the end, print the gold and how many things are left.

                    If the player types `2`, `9`, `1` and then `done`, it prints:

                    ```text
                    1. wolf pelt
                    2. fang
                    3. old boot
                    Sell which? (a number, or done)
                    You sell the fang for 4 gold.
                    1. wolf pelt
                    2. old boot
                    Sell which? (a number, or done)
                    The trader shakes her head.
                    1. wolf pelt
                    2. old boot
                    Sell which? (a number, or done)
                    You sell the wolf pelt for 4 gold.
                    1. old boot
                    Sell which? (a number, or done)
                    Gold: 8. Left in the bag: 1
                    ```
                    """,
                ExpectedOutput = "1. wolf pelt\n2. fang\n3. old boot\nSell which? (a number, or done)\nYou sell the fang for 4 gold.\n1. wolf pelt\n2. old boot\nSell which? (a number, or done)\nThe trader shakes her head.\n1. wolf pelt\n2. old boot\nSell which? (a number, or done)\nYou sell the wolf pelt for 4 gold.\n1. old boot\nSell which? (a number, or done)\nGold: 8. Left in the bag: 1",
                Input = ["2", "9", "1", "done"],
                MustContain = [".RemoveAt("],
                MustNotContain = ["You sell the fang"],
                Hint = "A while (bag.Count > 0) loop. int.TryParse the answer, and only sell when the number is from 1 to bag.Count. The item is at index number - 1: read its name before RemoveAt.",
                Solution = """
                    List<string> bag = ["wolf pelt", "fang", "old boot"];
                    int gold = 0;

                    while (bag.Count > 0)
                    {
                        for (int i = 0; i < bag.Count; i++)
                        {
                            Console.WriteLine($"{i + 1}. {bag[i]}");
                        }

                        Console.WriteLine("Sell which? (a number, or done)");
                        string answer = Console.ReadLine() ?? "done";
                        if (answer == "done")
                        {
                            break;
                        }

                        if (int.TryParse(answer, out int number) && number >= 1 && number <= bag.Count)
                        {
                            Console.WriteLine($"You sell the {bag[number - 1]} for 4 gold.");
                            bag.RemoveAt(number - 1);
                            gold += 4;
                        }
                        else
                        {
                            Console.WriteLine("The trader shakes her head.");
                        }
                    }

                    Console.WriteLine($"Gold: {gold}. Left in the bag: {bag.Count}");
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "3.1.4.d1",
                Prompt = """
                    This program says the hero drinks a Troll draught, but there isn't one on the belt. Use Remove's answer so it prints:

                    ```text
                    You have no Troll draught.
                    Potions left: 1
                    ```
                    """,
                BrokenCode = """
                    List<string> belt = ["Minor tonic"];
                    string wanted = "Troll draught";

                    belt.Remove(wanted);
                    Console.WriteLine($"You drink the {wanted}.");
                    Console.WriteLine($"Potions left: {belt.Count}");
                    """,
                ExpectedOutput = "You have no Troll draught.\nPotions left: 1",
                Hint = "Remove gives back true or false. Put the call inside an if, and print a different message for each answer.",
                Solution = """
                    List<string> belt = ["Minor tonic"];
                    string wanted = "Troll draught";

                    if (belt.Remove(wanted))
                    {
                        Console.WriteLine($"You drink the {wanted}.");
                    }
                    else
                    {
                        Console.WriteLine($"You have no {wanted}.");
                    }

                    Console.WriteLine($"Potions left: {belt.Count}");
                    """,
            },
            new DebugDrill
            {
                Id = "3.1.4.d2",
                Prompt = """
                    This program should throw away the things in slots 2 and 4, but it stops with an ArgumentOutOfRangeException. Fix it so it prints:

                    ```text
                    rope, torch
                    ```
                    """,
                BrokenCode = """
                    List<string> bag = ["rope", "old boot", "torch", "rusty nail"];

                    // Throw away slot 2 and slot 4.
                    bag.RemoveAt(1);
                    bag.RemoveAt(3);

                    Console.WriteLine(string.Join(", ", bag));
                    """,
                ExpectedOutput = "rope, torch",
                Hint = "After the first RemoveAt, everything behind it moves back one place, so index 3 no longer exists. Which removal could go first without moving the other item?",
                Solution = """
                    List<string> bag = ["rope", "old boot", "torch", "rusty nail"];

                    // Throw away slot 4 and slot 2: the later one first, so the earlier one doesn't move.
                    bag.RemoveAt(3);
                    bag.RemoveAt(1);

                    Console.WriteLine(string.Join(", ", bag));
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does Remove give back?",
                null,
                ["true if it found the item and took it out, false if there was none", "The item it removed", "The new Count", "Nothing: it's void"],
                0,
                "Remove's bool lets you check and remove in one step, as in if (belt.Remove(potion))."),
            new QuizQuestion(
                "What's left in the list?",
                "List<int> n = [2, 0, 1];\nn.Remove(1);",
                ["2, 0", "2, 1", "0, 1", "2, 0, 1"],
                0,
                "Remove(1) removes the value 1, not the item at index 1. RemoveAt(1) would have removed the 0."),
            new QuizQuestion(
                "After bag.RemoveAt(0), where is the item that was at index 1?",
                null,
                ["At index 0", "Still at index 1", "At index 2", "It's removed too"],
                0,
                "Everything after a removed item moves back one place to close the gap."),
            new QuizQuestion(
                "Which takes every item out of a list?",
                null,
                ["bag.Clear();", "bag.Remove();", "bag.RemoveAt(0);", "bag = null;"],
                0,
                "Clear empties the list, so its Count is 0, and the list is still there for new items."),
            new QuizQuestion(
                "A bag holds map, rope, map. What does bag.Remove(\"map\") remove?",
                null,
                ["Only the first map", "Both maps", "The last map", "Nothing, because there are two"],
                0,
                "Remove takes out only the first item equal to the one you name. Calling it again would take the next."),
        ],
        RecapCards =
        [
            new RecapCard("3.1.4.c1", "Remove or RemoveAt?", "Remove(item) takes out the first item equal to it; RemoveAt(index) takes out whatever is at that index."),
            new RecapCard("3.1.4.c2", "What does Remove give back?", "true if it found and removed the item, false (changing nothing) if it wasn't there."),
            new RecapCard("3.1.4.c3", "What happens to the items after one you remove?", "They move back one place to close the gap, and Count goes down by one."),
            new RecapCard("3.1.4.c4", "How do you remove several items, or all of them?", "RemoveRange(index, count) removes several in a row; Clear() removes everything."),
        ],
    };

    private static LessonContent FindingItems() => new()
    {
        LessonId = "3.1.5",
        Concept = """
            Two questions come up all the time about a list: is this item in it, and where? `Contains` answers the first with true or false. `IndexOf` answers the second with the item's index, or -1 if it isn't there, just like Array.IndexOf in lesson 1.8.8.

            **Why you'd want it.** The gate needs the iron key: is it in the bag? The player wants to read the map: which slot is it in? A hero wants to join: are they in the party already?

            Think of looking for your keys in a row of coat pockets. You check the first pocket, then the next, and stop as soon as you find them. If you reach the last pocket without finding them, they aren't there.

            **Is it there, and where?**

            ```
            List<string> bag = ["rope", "iron key", "map"];

            Console.WriteLine(bag.Contains("iron key"));
            Console.WriteLine(bag.IndexOf("map"));
            Console.WriteLine(bag.IndexOf("lantern"));
            ```

            ```text
            True
            2
            -1
            ```

            **Piece by piece:**

            - `bag.Contains("iron key")` gives back true, because one of the items is `"iron key"`.
            - `bag.IndexOf("map")` gives back 2, the index of the first item equal to `"map"`.
            - `bag.IndexOf("lantern")` gives back -1. No index is ever -1, so it can only mean "not found". Always check for it before using the answer as an index.

            **How they look.** Both start at index 0 and check each item in turn, stopping at the first match. Looking at the items one at a time, from the start, until you find the one you want is called a **linear search**. It's the search you wrote yourself in lesson 1.8.6; these methods are that search, ready-made.

            **More than one match.** IndexOf finds only the first. `IndexOf(item, start)` starts looking at the index start instead of 0, so `bag.IndexOf("map", at + 1)` finds the next map after the one at index at. `LastIndexOf(item)` searches backwards from the end, and finds the last match.

            **What counts as equal.** Contains and IndexOf compare with Equals, as Remove does:

            - Strings are equal when their text is, character for character, so capitals count: `"Map"` isn't `"map"`.
            - Numbers are equal when their values are.
            - Records compare their values (lesson 2.12.4), so a list holding `new Item("Rope", 2)` contains another `new Item("Rope", 2)`.
            - Your own classes, unless they say otherwise with Equals (unit 2.15), are equal only to the very same object. A new object with the same name and level is a different object, so Contains says false.

            **The rules:**

            1. `Contains(item)` gives back true if any item equals it.
            2. `IndexOf(item)` gives back the first matching index, or -1. Check for -1 before using it.
            3. `IndexOf(item, start)` searches from start; `LastIndexOf(item)` finds the last match.
            4. Both are linear searches, comparing with Equals.

            **Common mistakes:**

            - Using IndexOf's answer without checking for -1. `bag[-1]` stops the program with an ArgumentOutOfRangeException.
            - Capitals that don't match. `bag.Contains("Iron key")` is false for `"iron key"`. Keep items in one style, such as all lower case.
            - Looking for a new object of a class that doesn't define Equals. It's never found. Look for the object you put in, or make the type a record.
            - Calling Contains and then IndexOf for the same item. IndexOf's answer already says whether it's there, so one search does both jobs.
            """,
        UnderTheHood = """
            **The cost grows with the list.** A linear search checks every item when the one you want isn't there. For a bag of 20 items that's nothing. For 100,000 items, searched every turn, it adds up. Unit 3.2 brings dictionaries and sets, which find an item by going straight to it instead of searching; that's the right tool when you look things up by name all the time.

            **Contains is IndexOf.** Contains is the same search as IndexOf, with the answer turned into a bool: true when the index isn't -1. So neither is quicker than the other.

            **Equals, chosen once.** For each search, the list asks .NET for the default way to compare its T. For a type that implements `IEquatable<T>`, as strings, numbers and records do (lesson 2.15.3), that's the type's own Equals. Otherwise it's the Equals every object has, which for a class means "the same object".

            **Searching a sorted list.** List<T> also has BinarySearch, which only works on a list that's sorted (lesson 3.1.6 sorts). It looks at the middle item, decides which half the one you want must be in, and throws the other half away, again and again. A million items take about 20 looks instead of up to a million. On a list that isn't sorted, its answers are wrong, so linear search is the safe default.
            """,
        Examples =
        [
            new WorkedExample(
                "Do you have the key?",
                """
                List<string> bag = ["rope", "iron key", "map"];
                string[] locks = ["iron key", "bone key"];

                foreach (string key in locks)
                {
                    if (bag.Contains(key))
                    {
                        Console.WriteLine($"The {key} turns in the lock.");
                    }
                    else
                    {
                        Console.WriteLine($"You need the {key}.");
                    }
                }
                """,
                """
                This prints `The iron key turns in the lock.` and then `You need the bone key.`

                Each lock names the key it needs. Contains checks the bag's items one by one: it finds the iron key at index 1, but checks all three items and finds no bone key.

                **Try this:** add `bag.Add("bone key");` before the loop. Both locks open.
                """),
            new WorkedExample(
                "Which slot?",
                """
                List<string> bag = ["rope", "torch", "map", "apple"];

                int at = bag.IndexOf("map");
                if (at == -1)
                {
                    Console.WriteLine("You have no map.");
                }
                else
                {
                    Console.WriteLine($"The map is in slot {at + 1}.");
                }
                """,
                """
                This prints `The map is in slot 3.`

                IndexOf gives back 2, the map's index. The if checks for -1 first, and only then uses the index, adding 1 because players count slots from 1.

                **Try this:** look for `"lantern"` instead. IndexOf gives back -1, and the program says so instead of stopping.
                """),
            new WorkedExample(
                "Every match",
                """
                List<string> log = ["hit", "miss", "hit", "hit", "miss"];

                int at = log.IndexOf("miss");
                while (at != -1)
                {
                    Console.WriteLine($"Missed swing {at + 1}");
                    at = log.IndexOf("miss", at + 1);
                }
                """,
                """
                This prints `Missed swing 2` and `Missed swing 5`.

                The first IndexOf finds the miss at index 1. Inside the loop, `IndexOf("miss", at + 1)` starts looking just after it, and finds the one at index 4. Searching from index 5, past the end of the list, finds nothing, so it gives back -1 and the loop stops.

                **Try this:** change the last item to "hit". Only swing 2 is printed.
                """),
            new WorkedExample(
                "Records and classes",
                """
                List<Item> shelf = [new Item("Rope", 2)];
                Console.WriteLine(shelf.Contains(new Item("Rope", 2)));

                List<Hero> party = [new Hero("Ayla")];
                Console.WriteLine(party.Contains(new Hero("Ayla")));

                record Item(string Name, int Price);

                class Hero(string name)
                {
                    public string Name { get; } = name;
                }
                """,
                """
                This prints `True`, then `False`.

                Item is a record, so two Items with the same name and price are equal, and Contains finds the one on the shelf. Hero is a class with no Equals of its own, so a Hero is only equal to itself. The second `new Hero("Ayla")` is a new object, and Contains, rightly, doesn't find it.

                **Try this:** keep the first hero in a variable, `Hero ayla = new Hero("Ayla");`, make the list with `[ayla]`, and ask `party.Contains(ayla)`. That's the same object, so it's True.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                List<string> bag = ["Rope", "Map"];
                Console.WriteLine($"{bag.Contains("map")} {bag.IndexOf("Map")}");
                """,
                "What does this print?",
                ["False 1", "True 1", "True 2", "False -1"],
                0,
                "Strings compare exactly, capitals included, so \"map\" isn't in the bag. \"Map\" is, at index 1."),
            new PredictQuestion(
                """
                List<int> rolls = [4, 6, 4, 1];
                Console.WriteLine($"{rolls.IndexOf(4)} {rolls.LastIndexOf(4)} {rolls.IndexOf(5)}");
                """,
                "What does this print?",
                ["0 2 -1", "0 2 0", "1 3 -1", "0 0 -1"],
                0,
                "IndexOf finds the first 4, at index 0. LastIndexOf finds the last, at index 2. There's no 5, so IndexOf gives back -1."),
            new PredictQuestion(
                """
                List<Coin> purse = [new Coin(5)];
                Console.WriteLine(purse.Contains(new Coin(5)));

                class Coin(int value)
                {
                    public int Value { get; } = value;
                }
                """,
                "What does this print?",
                ["False", "True", "5", "Nothing: error, because Coin has no Equals"],
                0,
                "Coin is a class without an Equals of its own, so Contains compares references, and the new Coin is a different object. If Coin were a record, it would print True."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "3.1.5.e1",
                Tier = ExerciseTier.Core,
                Title = "Gate and crypt",
                Prompt = """
                    Write a program with a bag holding `rope`, `iron key` and `torch`. The gate needs the iron key and the crypt needs the bone key. Use Contains to print what happens at each:

                    ```text
                    The gate swings open.
                    The crypt stays shut.
                    ```
                    """,
                ExpectedOutput = "The gate swings open.\nThe crypt stays shut.",
                MustContain = [".Contains(\"iron key\")", ".Contains(\"bone key\")"],
                Hint = "Two if statements, each with else: if (bag.Contains(\"iron key\")) for the gate, and the same for the bone key and the crypt. Choose your own message for when a door opens.",
                Solution = """
                    List<string> bag = ["rope", "iron key", "torch"];

                    if (bag.Contains("iron key"))
                    {
                        Console.WriteLine("The gate swings open.");
                    }
                    else
                    {
                        Console.WriteLine("The gate is locked.");
                    }

                    if (bag.Contains("bone key"))
                    {
                        Console.WriteLine("The crypt opens.");
                    }
                    else
                    {
                        Console.WriteLine("The crypt stays shut.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.1.5.e2",
                Tier = ExerciseTier.Core,
                Title = "Where's the map?",
                Prompt = """
                    Write a program with a bag holding `rope`, `torch`, `map` and `apple`. Use IndexOf to find the map and print its slot, counting from 1. Then look for a lantern the same way, and print that there isn't one:

                    ```text
                    The map is in slot 3.
                    No lantern in the bag.
                    ```
                    """,
                ExpectedOutput = "The map is in slot 3.\nNo lantern in the bag.",
                MustContain = [".IndexOf(\"map\")", ".IndexOf(\"lantern\")", "-1"],
                MustNotContain = ["slot 3"],
                Hint = "Keep each answer in a variable, and check it against -1 before printing a slot. The slot is the index + 1.",
                Solution = """
                    List<string> bag = ["rope", "torch", "map", "apple"];

                    int mapAt = bag.IndexOf("map");
                    if (mapAt != -1)
                    {
                        Console.WriteLine($"The map is in slot {mapAt + 1}.");
                    }

                    int lanternAt = bag.IndexOf("lantern");
                    if (lanternAt == -1)
                    {
                        Console.WriteLine("No lantern in the bag.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.1.5.e3",
                Tier = ExerciseTier.Core,
                Title = "Check for -1",
                Prompt = """
                    This program stops with an ArgumentOutOfRangeException, because there's no map in the bag. Check IndexOf's answer first, so it prints:

                    ```text
                    You have no map.
                    ```
                    """,
                StarterCode = """
                    List<string> bag = ["rope", "torch"];

                    int at = bag.IndexOf("map");
                    Console.WriteLine($"You unfold the {bag[at]}.");
                    """,
                ExpectedOutput = "You have no map.",
                MustContain = ["-1"],
                Hint = "IndexOf gives back -1 when the item isn't there, and bag[-1] is out of range. Use an if with an else.",
                Solution = """
                    List<string> bag = ["rope", "torch"];

                    int at = bag.IndexOf("map");
                    if (at == -1)
                    {
                        Console.WriteLine("You have no map.");
                    }
                    else
                    {
                        Console.WriteLine($"You unfold the {bag[at]}.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.1.5.e4",
                Tier = ExerciseTier.Core,
                Title = "From memory: who's in the party?",
                Prompt = """
                    Without looking back, write a program with a party list of Ayla, Bram and Cole, and an array of two names to look for, Bram and Wren. For each name, use IndexOf to print where they are in the party, or that they aren't in it:

                    ```text
                    Bram is number 2 in the party.
                    Wren isn't in the party.
                    ```
                    """,
                ExpectedOutput = "Bram is number 2 in the party.\nWren isn't in the party.",
                MustContain = [".IndexOf("],
                MustNotContain = ["number 2"],
                Hint = "A foreach over the names. Inside it, int at = party.IndexOf(name);, then an if on -1.",
                Solution = """
                    List<string> party = ["Ayla", "Bram", "Cole"];
                    string[] names = ["Bram", "Wren"];

                    foreach (string name in names)
                    {
                        int at = party.IndexOf(name);
                        if (at == -1)
                        {
                            Console.WriteLine($"{name} isn't in the party.");
                        }
                        else
                        {
                            Console.WriteLine($"{name} is number {at + 1} in the party.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.1.5.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Every miss",
                Prompt = """
                    Write a program with the swing log `hit`, `miss`, `hit`, `miss`, `miss`. Without a for or foreach loop, use IndexOf with a start index to find every miss, print the number of each swing that missed, and then how many there were:

                    ```text
                    Missed swing 2
                    Missed swing 4
                    Missed swing 5
                    3 misses
                    ```
                    """,
                ExpectedOutput = "Missed swing 2\nMissed swing 4\nMissed swing 5\n3 misses",
                MustContain = [".IndexOf(\"miss\""],
                MustNotContain = ["for (", "foreach"],
                Hint = "Find the first miss, then loop while the answer isn't -1: count it, print it, and search again from just after it with IndexOf(\"miss\", at + 1).",
                Solution = """
                    List<string> log = ["hit", "miss", "hit", "miss", "miss"];

                    int misses = 0;
                    int at = log.IndexOf("miss");
                    while (at != -1)
                    {
                        misses++;
                        Console.WriteLine($"Missed swing {at + 1}");
                        at = log.IndexOf("miss", at + 1);
                    }

                    Console.WriteLine($"{misses} misses");
                    """,
            },
            new Exercise
            {
                Id = "3.1.5.e6",
                Tier = ExerciseTier.Stretch,
                Title = "For sale?",
                Prompt = """
                    Write a record `Item(string Name, int Price)`. The shop's list holds a Rope for 3, a Torch for 1 and a Lantern for 12. The player asks about a Torch for 1 and a Torch for 2. For each, use IndexOf with the whole record to print which slot it's in, or that it's not for sale:

                    ```text
                    Torch for 1: slot 2
                    Torch for 2: not for sale
                    ```
                    """,
                ExpectedOutput = "Torch for 1: slot 2\nTorch for 2: not for sale",
                MustContain = ["record Item", ".IndexOf("],
                Hint = "Put the two asked-for Items in an array and foreach over it. Records compare every value, so a Torch for 2 doesn't equal the shop's Torch for 1.",
                Solution = """
                    List<Item> shop = [new Item("Rope", 3), new Item("Torch", 1), new Item("Lantern", 12)];
                    Item[] asked = [new Item("Torch", 1), new Item("Torch", 2)];

                    foreach (Item item in asked)
                    {
                        int at = shop.IndexOf(item);
                        if (at == -1)
                        {
                            Console.WriteLine($"{item.Name} for {item.Price}: not for sale");
                        }
                        else
                        {
                            Console.WriteLine($"{item.Name} for {item.Price}: slot {at + 1}");
                        }
                    }

                    record Item(string Name, int Price);
                    """,
            },
            new Exercise
            {
                Id = "3.1.5.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Already here?",
                Prompt = """
                    Bram is in the party, but this program says a stranger has arrived, because Contains compares two different Hero objects. Make Hero a positional record with the same two properties, so heroes with the same name and level count as equal, and it prints:

                    ```text
                    Bram is already here.
                    ```
                    """,
                StarterCode = """
                    List<Hero> party = [new Hero("Ayla", 5), new Hero("Bram", 3)];
                    Hero visitor = new Hero("Bram", 3);

                    Console.WriteLine(party.Contains(visitor) ? "Bram is already here." : "A stranger arrives.");

                    class Hero(string name, int level)
                    {
                        public string Name { get; } = name;
                        public int Level { get; } = level;
                    }
                    """,
                ExpectedOutput = "Bram is already here.",
                MustContain = ["record Hero"],
                Hint = "record Hero(string Name, int Level); replaces the whole class. Records compare their values, so Contains finds the matching Bram.",
                Solution = """
                    List<Hero> party = [new Hero("Ayla", 5), new Hero("Bram", 3)];
                    Hero visitor = new Hero("Bram", 3);

                    Console.WriteLine(party.Contains(visitor) ? "Bram is already here." : "A stranger arrives.");

                    record Hero(string Name, int Level);
                    """,
            },
            new Exercise
            {
                Id = "3.1.5.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Keys and locks",
                Prompt = """
                    The hero carries an `iron key`. Write a program that asks `Command?` and reads commands until `done`:

                    - `take NAME`: if the hero already carries it, print `You already have the NAME.`; otherwise add it and print `You take the NAME.`
                    - `use NAME`: if the hero carries it, print which slot it came from, `You use the NAME from slot N.`, and remove it; otherwise print `You have no NAME.`
                    - anything else: print `Try take, use or done.`

                    At the end, print what the hero carries, or `You carry nothing.` Names can be more than one word. If the player types `take bone key`, `take bone key`, `use iron key`, `use silver key`, `dance` and `done`, it prints:

                    ```text
                    Command?
                    You take the bone key.
                    Command?
                    You already have the bone key.
                    Command?
                    You use the iron key from slot 1.
                    Command?
                    You have no silver key.
                    Command?
                    Try take, use or done.
                    Command?
                    You carry: bone key
                    ```
                    """,
                ExpectedOutput = "Command?\nYou take the bone key.\nCommand?\nYou already have the bone key.\nCommand?\nYou use the iron key from slot 1.\nCommand?\nYou have no silver key.\nCommand?\nTry take, use or done.\nCommand?\nYou carry: bone key",
                Input = ["take bone key", "take bone key", "use iron key", "use silver key", "dance", "done"],
                MustContain = [".Contains(", ".IndexOf("],
                MustNotContain = ["bone key"],
                Hint = "line.StartsWith(\"take \") spots the command, and line.Substring(5) is the rest of the line, the name. For use, IndexOf gives the slot and the -1 check in one search; then RemoveAt.",
                Solution = """
                    List<string> carried = ["iron key"];

                    while (true)
                    {
                        Console.WriteLine("Command?");
                        string line = Console.ReadLine() ?? "done";
                        if (line == "done")
                        {
                            break;
                        }

                        if (line.StartsWith("take "))
                        {
                            string thing = line.Substring(5);
                            if (carried.Contains(thing))
                            {
                                Console.WriteLine($"You already have the {thing}.");
                            }
                            else
                            {
                                carried.Add(thing);
                                Console.WriteLine($"You take the {thing}.");
                            }
                        }
                        else if (line.StartsWith("use "))
                        {
                            string thing = line.Substring(4);
                            int at = carried.IndexOf(thing);
                            if (at == -1)
                            {
                                Console.WriteLine($"You have no {thing}.");
                            }
                            else
                            {
                                carried.RemoveAt(at);
                                Console.WriteLine($"You use the {thing} from slot {at + 1}.");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Try take, use or done.");
                        }
                    }

                    if (carried.Count == 0)
                    {
                        Console.WriteLine("You carry nothing.");
                    }
                    else
                    {
                        Console.WriteLine($"You carry: {string.Join(", ", carried)}");
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "3.1.5.d1",
                Prompt = """
                    The player typed `iron key`, and the key is in the bag, but the gate stays shut. Everything in the bag should be written in lower case, like what the player types. Fix the bag so the program prints:

                    ```text
                    You unlock the gate.
                    ```
                    """,
                BrokenCode = """
                    List<string> bag = ["rope", "Iron key", "map"];
                    string wanted = "iron key";

                    if (bag.Contains(wanted))
                    {
                        Console.WriteLine("You unlock the gate.");
                    }
                    else
                    {
                        Console.WriteLine("The gate stays shut.");
                    }
                    """,
                ExpectedOutput = "You unlock the gate.",
                Hint = "Contains compares strings exactly, capitals included. Compare the item in the bag with wanted, letter by letter.",
                Solution = """
                    List<string> bag = ["rope", "iron key", "map"];
                    string wanted = "iron key";

                    if (bag.Contains(wanted))
                    {
                        Console.WriteLine("You unlock the gate.");
                    }
                    else
                    {
                        Console.WriteLine("The gate stays shut.");
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does IndexOf give back when the item isn't in the list?",
                null,
                ["-1", "0", "The list's Count", "It stops with an exception"],
                0,
                "-1 is never a real index, so it can only mean \"not found\". Check for it before using the answer."),
            new QuizQuestion(
                "What is a linear search?",
                null,
                ["Looking at the items one at a time, from the start, until you find the one you want", "Jumping straight to an item by its index", "Sorting a list, then searching it", "Searching only the first and last items"],
                0,
                "Contains and IndexOf both work this way, so they check every item when the one you want isn't there."),
            new QuizQuestion(
                "Why does this print False?",
                "List<Hero> party = [new Hero(\"Ayla\")];\nConsole.WriteLine(party.Contains(new Hero(\"Ayla\")));\n\nclass Hero(string name)\n{\n    public string Name { get; } = name;\n}",
                ["Hero is a class with no Equals of its own, so only the very same object counts as equal", "Contains only works on strings", "The names are compared with capitals", "The list is empty"],
                0,
                "Contains compares with Equals, which for a class means the same object. A record, or a class with its own Equals, would compare the names."),
            new QuizQuestion(
                "A list called log holds several \"miss\" items. Which finds the second one?",
                null,
                ["log.IndexOf(\"miss\", log.IndexOf(\"miss\") + 1)", "log.IndexOf(\"miss\", 2)", "log.IndexOf(\"miss\") + 1", "log.LastIndexOf(\"miss\")"],
                0,
                "Start the second search just after the first match. LastIndexOf finds the last miss, which is only the second if there are exactly two."),
            new QuizQuestion(
                "A bag holds \"map\". What does bag.Contains(\"Map\") give back?",
                null,
                ["False: comparing strings is exact, capitals included", "True: Contains ignores capitals", "It stops with an exception", "1"],
                0,
                "Strings are equal only when every character matches, and M and m are different characters."),
        ],
        RecapCards =
        [
            new RecapCard("3.1.5.c1", "What's the difference between Contains and IndexOf?", "Contains says whether an item is there, true or false. IndexOf says where, or -1 if it isn't."),
            new RecapCard("3.1.5.c2", "What is a linear search?", "Looking at the items one at a time, from the start, until you find the one you want. Contains and IndexOf both do it."),
            new RecapCard("3.1.5.c3", "How do Contains and IndexOf decide two items are equal?", "With Equals: strings by their exact text, records by their values, classes by being the same object unless they define Equals."),
            new RecapCard("3.1.5.c4", "How do you find the next match after index at?", "list.IndexOf(item, at + 1), which starts searching at that index."),
        ],
    };

    private static LessonContent SortingAList() => new()
    {
        LessonId = "3.1.6",
        Concept = """
            A list can put itself in order. `list.Sort()` sorts it by the items' own order: numbers smallest first, strings A to Z, and your own types by their CompareTo, from IComparable<T> (lesson 2.15.5). For any other order, you hand Sort a **comparer**: an object whose Compare method says which of two items comes first, so items can be sorted in an order you choose.

            **Why you'd want it.** One bag, many screens. The trader's screen shows the most valuable items first, the bag screen shows them A to Z, and the party screen shows heroes by level. A class can have only one CompareTo, its natural order. Every other order is a comparer.

            Think of a librarian with a trolley of books. Left to herself, she shelves them by title, which is their natural order. Hand her a card saying "tallest first", and she shelves the same books that way instead. The card is the comparer.

            **Sorting by the items' own order:**

            ```
            List<int> prices = [12, 5, 30, 8];
            prices.Sort();
            Console.WriteLine(string.Join(", ", prices));

            prices.Reverse();
            Console.WriteLine(string.Join(", ", prices));
            ```

            ```text
            5, 8, 12, 30
            30, 12, 8, 5
            ```

            Sort puts the list in order and gives nothing back: the list itself is changed. `Reverse()` turns it back to front, so Sort and then Reverse gives biggest first.

            **Sorting with a comparer:**

            ```
            List<Hero> party = [new Hero("Cole", 5), new Hero("Ayla", 7), new Hero("Bram", 3)];
            party.Sort(new ByName());

            foreach (Hero hero in party)
            {
                Console.WriteLine($"{hero.Name}, level {hero.Level}");
            }

            class Hero(string name, int level)
            {
                public string Name { get; } = name;
                public int Level { get; } = level;
            }

            class ByName : IComparer<Hero>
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

                    return string.Compare(x.Name, y.Name, StringComparison.Ordinal);
                }
            }
            ```

            ```text
            Ayla, level 7
            Bram, level 3
            Cole, level 5
            ```

            **Piece by piece:**

            - `IComparer<Hero>` is a generic interface .NET gives you, like IComparable<T> (lesson 2.13.8). It promises one method, `int Compare(Hero? x, Hero? y)`.
            - Compare works like CompareTo, but is handed both items: it gives back a negative number if x comes first, zero if they're level, and a positive number if y comes first. Only the sign counts.
            - The ? on each parameter is there because the interface says either could be null. The rule from lesson 2.15.5 holds: nothing comes first. Two nulls are level; a null x comes first; a null y comes after.
            - Once both are known to be there, compare their keys, here the names, with string.Compare and StringComparison.Ordinal, so the order is the same on every device.
            - `party.Sort(new ByName())` makes a ByName object and hands it to Sort, which calls its Compare on pairs of heroes until the list is in order.
            - Hero itself doesn't implement IComparable at all. The comparer does all the comparing.

            **Highest first, and ties.** Everything from lesson 2.15.5 carries over. For highest first, compare the other way round: `y.Level.CompareTo(x.Level)`. Compare the most important key first, return its answer unless it's 0, and end with a tie-breaker, because Sort doesn't promise to keep level items in the order they started in.

            **Values need no null check.** For a value type, such as int or a record struct, an item can never be null, so the method is just `public int Compare(int x, int y) => y.CompareTo(x);`, with no question marks.

            **The rules:**

            1. `list.Sort()` sorts by the items' own CompareTo, lowest first.
            2. For any other order, write a class that implements IComparer<T>, and pass one to Sort: `list.Sort(new ByName())`.
            3. Compare(x, y) gives back negative if x comes first, 0 if level, positive if y comes first. Deal with null first.
            4. `list.Reverse()` turns the list back to front.
            5. Sort and Reverse change the list and give nothing back.

            **Common mistakes:**

            - Calling `Sort()` on a list of a class with no CompareTo. It compiles, then stops with an InvalidOperationException, Failed to compare two elements in the array. Give the class IComparable<T>, or pass a comparer.
            - `List<int> sorted = prices.Sort();` is **CS0029**: Sort gives back void, so there's nothing to store. Sort the list, then use the list.
            - `public int Compare(Hero x, Hero y)` for a class, without the question marks: warning **CS8767**, because the parameters don't match the interface's.
            - `party.Sort(ByName);` without new: **CS0119**, 'ByName' is a type, which is not valid in the given context. Sort needs a comparer object, so make one with new.
            """,
        UnderTheHood = """
            **The same sort as arrays.** A list sorts the hidden array it keeps its items in, with the same introsort as Array.Sort (lesson 2.15.5), so everything you learned there holds: Compare is called many times, it must always give the same answer for the same two items, and items that compare as level can end up in either order. A tie-breaker settles them.

            **Where Sort() finds its order.** Without a comparer, Sort asks .NET for the default comparer for T. That one uses T's IComparable<T> if it has one, which is why ints, strings and your IComparable classes sort with no help. Passing a comparer replaces the default.

            **Strings and culture.** `names.Sort()` orders strings by the culture the program runs in (lesson 1.11.10). For an order that's the same everywhere, .NET has ready-made comparers for strings: `names.Sort(StringComparer.Ordinal);` sorts by each character's number, capitals before small letters.

            **Comparers are small objects.** A comparer usually has no fields at all: it's just its Compare method, wrapped in an object so it can be handed to Sort. Unit 3.6 shows a shorter way to hand Sort an order, written right where it's needed. The class you write here is how .NET itself describes an order, and it's the one you'll keep meeting, from Unity's code to .NET's own collections.
            """,
        Examples =
        [
            new WorkedExample(
                "Numbers and names",
                """
                List<int> prices = [12, 5, 30, 8];
                List<string> names = ["Cole", "Ayla", "Bram"];

                prices.Sort();
                names.Sort();
                Console.WriteLine(string.Join(", ", prices));
                Console.WriteLine(string.Join(", ", names));

                prices.Reverse();
                Console.WriteLine(string.Join(", ", prices));
                """,
                """
                This prints:

                ```text
                5, 8, 12, 30
                Ayla, Bram, Cole
                30, 12, 8, 5
                ```

                ints and strings both implement IComparable of themselves, so Sort() needs no help: numbers go smallest first, and names A to Z. Reverse then turns the prices back to front, which after a sort means dearest first.

                **Try this:** call `names.Reverse();` before `names.Sort();`. It makes no difference to the result: Sort puts them in order whatever order they started in.
                """),
            new WorkedExample(
                "Your own order",
                """
                List<Hero> party = [new Hero("Cole", 5), new Hero("Ayla", 7), new Hero("Bram", 3)];

                party.Sort(new HighestLevelFirst());

                foreach (Hero hero in party)
                {
                    Console.WriteLine($"{hero.Name}, level {hero.Level}");
                }

                class Hero(string name, int level)
                {
                    public string Name { get; } = name;
                    public int Level { get; } = level;
                }

                class HighestLevelFirst : IComparer<Hero>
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

                        int byLevel = y.Level.CompareTo(x.Level);
                        if (byLevel != 0)
                        {
                            return byLevel;
                        }

                        return string.Compare(x.Name, y.Name, StringComparison.Ordinal);
                    }
                }
                """,
                """
                This prints `Ayla, level 7`, `Cole, level 5` and `Bram, level 3`.

                After the null checks, the comparer compares levels with y on the left, so the highest level comes first. Only if two heroes share a level do their names decide, A to Z, so the order is the same every time.

                **Try this:** add `new Hero("Dara", 5)` to the party. She and Cole are both level 5, so the tie-breaker puts Cole first, then Dara.
                """),
            new WorkedExample(
                "Most valuable first",
                """
                List<Item> loot = [new Item("Wolf pelt", 4), new Item("Ember blade", 40), new Item("Oak shield", 12), new Item("Bone charm", 12)];
                loot.Sort(new MostValuableFirst());

                foreach (Item item in loot)
                {
                    Console.WriteLine($"{item.Name}: {item.Price} gold");
                }

                record Item(string Name, int Price);

                class MostValuableFirst : IComparer<Item>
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

                        int byPrice = y.Price.CompareTo(x.Price);
                        if (byPrice != 0)
                        {
                            return byPrice;
                        }

                        return string.Compare(x.Name, y.Name, StringComparison.Ordinal);
                    }
                }
                """,
                """
                This prints:

                ```text
                Ember blade: 40 gold
                Bone charm: 12 gold
                Oak shield: 12 gold
                Wolf pelt: 4 gold
                ```

                The trader's screen: dearest first. The Bone charm and the Oak shield cost the same, so their names break the tie. Item is a record, which is a class, so its items could be null, and the comparer checks for that first.

                **Try this:** write a second comparer, CheapestFirst, by swapping x and y in the price comparison, and sort with it instead.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                List<string> party = ["Bram", "Ayla", "Cole"];
                party.Sort();
                party.Reverse();
                Console.WriteLine(string.Join(", ", party));
                """,
                "What does this print?",
                ["Cole, Bram, Ayla", "Ayla, Bram, Cole", "Cole, Ayla, Bram", "Bram, Ayla, Cole"],
                0,
                "Sort puts the names A to Z: Ayla, Bram, Cole. Reverse turns that back to front."),
            new PredictQuestion(
                """
                List<int> rolls = [3, 9, 1];
                rolls.Sort(new HighestFirst());
                Console.WriteLine(string.Join(", ", rolls));

                class HighestFirst : IComparer<int>
                {
                    public int Compare(int x, int y) => y.CompareTo(x);
                }
                """,
                "What does this print?",
                ["9, 3, 1", "1, 3, 9", "3, 9, 1", "Nothing: error, because Compare has no question marks"],
                0,
                "Comparing y with x, the other way round, gives highest first. An int can't be null, so the parameters need no question marks."),
            new PredictQuestion(
                """
                List<Hero> party = [new Hero("Bram"), new Hero("Ayla")];
                party.Sort();
                Console.WriteLine(party[0].Name);

                class Hero(string name)
                {
                    public string Name { get; } = name;
                }
                """,
                "What happens when you run this?",
                ["It stops with an InvalidOperationException: a Hero has no CompareTo, so Sort can't compare two of them", "It prints Ayla", "It prints Bram", "Error CS0029 before it runs"],
                0,
                "It compiles, because any list has Sort(). But Sort() needs the items' own order, and Hero has none. Implement IComparable<Hero>, or pass a comparer."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "3.1.6.e1",
                Tier = ExerciseTier.Core,
                Title = "Lowest first, then highest",
                Prompt = """
                    Write a program with the rolls 14, 3, 9, 20 and 7 in a list. Sort it and print it, then reverse it and print it again:

                    ```text
                    3, 7, 9, 14, 20
                    20, 14, 9, 7, 3
                    ```
                    """,
                ExpectedOutput = "3, 7, 9, 14, 20\n20, 14, 9, 7, 3",
                MustContain = [".Sort()", ".Reverse()"],
                MustNotContain = ["3, 7, 9"],
                Hint = "rolls.Sort(); changes the list. Print it with string.Join, then rolls.Reverse(); and print again.",
                Solution = """
                    List<int> rolls = [14, 3, 9, 20, 7];

                    rolls.Sort();
                    Console.WriteLine(string.Join(", ", rolls));

                    rolls.Reverse();
                    Console.WriteLine(string.Join(", ", rolls));
                    """,
            },
            new Exercise
            {
                Id = "3.1.6.e2",
                Tier = ExerciseTier.Core,
                Title = "Sort gives nothing back",
                Prompt = """
                    This program won't run. The compiler reports **CS0029**, because Sort gives back void. Fix it so it sorts the prices and prints:

                    ```text
                    Cheapest first: 5, 8, 12, 30
                    ```
                    """,
                StarterCode = """
                    List<int> prices = [12, 5, 30, 8];
                    List<int> sorted = prices.Sort();
                    Console.WriteLine($"Cheapest first: {string.Join(", ", sorted)}");
                    """,
                ExpectedOutput = "Cheapest first: 5, 8, 12, 30",
                MustContain = ["prices.Sort();"],
                Hint = "Sort changes the list it's called on. Call it as a statement of its own, then print prices.",
                Solution = """
                    List<int> prices = [12, 5, 30, 8];
                    prices.Sort();
                    Console.WriteLine($"Cheapest first: {string.Join(", ", prices)}");
                    """,
            },
            new Exercise
            {
                Id = "3.1.6.e3",
                Tier = ExerciseTier.Core,
                Title = "Heroes by level",
                Prompt = """
                    Write a class `Hero` with a primary constructor and two properties, Name and Level, that implements `IComparable<Hero>` so heroes sort lowest level first. Put Ayla (level 7), Bram (3) and Cole (5) in a `List<Hero>`, sort it with `Sort()`, and print:

                    ```text
                    Bram, level 3
                    Cole, level 5
                    Ayla, level 7
                    ```
                    """,
                ExpectedOutput = "Bram, level 3\nCole, level 5\nAyla, level 7",
                MustContain = ["IComparable<Hero>", ".Sort()"],
                Hint = "CompareTo(Hero? other) gives back 1 when other is null, and otherwise Level.CompareTo(other.Level).",
                Solution = """
                    List<Hero> party = [new Hero("Ayla", 7), new Hero("Bram", 3), new Hero("Cole", 5)];
                    party.Sort();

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
            new Exercise
            {
                Id = "3.1.6.e4",
                Tier = ExerciseTier.Core,
                Title = "Highest roll first",
                Prompt = """
                    Write a comparer class `HighestFirst` that implements `IComparer<int>`, and use it to sort the rolls 3, 9, 1 and 6, highest first, without Reverse:

                    ```text
                    9, 6, 3, 1
                    ```
                    """,
                ExpectedOutput = "9, 6, 3, 1",
                MustContain = ["IComparer<int>", ".Sort(new HighestFirst())"],
                MustNotContain = [".Reverse()"],
                Hint = "An int can't be null, so Compare is one line: public int Compare(int x, int y) => y.CompareTo(x);.",
                Solution = """
                    List<int> rolls = [3, 9, 1, 6];
                    rolls.Sort(new HighestFirst());
                    Console.WriteLine(string.Join(", ", rolls));

                    class HighestFirst : IComparer<int>
                    {
                        public int Compare(int x, int y) => y.CompareTo(x);
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.1.6.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: A to Z",
                Prompt = """
                    Without looking back, write a record `Hero(string Name, int Level)` and a comparer class `ByName` that sorts heroes A to Z, using string.Compare with StringComparison.Ordinal. Deal with null first. Sort a list of Cole (5), Ayla (7) and Bram (3) with it, and print:

                    ```text
                    Ayla, level 7
                    Bram, level 3
                    Cole, level 5
                    ```
                    """,
                ExpectedOutput = "Ayla, level 7\nBram, level 3\nCole, level 5",
                MustContain = ["IComparer<Hero>", "new ByName()", "StringComparison.Ordinal"],
                Hint = "Compare(Hero? x, Hero? y): two nulls are level, a null x comes first, a null y comes after. Then compare the names.",
                Solution = """
                    List<Hero> party = [new Hero("Cole", 5), new Hero("Ayla", 7), new Hero("Bram", 3)];
                    party.Sort(new ByName());

                    foreach (Hero hero in party)
                    {
                        Console.WriteLine($"{hero.Name}, level {hero.Level}");
                    }

                    record Hero(string Name, int Level);

                    class ByName : IComparer<Hero>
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

                            return string.Compare(x.Name, y.Name, StringComparison.Ordinal);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.1.6.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Break the tie",
                Prompt = """
                    The Oak shield and the Bone charm both cost 12, and this comparer has nothing to say about which comes first, so they come out in whatever order Sort leaves them. Add a tie-breaker: when the prices are level, names A to Z, with string.Compare and StringComparison.Ordinal. Then it always prints:

                    ```text
                    40 gold: Ember blade
                    12 gold: Bone charm
                    12 gold: Oak shield
                    4 gold: Wolf pelt
                    ```
                    """,
                StarterCode = """
                    List<Item> loot = [new Item("Oak shield", 12), new Item("Wolf pelt", 4), new Item("Ember blade", 40), new Item("Bone charm", 12)];
                    loot.Sort(new MostValuableFirst());

                    foreach (Item item in loot)
                    {
                        Console.WriteLine($"{item.Price} gold: {item.Name}");
                    }

                    record Item(string Name, int Price);

                    class MostValuableFirst : IComparer<Item>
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

                            return y.Price.CompareTo(x.Price);
                        }
                    }
                    """,
                ExpectedOutput = "40 gold: Ember blade\n12 gold: Bone charm\n12 gold: Oak shield\n4 gold: Wolf pelt",
                MustContain = ["StringComparison.Ordinal"],
                Hint = "Keep the price comparison in a variable. If it isn't 0, return it; otherwise return string.Compare(x.Name, y.Name, StringComparison.Ordinal).",
                Solution = """
                    List<Item> loot = [new Item("Oak shield", 12), new Item("Wolf pelt", 4), new Item("Ember blade", 40), new Item("Bone charm", 12)];
                    loot.Sort(new MostValuableFirst());

                    foreach (Item item in loot)
                    {
                        Console.WriteLine($"{item.Price} gold: {item.Name}");
                    }

                    record Item(string Name, int Price);

                    class MostValuableFirst : IComparer<Item>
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

                            int byPrice = y.Price.CompareTo(x.Price);
                            if (byPrice != 0)
                            {
                                return byPrice;
                            }

                            return string.Compare(x.Name, y.Name, StringComparison.Ordinal);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.1.6.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Two orders, one list",
                Prompt = """
                    Write a `record struct Quest(string Name, int Level)` and two comparers for it: `ByLevel` (lowest first, then names A to Z) and `ByName` (A to Z, with StringComparison.Ordinal). A record struct can't be null, so their Compare methods take `Quest x, Quest y`. Sort the list of quests with each in turn, and print it after each sort:

                    ```text
                    By level:
                      Rats in the cellar (level 1)
                      Wolves at the mill (level 3)
                      The barrow king (level 8)
                    By name:
                      Rats in the cellar (level 1)
                      The barrow king (level 8)
                      Wolves at the mill (level 3)
                    ```

                    The quests are Wolves at the mill (3), The barrow king (8) and Rats in the cellar (1).
                    """,
                ExpectedOutput = "By level:\n  Rats in the cellar (level 1)\n  Wolves at the mill (level 3)\n  The barrow king (level 8)\nBy name:\n  Rats in the cellar (level 1)\n  The barrow king (level 8)\n  Wolves at the mill (level 3)",
                MustContain = ["record struct Quest", "IComparer<Quest>", "new ByLevel()", "new ByName()"],
                Hint = "A local function Show(string heading) can print the heading and every quest, so you call it after each Sort instead of writing the loop twice.",
                Solution = """
                    List<Quest> quests = [new Quest("Wolves at the mill", 3), new Quest("The barrow king", 8), new Quest("Rats in the cellar", 1)];

                    quests.Sort(new ByLevel());
                    Show("By level");

                    quests.Sort(new ByName());
                    Show("By name");

                    void Show(string heading)
                    {
                        Console.WriteLine($"{heading}:");
                        foreach (Quest quest in quests)
                        {
                            Console.WriteLine($"  {quest.Name} (level {quest.Level})");
                        }
                    }

                    record struct Quest(string Name, int Level);

                    class ByLevel : IComparer<Quest>
                    {
                        public int Compare(Quest x, Quest y)
                        {
                            int byLevel = x.Level.CompareTo(y.Level);
                            return byLevel != 0 ? byLevel : string.Compare(x.Name, y.Name, StringComparison.Ordinal);
                        }
                    }

                    class ByName : IComparer<Quest>
                    {
                        public int Compare(Quest x, Quest y) => string.Compare(x.Name, y.Name, StringComparison.Ordinal);
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.1.6.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The loot screen",
                Prompt = """
                    Write a loot screen that sorts the same list whichever way the player asks. The loot is a list of `record Item(string Name, int Price)`: Oak shield (12), Wolf pelt (4), Ember blade (40) and Bone charm (12). Ask `Sort by? (price, name or done)`. For `price`, sort most valuable first, with names A to Z breaking ties; for `name`, sort A to Z; then print every item. Anything else gets `You can sort by price or name.` When the player types `done`, print `You close the pack.`

                    If the player types `name`, `price`, `level` and then `done`, it prints:

                    ```text
                    Sort by? (price, name or done)
                    Bone charm: 12 gold
                    Ember blade: 40 gold
                    Oak shield: 12 gold
                    Wolf pelt: 4 gold
                    Sort by? (price, name or done)
                    Ember blade: 40 gold
                    Bone charm: 12 gold
                    Oak shield: 12 gold
                    Wolf pelt: 4 gold
                    Sort by? (price, name or done)
                    You can sort by price or name.
                    Sort by? (price, name or done)
                    You close the pack.
                    ```
                    """,
                ExpectedOutput = "Sort by? (price, name or done)\nBone charm: 12 gold\nEmber blade: 40 gold\nOak shield: 12 gold\nWolf pelt: 4 gold\nSort by? (price, name or done)\nEmber blade: 40 gold\nBone charm: 12 gold\nOak shield: 12 gold\nWolf pelt: 4 gold\nSort by? (price, name or done)\nYou can sort by price or name.\nSort by? (price, name or done)\nYou close the pack.",
                Input = ["name", "price", "level", "done"],
                MustContain = ["IComparer<Item>"],
                MustNotContain = ["Ember blade: 40"],
                Hint = "Two comparer classes, MostValuableFirst and ByName. In the loop, sort with the one the player asked for, or print the help and continue; then print every item.",
                Solution = """
                    List<Item> loot = [new Item("Oak shield", 12), new Item("Wolf pelt", 4), new Item("Ember blade", 40), new Item("Bone charm", 12)];

                    while (true)
                    {
                        Console.WriteLine("Sort by? (price, name or done)");
                        string answer = Console.ReadLine() ?? "done";
                        if (answer == "done")
                        {
                            break;
                        }

                        if (answer == "price")
                        {
                            loot.Sort(new MostValuableFirst());
                        }
                        else if (answer == "name")
                        {
                            loot.Sort(new ByName());
                        }
                        else
                        {
                            Console.WriteLine("You can sort by price or name.");
                            continue;
                        }

                        foreach (Item item in loot)
                        {
                            Console.WriteLine($"{item.Name}: {item.Price} gold");
                        }
                    }

                    Console.WriteLine("You close the pack.");

                    record Item(string Name, int Price);

                    class MostValuableFirst : IComparer<Item>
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

                            int byPrice = y.Price.CompareTo(x.Price);
                            if (byPrice != 0)
                            {
                                return byPrice;
                            }

                            return string.Compare(x.Name, y.Name, StringComparison.Ordinal);
                        }
                    }

                    class ByName : IComparer<Item>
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
                Id = "3.1.6.d1",
                Prompt = """
                    This program compiles, then stops with an InvalidOperationException: Failed to compare two elements in the array. Give heroes an order of their own, lowest level first, so it prints:

                    ```text
                    Bram, level 3
                    Cole, level 5
                    Ayla, level 7
                    ```
                    """,
                BrokenCode = """
                    List<Hero> party = [new Hero("Cole", 5), new Hero("Ayla", 7), new Hero("Bram", 3)];
                    party.Sort();

                    foreach (Hero hero in party)
                    {
                        Console.WriteLine($"{hero.Name}, level {hero.Level}");
                    }

                    class Hero(string name, int level)
                    {
                        public string Name { get; } = name;
                        public int Level { get; } = level;
                    }
                    """,
                ExpectedOutput = "Bram, level 3\nCole, level 5\nAyla, level 7",
                Hint = "Sort() with nothing in the brackets uses the items' own order, and Hero doesn't have one. Which interface gives a class its natural order?",
                Solution = """
                    List<Hero> party = [new Hero("Cole", 5), new Hero("Ayla", 7), new Hero("Bram", 3)];
                    party.Sort();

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
                "What is a comparer?",
                null,
                ["An object whose Compare method says which of two items comes first, so a list can be sorted in an order you choose", "A method that checks whether two lists are equal", "The item a list is sorted by", "Another name for Sort"],
                0,
                "A comparer implements IComparer<T>. Pass one to Sort, and Sort uses its Compare instead of the items' own order."),
            new QuizQuestion(
                "What does list.Sort(), with nothing in the brackets, use to put items in order?",
                null,
                ["The items' own CompareTo, from IComparable<T>", "Their order in memory", "Alphabetical order of their type names", "The order they were added"],
                0,
                "Sort() uses the default comparer for T, which uses T's IComparable<T>. If T has none, Sort stops with an InvalidOperationException."),
            new QuizQuestion(
                "ByLevel is a class that implements IComparer<Hero>. How do you sort party with it?",
                null,
                ["party.Sort(new ByLevel());", "party.Sort(ByLevel);", "party.Sort(); party.ByLevel();", "ByLevel.Sort(party);"],
                0,
                "Sort takes a comparer object, so make one with new and pass it in. The class's name alone isn't a value."),
            new QuizQuestion(
                "A comparer's Compare(x, y) gives back -1. What does that mean?",
                null,
                ["x comes before y", "y comes before x", "x and y are level", "Something went wrong"],
                0,
                "Negative means x first, positive means y first, and zero means level. Only the sign counts, not the number."),
            new QuizQuestion(
                "Which Compare puts the highest level first?",
                null,
                ["y.Level.CompareTo(x.Level)", "x.Level.CompareTo(y.Level)", "x.Level - y.Level", "x.Level > y.Level ? 1 : 0"],
                0,
                "Comparing y with x, the other way round, reverses the order. Subtracting can overflow, and the last one never says x comes first."),
        ],
        RecapCards =
        [
            new RecapCard("3.1.6.c1", "What is a comparer?", "An object whose Compare method says which of two items comes first, so items can be sorted in an order you choose. It implements IComparer<T>."),
            new RecapCard("3.1.6.c2", "Sort() or Sort(comparer)?", "Sort() uses the items' own order, from IComparable<T>. Sort(new ByName()) uses the comparer's order instead."),
            new RecapCard("3.1.6.c3", "What does Compare(x, y) give back?", "Negative if x comes first, 0 if they're level, positive if y comes first."),
            new RecapCard("3.1.6.c4", "Does Sort give back a sorted list?", "No. Sort and Reverse change the list itself and give back nothing."),
        ],
    };

    private static LessonContent ChangingAListWhileLooping() => new()
    {
        LessonId = "3.1.7",
        Concept = """
            Removing one item is easy. Removing every item that matches something, while a loop walks through the list, is where most list bugs live. Items move when others are removed, and a loop that doesn't allow for that skips some, or stops the program. This lesson shows what goes wrong, and the two safe ways to do it.

            **Why you'd want it.** At the end of every combat round, the fallen foes leave the fight. When the hero rests, the spoiled food leaves the bag. Each time, the program goes through a list and takes out the items that match.

            Think of counting people along a row of seats while some of them get up to leave, and everyone shuffles along to close each gap. If you're working from the left, the person who shuffles into the seat you just checked never gets counted. Work from the right-hand end instead, and the shuffling only happens among seats you've already passed.

            **The skipped item.** Five wolves; a health of 0 means fallen. This loop is meant to remove the fallen:

            ```
            List<int> health = [0, 0, 12, 0, 7];
            for (int i = 0; i < health.Count; i++)
            {
                if (health[i] == 0)
                {
                    health.RemoveAt(i);
                }
            }

            Console.WriteLine(string.Join(", ", health));
            ```

            ```text
            0, 12, 7
            ```

            One fallen wolf is left behind. When i is 0, the first 0 is removed, and the second 0 moves back to index 0. Then i goes up to 1, so index 0, with its 0, is never checked again. Every removal pulls the next item into the place you've just looked at.

            **Safe way 1: loop backwards.** Start at the end and work towards the front:

            ```
            for (int i = health.Count - 1; i >= 0; i--)
            {
                if (health[i] == 0)
                {
                    health.RemoveAt(i);
                }
            }
            ```

            Now it prints `12, 7`. A removal only moves the items after it, and going backwards, you've already checked all of those.

            **Safe way 2: build a new list.** Walk the old list and put the items you want to keep in a new one, then use the new one:

            ```
            List<int> standing = [];
            foreach (int hp in health)
            {
                if (hp > 0)
                {
                    standing.Add(hp);
                }
            }

            health = standing;
            ```

            Nothing moves, so nothing is skipped, and the kept items stay in their order. This is the way to choose when you also want to do something with each removed item in order, such as printing that it fell.

            **Never change a list inside foreach over it.** Adding to or removing from the list a foreach is walking through stops the program with an InvalidOperationException: Collection was modified; enumeration operation may not execute. foreach can't keep its place in a list that changes under it, so it refuses to carry on. (Unit 3.5 shows RemoveAll, which removes every match in one call.)

            **Adding while looping.** In a for loop, `i < list.Count` reads Count each time round, so items added during the loop are visited too. If that's not what you want, keep the starting Count in a variable first: `int start = list.Count;` and loop while `i < start`.

            **The rules:**

            1. Never Add or Remove inside a foreach over the same list.
            2. To remove by index inside a loop, go backwards, from Count - 1 down to 0.
            3. Or build a new list of the items to keep.
            4. Replacing an item with `list[i] = value` in a for loop is fine: nothing moves.
            5. To add in a for loop but visit only the old items, save Count before the loop.

            **Common mistakes:**

            - Removing inside foreach: InvalidOperationException, Collection was modified.
            - Removing in a forward for loop: no error, just items silently skipped.
            - Adding in a for loop that reads Count each time, when every visit adds another item: the loop never catches up with the end.
            """,
        UnderTheHood = """
            **How foreach notices.** A list keeps a version number, a count of every change made to it. When foreach starts, it asks the list for a small helper that walks through it, and the helper remembers the version number at that moment (unit 3.4 shows how foreach and its helper work). Each time foreach moves to the next item, the helper checks the number again. If it has changed, the helper throws. That's why the exception comes on the next step of the loop, not on the line that changed the list.

            **Why it refuses instead of guessing.** After a removal, the helper's place in the list might point at an item it has already given you, or skip one it hasn't. Rather than quietly give wrong answers, which is exactly what the forward for loop does, it stops the program, so the bug can't hide.

            **What each safe way costs.** Removing backwards is quick for a few removals, but each RemoveAt moves every item after it. Building a new list moves nothing, and visits each item once, so for a big list with many removals it does less work, at the price of memory for a second list for a moment. The old list is left for the garbage collector once nothing refers to it.
            """,
        Examples =
        [
            new WorkedExample(
                "Forwards and backwards",
                """
                List<int> forwards = [0, 0, 12, 0, 7];
                for (int i = 0; i < forwards.Count; i++)
                {
                    if (forwards[i] == 0)
                    {
                        forwards.RemoveAt(i);
                    }
                }

                List<int> backwards = [0, 0, 12, 0, 7];
                for (int i = backwards.Count - 1; i >= 0; i--)
                {
                    if (backwards[i] == 0)
                    {
                        backwards.RemoveAt(i);
                    }
                }

                Console.WriteLine($"Forwards:  {string.Join(", ", forwards)}");
                Console.WriteLine($"Backwards: {string.Join(", ", backwards)}");
                """,
                """
                This prints:

                ```text
                Forwards:  0, 12, 7
                Backwards: 12, 7
                ```

                The same list, the same test, two directions. Going forwards, removing index 0 moves the second 0 into index 0, just after the loop has checked it, so it's skipped. Going backwards, the loop starts at index 4 and finishes at 0; each removal moves only items it has already checked.

                **Try this:** trace the backwards loop on paper, writing the list down after each RemoveAt. It removes index 3, then 1, then 0.
                """),
            new WorkedExample(
                "Keeping the survivors",
                """
                List<Monster> foes = [new Monster("wolf", 0), new Monster("bandit", 9), new Monster("bat", 0), new Monster("ogre", 30)];

                List<Monster> standing = [];
                foreach (Monster foe in foes)
                {
                    if (foe.Health > 0)
                    {
                        standing.Add(foe);
                    }
                    else
                    {
                        Console.WriteLine($"The {foe.Name} falls.");
                    }
                }

                foes = standing;
                Console.WriteLine($"Still standing: {foes.Count}");

                record Monster(string Name, int Health);
                """,
                """
                This prints `The wolf falls.`, `The bat falls.` and `Still standing: 2`.

                The foreach only reads foes; it's standing that changes, so there's no exception. Survivors go into the new list in their old order, and the fallen are announced in the order they stood. Then foes is pointed at the new list.

                **Try this:** move the Add into the foreach's else, so the new list holds the fallen instead, and print their names.
                """),
            new WorkedExample(
                "Slimes that split",
                """
                List<int> slimes = [8, 3, 6];

                int start = slimes.Count;
                for (int i = 0; i < start; i++)
                {
                    if (slimes[i] >= 4)
                    {
                        slimes[i] /= 2;
                        slimes.Add(slimes[i]);
                    }
                }

                Console.WriteLine(string.Join(", ", slimes));
                """,
                """
                This prints `4, 3, 3, 4, 3`.

                Every slime of size 4 or more splits: it halves, and a new slime of the same size joins the end. The new slimes shouldn't split again until next round, so the loop runs only over the three slimes there were at the start, saved in start before the loop.

                **Try this:** change `i < start` to `i < slimes.Count`. Now the loop reaches the new slimes too, and the 4 that the 8 left behind splits again in the same round: `4, 3, 3, 2, 3, 2`.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                List<string> bag = ["old boot", "old boot", "rope"];
                for (int i = 0; i < bag.Count; i++)
                {
                    if (bag[i] == "old boot")
                    {
                        bag.RemoveAt(i);
                    }
                }

                Console.WriteLine(string.Join(", ", bag));
                """,
                "What does this print?",
                ["old boot, rope", "rope", "old boot, old boot, rope", "It stops with an InvalidOperationException"],
                0,
                "Removing index 0 moves the second boot into index 0, and then i moves on to 1. The second boot is never checked, so it stays."),
            new PredictQuestion(
                """
                List<int> rolls = [1, 5, 1];
                foreach (int roll in rolls)
                {
                    if (roll == 1)
                    {
                        rolls.Remove(roll);
                    }
                }

                Console.WriteLine(rolls.Count);
                """,
                "What happens when you run this?",
                ["It stops with an InvalidOperationException: the list changed while foreach was walking through it", "It prints 1", "It prints 2", "It prints 3"],
                0,
                "The first Remove changes the list, and on its next step foreach finds out and throws: Collection was modified."),
            new PredictQuestion(
                """
                List<int> hp = [0, 4, 0];
                for (int i = hp.Count - 1; i >= 0; i--)
                {
                    if (hp[i] == 0)
                    {
                        hp.RemoveAt(i);
                    }
                }

                Console.WriteLine(string.Join(", ", hp));
                """,
                "What does this print?",
                ["4", "0, 4", "4, 0", "0"],
                0,
                "Going backwards, i is 2, then 1, then 0. Both zeros are checked and removed, because each removal only moves items that have already been checked."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "3.1.7.e1",
                Tier = ExerciseTier.Core,
                Title = "Clear the field, backwards",
                Prompt = """
                    Write a program with the wolves' health 0, 0, 12, 0 and 7 in a list. Remove every wolf whose health is 0, with a for loop that runs backwards, and print who's left:

                    ```text
                    Still standing: 12, 7
                    ```
                    """,
                ExpectedOutput = "Still standing: 12, 7",
                MustContain = ["i--", ".RemoveAt("],
                MustNotContain = ["foreach"],
                Hint = "for (int i = health.Count - 1; i >= 0; i--), and inside it, RemoveAt(i) when health[i] is 0.",
                Solution = """
                    List<int> health = [0, 0, 12, 0, 7];

                    for (int i = health.Count - 1; i >= 0; i--)
                    {
                        if (health[i] == 0)
                        {
                            health.RemoveAt(i);
                        }
                    }

                    Console.WriteLine($"Still standing: {string.Join(", ", health)}");
                    """,
            },
            new Exercise
            {
                Id = "3.1.7.e2",
                Tier = ExerciseTier.Core,
                Title = "The boot that got away",
                Prompt = """
                    This program should throw away every old boot, but one is left behind: it prints `Bag: old boot, rope, torch`. Fix the loop so it prints:

                    ```text
                    Bag: rope, torch
                    ```
                    """,
                StarterCode = """
                    List<string> bag = ["old boot", "old boot", "rope", "old boot", "torch"];

                    for (int i = 0; i < bag.Count; i++)
                    {
                        if (bag[i] == "old boot")
                        {
                            bag.RemoveAt(i);
                        }
                    }

                    Console.WriteLine($"Bag: {string.Join(", ", bag)}");
                    """,
                ExpectedOutput = "Bag: rope, torch",
                MustContain = ["i--"],
                Hint = "Each removal moves the next boot into the place the loop has just checked. Which direction never moves an unchecked item?",
                Solution = """
                    List<string> bag = ["old boot", "old boot", "rope", "old boot", "torch"];

                    for (int i = bag.Count - 1; i >= 0; i--)
                    {
                        if (bag[i] == "old boot")
                        {
                            bag.RemoveAt(i);
                        }
                    }

                    Console.WriteLine($"Bag: {string.Join(", ", bag)}");
                    """,
            },
            new Exercise
            {
                Id = "3.1.7.e3",
                Tier = ExerciseTier.Core,
                Title = "Keep the fresh food",
                Prompt = """
                    Write a program with the food `bread`, `rotten apple`, `cheese` and `rotten fish` in a list. Without removing anything, build a new list of the food that doesn't start with `rotten`, work out how many were thrown away, then make food refer to the new list and print:

                    ```text
                    Fresh food: bread, cheese
                    Thrown away: 2
                    ```
                    """,
                ExpectedOutput = "Fresh food: bread, cheese\nThrown away: 2",
                MustContain = ["foreach", ".Add("],
                MustNotContain = [".Remove"],
                Hint = "Start an empty list called fresh, and Add each item for which !item.StartsWith(\"rotten\"). The number thrown away is food.Count - fresh.Count, worked out before food = fresh;.",
                Solution = """
                    List<string> food = ["bread", "rotten apple", "cheese", "rotten fish"];
                    List<string> fresh = [];

                    foreach (string item in food)
                    {
                        if (!item.StartsWith("rotten"))
                        {
                            fresh.Add(item);
                        }
                    }

                    int thrownAway = food.Count - fresh.Count;
                    food = fresh;

                    Console.WriteLine($"Fresh food: {string.Join(", ", food)}");
                    Console.WriteLine($"Thrown away: {thrownAway}");
                    """,
            },
            new Exercise
            {
                Id = "3.1.7.e4",
                Tier = ExerciseTier.Core,
                Title = "Collection was modified",
                Prompt = """
                    This program should take the finished quests off the log, but it stops with an InvalidOperationException: Collection was modified; enumeration operation may not execute. Fix it so it prints:

                    ```text
                    The lost ring
                    ```
                    """,
                StarterCode = """
                    List<string> quests = ["Wolves at the mill (done)", "The lost ring", "Rats in the cellar (done)"];

                    foreach (string quest in quests)
                    {
                        if (quest.EndsWith("(done)"))
                        {
                            quests.Remove(quest);
                        }
                    }

                    Console.WriteLine(string.Join(", ", quests));
                    """,
                ExpectedOutput = "The lost ring",
                Hint = "foreach can't carry on through a list that changes under it. Loop backwards by index with a for loop instead, and use RemoveAt.",
                Solution = """
                    List<string> quests = ["Wolves at the mill (done)", "The lost ring", "Rats in the cellar (done)"];

                    for (int i = quests.Count - 1; i >= 0; i--)
                    {
                        if (quests[i].EndsWith("(done)"))
                        {
                            quests.RemoveAt(i);
                        }
                    }

                    Console.WriteLine(string.Join(", ", quests));
                    """,
            },
            new Exercise
            {
                Id = "3.1.7.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: low rolls out",
                Prompt = """
                    Without looking back, write a program that removes every roll below 3 from the list 5, 1, 6, 2, 2, 4, looping backwards, and counts how many it removed. Print:

                    ```text
                    Kept: 5, 6, 4
                    Removed: 3
                    ```
                    """,
                ExpectedOutput = "Kept: 5, 6, 4\nRemoved: 3",
                MustContain = ["i--", ".RemoveAt("],
                Hint = "Start i at rolls.Count - 1 and go down to 0. Count each RemoveAt.",
                Solution = """
                    List<int> rolls = [5, 1, 6, 2, 2, 4];
                    int removed = 0;

                    for (int i = rolls.Count - 1; i >= 0; i--)
                    {
                        if (rolls[i] < 3)
                        {
                            rolls.RemoveAt(i);
                            removed++;
                        }
                    }

                    Console.WriteLine($"Kept: {string.Join(", ", rolls)}");
                    Console.WriteLine($"Removed: {removed}");
                    """,
            },
            new Exercise
            {
                Id = "3.1.7.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Slimes split",
                Prompt = """
                    In each round, every slime of size 4 or more splits: it halves (with integer division), and a new slime of that same size joins the end of the list. New slimes don't split until the next round. Starting from slimes of size 10, 2 and 5, write a program that runs two rounds and prints the slimes after each:

                    ```text
                    Round 1: 5, 2, 2, 5, 2
                    Round 2: 2, 2, 2, 2, 2, 2, 2
                    ```
                    """,
                ExpectedOutput = "Round 1: 5, 2, 2, 5, 2\nRound 2: 2, 2, 2, 2, 2, 2, 2",
                MustContain = [".Count;", ".Add("],
                Hint = "An outer loop for the two rounds. At the start of each round, save slimes.Count in a variable, and let the inner loop run only that far.",
                Solution = """
                    List<int> slimes = [10, 2, 5];

                    for (int round = 1; round <= 2; round++)
                    {
                        int start = slimes.Count;
                        for (int i = 0; i < start; i++)
                        {
                            if (slimes[i] >= 4)
                            {
                                slimes[i] /= 2;
                                slimes.Add(slimes[i]);
                            }
                        }

                        Console.WriteLine($"Round {round}: {string.Join(", ", slimes)}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.1.7.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Poison",
                Prompt = """
                    Poison takes 3 health from every hero, but never takes anyone below 0. Then every hero at 0 leaves the fight. Finish the program so it does both, and prints:

                    ```text
                    After the poison: 7, 4
                    ```
                    """,
                StarterCode = """
                    List<int> health = [10, 2, 7, 3];

                    // Poison: take 3 from each, but never below 0. Then remove everyone at 0.

                    Console.WriteLine($"After the poison: {string.Join(", ", health)}");
                    """,
                ExpectedOutput = "After the poison: 7, 4",
                MustContain = ["i--"],
                Hint = "A forward for loop can replace each value in place, with Math.Max(health[i] - 3, 0), because replacing moves nothing. Removing needs a second loop, backwards.",
                Solution = """
                    List<int> health = [10, 2, 7, 3];

                    for (int i = 0; i < health.Count; i++)
                    {
                        health[i] = Math.Max(health[i] - 3, 0);
                    }

                    for (int i = health.Count - 1; i >= 0; i--)
                    {
                        if (health[i] == 0)
                        {
                            health.RemoveAt(i);
                        }
                    }

                    Console.WriteLine($"After the poison: {string.Join(", ", health)}");
                    """,
            },
            new Exercise
            {
                Id = "3.1.7.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Round by round",
                Prompt = """
                    Write a class `Foe` with a primary constructor, a Name, a Health with a private setter, and a method `Hit(int damage)` that takes the damage off its health. Put a wolf (10), a bat (4) and a bandit (15) in a `List<Foe>`. Each round, Ayla hits every foe for 6. Foes at 0 health or below fall, in the order they stand, and leave the fight; then print who's still standing. Keep going until none are left:

                    ```text
                    Round 1
                    The bat falls.
                    Standing: wolf 4, bandit 9
                    Round 2
                    The wolf falls.
                    Standing: bandit 3
                    Round 3
                    The bandit falls.
                    Victory in 3 rounds!
                    ```
                    """,
                ExpectedOutput = "Round 1\nThe bat falls.\nStanding: wolf 4, bandit 9\nRound 2\nThe wolf falls.\nStanding: bandit 3\nRound 3\nThe bandit falls.\nVictory in 3 rounds!",
                MustContain = ["List<Foe>"],
                MustNotContain = ["Round 3"],
                Hint = "A while (foes.Count > 0) loop. Each round, build a new list of the foes still standing as you hit them, announcing the ones that fall, then make foes refer to it. A List<string> of \"wolf 4\" and the like makes the Standing line.",
                Solution = """
                    List<Foe> foes = [new Foe("wolf", 10), new Foe("bat", 4), new Foe("bandit", 15)];
                    int round = 0;

                    while (foes.Count > 0)
                    {
                        round++;
                        Console.WriteLine($"Round {round}");

                        List<Foe> standing = [];
                        foreach (Foe foe in foes)
                        {
                            foe.Hit(6);
                            if (foe.Health > 0)
                            {
                                standing.Add(foe);
                            }
                            else
                            {
                                Console.WriteLine($"The {foe.Name} falls.");
                            }
                        }

                        foes = standing;

                        if (foes.Count > 0)
                        {
                            List<string> left = [];
                            foreach (Foe foe in foes)
                            {
                                left.Add($"{foe.Name} {foe.Health}");
                            }

                            Console.WriteLine($"Standing: {string.Join(", ", left)}");
                        }
                    }

                    Console.WriteLine($"Victory in {round} rounds!");

                    class Foe(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; private set; } = health;

                        public void Hit(int damage) => Health -= damage;
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "3.1.7.d1",
                Prompt = """
                    Opening the sealed chest should put its gold ring and old map in the bag, but the program stops with an InvalidOperationException: Collection was modified. Fix it so it prints:

                    ```text
                    Bag: sealed chest, rope, gold ring, old map
                    ```
                    """,
                BrokenCode = """
                    List<string> bag = ["sealed chest", "rope"];

                    foreach (string item in bag)
                    {
                        if (item == "sealed chest")
                        {
                            bag.Add("gold ring");
                            bag.Add("old map");
                        }
                    }

                    Console.WriteLine($"Bag: {string.Join(", ", bag)}");
                    """,
                ExpectedOutput = "Bag: sealed chest, rope, gold ring, old map",
                Hint = "Don't change bag while foreach walks through it. Collect what's found in a second list during the loop, and add it all to the bag after the loop, with AddRange.",
                Solution = """
                    List<string> bag = ["sealed chest", "rope"];
                    List<string> found = [];

                    foreach (string item in bag)
                    {
                        if (item == "sealed chest")
                        {
                            found.Add("gold ring");
                            found.Add("old map");
                        }
                    }

                    bag.AddRange(found);
                    Console.WriteLine($"Bag: {string.Join(", ", bag)}");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What happens if you Remove from a list inside a foreach over that list?",
                null,
                ["It stops with an InvalidOperationException: Collection was modified", "The item is removed and the loop carries on", "The loop skips the next item but carries on", "Nothing is removed"],
                0,
                "foreach checks that the list hasn't changed every time it moves on, and throws if it has."),
            new QuizQuestion(
                "Why does removing in a forward for loop skip items?",
                null,
                ["The items after the removed one move back, so the next item moves into the index the loop has just checked", "RemoveAt removes two items at a time", "Count stops changing during a loop", "The loop runs backwards by mistake"],
                0,
                "After RemoveAt(i), the item that was at i + 1 is at i, but the loop goes on to i + 1, so it's never checked."),
            new QuizQuestion(
                "Which loop removes matching items safely by index?",
                null,
                ["for (int i = list.Count - 1; i >= 0; i--)", "for (int i = 0; i < list.Count; i++)", "for (int i = 0; i <= list.Count; i++)", "foreach (int item in list)"],
                0,
                "Going backwards, every item a removal moves has already been checked."),
            new QuizQuestion(
                "Inside a for loop over a list, is health[i] = 0; safe?",
                null,
                ["Yes: replacing an item moves nothing, so the loop isn't thrown off", "No: it stops with an InvalidOperationException", "No: it skips the next item", "Only if the loop runs backwards"],
                0,
                "Only adding and removing move items. Replacing one in a for loop is fine."),
            new QuizQuestion(
                "A for loop runs while i < list.Count and Adds an item every time round. What happens?",
                null,
                ["It never catches up with the end, because Count grows as fast as i", "It runs once for each item there was at the start", "It stops with an InvalidOperationException", "It runs once and stops"],
                0,
                "Count is read each time round, and it keeps growing. Save the starting Count in a variable to visit only the old items."),
        ],
        RecapCards =
        [
            new RecapCard("3.1.7.c1", "Can you add to or remove from a list inside a foreach over it?", "No. It stops with an InvalidOperationException: Collection was modified."),
            new RecapCard("3.1.7.c2", "How do you remove matching items with a for loop?", "Loop backwards, from Count - 1 down to 0, so each removal only moves items you've already checked."),
            new RecapCard("3.1.7.c3", "What's the other safe way to remove many items?", "Build a new list of the items to keep, then use it in place of the old one."),
            new RecapCard("3.1.7.c4", "How do you add items in a for loop but visit only the old ones?", "Save the Count before the loop, int start = list.Count;, and loop while i < start."),
        ],
    };

    private static LessonContent HowAListGrows() => new()
    {
        LessonId = "3.1.8",
        Concept = """
            Lesson 3.1.1 said that a list keeps its items in an ordinary array, with spare room at the end. How much room it has is its **capacity**: how many items it has room for before it must grow. A list's `Capacity` property tells you, and it's never less than its Count. Count is how many items are in the list; Capacity is how many fit before the list has to find more room.

            **Why you'd want to know.** Most of the time, you don't need to think about capacity: Add just works, and quickly. But knowing how a list grows explains why it's quick, when it isn't, and what `new List<T>(100)` is for. A game that loads 5,000 items from a file at start-up knows how many are coming, and can save the list a lot of work by saying so.

            Think of a family that has outgrown its house. Moving is a big job, so when they move, they choose a house with twice as many bedrooms as they need. For a long while after that, each new arrival just takes a spare room. They only move again when every bedroom is full.

            **Watching a list grow:**

            ```
            List<int> rolls = [];
            Console.WriteLine($"Count {rolls.Count}, capacity {rolls.Capacity}");

            for (int roll = 1; roll <= 9; roll++)
            {
                rolls.Add(roll);
                Console.WriteLine($"Count {rolls.Count}, capacity {rolls.Capacity}");
            }
            ```

            ```text
            Count 0, capacity 0
            Count 1, capacity 4
            Count 2, capacity 4
            Count 3, capacity 4
            Count 4, capacity 4
            Count 5, capacity 8
            Count 6, capacity 8
            Count 7, capacity 8
            Count 8, capacity 8
            Count 9, capacity 16
            ```

            **Piece by piece:**

            - An empty list starts with no room at all: capacity 0.
            - The first Add finds no room, so the list makes a hidden array with room for 4, and puts the item in it.
            - Adds 2 to 4 each drop their item into a spare place. Nothing else happens.
            - The 5th Add finds the array full. The list makes a new array twice as big, 8, copies the 4 items across, then adds the 5th. The old array is left for the garbage collector.
            - The 9th Add doubles the room again, to 16.

            **Why doubling.** Each time the list copies, it makes as much new room as it already had. So copies get rarer as the list grows: adding a million items copies in only about 20 moves, and the copying adds up to less than two copies of each item. Almost every Add is just "put it in the next place".

            **Room up front.** If you know how many items are coming, say so when you make the list: `new List<int>(1000)` starts with a capacity of 1000, so the first thousand Adds never copy anything. The number in brackets is room, not items: the list is still empty, with a Count of 0.

            **Giving room back.** Removing items never shrinks the room, and Clear keeps it too, ready for the list to fill again. If a list has finished growing and has a lot of spare room, `TrimExcess()` shrinks its capacity to fit its Count.

            **The rules:**

            1. Capacity is the room; Count is what's in use. Capacity is never less than Count.
            2. When an Add finds the list full, the list makes a bigger array (twice the size, or 4 the first time) and copies its items across.
            3. `new List<T>(n)` starts empty, with room for n.
            4. Removing and Clear keep the room; TrimExcess gives spare room back.
            5. Use Count for anything about the items, never Capacity.

            **Common mistakes:**

            - Looping to Capacity instead of Count. Past the last item, the list's indexer throws an ArgumentOutOfRangeException: the spare room isn't items.
            - Thinking `new List<int>(10)` holds ten items. It holds none, so `list[0] = 5;` throws an ArgumentOutOfRangeException. Fill it with Add.
            - Setting `Capacity` to less than Count: ArgumentOutOfRangeException, because the items wouldn't fit.
            - Worrying about capacity for small lists. A list of a few hundred items grows in a handful of quick steps. Give room up front only when you know how many items are coming.
            """,
        UnderTheHood = """
            **What's inside.** A List<T> is a small object with a few private fields: the hidden array, the Count, and the version number that lesson 3.1.7's foreach checks. Capacity is just the length of the hidden array. The 4, and the doubling, are how .NET does it today; the documentation promises only that the room grows automatically, so don't write code that depends on the exact numbers.

            **Why not grow by one?** If a list made its array just one bigger each time, adding 1,000 items would copy nearly 500,000 items along the way, because every Add would copy everything already there. Doubling keeps the total copying below twice the number of items, however many you add. That's what makes Add quick on average, even though one Add in a while is slow.

            **The other costs.** Reading or replacing by index is instant, whatever the size: the list goes straight to that place in the array. Adding and removing at the end are quick. Inserting or removing near the front is the slow case, because every item behind has to move (lessons 3.1.3 and 3.1.4).

            **Memory.** Right after doubling, half the room is spare. For a list of objects, each spare place holds only an empty reference, so it costs little. If a big list is finished growing and kept for a long time, TrimExcess hands the spare room back; it does nothing when the list is already more than 90% full, because the saving wouldn't be worth a copy.
            """,
        Examples =
        [
            new WorkedExample(
                "Watching the room grow",
                """
                List<int> rolls = [];
                Console.WriteLine($"Count {rolls.Count}, capacity {rolls.Capacity}");

                for (int roll = 1; roll <= 9; roll++)
                {
                    rolls.Add(roll);
                    Console.WriteLine($"Count {rolls.Count}, capacity {rolls.Capacity}");
                }
                """,
                """
                This prints ten lines, from `Count 0, capacity 0` to `Count 9, capacity 16`.

                Watch the capacity column. It jumps from 0 to 4 on the first Add, from 4 to 8 on the 5th, and from 8 to 16 on the 9th. On every other Add, it doesn't move: those items went into spare room.

                **Try this:** run the loop to 17. On the 17th Add, the capacity jumps to 32.
                """),
            new WorkedExample(
                "Room up front",
                """
                List<int> rolls = new List<int>(10);
                Console.WriteLine($"Count {rolls.Count}, capacity {rolls.Capacity}");

                for (int i = 1; i <= 10; i++)
                {
                    rolls.Add(i * 2);
                }

                Console.WriteLine($"Count {rolls.Count}, capacity {rolls.Capacity}");

                rolls.Add(99);
                Console.WriteLine($"Count {rolls.Count}, capacity {rolls.Capacity}");
                """,
                """
                This prints:

                ```text
                Count 0, capacity 10
                Count 10, capacity 10
                Count 11, capacity 20
                ```

                The list starts empty, with room for 10, so ten Adds fill it without a single copy. The 11th finds no room, and the list doubles, to 20.

                **Try this:** change the 10 in the brackets to 11. Now the 99 fits too, and the last line says capacity 11.
                """),
            new WorkedExample(
                "Clear and TrimExcess",
                """
                List<string> log = [];
                for (int turn = 1; turn <= 9; turn++)
                {
                    log.Add($"Turn {turn}");
                }

                Console.WriteLine($"Count {log.Count}, capacity {log.Capacity}");

                log.TrimExcess();
                Console.WriteLine($"Count {log.Count}, capacity {log.Capacity}");

                log.Clear();
                Console.WriteLine($"Count {log.Count}, capacity {log.Capacity}");
                """,
                """
                This prints:

                ```text
                Count 9, capacity 16
                Count 9, capacity 9
                Count 0, capacity 9
                ```

                After nine Adds the list has room for 16, so 7 places are spare. TrimExcess shrinks the room to exactly 9. Clear then takes out every item, but keeps the room, ready for the next fight's log.

                **Try this:** add an eight-turn log instead. With 8 of 8 places used, the list is already full, so TrimExcess leaves the capacity at 8.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                List<int> slots = new List<int>(3);
                Console.WriteLine($"{slots.Count} {slots.Capacity}");
                """,
                "What does this print?",
                ["0 3", "3 3", "3 0", "0 0"],
                0,
                "The number in brackets is room, not items. The list is empty, with room for 3."),
            new PredictQuestion(
                """
                List<string> bag = [];
                for (int i = 0; i < 5; i++)
                {
                    bag.Add("stone");
                }

                Console.WriteLine($"{bag.Count} {bag.Capacity}");
                """,
                "What does this print?",
                ["5 8", "5 5", "5 4", "5 10"],
                0,
                "The first Add makes room for 4. The 5th finds the list full, so the room doubles to 8."),
            new PredictQuestion(
                """
                List<int> rolls = new List<int>(4);
                rolls[0] = 6;
                Console.WriteLine(rolls[0]);
                """,
                "What happens when you run this?",
                ["It stops with an ArgumentOutOfRangeException, because the list has room for 4 but holds nothing", "It prints 6", "It prints 0", "Error CS1061 before it runs"],
                0,
                "Capacity is room, not items. Index 0 only exists once an item is there, so use Add."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "3.1.8.e1",
                Tier = ExerciseTier.Core,
                Title = "Room and items",
                Prompt = """
                    Write a program that starts an empty list of strings, adds five log lines, `Turn 1` to `Turn 5`, with a for loop, and then prints its Count and its Capacity:

                    ```text
                    Count 5, capacity 8
                    ```
                    """,
                ExpectedOutput = "Count 5, capacity 8",
                MustContain = [".Capacity", ".Count"],
                MustNotContain = ["capacity 8"],
                Hint = "Inside the loop, log.Add($\"Turn {turn}\");. After it, print log.Count and log.Capacity.",
                Solution = """
                    List<string> log = [];
                    for (int turn = 1; turn <= 5; turn++)
                    {
                        log.Add($"Turn {turn}");
                    }

                    Console.WriteLine($"Count {log.Count}, capacity {log.Capacity}");
                    """,
            },
            new Exercise
            {
                Id = "3.1.8.e2",
                Tier = ExerciseTier.Core,
                Title = "Room for twenty",
                Prompt = """
                    The hero's bag has 20 slots. Write a program that makes a list of strings with room for 20 up front, and prints its room and its items; then adds `rope`, `torch` and `map`, and prints them again:

                    ```text
                    Room for 20, holding 0
                    Room for 20, holding 3
                    ```
                    """,
                ExpectedOutput = "Room for 20, holding 0\nRoom for 20, holding 3",
                MustContain = ["(20)", ".Capacity", ".Count"],
                MustNotContain = ["Room for 20"],
                Hint = "List<string> bag = new List<string>(20); gives the room. Print bag.Capacity and bag.Count.",
                Solution = """
                    List<string> bag = new List<string>(20);
                    Console.WriteLine($"Room for {bag.Capacity}, holding {bag.Count}");

                    bag.Add("rope");
                    bag.Add("torch");
                    bag.Add("map");
                    Console.WriteLine($"Room for {bag.Capacity}, holding {bag.Count}");
                    """,
            },
            new Exercise
            {
                Id = "3.1.8.e3",
                Tier = ExerciseTier.Core,
                Title = "Count, not Capacity",
                Prompt = """
                    This program prints the two items in the bag, then stops with an ArgumentOutOfRangeException. Fix the loop so it prints just:

                    ```text
                    1. rope
                    2. torch
                    ```
                    """,
                StarterCode = """
                    List<string> bag = new List<string>(8);
                    bag.Add("rope");
                    bag.Add("torch");

                    for (int i = 0; i < bag.Capacity; i++)
                    {
                        Console.WriteLine($"{i + 1}. {bag[i]}");
                    }
                    """,
                ExpectedOutput = "1. rope\n2. torch",
                MustContain = [".Count"],
                Hint = "The bag has room for 8, but holds 2. Which property says how many items there are?",
                Solution = """
                    List<string> bag = new List<string>(8);
                    bag.Add("rope");
                    bag.Add("torch");

                    for (int i = 0; i < bag.Count; i++)
                    {
                        Console.WriteLine($"{i + 1}. {bag[i]}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.1.8.e4",
                Tier = ExerciseTier.Core,
                Title = "Clear keeps the room",
                Prompt = """
                    Write a program that adds six lines, `Turn 1` to `Turn 6`, to an empty log, prints its Count and Capacity, then clears it and prints them again:

                    ```text
                    Count 6, capacity 8
                    Count 0, capacity 8
                    ```
                    """,
                ExpectedOutput = "Count 6, capacity 8\nCount 0, capacity 8",
                MustContain = [".Clear()", ".Capacity"],
                MustNotContain = ["capacity 8"],
                Hint = "The same print line twice, with log.Clear(); between them.",
                Solution = """
                    List<string> log = [];
                    for (int turn = 1; turn <= 6; turn++)
                    {
                        log.Add($"Turn {turn}");
                    }

                    Console.WriteLine($"Count {log.Count}, capacity {log.Capacity}");
                    log.Clear();
                    Console.WriteLine($"Count {log.Count}, capacity {log.Capacity}");
                    """,
            },
            new Exercise
            {
                Id = "3.1.8.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Watch it grow",
                Prompt = """
                    Write a program that adds the numbers 1 to 17 to an empty list, one at a time, and prints a line only when an Add changes the capacity:

                    ```text
                    Capacity 4 at count 1
                    Capacity 8 at count 5
                    Capacity 16 at count 9
                    Capacity 32 at count 17
                    ```
                    """,
                ExpectedOutput = "Capacity 4 at count 1\nCapacity 8 at count 5\nCapacity 16 at count 9\nCapacity 32 at count 17",
                MustContain = [".Capacity"],
                MustNotContain = ["32"],
                Hint = "Keep the capacity you last saw in a variable. After each Add, if Capacity is different, print the line and remember the new capacity.",
                Solution = """
                    List<int> numbers = [];
                    int lastCapacity = numbers.Capacity;

                    for (int n = 1; n <= 17; n++)
                    {
                        numbers.Add(n);
                        if (numbers.Capacity != lastCapacity)
                        {
                            Console.WriteLine($"Capacity {numbers.Capacity} at count {numbers.Count}");
                            lastCapacity = numbers.Capacity;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.1.8.e6",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: room up front",
                Prompt = """
                    Without looking back, write a program that makes a list of ints with room for 10, adds the numbers 1 to 12, and prints its Count and Capacity after the 10th Add and after the 12th:

                    ```text
                    After 10: count 10, capacity 10
                    After 12: count 12, capacity 20
                    ```
                    """,
                ExpectedOutput = "After 10: count 10, capacity 10\nAfter 12: count 12, capacity 20",
                MustContain = ["(10)", ".Capacity"],
                MustNotContain = ["capacity 20"],
                Hint = "new List<int>(10) gives the room. Inside the loop, print only when n is 10 or 12.",
                Solution = """
                    List<int> numbers = new List<int>(10);

                    for (int n = 1; n <= 12; n++)
                    {
                        numbers.Add(n);
                        if (n == 10 || n == 12)
                        {
                            Console.WriteLine($"After {n}: count {numbers.Count}, capacity {numbers.Capacity}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.1.8.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Give back the room",
                Prompt = """
                    The fight is over and its log won't grow again, but the list is holding room for 16 lines. Add one line where the comment is, so the log gives back its spare room and the program prints:

                    ```text
                    Before: count 9, capacity 16
                    After: count 9, capacity 9
                    ```
                    """,
                StarterCode = """
                    List<string> log = [];
                    for (int turn = 1; turn <= 9; turn++)
                    {
                        log.Add($"Turn {turn}");
                    }

                    Console.WriteLine($"Before: count {log.Count}, capacity {log.Capacity}");

                    // Give back the spare room here.

                    Console.WriteLine($"After: count {log.Count}, capacity {log.Capacity}");
                    """,
                ExpectedOutput = "Before: count 9, capacity 16\nAfter: count 9, capacity 9",
                MustContain = [".TrimExcess()"],
                Hint = "Which method shrinks a list's capacity to fit its Count?",
                Solution = """
                    List<string> log = [];
                    for (int turn = 1; turn <= 9; turn++)
                    {
                        log.Add($"Turn {turn}");
                    }

                    Console.WriteLine($"Before: count {log.Count}, capacity {log.Capacity}");

                    log.TrimExcess();

                    Console.WriteLine($"After: count {log.Count}, capacity {log.Capacity}");
                    """,
            },
            new Exercise
            {
                Id = "3.1.8.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Counting the copying",
                Prompt = """
                    Find out how much copying a list really does. Add the numbers 1 to 100 to an empty list. Whenever an Add changes the capacity, the list has just copied every item it held before that Add into its new array, so work out how many that was, print a line, and keep a total. At the end, print the count and the total:

                    ```text
                    Grew to 4 after copying 0 items
                    Grew to 8 after copying 4 items
                    Grew to 16 after copying 8 items
                    Grew to 32 after copying 16 items
                    Grew to 64 after copying 32 items
                    Grew to 128 after copying 64 items
                    100 items, 124 copies in all
                    ```

                    Fewer copies than two for each item, just as doubling promises.
                    """,
                ExpectedOutput = "Grew to 4 after copying 0 items\nGrew to 8 after copying 4 items\nGrew to 16 after copying 8 items\nGrew to 32 after copying 16 items\nGrew to 64 after copying 32 items\nGrew to 128 after copying 64 items\n100 items, 124 copies in all",
                MustContain = [".Capacity"],
                MustNotContain = ["124"],
                Hint = "Read Capacity before each Add. If it's different afterwards, the items copied were all those there before the Add: Count - 1.",
                Solution = """
                    List<int> numbers = [];
                    int copies = 0;

                    for (int n = 1; n <= 100; n++)
                    {
                        int before = numbers.Capacity;
                        numbers.Add(n);
                        if (numbers.Capacity != before)
                        {
                            int copied = numbers.Count - 1;
                            copies += copied;
                            Console.WriteLine($"Grew to {numbers.Capacity} after copying {copied} items");
                        }
                    }

                    Console.WriteLine($"{numbers.Count} items, {copies} copies in all");
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "3.1.8.d1",
                Prompt = """
                    This program makes a list with room for five scores and fills it in, but it stops with an ArgumentOutOfRangeException. Fix it so it prints:

                    ```text
                    10, 20, 30, 40, 50
                    ```
                    """,
                BrokenCode = """
                    List<int> scores = new List<int>(5);

                    for (int i = 0; i < 5; i++)
                    {
                        scores[i] = (i + 1) * 10;
                    }

                    Console.WriteLine(string.Join(", ", scores));
                    """,
                ExpectedOutput = "10, 20, 30, 40, 50",
                Hint = "The 5 is room, not items: the list starts empty, so there's no index 0 to set. How do items get into a list?",
                Solution = """
                    List<int> scores = new List<int>(5);

                    for (int i = 0; i < 5; i++)
                    {
                        scores.Add((i + 1) * 10);
                    }

                    Console.WriteLine(string.Join(", ", scores));
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a list's capacity?",
                null,
                ["How many items it has room for before it must grow", "How many items it holds", "The most items a list can ever hold", "How much memory each item takes"],
                0,
                "Capacity is the room in the hidden array. Count is how much of it is used."),
            new QuizQuestion(
                "What happens when you Add to a list whose Count equals its Capacity?",
                null,
                ["It makes a new, bigger array, copies its items across, then adds the new one", "It stops with an exception", "It overwrites the last item", "It refuses, and Add gives back false"],
                0,
                "A full list grows automatically. In .NET today, the new array is twice the size of the old one."),
            new QuizQuestion(
                "What is n.Count after this line?",
                "List<int> n = new List<int>(50);",
                ["0", "50", "1", "100"],
                0,
                "The 50 is the capacity, the room. Nothing has been added yet."),
            new QuizQuestion(
                "Why does doubling the room make Add quick on the whole?",
                null,
                ["Each copy makes as much new room as there was, so copies get rarer and rarer as the list grows", "Doubling means nothing is ever copied", "The list sorts itself as it grows", "Only the first Add is slow"],
                0,
                "Most Adds just use spare room. The few that copy pay for many quick ones after them."),
            new QuizQuestion(
                "What does Clear do to a list's capacity?",
                null,
                ["Nothing: the room stays, ready for new items", "Sets it to 0", "Halves it", "Sets it to 4"],
                0,
                "Clear sets Count to 0 but keeps the hidden array. TrimExcess is what gives room back."),
        ],
        RecapCards =
        [
            new RecapCard("3.1.8.c1", "What is capacity?", "How many items a list has room for before it must grow. It's never less than Count."),
            new RecapCard("3.1.8.c2", "How does a full list grow?", "It makes a new array twice as big (4 the first time), copies its items across, and drops the old array."),
            new RecapCard("3.1.8.c3", "What does new List<int>(100) give you?", "An empty list, Count 0, with room for 100 items before it has to grow."),
            new RecapCard("3.1.8.c4", "Count or Capacity: which should a loop use?", "Count. Capacity is spare room, and indexes past Count are out of range."),
        ],
    };

    private static LessonContent ListOrArray() => new()
    {
        LessonId = "3.1.9",
        Concept = """
            Lists and arrays both hold items in order, numbered from 0. You've used arrays since unit 1.8, and lists all through this unit. So which should you use? The difference that matters is size: an array's is fixed when it's made, and a list's changes. Choose by whether the number of items can change, and turn one into the other when you need to.

            **Why you'd want to choose well.** Emberfall needs both. A hero's five stats, the seven days of the week and the squares of a map never change in number, so they're arrays. The bag, the quest log and the foes in a fight come and go, so they're lists. The type then tells anyone reading the code which kind of thing it is: nobody will try to add an eighth day.

            Think of a muffin tin and a basket. The tin has twelve cups, and always will. The basket holds as much or as little as you put in it.

            **Converting between them:**

            ```
            string[] starters = ["Ayla", "Bram"];
            List<string> party = [.. starters];
            party.Add("Cole");

            string[] roster = party.ToArray();
            Console.WriteLine($"{roster.Length} on the roster: {string.Join(", ", roster)}");
            ```

            ```text
            3 on the roster: Ayla, Bram, Cole
            ```

            **Piece by piece:**

            - `[.. starters]` copies the array's items into a new list, as in lesson 3.1.2. `new List<string>(starters)` does the same.
            - The list grows to three.
            - `party.ToArray()` copies the list's items into a new array, exactly as long as the list's Count. `[.. party]` into an array variable does the same.
            - Each conversion makes a copy. After it, changing the list doesn't change the array, or the other way round.

            **Choosing:**

            - A fixed number of items, known when the code is written or when the collection is made: an array. Stats, days, a grid (lesson 1.15.3).
            - Items that come and go: a list. A bag, a log, the foes in a fight.
            - A method that collects results without knowing how many it will find: build a list, and give back the list.
            - For reading, either works. Indexes, `^1`, foreach, string.Join and list patterns (lesson 2.17.6) work the same way on both. Only the size has two names: Length for an array, Count for a list.

            **Share or copy.** `List<string> sameParty = party;` copies the reference, so there's one list with two names (lesson 1.15.5). `[.. party]` and ToArray make a new collection: a shallow copy, which holds the same items but is separate from then on.

            **Lists in methods.** A method can take a list as a parameter, and give one back. A list is a reference type, so a method you hand a list to can Add to it and Remove from it, and the caller sees the change. That's handy for a method like Loot, whose job is to fill the bag. A method that should only read a list ought to be unable to change it; unit 3.4 shows how to say that.

            **The rules:**

            1. Size fixed: an array. Items come and go: a list.
            2. `[.. array]` makes a list from an array; `list.ToArray()` makes an array from a list. Both copy.
            3. `=` shares one collection; a spread or ToArray copies it.
            4. A method you hand a list to can change it, and the caller sees the change.

            **Common mistakes:**

            - `string[] roster = party;` is **CS0029**: a list isn't an array. Convert it with ToArray or a spread.
            - Calling Add on an array: **CS1061**, because arrays have no Add. If it needs to grow, it should be a list.
            - Expecting `=` to make a copy, then being surprised when the "backup" changes too.
            - A list for something whose size is fixed, which invites an Add that makes no sense, such as an eighth day of the week.
            """,
        UnderTheHood = """
            **Arrays are built in; lists are written in C#.** Arrays are part of C# and the runtime themselves, which is why they have their own syntax, multidimensional and jagged forms, and Length. List<T> is an ordinary class in .NET's library, written in C#, that keeps an array inside it, as you've seen all unit. Lesson 3.4.6 has you write a collection of your own.

            **The cost of a list.** A list is an extra object (with its array, its count and its version number) and a little spare room, and each index goes through the list's indexer, which checks it against Count. For collections of a few thousand items, the difference in speed is too small to notice. Choose by meaning, not speed: it's the fixed size, not the performance, that makes an array the right choice.

            **How conversions copy.** ToArray makes a new array exactly Count long and copies the items into it in one go. Making a list from an array copies the other way. Both are shallow copies: for a list of objects, the new collection holds references to the same objects, so changing an object's properties shows through both, while adding or removing items doesn't.

            **One shape of code for both.** string.Join and foreach accept arrays and lists alike because both promise the same thing: that they can be walked through, item by item. Unit 3.4 names that promise, and shows how to write methods that take any collection, array or list.
            """,
        Examples =
        [
            new WorkedExample(
                "From array to list and back",
                """
                string[] starters = ["Ayla", "Bram"];
                List<string> party = [.. starters];
                party.Add("Cole");

                string[] roster = party.ToArray();
                party.Remove("Ayla");

                Console.WriteLine($"Party: {string.Join(", ", party)}");
                Console.WriteLine($"Roster: {string.Join(", ", roster)}");
                Console.WriteLine($"Starters: {string.Join(", ", starters)}");
                """,
                """
                This prints:

                ```text
                Party: Bram, Cole
                Roster: Ayla, Bram, Cole
                Starters: Ayla, Bram
                ```

                Three separate collections. The list started as a copy of the starters, gained Cole and lost Ayla. The roster is a copy of the party as it was when ToArray ran, so Ayla is still on it, and the starters array never changed at all.

                **Try this:** move `party.Remove("Ayla");` above the ToArray line. Now the roster lists only Bram and Cole.
                """),
            new WorkedExample(
                "A method that builds a list",
                """
                string[] party = ["Ayla", "Bram", "Cole", "Dara"];
                int[] health = [30, 8, 25, 5];

                List<string> wounded = Wounded(party, health, 10);
                Console.WriteLine($"Needs healing: {string.Join(", ", wounded)}");

                List<string> Wounded(string[] names, int[] hp, int limit)
                {
                    List<string> found = [];
                    for (int i = 0; i < names.Length; i++)
                    {
                        if (hp[i] < limit)
                        {
                            found.Add(names[i]);
                        }
                    }

                    return found;
                }
                """,
                """
                This prints `Needs healing: Bram, Dara`.

                The party and their health are arrays: four heroes, fixed, lined up by index. But Wounded can't know how many heroes it will find below 10 health, so it starts an empty list, adds each one it finds, and gives the list back. The caller gets exactly as many names as were found: none, one or all four.

                **Try this:** change the limit to 50. Every hero is listed. Change it to 1, and the line ends straight after the colon, because the list is empty.
                """),
            new WorkedExample(
                "Share or copy",
                """
                List<string> party = ["Ayla", "Bram"];
                List<string> sameParty = party;
                List<string> snapshot = [.. party];

                Recruit(party, "Cole");

                Console.WriteLine($"party: {party.Count}, sameParty: {sameParty.Count}, snapshot: {snapshot.Count}");

                void Recruit(List<string> heroes, string name)
                {
                    heroes.Add(name);
                }
                """,
                """
                This prints `party: 3, sameParty: 3, snapshot: 2`.

                `sameParty = party` shares the one list, so it sees Cole. The spread made a new list, which still holds two names. Recruit was handed a reference to the party's list, so its Add changed that list: the caller sees Cole without Recruit giving anything back.

                **Try this:** call `Recruit(snapshot, "Wren");` as well. Now only the snapshot has Wren.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                List<int> gold = [5, 10];
                int[] copy = gold.ToArray();
                gold.Add(20);
                Console.WriteLine($"{gold.Count} {copy.Length}");
                """,
                "What does this print?",
                ["3 2", "3 3", "2 2", "2 3"],
                0,
                "ToArray made a separate array of the two items there at the time. Adding to the list afterwards doesn't change it."),
            new PredictQuestion(
                """
                List<string> bag = ["rope"];
                AddTorch(bag);
                Console.WriteLine(bag.Count);

                void AddTorch(List<string> items)
                {
                    items.Add("torch");
                }
                """,
                "What does this print?",
                ["2", "1", "0", "Nothing: error, because AddTorch doesn't return the list"],
                0,
                "items refers to the same list as bag, so the Add inside the method changes the caller's list."),
            new PredictQuestion(
                """
                int[] slots = [1, 2, 3];
                slots.Add(4);
                Console.WriteLine(slots.Length);
                """,
                "What happens when you run this?",
                ["Error CS1061: arrays have no Add, because their size is fixed", "It prints 4", "It prints 3", "It stops with an ArgumentOutOfRangeException"],
                0,
                "An array can't grow, so it has no Add. If the items come and go, it should be a list."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "3.1.9.e1",
                Tier = ExerciseTier.Core,
                Title = "The roster",
                Prompt = """
                    Write a program with a party list of Ayla and Bram. Add Cole, then make an array called `roster` from the list with ToArray, and print the array's Length and its names:

                    ```text
                    3 on the roster: Ayla, Bram, Cole
                    ```
                    """,
                ExpectedOutput = "3 on the roster: Ayla, Bram, Cole",
                MustContain = [".ToArray()", ".Length"],
                Hint = "string[] roster = party.ToArray(); then print roster.Length and string.Join(\", \", roster).",
                Solution = """
                    List<string> party = ["Ayla", "Bram"];
                    party.Add("Cole");

                    string[] roster = party.ToArray();
                    Console.WriteLine($"{roster.Length} on the roster: {string.Join(", ", roster)}");
                    """,
            },
            new Exercise
            {
                Id = "3.1.9.e2",
                Tier = ExerciseTier.Core,
                Title = "A list isn't an array",
                Prompt = """
                    This program won't run. The compiler reports **CS0029**, because a list can't be put straight into an array variable. Fix the second line so it prints:

                    ```text
                    Roster of 3: Ayla, Bram, Cole
                    ```
                    """,
                StarterCode = """
                    List<string> party = ["Ayla", "Bram", "Cole"];
                    string[] roster = party;
                    Console.WriteLine($"Roster of {roster.Length}: {string.Join(", ", roster)}");
                    """,
                ExpectedOutput = "Roster of 3: Ayla, Bram, Cole",
                Hint = "Make a new array from the list's items, with ToArray() or a spread.",
                Solution = """
                    List<string> party = ["Ayla", "Bram", "Cole"];
                    string[] roster = party.ToArray();
                    Console.WriteLine($"Roster of {roster.Length}: {string.Join(", ", roster)}");
                    """,
            },
            new Exercise
            {
                Id = "3.1.9.e3",
                Tier = ExerciseTier.Core,
                Title = "Which rolls hit?",
                Prompt = """
                    Write a method `List<int> Hits(int[] attackRolls, int armour)` that gives back a list of the rolls higher than the armour. Call it with the rolls 12, 4, 17, 9 and 15 and an armour of 10, and print:

                    ```text
                    3 hits: 12, 17, 15
                    ```
                    """,
                ExpectedOutput = "3 hits: 12, 17, 15",
                MustContain = ["List<int> Hits("],
                MustNotContain = ["12, 17"],
                Hint = "Inside Hits: start an empty list, Add each roll that's bigger than armour, and return the list. Print hits.Count and the hits.",
                Solution = """
                    int[] rolls = [12, 4, 17, 9, 15];
                    List<int> hits = Hits(rolls, 10);
                    Console.WriteLine($"{hits.Count} hits: {string.Join(", ", hits)}");

                    List<int> Hits(int[] attackRolls, int armour)
                    {
                        List<int> found = [];
                        foreach (int roll in attackRolls)
                        {
                            if (roll > armour)
                            {
                                found.Add(roll);
                            }
                        }

                        return found;
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.1.9.e4",
                Tier = ExerciseTier.Core,
                Title = "Before the fight",
                Prompt = """
                    Before a risky fight, the game keeps a copy of the bag. Write a program with a bag holding `rope` and `torch`, and a copy of it called `beforeFight`, made with a spread. Then the fight burns the torch and the hero picks up a `wolf fang`. Print both:

                    ```text
                    Before: rope, torch
                    After: rope, wolf fang
                    ```
                    """,
                ExpectedOutput = "Before: rope, torch\nAfter: rope, wolf fang",
                MustContain = ["[.. bag]"],
                MustNotContain = ["beforeFight = bag"],
                Hint = "List<string> beforeFight = [.. bag]; makes a separate list. Then change bag with Remove and Add.",
                Solution = """
                    List<string> bag = ["rope", "torch"];
                    List<string> beforeFight = [.. bag];

                    bag.Remove("torch");
                    bag.Add("wolf fang");

                    Console.WriteLine($"Before: {string.Join(", ", beforeFight)}");
                    Console.WriteLine($"After: {string.Join(", ", bag)}");
                    """,
            },
            new Exercise
            {
                Id = "3.1.9.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: three collections",
                Prompt = """
                    Without looking back, write a program that makes an array of the starters Ayla and Bram; makes a list called party from it with a spread; adds Cole to the list; makes an array called roster from the list with ToArray; and then adds Dara to the list. Print the size of all three:

                    ```text
                    Starters: 2
                    Party: 4
                    Roster: 3
                    ```
                    """,
                ExpectedOutput = "Starters: 2\nParty: 4\nRoster: 3",
                MustContain = ["[.. starters]", ".ToArray()"],
                Hint = "Each conversion copies, so the three collections end up with different sizes. Arrays have Length; the list has Count.",
                Solution = """
                    string[] starters = ["Ayla", "Bram"];
                    List<string> party = [.. starters];
                    party.Add("Cole");

                    string[] roster = party.ToArray();
                    party.Add("Dara");

                    Console.WriteLine($"Starters: {starters.Length}");
                    Console.WriteLine($"Party: {party.Count}");
                    Console.WriteLine($"Roster: {roster.Length}");
                    """,
            },
            new Exercise
            {
                Id = "3.1.9.e6",
                Tier = ExerciseTier.Stretch,
                Title = "A method that loots",
                Prompt = """
                    Write a method `void Loot(List<string> items, string[] found)` that goes through what was found and puts each thing in the list, unless the list already has one, saying which. Call it as `Loot(bag, chest);` with a bag holding `rope` and `torch` and a chest holding `silver ring`, `rope` and `old map`. Loot gives nothing back, but the caller's bag changes:

                    ```text
                    You take the silver ring.
                    You already have a rope.
                    You take the old map.
                    Bag: rope, torch, silver ring, old map
                    ```
                    """,
                ExpectedOutput = "You take the silver ring.\nYou already have a rope.\nYou take the old map.\nBag: rope, torch, silver ring, old map",
                MustContain = ["Loot(bag, chest)", "List<string> items"],
                Hint = "Inside Loot, foreach over found, and use items.Contains to choose between the two messages. Print the bag after the call.",
                Solution = """
                    List<string> bag = ["rope", "torch"];
                    string[] chest = ["silver ring", "rope", "old map"];

                    Loot(bag, chest);
                    Console.WriteLine($"Bag: {string.Join(", ", bag)}");

                    void Loot(List<string> items, string[] found)
                    {
                        foreach (string thing in found)
                        {
                            if (items.Contains(thing))
                            {
                                Console.WriteLine($"You already have a {thing}.");
                            }
                            else
                            {
                                items.Add(thing);
                                Console.WriteLine($"You take the {thing}.");
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.1.9.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The right tool",
                Prompt = """
                    This program grows an array by making a new one every turn. Change log to a list that grows with Add, and hand PrintLog an array made from it with ToArray. PrintLog stays as it is. It should still print:

                    ```text
                    Turn 1: Ayla strikes.
                    Turn 2: Ayla strikes.
                    Turn 3: Ayla strikes.
                    ```
                    """,
                StarterCode = """
                    string[] log = [];
                    for (int turn = 1; turn <= 3; turn++)
                    {
                        log = [.. log, $"Turn {turn}: Ayla strikes."];
                    }

                    PrintLog(log);

                    void PrintLog(string[] lines)
                    {
                        foreach (string line in lines)
                        {
                            Console.WriteLine(line);
                        }
                    }
                    """,
                ExpectedOutput = "Turn 1: Ayla strikes.\nTurn 2: Ayla strikes.\nTurn 3: Ayla strikes.",
                MustContain = ["List<string> log", "log.Add(", ".ToArray()"],
                MustNotContain = ["[.. log"],
                Hint = "List<string> log = []; and log.Add(...) inside the loop. PrintLog takes a string[], so call it with log.ToArray().",
                Solution = """
                    List<string> log = [];
                    for (int turn = 1; turn <= 3; turn++)
                    {
                        log.Add($"Turn {turn}: Ayla strikes.");
                    }

                    PrintLog(log.ToArray());

                    void PrintLog(string[] lines)
                    {
                        foreach (string line in lines)
                        {
                            Console.WriteLine(line);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.1.9.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Marks on the map",
                Prompt = """
                    A map is an array of rows, each a string, with `W` for a wolf, `C` for a chest and `.` for empty ground: `"..W."`, `".W.C"` and `"C..W"`. It never changes size, so it's an array. Write a method `List<string> FindMarks(string[] rows, char mark)` that gives back where every square with that mark is, as `(row, column)`, counting from 1. Use it to list the wolves, the chests and the herbs (`H`), printing `none` when the list is empty:

                    ```text
                    Wolves: (1, 3), (2, 2), (3, 4)
                    Chests: (2, 4), (3, 1)
                    Herbs: none
                    ```
                    """,
                ExpectedOutput = "Wolves: (1, 3), (2, 2), (3, 4)\nChests: (2, 4), (3, 1)\nHerbs: none",
                MustContain = ["List<string> FindMarks("],
                MustNotContain = ["(1, 3)"],
                Hint = "A loop over the rows with a loop over each row's characters inside it. rows[row][column] is one character. A second method, Show(string label, List<string> places), can print a line, checking places.Count for none.",
                Solution = """
                    string[] map = ["..W.", ".W.C", "C..W"];

                    Show("Wolves", FindMarks(map, 'W'));
                    Show("Chests", FindMarks(map, 'C'));
                    Show("Herbs", FindMarks(map, 'H'));

                    List<string> FindMarks(string[] rows, char mark)
                    {
                        List<string> places = [];
                        for (int row = 0; row < rows.Length; row++)
                        {
                            for (int column = 0; column < rows[row].Length; column++)
                            {
                                if (rows[row][column] == mark)
                                {
                                    places.Add($"({row + 1}, {column + 1})");
                                }
                            }
                        }

                        return places;
                    }

                    void Show(string label, List<string> places)
                    {
                        if (places.Count == 0)
                        {
                            Console.WriteLine($"{label}: none");
                        }
                        else
                        {
                            Console.WriteLine($"{label}: {string.Join(", ", places)}");
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "3.1.9.d1",
                Prompt = """
                    This program won't run. The compiler reports **CS1061**, because an array has no Add. The bag needs to grow, so fix it so it prints:

                    ```text
                    Bag: rope, torch
                    ```
                    """,
                BrokenCode = """
                    string[] bag = [];
                    bag.Add("rope");
                    bag.Add("torch");
                    Console.WriteLine($"Bag: {string.Join(", ", bag)}");
                    """,
                ExpectedOutput = "Bag: rope, torch",
                Hint = "An array's size is fixed. Which collection grows with Add?",
                Solution = """
                    List<string> bag = [];
                    bag.Add("rope");
                    bag.Add("torch");
                    Console.WriteLine($"Bag: {string.Join(", ", bag)}");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Which fits the seven days of the week best?",
                null,
                ["An array: there are always exactly seven", "A list, so days can be added", "A list, because lists are always quicker", "Either, because they're the same type"],
                0,
                "A fixed number of items is what arrays are for, and the type tells readers it won't change."),
            new QuizQuestion(
                "Which fits the hero's quest log best?",
                null,
                ["A list: quests are added and finished all game long", "An array of a hundred, in case", "An array, made new with a spread for each quest", "A string with the quests joined together"],
                0,
                "Items that come and go belong in a list, which grows and shrinks with them."),
            new QuizQuestion(
                "What does party.ToArray() give you?",
                null,
                ["A new array holding a copy of the list's items", "The array hidden inside the list", "The list itself, now fixed in size", "Nothing: it turns party into an array"],
                0,
                "ToArray copies the items into a new array, exactly Count long. Changing the list afterwards doesn't change it."),
            new QuizQuestion(
                "What is a.Count after this?",
                "List<string> a = [\"x\"];\nList<string> b = a;\nb.Add(\"y\");",
                ["2", "1", "0", "3"],
                0,
                "b = a copies the reference, so a and b are one list. A spread, [.. a], would have made a copy."),
            new QuizQuestion(
                "What can a list do that an array can't?",
                null,
                ["Change its size, with Add, Insert and Remove", "Be read by index", "Be walked through with foreach", "Be printed with string.Join"],
                0,
                "Reading works the same on both. Only a list can grow and shrink."),
        ],
        RecapCards =
        [
            new RecapCard("3.1.9.c1", "When should you choose an array over a list?", "When the number of items is fixed, like days of the week or a hero's stats. If items come and go, use a list."),
            new RecapCard("3.1.9.c2", "How do you turn a list into an array, and an array into a list?", "list.ToArray() makes an array; [.. array] makes a list. Both are copies."),
            new RecapCard("3.1.9.c3", "Does List<string> b = a; copy the list?", "No. It shares one list between two names. [.. a] makes a copy."),
            new RecapCard("3.1.9.c4", "If a method Adds to a list it was handed, does the caller see it?", "Yes. A list is a reference type, so the method changed the caller's list."),
        ],
    };

    private static LessonContent ProjectTheInventory() => new()
    {
        LessonId = "3.1.10",
        Concept = """
            **What you'll build:** the hero's inventory. A bag with five slots and the ground beside it are both inventories: lists of items with a limit on how many they hold. The player picks things up from the ground by name, drops them by number, sorts the bag most valuable first, and sells the junk. Every idea in this unit has a job to do: Add, the index and Count, RemoveAt, a linear search, a comparer, and removing while looping. In lesson 2.13.11, a bag grew by making a new array for every item; now a List does that work.

            **A sample run.** The prompts are printed with WriteLine, and the sample shows only what the program prints, the way the checks see it. If the player types `show`, `take ember blade`, `take old boot`, `take lantern`, `take moss salve`, `take rope`, `sell`, `take rope`, `sort`, `drop 9`, `drop 4`, `show`, `dance` and `done`, it prints:

            ```text
            Command?
            Bag (2/5):
              1. Torch (1 gold)
              2. Rat tail (1 gold)
            Ground (4/20):
              1. Rope (2 gold)
              2. Old boot (1 gold)
              3. Ember blade (40 gold)
              4. Moss salve (6 gold)
            Command?
            You take the Ember blade.
            Command?
            You take the Old boot.
            Command?
            There's no lantern here.
            Command?
            You take the Moss salve.
            Command?
            Your bag is full.
            Command?
            You sell your junk for 2 gold.
            Command?
            You take the Rope.
            Command?
            Bag sorted, most valuable first.
            Command?
            Your bag has no item 9.
            Command?
            You drop the Torch.
            Command?
            Bag (3/5):
              1. Ember blade (40 gold)
              2. Moss salve (6 gold)
              3. Rope (2 gold)
            Ground (1/20):
              1. Torch (1 gold)
            Command?
            Try show, take NAME, drop NUMBER, sort, sell or done.
            Command?
            You set off with 3 items and 2 gold.
            ```

            **The pieces:**

            - `record Item(string Name, int Price, bool IsJunk)`, which prints itself as `Torch (1 gold)`.
            - `class Inventory`, with a name, a number of slots, and a private `List<Item>`. It can TryAdd an item, Show itself, say whether it Holds an item number, TakeAt a number, find the NumberOf an item by name, SortByValue and SellJunk.
            - `class MostValuableFirst`, the comparer SortByValue uses: dearest first, names A to Z when prices are level.
            - Two local functions in the top-level statements, Take and Drop, which move items between the bag and the ground.
            - The command loop, which reads what the player types and calls the rest.

            The player counts items from 1, and the list counts from 0. Inventory turns one into the other in one place, so `TakeAt(1)` means the first item, and NumberOf gives back 0 when there's no such item, since no item is ever number 0.

            **The plan:**

            1. Items and a bag: the record, and an Inventory that can TryAdd.
            2. Showing what's inside: ToString for Item, and Show.
            3. Finding and taking out: NumberOf, Holds and TakeAt.
            4. Picking up: the ground, and Take.
            5. Dropping: Drop.
            6. Most valuable first: the comparer, and SortByValue.
            7. Selling the junk: SellJunk.
            8. The player's commands.

            Steps 1 to 7 test the inventory with a few lines at the top of the program, which each step replaces. Step 8 swaps them for the player. Each step starts from your code for the step before.
            """,
        UnderTheHood = """
            **Plan from the outside in.** Start with the sample run, and for each line ask which job prints it and what that job needs to know. `Bag (2/5):` needs a name, a Count and a number of slots, so those belong to Inventory. `There's no lantern here.` needs a search by name. Jobs about one inventory become its methods; jobs that need two, such as moving an item from the ground to the bag, live outside it.

            **Choose each list operation for its job.** Adding an item: Add, on the end. Taking out item 3: RemoveAt, with 3 turned into index 2. Finding an item by name: a linear search, written out, because Contains and IndexOf compare whole items and the player only types a name. Selling every piece of junk: a loop that runs backwards, so no item is skipped. The best item first: Sort, with a comparer that ends in a tie-breaker, so the same bag always shows the same way.

            **Slots are a rule, not a capacity.** The bag holding five things is a rule of the game, so Inventory keeps its own Slots and checks it in TryAdd. A List's Capacity is how much room it happens to have; it grows whenever it likes, and must never decide the game. Inventory does use it, though: it makes its list with room for its slots up front, since it knows the list will never hold more.

            **Keep every step runnable, and test the edges.** Each step adds a line or two to the output, so when a step goes wrong, the mistake is almost always in what that step added. The tests try what should be refused as well as what should work: a full bag, a name that isn't there, an item number that's too big. Every path through Take and Drop runs at least once.

            **The player last.** Step 8 only reads commands and calls methods that steps 1 to 7 built and tested. In Part 5, Emberfall's screens will call plain C# classes like Inventory in the same way, with buttons in place of typed commands.
            """,
        Examples =
        [
            new WorkedExample(
                "A smaller collection: the quiver",
                """
                Quiver quiver = new Quiver(3);
                string[] arrows = ["fire arrow", "plain arrow", "frost arrow", "plain arrow"];

                foreach (string arrow in arrows)
                {
                    if (quiver.TryAdd(arrow))
                    {
                        Console.WriteLine($"Into the quiver: {arrow}");
                    }
                    else
                    {
                        Console.WriteLine($"No room for the {arrow}.");
                    }
                }

                Console.WriteLine($"You loose the {quiver.Shoot()}.");
                Console.WriteLine(quiver.Describe());

                class Quiver(int size)
                {
                    private readonly List<string> _arrows = new List<string>(size);

                    public int Size { get; } = size;

                    public bool TryAdd(string arrow)
                    {
                        if (_arrows.Count >= Size)
                        {
                            return false;
                        }

                        _arrows.Add(arrow);
                        return true;
                    }

                    public string Shoot()
                    {
                        string arrow = _arrows[^1];
                        _arrows.RemoveAt(_arrows.Count - 1);
                        return arrow;
                    }

                    public string Describe() => $"Quiver ({_arrows.Count}/{Size}): {string.Join(", ", _arrows)}";
                }
                """,
                """
                This prints:

                ```text
                Into the quiver: fire arrow
                Into the quiver: plain arrow
                Into the quiver: frost arrow
                No room for the plain arrow.
                You loose the frost arrow.
                Quiver (2/3): fire arrow, plain arrow
                ```

                The same shape as the inventory, only smaller: a class with a private list and a size limit of its own. TryAdd refuses when the quiver is full and says so with a bool. Shoot takes the last arrow added, with `^1` and RemoveAt, so the quiver works like a pile: last in, first out.

                **Try this:** call Shoot three more times. The third call finds the list empty, and `_arrows[^1]` stops the program with an ArgumentOutOfRangeException. A real quiver needs a check first, the way the inventory's Holds checks a number.
                """),
            new WorkedExample(
                "A smaller command loop: the camp",
                """
                List<string> camp = [];

                while (true)
                {
                    Console.WriteLine("Command?");
                    string line = Console.ReadLine() ?? "done";
                    if (line == "done")
                    {
                        break;
                    }

                    if (line.StartsWith("pitch "))
                    {
                        camp.Add(line.Substring(6));
                        Console.WriteLine($"Camp: {string.Join(", ", camp)}");
                    }
                    else if (line.StartsWith("strike ") && int.TryParse(line.Substring(7), out int number) && number >= 1 && number <= camp.Count)
                    {
                        Console.WriteLine($"You pack away the {camp[number - 1]}.");
                        camp.RemoveAt(number - 1);
                    }
                    else
                    {
                        Console.WriteLine("Try pitch NAME, strike NUMBER or done.");
                    }
                }

                Console.WriteLine($"Still standing: {camp.Count}");
                """,
                """
                The shape of step 8: ask, read a line, and let each command do one job. A name can be several words, so `line.Substring(6)` takes everything after `pitch `. The strike command checks, in one condition, that the rest is a number and that the number is a place in the list, so a bad number can't reach RemoveAt.

                Run it and type `pitch tent`, `pitch cook fire`, `strike 1`, `strike 5` and `done`. It prints `Camp: tent`, `Camp: tent, cook fire`, `You pack away the tent.`, the help line, and `Still standing: 1`, each after a `Command?`.

                **Try this:** add a command `look` that prints the camp with numbers, using a for loop and Count.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                List<string> names = ["Rope", "Ember blade"];
                Console.WriteLine(NumberOf("EMBER BLADE"));

                int NumberOf(string wanted)
                {
                    for (int i = 0; i < names.Count; i++)
                    {
                        if (string.Equals(names[i], wanted, StringComparison.OrdinalIgnoreCase))
                        {
                            return i + 1;
                        }
                    }

                    return 0;
                }
                """,
                "What does this print?",
                ["2", "1", "0", "-1"],
                0,
                "OrdinalIgnoreCase ignores capitals, so EMBER BLADE matches Ember blade at index 1, and the method gives back the number a player would use: 2."),
            new PredictQuestion(
                """
                List<int> prices = [1, 5, 1, 3];
                int gold = 0;
                for (int i = prices.Count - 1; i >= 0; i--)
                {
                    if (prices[i] == 1)
                    {
                        gold += prices[i];
                        prices.RemoveAt(i);
                    }
                }

                Console.WriteLine($"{gold} gold, {prices.Count} left");
                """,
                "What does this print?",
                ["2 gold, 2 left", "1 gold, 3 left", "2 gold, 4 left", "It stops with an InvalidOperationException"],
                0,
                "Going backwards, both 1s are found and removed, and nothing is skipped. A for loop, unlike foreach, doesn't mind the list changing."),
            new PredictQuestion(
                """
                List<string> bag = new List<string>(2);
                bag.Add("rope");
                bag.Add("torch");
                bag.Add("map");
                Console.WriteLine($"{bag.Count} {bag.Capacity}");
                """,
                "What does this print?",
                ["3 4", "2 2", "It stops: the bag is full", "3 3"],
                0,
                "Capacity is room, not a limit. The third Add doubles the room to 4. That's why the inventory keeps its own Slots rule."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "3.1.10.e1",
                Tier = ExerciseTier.Core,
                Title = "Step 1: items and a bag",
                Prompt = """
                    Without looking back, write a program that starts with the comment `// The inventory` and has:

                    - a record `Item(string Name, int Price, bool IsJunk)`;
                    - a class `Inventory` whose primary constructor takes a name and a number of slots, kept in the properties `Name` and `Slots`. Inside, it keeps a private `List<Item>`, made with room for its slots up front. `Count` is how many items it holds, `IsFull` is true once Count has reached Slots, and `TryAdd(Item item)` adds the item and gives back true, or adds nothing and gives back false when the inventory is full.

                    Test it with a bag of 2 slots and three things found on the road, a Torch (1 gold), a Rope (2) and an Old boot (1, junk), trying to pack each in turn:

                    ```text
                    Packed the Torch.
                    Packed the Rope.
                    No room for the Old boot.
                    Bag holds 2 of 2.
                    ```
                    """,
                ExpectedOutput = "Packed the Torch.\nPacked the Rope.\nNo room for the Old boot.\nBag holds 2 of 2.",
                MustContain = ["List<Item>", "TryAdd("],
                MustNotContain = ["holds 2"],
                Hint = "private readonly List<Item> _items = new List<Item>(slots); gives the room up front. Count => _items.Count; and IsFull => Count >= Slots;. In TryAdd, give back false straight away if IsFull.",
                Solution = """
                    // The inventory
                    Inventory bag = new Inventory("Bag", 2);
                    Item[] found = [new Item("Torch", 1, false), new Item("Rope", 2, false), new Item("Old boot", 1, true)];

                    foreach (Item item in found)
                    {
                        if (bag.TryAdd(item))
                        {
                            Console.WriteLine($"Packed the {item.Name}.");
                        }
                        else
                        {
                            Console.WriteLine($"No room for the {item.Name}.");
                        }
                    }

                    Console.WriteLine($"{bag.Name} holds {bag.Count} of {bag.Slots}.");

                    record Item(string Name, int Price, bool IsJunk);

                    class Inventory(string name, int slots)
                    {
                        private readonly List<Item> _items = new List<Item>(slots);

                        public string Name { get; } = name;
                        public int Slots { get; } = slots;
                        public int Count => _items.Count;
                        public bool IsFull => Count >= Slots;

                        public bool TryAdd(Item item)
                        {
                            if (IsFull)
                            {
                                return false;
                            }

                            _items.Add(item);
                            return true;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.1.10.e2",
                Tier = ExerciseTier.Core,
                Title = "Step 2: what's inside",
                Prompt = """
                    Give Item a ToString that gives back its name and price, such as `Torch (1 gold)`. Give Inventory a method `Show` that prints its name with its Count and Slots, then each item numbered from 1 and indented by two spaces, or `  (empty)` if it holds nothing.

                    Replace the test lines with these:

                    ```
                    // The inventory
                    Inventory bag = new Inventory("Bag", 3);
                    bag.TryAdd(new Item("Torch", 1, false));
                    bag.TryAdd(new Item("Rope", 2, false));
                    bag.Show();

                    Inventory ground = new Inventory("Ground", 20);
                    ground.Show();
                    ```

                    It should print:

                    ```text
                    Bag (2/3):
                      1. Torch (1 gold)
                      2. Rope (2 gold)
                    Ground (0/20):
                      (empty)
                    ```
                    """,
                StarterCode = """
                    // The inventory
                    Inventory bag = new Inventory("Bag", 2);
                    Item[] found = [new Item("Torch", 1, false), new Item("Rope", 2, false), new Item("Old boot", 1, true)];

                    foreach (Item item in found)
                    {
                        if (bag.TryAdd(item))
                        {
                            Console.WriteLine($"Packed the {item.Name}.");
                        }
                        else
                        {
                            Console.WriteLine($"No room for the {item.Name}.");
                        }
                    }

                    Console.WriteLine($"{bag.Name} holds {bag.Count} of {bag.Slots}.");

                    record Item(string Name, int Price, bool IsJunk);

                    class Inventory(string name, int slots)
                    {
                        private readonly List<Item> _items = new List<Item>(slots);

                        public string Name { get; } = name;
                        public int Slots { get; } = slots;
                        public int Count => _items.Count;
                        public bool IsFull => Count >= Slots;

                        public bool TryAdd(Item item)
                        {
                            if (IsFull)
                            {
                                return false;
                            }

                            _items.Add(item);
                            return true;
                        }
                    }
                    """,
                ExpectedOutput = "Bag (2/3):\n  1. Torch (1 gold)\n  2. Rope (2 gold)\nGround (0/20):\n  (empty)",
                MustContain = ["override string ToString", ".Show()"],
                Hint = "A record can have a body: record Item(...) { public override string ToString() => $\"{Name} ({Price} gold)\"; }. In Show, a for loop with Count prints $\"  {i + 1}. {_items[i]}\", which uses that ToString.",
                Solution = """
                    // The inventory
                    Inventory bag = new Inventory("Bag", 3);
                    bag.TryAdd(new Item("Torch", 1, false));
                    bag.TryAdd(new Item("Rope", 2, false));
                    bag.Show();

                    Inventory ground = new Inventory("Ground", 20);
                    ground.Show();

                    record Item(string Name, int Price, bool IsJunk)
                    {
                        public override string ToString() => $"{Name} ({Price} gold)";
                    }

                    class Inventory(string name, int slots)
                    {
                        private readonly List<Item> _items = new List<Item>(slots);

                        public string Name { get; } = name;
                        public int Slots { get; } = slots;
                        public int Count => _items.Count;
                        public bool IsFull => Count >= Slots;

                        public bool TryAdd(Item item)
                        {
                            if (IsFull)
                            {
                                return false;
                            }

                            _items.Add(item);
                            return true;
                        }

                        public void Show()
                        {
                            Console.WriteLine($"{Name} ({Count}/{Slots}):");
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
                Id = "3.1.10.e3",
                Tier = ExerciseTier.Core,
                Title = "Step 3: finding and taking out",
                Prompt = """
                    Players count items from 1. Give Inventory three methods that work in those numbers: `Holds(int number)`, true if there's an item with that number; `TakeAt(int number)`, which takes that item out and gives it back; and `NumberOf(string itemName)`, a linear search that gives back the number of the first item with that name, ignoring capitals, or 0 if there isn't one. No item is ever number 0, so 0 can only mean none.

                    Replace the test lines with these:

                    ```
                    // The inventory
                    Inventory bag = new Inventory("Bag", 3);
                    bag.TryAdd(new Item("Torch", 1, false));
                    bag.TryAdd(new Item("Rope", 2, false));
                    bag.TryAdd(new Item("Old boot", 1, true));

                    Console.WriteLine($"rope is item {bag.NumberOf("rope")}");
                    Console.WriteLine($"lantern is item {bag.NumberOf("lantern")}");
                    Console.WriteLine($"Holds item 3: {bag.Holds(3)}. Holds item 4: {bag.Holds(4)}.");

                    Item taken = bag.TakeAt(1);
                    Console.WriteLine($"Took out the {taken.Name}.");
                    bag.Show();
                    ```

                    It should print:

                    ```text
                    rope is item 2
                    lantern is item 0
                    Holds item 3: True. Holds item 4: False.
                    Took out the Torch.
                    Bag (2/3):
                      1. Rope (2 gold)
                      2. Old boot (1 gold)
                    ```
                    """,
                StarterCode = """
                    // The inventory
                    Inventory bag = new Inventory("Bag", 3);
                    bag.TryAdd(new Item("Torch", 1, false));
                    bag.TryAdd(new Item("Rope", 2, false));
                    bag.Show();

                    Inventory ground = new Inventory("Ground", 20);
                    ground.Show();

                    record Item(string Name, int Price, bool IsJunk)
                    {
                        public override string ToString() => $"{Name} ({Price} gold)";
                    }

                    class Inventory(string name, int slots)
                    {
                        private readonly List<Item> _items = new List<Item>(slots);

                        public string Name { get; } = name;
                        public int Slots { get; } = slots;
                        public int Count => _items.Count;
                        public bool IsFull => Count >= Slots;

                        public bool TryAdd(Item item)
                        {
                            if (IsFull)
                            {
                                return false;
                            }

                            _items.Add(item);
                            return true;
                        }

                        public void Show()
                        {
                            Console.WriteLine($"{Name} ({Count}/{Slots}):");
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
                ExpectedOutput = "rope is item 2\nlantern is item 0\nHolds item 3: True. Holds item 4: False.\nTook out the Torch.\nBag (2/3):\n  1. Rope (2 gold)\n  2. Old boot (1 gold)",
                MustContain = ["StringComparison.OrdinalIgnoreCase", ".RemoveAt("],
                Hint = "Item number n is at index n - 1. NumberOf loops with for, comparing with string.Equals(_items[i].Name, itemName, StringComparison.OrdinalIgnoreCase), gives back i + 1 on a match, and 0 after the loop.",
                Solution = """
                    // The inventory
                    Inventory bag = new Inventory("Bag", 3);
                    bag.TryAdd(new Item("Torch", 1, false));
                    bag.TryAdd(new Item("Rope", 2, false));
                    bag.TryAdd(new Item("Old boot", 1, true));

                    Console.WriteLine($"rope is item {bag.NumberOf("rope")}");
                    Console.WriteLine($"lantern is item {bag.NumberOf("lantern")}");
                    Console.WriteLine($"Holds item 3: {bag.Holds(3)}. Holds item 4: {bag.Holds(4)}.");

                    Item taken = bag.TakeAt(1);
                    Console.WriteLine($"Took out the {taken.Name}.");
                    bag.Show();

                    record Item(string Name, int Price, bool IsJunk)
                    {
                        public override string ToString() => $"{Name} ({Price} gold)";
                    }

                    class Inventory(string name, int slots)
                    {
                        private readonly List<Item> _items = new List<Item>(slots);

                        public string Name { get; } = name;
                        public int Slots { get; } = slots;
                        public int Count => _items.Count;
                        public bool IsFull => Count >= Slots;

                        public bool TryAdd(Item item)
                        {
                            if (IsFull)
                            {
                                return false;
                            }

                            _items.Add(item);
                            return true;
                        }

                        public void Show()
                        {
                            Console.WriteLine($"{Name} ({Count}/{Slots}):");
                            if (Count == 0)
                            {
                                Console.WriteLine("  (empty)");
                            }

                            for (int i = 0; i < Count; i++)
                            {
                                Console.WriteLine($"  {i + 1}. {_items[i]}");
                            }
                        }

                        public bool Holds(int number) => number >= 1 && number <= Count;

                        public Item TakeAt(int number)
                        {
                            Item item = _items[number - 1];
                            _items.RemoveAt(number - 1);
                            return item;
                        }

                        public int NumberOf(string itemName)
                        {
                            for (int i = 0; i < Count; i++)
                            {
                                if (string.Equals(_items[i].Name, itemName, StringComparison.OrdinalIgnoreCase))
                                {
                                    return i + 1;
                                }
                            }

                            return 0;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.1.10.e4",
                Tier = ExerciseTier.Core,
                Title = "Step 4: picking up",
                Prompt = """
                    Items now lie on the ground, which is an Inventory too, with 20 slots. Add a local function `Take(string name)` after the top-level statements. It finds the item on the ground with NumberOf. If there's none, it prints `There's no NAME here.` with the name the player gave; if the bag is full, `Your bag is full.`; otherwise it takes the item off the ground, puts it in the bag, and prints `You take the NAME.` with the item's own name.

                    Replace the test lines with these:

                    ```
                    // The inventory
                    Inventory bag = new Inventory("Bag", 2);
                    Inventory ground = new Inventory("Ground", 20);
                    ground.TryAdd(new Item("Rope", 2, false));
                    ground.TryAdd(new Item("Ember blade", 40, false));
                    ground.TryAdd(new Item("Old boot", 1, true));

                    Take("ember blade");
                    Take("lantern");
                    Take("rope");
                    Take("old boot");
                    bag.Show();
                    ground.Show();
                    ```

                    It should print:

                    ```text
                    You take the Ember blade.
                    There's no lantern here.
                    You take the Rope.
                    Your bag is full.
                    Bag (2/2):
                      1. Ember blade (40 gold)
                      2. Rope (2 gold)
                    Ground (1/20):
                      1. Old boot (1 gold)
                    ```
                    """,
                StarterCode = """
                    // The inventory
                    Inventory bag = new Inventory("Bag", 3);
                    bag.TryAdd(new Item("Torch", 1, false));
                    bag.TryAdd(new Item("Rope", 2, false));
                    bag.TryAdd(new Item("Old boot", 1, true));

                    Console.WriteLine($"rope is item {bag.NumberOf("rope")}");
                    Console.WriteLine($"lantern is item {bag.NumberOf("lantern")}");
                    Console.WriteLine($"Holds item 3: {bag.Holds(3)}. Holds item 4: {bag.Holds(4)}.");

                    Item taken = bag.TakeAt(1);
                    Console.WriteLine($"Took out the {taken.Name}.");
                    bag.Show();

                    record Item(string Name, int Price, bool IsJunk)
                    {
                        public override string ToString() => $"{Name} ({Price} gold)";
                    }

                    class Inventory(string name, int slots)
                    {
                        private readonly List<Item> _items = new List<Item>(slots);

                        public string Name { get; } = name;
                        public int Slots { get; } = slots;
                        public int Count => _items.Count;
                        public bool IsFull => Count >= Slots;

                        public bool TryAdd(Item item)
                        {
                            if (IsFull)
                            {
                                return false;
                            }

                            _items.Add(item);
                            return true;
                        }

                        public void Show()
                        {
                            Console.WriteLine($"{Name} ({Count}/{Slots}):");
                            if (Count == 0)
                            {
                                Console.WriteLine("  (empty)");
                            }

                            for (int i = 0; i < Count; i++)
                            {
                                Console.WriteLine($"  {i + 1}. {_items[i]}");
                            }
                        }

                        public bool Holds(int number) => number >= 1 && number <= Count;

                        public Item TakeAt(int number)
                        {
                            Item item = _items[number - 1];
                            _items.RemoveAt(number - 1);
                            return item;
                        }

                        public int NumberOf(string itemName)
                        {
                            for (int i = 0; i < Count; i++)
                            {
                                if (string.Equals(_items[i].Name, itemName, StringComparison.OrdinalIgnoreCase))
                                {
                                    return i + 1;
                                }
                            }

                            return 0;
                        }
                    }
                    """,
                ExpectedOutput = "You take the Ember blade.\nThere's no lantern here.\nYou take the Rope.\nYour bag is full.\nBag (2/2):\n  1. Ember blade (40 gold)\n  2. Rope (2 gold)\nGround (1/20):\n  1. Old boot (1 gold)",
                MustContain = ["void Take(", "ground.TakeAt("],
                Hint = "Take can use bag and ground directly, because it's a local function in the top-level statements. Check for 0 first, then IsFull, and only then TakeAt.",
                Solution = """
                    // The inventory
                    Inventory bag = new Inventory("Bag", 2);
                    Inventory ground = new Inventory("Ground", 20);
                    ground.TryAdd(new Item("Rope", 2, false));
                    ground.TryAdd(new Item("Ember blade", 40, false));
                    ground.TryAdd(new Item("Old boot", 1, true));

                    Take("ember blade");
                    Take("lantern");
                    Take("rope");
                    Take("old boot");
                    bag.Show();
                    ground.Show();

                    void Take(string name)
                    {
                        int number = ground.NumberOf(name);
                        if (number == 0)
                        {
                            Console.WriteLine($"There's no {name} here.");
                        }
                        else if (bag.IsFull)
                        {
                            Console.WriteLine("Your bag is full.");
                        }
                        else
                        {
                            Item item = ground.TakeAt(number);
                            bag.TryAdd(item);
                            Console.WriteLine($"You take the {item.Name}.");
                        }
                    }

                    record Item(string Name, int Price, bool IsJunk)
                    {
                        public override string ToString() => $"{Name} ({Price} gold)";
                    }

                    class Inventory(string name, int slots)
                    {
                        private readonly List<Item> _items = new List<Item>(slots);

                        public string Name { get; } = name;
                        public int Slots { get; } = slots;
                        public int Count => _items.Count;
                        public bool IsFull => Count >= Slots;

                        public bool TryAdd(Item item)
                        {
                            if (IsFull)
                            {
                                return false;
                            }

                            _items.Add(item);
                            return true;
                        }

                        public void Show()
                        {
                            Console.WriteLine($"{Name} ({Count}/{Slots}):");
                            if (Count == 0)
                            {
                                Console.WriteLine("  (empty)");
                            }

                            for (int i = 0; i < Count; i++)
                            {
                                Console.WriteLine($"  {i + 1}. {_items[i]}");
                            }
                        }

                        public bool Holds(int number) => number >= 1 && number <= Count;

                        public Item TakeAt(int number)
                        {
                            Item item = _items[number - 1];
                            _items.RemoveAt(number - 1);
                            return item;
                        }

                        public int NumberOf(string itemName)
                        {
                            for (int i = 0; i < Count; i++)
                            {
                                if (string.Equals(_items[i].Name, itemName, StringComparison.OrdinalIgnoreCase))
                                {
                                    return i + 1;
                                }
                            }

                            return 0;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.1.10.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Step 5: dropping",
                Prompt = """
                    Add a second local function, `Drop(int number)`. If the bag doesn't hold that number, it prints `Your bag has no item N.`; otherwise it takes the item out of the bag, puts it on the ground, and prints `You drop the NAME.`

                    Replace the test lines with these:

                    ```
                    // The inventory
                    Inventory bag = new Inventory("Bag", 2);
                    Inventory ground = new Inventory("Ground", 20);
                    ground.TryAdd(new Item("Rope", 2, false));
                    ground.TryAdd(new Item("Ember blade", 40, false));

                    Take("ember blade");
                    Take("rope");
                    Drop(5);
                    Drop(1);
                    bag.Show();
                    ground.Show();
                    ```

                    It should print:

                    ```text
                    You take the Ember blade.
                    You take the Rope.
                    Your bag has no item 5.
                    You drop the Ember blade.
                    Bag (1/2):
                      1. Rope (2 gold)
                    Ground (1/20):
                      1. Ember blade (40 gold)
                    ```
                    """,
                StarterCode = """
                    // The inventory
                    Inventory bag = new Inventory("Bag", 2);
                    Inventory ground = new Inventory("Ground", 20);
                    ground.TryAdd(new Item("Rope", 2, false));
                    ground.TryAdd(new Item("Ember blade", 40, false));
                    ground.TryAdd(new Item("Old boot", 1, true));

                    Take("ember blade");
                    Take("lantern");
                    Take("rope");
                    Take("old boot");
                    bag.Show();
                    ground.Show();

                    void Take(string name)
                    {
                        int number = ground.NumberOf(name);
                        if (number == 0)
                        {
                            Console.WriteLine($"There's no {name} here.");
                        }
                        else if (bag.IsFull)
                        {
                            Console.WriteLine("Your bag is full.");
                        }
                        else
                        {
                            Item item = ground.TakeAt(number);
                            bag.TryAdd(item);
                            Console.WriteLine($"You take the {item.Name}.");
                        }
                    }

                    record Item(string Name, int Price, bool IsJunk)
                    {
                        public override string ToString() => $"{Name} ({Price} gold)";
                    }

                    class Inventory(string name, int slots)
                    {
                        private readonly List<Item> _items = new List<Item>(slots);

                        public string Name { get; } = name;
                        public int Slots { get; } = slots;
                        public int Count => _items.Count;
                        public bool IsFull => Count >= Slots;

                        public bool TryAdd(Item item)
                        {
                            if (IsFull)
                            {
                                return false;
                            }

                            _items.Add(item);
                            return true;
                        }

                        public void Show()
                        {
                            Console.WriteLine($"{Name} ({Count}/{Slots}):");
                            if (Count == 0)
                            {
                                Console.WriteLine("  (empty)");
                            }

                            for (int i = 0; i < Count; i++)
                            {
                                Console.WriteLine($"  {i + 1}. {_items[i]}");
                            }
                        }

                        public bool Holds(int number) => number >= 1 && number <= Count;

                        public Item TakeAt(int number)
                        {
                            Item item = _items[number - 1];
                            _items.RemoveAt(number - 1);
                            return item;
                        }

                        public int NumberOf(string itemName)
                        {
                            for (int i = 0; i < Count; i++)
                            {
                                if (string.Equals(_items[i].Name, itemName, StringComparison.OrdinalIgnoreCase))
                                {
                                    return i + 1;
                                }
                            }

                            return 0;
                        }
                    }
                    """,
                ExpectedOutput = "You take the Ember blade.\nYou take the Rope.\nYour bag has no item 5.\nYou drop the Ember blade.\nBag (1/2):\n  1. Rope (2 gold)\nGround (1/20):\n  1. Ember blade (40 gold)",
                MustContain = ["void Drop(", "bag.Holds("],
                Hint = "A guard clause first: if (!bag.Holds(number)), print the message and return. Then TakeAt, TryAdd on the ground, and the message.",
                Solution = """
                    // The inventory
                    Inventory bag = new Inventory("Bag", 2);
                    Inventory ground = new Inventory("Ground", 20);
                    ground.TryAdd(new Item("Rope", 2, false));
                    ground.TryAdd(new Item("Ember blade", 40, false));

                    Take("ember blade");
                    Take("rope");
                    Drop(5);
                    Drop(1);
                    bag.Show();
                    ground.Show();

                    void Take(string name)
                    {
                        int number = ground.NumberOf(name);
                        if (number == 0)
                        {
                            Console.WriteLine($"There's no {name} here.");
                        }
                        else if (bag.IsFull)
                        {
                            Console.WriteLine("Your bag is full.");
                        }
                        else
                        {
                            Item item = ground.TakeAt(number);
                            bag.TryAdd(item);
                            Console.WriteLine($"You take the {item.Name}.");
                        }
                    }

                    void Drop(int number)
                    {
                        if (!bag.Holds(number))
                        {
                            Console.WriteLine($"Your bag has no item {number}.");
                            return;
                        }

                        Item item = bag.TakeAt(number);
                        ground.TryAdd(item);
                        Console.WriteLine($"You drop the {item.Name}.");
                    }

                    record Item(string Name, int Price, bool IsJunk)
                    {
                        public override string ToString() => $"{Name} ({Price} gold)";
                    }

                    class Inventory(string name, int slots)
                    {
                        private readonly List<Item> _items = new List<Item>(slots);

                        public string Name { get; } = name;
                        public int Slots { get; } = slots;
                        public int Count => _items.Count;
                        public bool IsFull => Count >= Slots;

                        public bool TryAdd(Item item)
                        {
                            if (IsFull)
                            {
                                return false;
                            }

                            _items.Add(item);
                            return true;
                        }

                        public void Show()
                        {
                            Console.WriteLine($"{Name} ({Count}/{Slots}):");
                            if (Count == 0)
                            {
                                Console.WriteLine("  (empty)");
                            }

                            for (int i = 0; i < Count; i++)
                            {
                                Console.WriteLine($"  {i + 1}. {_items[i]}");
                            }
                        }

                        public bool Holds(int number) => number >= 1 && number <= Count;

                        public Item TakeAt(int number)
                        {
                            Item item = _items[number - 1];
                            _items.RemoveAt(number - 1);
                            return item;
                        }

                        public int NumberOf(string itemName)
                        {
                            for (int i = 0; i < Count; i++)
                            {
                                if (string.Equals(_items[i].Name, itemName, StringComparison.OrdinalIgnoreCase))
                                {
                                    return i + 1;
                                }
                            }

                            return 0;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.1.10.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Step 6: most valuable first",
                Prompt = """
                    Write a comparer class `MostValuableFirst` for items: dearest first, and when prices are level, names A to Z with StringComparison.Ordinal. Deal with null first. Then give Inventory a method `SortByValue` that sorts its list with it.

                    Replace the test lines with these:

                    ```
                    // The inventory
                    Inventory bag = new Inventory("Bag", 5);
                    Inventory ground = new Inventory("Ground", 20);
                    bag.TryAdd(new Item("Torch", 1, false));
                    bag.TryAdd(new Item("Rat tail", 1, true));
                    ground.TryAdd(new Item("Rope", 2, false));
                    ground.TryAdd(new Item("Ember blade", 40, false));

                    Take("rope");
                    Take("ember blade");
                    Drop(9);
                    bag.SortByValue();
                    bag.Show();
                    ```

                    It should print:

                    ```text
                    You take the Rope.
                    You take the Ember blade.
                    Your bag has no item 9.
                    Bag (4/5):
                      1. Ember blade (40 gold)
                      2. Rope (2 gold)
                      3. Rat tail (1 gold)
                      4. Torch (1 gold)
                    ```
                    """,
                StarterCode = """
                    // The inventory
                    Inventory bag = new Inventory("Bag", 2);
                    Inventory ground = new Inventory("Ground", 20);
                    ground.TryAdd(new Item("Rope", 2, false));
                    ground.TryAdd(new Item("Ember blade", 40, false));

                    Take("ember blade");
                    Take("rope");
                    Drop(5);
                    Drop(1);
                    bag.Show();
                    ground.Show();

                    void Take(string name)
                    {
                        int number = ground.NumberOf(name);
                        if (number == 0)
                        {
                            Console.WriteLine($"There's no {name} here.");
                        }
                        else if (bag.IsFull)
                        {
                            Console.WriteLine("Your bag is full.");
                        }
                        else
                        {
                            Item item = ground.TakeAt(number);
                            bag.TryAdd(item);
                            Console.WriteLine($"You take the {item.Name}.");
                        }
                    }

                    void Drop(int number)
                    {
                        if (!bag.Holds(number))
                        {
                            Console.WriteLine($"Your bag has no item {number}.");
                            return;
                        }

                        Item item = bag.TakeAt(number);
                        ground.TryAdd(item);
                        Console.WriteLine($"You drop the {item.Name}.");
                    }

                    record Item(string Name, int Price, bool IsJunk)
                    {
                        public override string ToString() => $"{Name} ({Price} gold)";
                    }

                    class Inventory(string name, int slots)
                    {
                        private readonly List<Item> _items = new List<Item>(slots);

                        public string Name { get; } = name;
                        public int Slots { get; } = slots;
                        public int Count => _items.Count;
                        public bool IsFull => Count >= Slots;

                        public bool TryAdd(Item item)
                        {
                            if (IsFull)
                            {
                                return false;
                            }

                            _items.Add(item);
                            return true;
                        }

                        public void Show()
                        {
                            Console.WriteLine($"{Name} ({Count}/{Slots}):");
                            if (Count == 0)
                            {
                                Console.WriteLine("  (empty)");
                            }

                            for (int i = 0; i < Count; i++)
                            {
                                Console.WriteLine($"  {i + 1}. {_items[i]}");
                            }
                        }

                        public bool Holds(int number) => number >= 1 && number <= Count;

                        public Item TakeAt(int number)
                        {
                            Item item = _items[number - 1];
                            _items.RemoveAt(number - 1);
                            return item;
                        }

                        public int NumberOf(string itemName)
                        {
                            for (int i = 0; i < Count; i++)
                            {
                                if (string.Equals(_items[i].Name, itemName, StringComparison.OrdinalIgnoreCase))
                                {
                                    return i + 1;
                                }
                            }

                            return 0;
                        }
                    }
                    """,
                ExpectedOutput = "You take the Rope.\nYou take the Ember blade.\nYour bag has no item 9.\nBag (4/5):\n  1. Ember blade (40 gold)\n  2. Rope (2 gold)\n  3. Rat tail (1 gold)\n  4. Torch (1 gold)",
                MustContain = ["IComparer<Item>", "SortByValue"],
                Hint = "Compare y's price with x's for dearest first. If that gives 0, the names decide. SortByValue is one line: _items.Sort(new MostValuableFirst());.",
                Solution = """
                    // The inventory
                    Inventory bag = new Inventory("Bag", 5);
                    Inventory ground = new Inventory("Ground", 20);
                    bag.TryAdd(new Item("Torch", 1, false));
                    bag.TryAdd(new Item("Rat tail", 1, true));
                    ground.TryAdd(new Item("Rope", 2, false));
                    ground.TryAdd(new Item("Ember blade", 40, false));

                    Take("rope");
                    Take("ember blade");
                    Drop(9);
                    bag.SortByValue();
                    bag.Show();

                    void Take(string name)
                    {
                        int number = ground.NumberOf(name);
                        if (number == 0)
                        {
                            Console.WriteLine($"There's no {name} here.");
                        }
                        else if (bag.IsFull)
                        {
                            Console.WriteLine("Your bag is full.");
                        }
                        else
                        {
                            Item item = ground.TakeAt(number);
                            bag.TryAdd(item);
                            Console.WriteLine($"You take the {item.Name}.");
                        }
                    }

                    void Drop(int number)
                    {
                        if (!bag.Holds(number))
                        {
                            Console.WriteLine($"Your bag has no item {number}.");
                            return;
                        }

                        Item item = bag.TakeAt(number);
                        ground.TryAdd(item);
                        Console.WriteLine($"You drop the {item.Name}.");
                    }

                    record Item(string Name, int Price, bool IsJunk)
                    {
                        public override string ToString() => $"{Name} ({Price} gold)";
                    }

                    class Inventory(string name, int slots)
                    {
                        private readonly List<Item> _items = new List<Item>(slots);

                        public string Name { get; } = name;
                        public int Slots { get; } = slots;
                        public int Count => _items.Count;
                        public bool IsFull => Count >= Slots;

                        public bool TryAdd(Item item)
                        {
                            if (IsFull)
                            {
                                return false;
                            }

                            _items.Add(item);
                            return true;
                        }

                        public void Show()
                        {
                            Console.WriteLine($"{Name} ({Count}/{Slots}):");
                            if (Count == 0)
                            {
                                Console.WriteLine("  (empty)");
                            }

                            for (int i = 0; i < Count; i++)
                            {
                                Console.WriteLine($"  {i + 1}. {_items[i]}");
                            }
                        }

                        public bool Holds(int number) => number >= 1 && number <= Count;

                        public Item TakeAt(int number)
                        {
                            Item item = _items[number - 1];
                            _items.RemoveAt(number - 1);
                            return item;
                        }

                        public int NumberOf(string itemName)
                        {
                            for (int i = 0; i < Count; i++)
                            {
                                if (string.Equals(_items[i].Name, itemName, StringComparison.OrdinalIgnoreCase))
                                {
                                    return i + 1;
                                }
                            }

                            return 0;
                        }

                        public void SortByValue() => _items.Sort(new MostValuableFirst());
                    }

                    class MostValuableFirst : IComparer<Item>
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

                            int byPrice = y.Price.CompareTo(x.Price);
                            if (byPrice != 0)
                            {
                                return byPrice;
                            }

                            return string.Compare(x.Name, y.Name, StringComparison.Ordinal);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.1.10.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Step 7: selling the junk",
                Prompt = """
                    Give Inventory a method `SellJunk` that takes every junk item out of the inventory and gives back their total price. It removes items while it loops, so it must loop backwards.

                    Replace the test lines with these:

                    ```
                    // The inventory
                    Inventory bag = new Inventory("Bag", 5);
                    Inventory ground = new Inventory("Ground", 20);
                    bag.TryAdd(new Item("Torch", 1, false));
                    bag.TryAdd(new Item("Rat tail", 1, true));
                    ground.TryAdd(new Item("Rope", 2, false));
                    ground.TryAdd(new Item("Old boot", 1, true));
                    ground.TryAdd(new Item("Ember blade", 40, false));

                    Take("rope");
                    Take("old boot");
                    Drop(1);
                    int gold = bag.SellJunk();
                    Console.WriteLine($"You sell your junk for {gold} gold.");
                    bag.Show();
                    ground.Show();
                    ```

                    It should print:

                    ```text
                    You take the Rope.
                    You take the Old boot.
                    You drop the Torch.
                    You sell your junk for 2 gold.
                    Bag (1/5):
                      1. Rope (2 gold)
                    Ground (2/20):
                      1. Ember blade (40 gold)
                      2. Torch (1 gold)
                    ```
                    """,
                StarterCode = """
                    // The inventory
                    Inventory bag = new Inventory("Bag", 5);
                    Inventory ground = new Inventory("Ground", 20);
                    bag.TryAdd(new Item("Torch", 1, false));
                    bag.TryAdd(new Item("Rat tail", 1, true));
                    ground.TryAdd(new Item("Rope", 2, false));
                    ground.TryAdd(new Item("Ember blade", 40, false));

                    Take("rope");
                    Take("ember blade");
                    Drop(9);
                    bag.SortByValue();
                    bag.Show();

                    void Take(string name)
                    {
                        int number = ground.NumberOf(name);
                        if (number == 0)
                        {
                            Console.WriteLine($"There's no {name} here.");
                        }
                        else if (bag.IsFull)
                        {
                            Console.WriteLine("Your bag is full.");
                        }
                        else
                        {
                            Item item = ground.TakeAt(number);
                            bag.TryAdd(item);
                            Console.WriteLine($"You take the {item.Name}.");
                        }
                    }

                    void Drop(int number)
                    {
                        if (!bag.Holds(number))
                        {
                            Console.WriteLine($"Your bag has no item {number}.");
                            return;
                        }

                        Item item = bag.TakeAt(number);
                        ground.TryAdd(item);
                        Console.WriteLine($"You drop the {item.Name}.");
                    }

                    record Item(string Name, int Price, bool IsJunk)
                    {
                        public override string ToString() => $"{Name} ({Price} gold)";
                    }

                    class Inventory(string name, int slots)
                    {
                        private readonly List<Item> _items = new List<Item>(slots);

                        public string Name { get; } = name;
                        public int Slots { get; } = slots;
                        public int Count => _items.Count;
                        public bool IsFull => Count >= Slots;

                        public bool TryAdd(Item item)
                        {
                            if (IsFull)
                            {
                                return false;
                            }

                            _items.Add(item);
                            return true;
                        }

                        public void Show()
                        {
                            Console.WriteLine($"{Name} ({Count}/{Slots}):");
                            if (Count == 0)
                            {
                                Console.WriteLine("  (empty)");
                            }

                            for (int i = 0; i < Count; i++)
                            {
                                Console.WriteLine($"  {i + 1}. {_items[i]}");
                            }
                        }

                        public bool Holds(int number) => number >= 1 && number <= Count;

                        public Item TakeAt(int number)
                        {
                            Item item = _items[number - 1];
                            _items.RemoveAt(number - 1);
                            return item;
                        }

                        public int NumberOf(string itemName)
                        {
                            for (int i = 0; i < Count; i++)
                            {
                                if (string.Equals(_items[i].Name, itemName, StringComparison.OrdinalIgnoreCase))
                                {
                                    return i + 1;
                                }
                            }

                            return 0;
                        }

                        public void SortByValue() => _items.Sort(new MostValuableFirst());
                    }

                    class MostValuableFirst : IComparer<Item>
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

                            int byPrice = y.Price.CompareTo(x.Price);
                            if (byPrice != 0)
                            {
                                return byPrice;
                            }

                            return string.Compare(x.Name, y.Name, StringComparison.Ordinal);
                        }
                    }
                    """,
                ExpectedOutput = "You take the Rope.\nYou take the Old boot.\nYou drop the Torch.\nYou sell your junk for 2 gold.\nBag (1/5):\n  1. Rope (2 gold)\nGround (2/20):\n  1. Ember blade (40 gold)\n  2. Torch (1 gold)",
                MustContain = ["SellJunk", "i--"],
                Hint = "for (int i = Count - 1; i >= 0; i--): for each item whose IsJunk is true, add its Price to a total and RemoveAt(i). Give back the total.",
                Solution = """
                    // The inventory
                    Inventory bag = new Inventory("Bag", 5);
                    Inventory ground = new Inventory("Ground", 20);
                    bag.TryAdd(new Item("Torch", 1, false));
                    bag.TryAdd(new Item("Rat tail", 1, true));
                    ground.TryAdd(new Item("Rope", 2, false));
                    ground.TryAdd(new Item("Old boot", 1, true));
                    ground.TryAdd(new Item("Ember blade", 40, false));

                    Take("rope");
                    Take("old boot");
                    Drop(1);
                    int gold = bag.SellJunk();
                    Console.WriteLine($"You sell your junk for {gold} gold.");
                    bag.Show();
                    ground.Show();

                    void Take(string name)
                    {
                        int number = ground.NumberOf(name);
                        if (number == 0)
                        {
                            Console.WriteLine($"There's no {name} here.");
                        }
                        else if (bag.IsFull)
                        {
                            Console.WriteLine("Your bag is full.");
                        }
                        else
                        {
                            Item item = ground.TakeAt(number);
                            bag.TryAdd(item);
                            Console.WriteLine($"You take the {item.Name}.");
                        }
                    }

                    void Drop(int number)
                    {
                        if (!bag.Holds(number))
                        {
                            Console.WriteLine($"Your bag has no item {number}.");
                            return;
                        }

                        Item item = bag.TakeAt(number);
                        ground.TryAdd(item);
                        Console.WriteLine($"You drop the {item.Name}.");
                    }

                    record Item(string Name, int Price, bool IsJunk)
                    {
                        public override string ToString() => $"{Name} ({Price} gold)";
                    }

                    class Inventory(string name, int slots)
                    {
                        private readonly List<Item> _items = new List<Item>(slots);

                        public string Name { get; } = name;
                        public int Slots { get; } = slots;
                        public int Count => _items.Count;
                        public bool IsFull => Count >= Slots;

                        public bool TryAdd(Item item)
                        {
                            if (IsFull)
                            {
                                return false;
                            }

                            _items.Add(item);
                            return true;
                        }

                        public void Show()
                        {
                            Console.WriteLine($"{Name} ({Count}/{Slots}):");
                            if (Count == 0)
                            {
                                Console.WriteLine("  (empty)");
                            }

                            for (int i = 0; i < Count; i++)
                            {
                                Console.WriteLine($"  {i + 1}. {_items[i]}");
                            }
                        }

                        public bool Holds(int number) => number >= 1 && number <= Count;

                        public Item TakeAt(int number)
                        {
                            Item item = _items[number - 1];
                            _items.RemoveAt(number - 1);
                            return item;
                        }

                        public int NumberOf(string itemName)
                        {
                            for (int i = 0; i < Count; i++)
                            {
                                if (string.Equals(_items[i].Name, itemName, StringComparison.OrdinalIgnoreCase))
                                {
                                    return i + 1;
                                }
                            }

                            return 0;
                        }

                        public void SortByValue() => _items.Sort(new MostValuableFirst());

                        public int SellJunk()
                        {
                            int gold = 0;
                            for (int i = Count - 1; i >= 0; i--)
                            {
                                if (_items[i].IsJunk)
                                {
                                    gold += _items[i].Price;
                                    _items.RemoveAt(i);
                                }
                            }

                            return gold;
                        }
                    }

                    class MostValuableFirst : IComparer<Item>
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

                            int byPrice = y.Price.CompareTo(x.Price);
                            if (byPrice != 0)
                            {
                                return byPrice;
                            }

                            return string.Compare(x.Name, y.Name, StringComparison.Ordinal);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.1.10.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Step 8: the player's commands",
                Prompt = """
                    Now the player takes over. Replace the test lines with the real start: a bag with 5 slots holding a Torch (1 gold) and a Rat tail (1, junk); the ground, with 20 slots, holding a Rope (2), an Old boot (1, junk), an Ember blade (40) and a Moss salve (6); and the hero's gold, starting at 0. Then a loop asks `Command?` and reads a line:

                    - `show`: show the bag, then the ground.
                    - `take NAME`: Take, with everything after `take `.
                    - `drop NUMBER`: Drop, if the rest of the line is a number.
                    - `sort`: sort the bag, and print `Bag sorted, most valuable first.`
                    - `sell`: sell the bag's junk, add the price to the gold, and print `You sell your junk for N gold.`
                    - `done`: stop.
                    - anything else: print `Try show, take NAME, drop NUMBER, sort, sell or done.`

                    At the end, print `You set off with N items and G gold.` The sample run in the brief is the test: the same commands must give the same output.
                    """,
                StarterCode = """
                    // The inventory
                    Inventory bag = new Inventory("Bag", 5);
                    Inventory ground = new Inventory("Ground", 20);
                    bag.TryAdd(new Item("Torch", 1, false));
                    bag.TryAdd(new Item("Rat tail", 1, true));
                    ground.TryAdd(new Item("Rope", 2, false));
                    ground.TryAdd(new Item("Old boot", 1, true));
                    ground.TryAdd(new Item("Ember blade", 40, false));

                    Take("rope");
                    Take("old boot");
                    Drop(1);
                    int gold = bag.SellJunk();
                    Console.WriteLine($"You sell your junk for {gold} gold.");
                    bag.Show();
                    ground.Show();

                    void Take(string name)
                    {
                        int number = ground.NumberOf(name);
                        if (number == 0)
                        {
                            Console.WriteLine($"There's no {name} here.");
                        }
                        else if (bag.IsFull)
                        {
                            Console.WriteLine("Your bag is full.");
                        }
                        else
                        {
                            Item item = ground.TakeAt(number);
                            bag.TryAdd(item);
                            Console.WriteLine($"You take the {item.Name}.");
                        }
                    }

                    void Drop(int number)
                    {
                        if (!bag.Holds(number))
                        {
                            Console.WriteLine($"Your bag has no item {number}.");
                            return;
                        }

                        Item item = bag.TakeAt(number);
                        ground.TryAdd(item);
                        Console.WriteLine($"You drop the {item.Name}.");
                    }

                    record Item(string Name, int Price, bool IsJunk)
                    {
                        public override string ToString() => $"{Name} ({Price} gold)";
                    }

                    class Inventory(string name, int slots)
                    {
                        private readonly List<Item> _items = new List<Item>(slots);

                        public string Name { get; } = name;
                        public int Slots { get; } = slots;
                        public int Count => _items.Count;
                        public bool IsFull => Count >= Slots;

                        public bool TryAdd(Item item)
                        {
                            if (IsFull)
                            {
                                return false;
                            }

                            _items.Add(item);
                            return true;
                        }

                        public void Show()
                        {
                            Console.WriteLine($"{Name} ({Count}/{Slots}):");
                            if (Count == 0)
                            {
                                Console.WriteLine("  (empty)");
                            }

                            for (int i = 0; i < Count; i++)
                            {
                                Console.WriteLine($"  {i + 1}. {_items[i]}");
                            }
                        }

                        public bool Holds(int number) => number >= 1 && number <= Count;

                        public Item TakeAt(int number)
                        {
                            Item item = _items[number - 1];
                            _items.RemoveAt(number - 1);
                            return item;
                        }

                        public int NumberOf(string itemName)
                        {
                            for (int i = 0; i < Count; i++)
                            {
                                if (string.Equals(_items[i].Name, itemName, StringComparison.OrdinalIgnoreCase))
                                {
                                    return i + 1;
                                }
                            }

                            return 0;
                        }

                        public void SortByValue() => _items.Sort(new MostValuableFirst());

                        public int SellJunk()
                        {
                            int gold = 0;
                            for (int i = Count - 1; i >= 0; i--)
                            {
                                if (_items[i].IsJunk)
                                {
                                    gold += _items[i].Price;
                                    _items.RemoveAt(i);
                                }
                            }

                            return gold;
                        }
                    }

                    class MostValuableFirst : IComparer<Item>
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

                            int byPrice = y.Price.CompareTo(x.Price);
                            if (byPrice != 0)
                            {
                                return byPrice;
                            }

                            return string.Compare(x.Name, y.Name, StringComparison.Ordinal);
                        }
                    }
                    """,
                ExpectedOutput = "Command?\nBag (2/5):\n  1. Torch (1 gold)\n  2. Rat tail (1 gold)\nGround (4/20):\n  1. Rope (2 gold)\n  2. Old boot (1 gold)\n  3. Ember blade (40 gold)\n  4. Moss salve (6 gold)\nCommand?\nYou take the Ember blade.\nCommand?\nYou take the Old boot.\nCommand?\nThere's no lantern here.\nCommand?\nYou take the Moss salve.\nCommand?\nYour bag is full.\nCommand?\nYou sell your junk for 2 gold.\nCommand?\nYou take the Rope.\nCommand?\nBag sorted, most valuable first.\nCommand?\nYour bag has no item 9.\nCommand?\nYou drop the Torch.\nCommand?\nBag (3/5):\n  1. Ember blade (40 gold)\n  2. Moss salve (6 gold)\n  3. Rope (2 gold)\nGround (1/20):\n  1. Torch (1 gold)\nCommand?\nTry show, take NAME, drop NUMBER, sort, sell or done.\nCommand?\nYou set off with 3 items and 2 gold.",
                Input = ["show", "take ember blade", "take old boot", "take lantern", "take moss salve", "take rope", "sell", "take rope", "sort", "drop 9", "drop 4", "show", "dance", "done"],
                MustContain = ["Console.ReadLine()", "SortByValue()", "SellJunk()"],
                Hint = "Use the camp example's loop. line.StartsWith(\"take \") and line.Substring(5) give the name. For drop, put int.TryParse(line.Substring(5), out int number) in the same condition as line.StartsWith(\"drop \").",
                Solution = """
                    // The inventory
                    Inventory bag = new Inventory("Bag", 5);
                    Inventory ground = new Inventory("Ground", 20);
                    bag.TryAdd(new Item("Torch", 1, false));
                    bag.TryAdd(new Item("Rat tail", 1, true));
                    ground.TryAdd(new Item("Rope", 2, false));
                    ground.TryAdd(new Item("Old boot", 1, true));
                    ground.TryAdd(new Item("Ember blade", 40, false));
                    ground.TryAdd(new Item("Moss salve", 6, false));
                    int gold = 0;

                    while (true)
                    {
                        Console.WriteLine("Command?");
                        string line = Console.ReadLine() ?? "done";
                        if (line == "done")
                        {
                            break;
                        }

                        if (line == "show")
                        {
                            bag.Show();
                            ground.Show();
                        }
                        else if (line.StartsWith("take "))
                        {
                            Take(line.Substring(5));
                        }
                        else if (line.StartsWith("drop ") && int.TryParse(line.Substring(5), out int number))
                        {
                            Drop(number);
                        }
                        else if (line == "sort")
                        {
                            bag.SortByValue();
                            Console.WriteLine("Bag sorted, most valuable first.");
                        }
                        else if (line == "sell")
                        {
                            int sold = bag.SellJunk();
                            gold += sold;
                            Console.WriteLine($"You sell your junk for {sold} gold.");
                        }
                        else
                        {
                            Console.WriteLine("Try show, take NAME, drop NUMBER, sort, sell or done.");
                        }
                    }

                    Console.WriteLine($"You set off with {bag.Count} items and {gold} gold.");

                    void Take(string name)
                    {
                        int number = ground.NumberOf(name);
                        if (number == 0)
                        {
                            Console.WriteLine($"There's no {name} here.");
                        }
                        else if (bag.IsFull)
                        {
                            Console.WriteLine("Your bag is full.");
                        }
                        else
                        {
                            Item item = ground.TakeAt(number);
                            bag.TryAdd(item);
                            Console.WriteLine($"You take the {item.Name}.");
                        }
                    }

                    void Drop(int number)
                    {
                        if (!bag.Holds(number))
                        {
                            Console.WriteLine($"Your bag has no item {number}.");
                            return;
                        }

                        Item item = bag.TakeAt(number);
                        ground.TryAdd(item);
                        Console.WriteLine($"You drop the {item.Name}.");
                    }

                    record Item(string Name, int Price, bool IsJunk)
                    {
                        public override string ToString() => $"{Name} ({Price} gold)";
                    }

                    class Inventory(string name, int slots)
                    {
                        private readonly List<Item> _items = new List<Item>(slots);

                        public string Name { get; } = name;
                        public int Slots { get; } = slots;
                        public int Count => _items.Count;
                        public bool IsFull => Count >= Slots;

                        public bool TryAdd(Item item)
                        {
                            if (IsFull)
                            {
                                return false;
                            }

                            _items.Add(item);
                            return true;
                        }

                        public void Show()
                        {
                            Console.WriteLine($"{Name} ({Count}/{Slots}):");
                            if (Count == 0)
                            {
                                Console.WriteLine("  (empty)");
                            }

                            for (int i = 0; i < Count; i++)
                            {
                                Console.WriteLine($"  {i + 1}. {_items[i]}");
                            }
                        }

                        public bool Holds(int number) => number >= 1 && number <= Count;

                        public Item TakeAt(int number)
                        {
                            Item item = _items[number - 1];
                            _items.RemoveAt(number - 1);
                            return item;
                        }

                        public int NumberOf(string itemName)
                        {
                            for (int i = 0; i < Count; i++)
                            {
                                if (string.Equals(_items[i].Name, itemName, StringComparison.OrdinalIgnoreCase))
                                {
                                    return i + 1;
                                }
                            }

                            return 0;
                        }

                        public void SortByValue() => _items.Sort(new MostValuableFirst());

                        public int SellJunk()
                        {
                            int gold = 0;
                            for (int i = Count - 1; i >= 0; i--)
                            {
                                if (_items[i].IsJunk)
                                {
                                    gold += _items[i].Price;
                                    _items.RemoveAt(i);
                                }
                            }

                            return gold;
                        }
                    }

                    class MostValuableFirst : IComparer<Item>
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

                            int byPrice = y.Price.CompareTo(x.Price);
                            if (byPrice != 0)
                            {
                                return byPrice;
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
                Id = "3.1.10.d1",
                Prompt = """
                    The player asks for items 1 and 2, meaning the first and the second, but the program takes out the torch and then stops with an ArgumentOutOfRangeException. TakeAt mixes up the player's numbers with the list's indexes. Fix it so it prints:

                    ```text
                    You take out the rope.
                    You take out the map.
                    Left: torch
                    ```
                    """,
                BrokenCode = """
                    List<string> bag = ["rope", "torch", "map"];

                    Console.WriteLine($"You take out the {TakeAt(1)}.");
                    Console.WriteLine($"You take out the {TakeAt(2)}.");
                    Console.WriteLine($"Left: {string.Join(", ", bag)}");

                    string TakeAt(int number)
                    {
                        string item = bag[number];
                        bag.RemoveAt(number);
                        return item;
                    }
                    """,
                ExpectedOutput = "You take out the rope.\nYou take out the map.\nLeft: torch",
                Hint = "Players count from 1 and lists from 0. Item number n is at index n - 1, both for reading it and for removing it.",
                Solution = """
                    List<string> bag = ["rope", "torch", "map"];

                    Console.WriteLine($"You take out the {TakeAt(1)}.");
                    Console.WriteLine($"You take out the {TakeAt(2)}.");
                    Console.WriteLine($"Left: {string.Join(", ", bag)}");

                    string TakeAt(int number)
                    {
                        string item = bag[number - 1];
                        bag.RemoveAt(number - 1);
                        return item;
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Why does Inventory keep a Slots rule of its own, instead of using its list's Capacity?",
                null,
                ["Slots is a rule of the game; Capacity is room the list grows past whenever it needs to", "Capacity can't be read from outside a list", "Capacity is always 4", "Slots makes the list quicker"],
                0,
                "A list never refuses an Add: when it's full, it grows. Only the inventory's own check can say the bag is full."),
            new QuizQuestion(
                "Why does SellJunk loop backwards?",
                null,
                ["So that removing an item only moves items the loop has already checked", "So the most valuable junk is sold first", "Because foreach can't run backwards", "So the gold is added up in order"],
                0,
                "Looping forwards, each removal would pull the next item into the place just checked, and junk could be skipped."),
            new QuizQuestion(
                "The player types drop 2. Which index does TakeAt remove?",
                null,
                ["1", "2", "3", "-1"],
                0,
                "Item numbers start at 1 and indexes at 0, so item 2 is at index 1. TakeAt does that sum in one place."),
            new QuizQuestion(
                "Why does NumberOf search item by item, instead of calling the list's IndexOf?",
                null,
                ["IndexOf compares whole items, and the player only types a name", "IndexOf is slower", "IndexOf only works on strings", "IndexOf can't search a private list"],
                0,
                "IndexOf would need an Item equal in name, price and junk. NumberOf is a linear search that looks only at the name, ignoring capitals."),
            new QuizQuestion(
                "Why does MostValuableFirst end with a comparison of names?",
                null,
                ["Sort doesn't keep level items in order, so without a tie-breaker, items with the same price could come out either way round", "Names are compared first in every comparer", "Without it, Sort stops with an exception", "It makes the sort quicker"],
                0,
                "With the names breaking ties, the same bag always sorts the same way, which is what a player expects."),
        ],
        RecapCards =
        [
            new RecapCard("3.1.10.c1", "How does the inventory turn a player's item number into a list index?", "number - 1, in one place, TakeAt, with Holds checking first that the number is from 1 to Count."),
            new RecapCard("3.1.10.c2", "Why is the bag's size a Slots property, not the list's Capacity?", "Slots is a rule of the game. Capacity is room, and a list grows past it whenever an Add needs more."),
            new RecapCard("3.1.10.c3", "How do you plan a program like the inventory?", "From the outside in: for each line of the sample run, ask which job prints it and what it needs. Build and test the smallest pieces first, and the player's commands last."),
        ],
    };
}
