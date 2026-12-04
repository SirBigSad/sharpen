namespace Sharpen.Core.Learning.Content;

/// <summary>Unit 2.15, Pattern matching mastery: every kind of pattern C# has, from type patterns to list patterns, and how to use them in real code.</summary>
internal static class Unit_2_15
{
    public static IReadOnlyList<LessonContent> Lessons { get; } =
    [
        TypePatterns(),
    ];

    private static LessonContent TypePatterns() => new()
    {
        LessonId = "2.15.1",
        Concept = """
            This unit is about **patterns**: small descriptions of a value's shape that C# can test for you. You've used a few already: constants and ranges (lesson 1.7.7), and `is Dragon dragon` and type switches (lessons 2.7.4 and 2.7.5). The unit covers every kind, starting with the one you'll use most, the **type pattern**.

            A type pattern asks "is this value of that type?", and it's written as just the type:

            ```
            if (loot is Weapon)
            ```

            Add a name, and it's a **declaration pattern**, which also hands you the value as that type:

            ```
            if (loot is Weapon weapon)
            {
                Console.WriteLine($"{weapon.Name}: {weapon.Damage} damage");
            }
            ```

            Think of sorting a fallen enemy's pack. You lift each thing out and ask what it is: a weapon goes on the rack, a potion on your belt, coins in the purse. A type pattern is that question. A declaration pattern is the question with the thing already in your hand.

            **What matches.** `value is Weapon` is true when the object's real type is `Weapon`, derives from `Weapon`, or, for an interface, implements it. It's checked while the program runs: the variable might be declared as `Item` or `object`, but it's the object that counts.

            - **null never matches a type pattern.** `null is Weapon` is false, so inside `if (loot is Weapon weapon)`, `weapon` is never null.
            - **Value types match too.** An `object` holding `25` matches `int gold`, and `gold` is a real `int`, out of its box. The type must be exact: that same `object` doesn't match `long`, even though an `int` converts to a `long`.
            - **Nullable value types** match their underlying type when they hold a value. `int? bonus = 5;` matches `bonus is int amount`; when `bonus` is null, it doesn't.
            - **Generic code can test a `T`.** In a method with a plain `T`, `item is IStackable stack` works whatever `T` is.

            **In switches.** Each arm can be a type pattern, with or without a name:

            ```
            string slot = loot switch
            {
                Weapon weapon => $"rack: {weapon.Name}",
                Potion => "belt",
                Gold gold => $"purse: {gold.Amount}",
                _ => "pack",
            };
            ```

            The arms are tried from the top, and the first match wins. So put specific types before general ones. A `Weapon` arm after an `Item` arm could never be reached: that's **CS8510** in a switch expression and **CS8120** in a switch statement.

            **`when` adds a condition.** After a pattern, `when` and any `bool` expression narrows the arm, and it can use the variable the pattern declared: `Potion potion when potion.Heal >= 50 => "save it for the boss"`. If the condition is false, the next arm is tried. It works after `case` in a switch statement, too.

            **Where the variable can be used.** A declaration pattern's variable only exists where the compiler is sure the test passed:

            - `if (loot is Weapon weapon && weapon.Damage > 10)` works: the right side of `&&` only runs when the left was true.
            - With `||` it doesn't: the right side runs when the test *failed*, so the variable might not be set. That's **CS0165**.
            - `if (loot is not Weapon weapon) return;` is a guard clause: after it, `weapon` is ready to use.
            - In a switch, each arm's variable belongs to that arm, so every arm can use the same name.

            **Errors to know:**

            - **CS8121**: An expression of type 'Potion' cannot be handled by a pattern of type 'Weapon'. The test could never pass.
            - **CS8510**: a switch expression arm can never be reached, because an earlier arm already handles everything it would.
            - **CS8120**: the same for a `case` in a switch statement.
            - **CS0165**: Use of unassigned local variable 'weapon'.
            """,
        UnderTheHood = """
            **One check, kept.** For a reference type, a type pattern compiles to the `isinst` instruction from lesson 2.7.4: it tests the object's type once, and a declaration pattern stores the result straight into its variable. There's no second cast.

            **Value types: unbox.** For `loot is int gold` with `loot` an `object`, the compiled code checks that the box holds exactly an `int`, then copies the number out of the box into `gold`. Unboxing never converts, it only copies out what's there, which is why a boxed `int` doesn't match `long`.

            **Switches become decision trees.** A switch with type patterns is compiled into type tests in order, each jumping to its arm when it passes. The compiler builds the same kind of decision tree as for constants (lesson 1.7.7), and it uses the type hierarchy to spot arms that can never be reached: if `Item` comes first, every `Weapon` has already gone that way.

            **Why null never matches.** `isinst` gives back null for a null reference, and the pattern treats that as "no match". So a declaration pattern's variable is never null, and the nullable checker (lesson 2.13.3) knows it.

            **`when` is just code.** A `when` condition is ordinary code that runs after its pattern matched. The compiler can't see inside it, so it can't use it to prove that later arms are unreachable, or that every case is handled.
            """,
        Examples =
        [
            new WorkedExample(
                "Sorting the pack",
                """
                object[] pack = [new Weapon("Ember blade", 14), new Potion("Healing draught", 30), 25, "a strange letter", new Potion("Elixir of the deep", 60)];

                foreach (object thing in pack)
                {
                    Console.WriteLine(Sort(thing));
                }

                static string Sort(object thing) => thing switch
                {
                    Weapon weapon => $"Rack: {weapon.Name} ({weapon.Damage} damage)",
                    Potion potion when potion.Heal >= 50 => $"Save for the boss: {potion.Name}",
                    Potion potion => $"Belt: {potion.Name}",
                    int gold => $"Purse: {gold} gold",
                    _ => $"Pack: {thing}",
                };

                record Weapon(string Name, int Damage);

                record Potion(string Name, int Heal);
                """,
                """
                It prints:

                ```
                Rack: Ember blade (14 damage)
                Belt: Healing draught
                Purse: 25 gold
                Pack: a strange letter
                Save for the boss: Elixir of the deep
                ```

                - Each arm is a declaration pattern: it tests the type and names the value as that type, so `weapon.Damage` needs no cast.
                - The first `Potion` arm has a `when` condition. The healing draught fails it and falls through to the next arm; the elixir passes.
                - `int gold` matches the boxed `25` and unboxes it.
                - `_` catches everything else, here a string.

                Swap the two `Potion` arms. It's CS8510: the plain `Potion` arm catches every potion, so the one with `when` can never be reached.
                """),
            new WorkedExample(
                "Where the variable can be used",
                """
                Item[] loot = [new Weapon("Rusty knife", 4), new Weapon("Ember blade", 14), new Potion("Healing draught", 30)];

                foreach (Item item in loot)
                {
                    if (item is Weapon weapon && weapon.Damage > 10)
                    {
                        Console.WriteLine($"{weapon.Name} is worth keeping.");
                    }
                }

                Console.WriteLine(Drink(loot[2]));
                Console.WriteLine(Drink(loot[0]));

                static string Drink(Item item)
                {
                    if (item is not Potion potion)
                    {
                        return $"You can't drink a {item.Name}.";
                    }

                    return $"You drink the {potion.Name} and heal {potion.Heal}.";
                }

                abstract record Item(string Name);

                record Weapon(string Name, int Damage) : Item(Name);

                record Potion(string Name, int Heal) : Item(Name);
                """,
                """
                It prints:

                ```
                Ember blade is worth keeping.
                You drink the Healing draught and heal 30.
                You can't drink a Rusty knife.
                ```

                - In `item is Weapon weapon && weapon.Damage > 10`, the right side only runs when the left matched, so `weapon` is safe to use there and inside the `if`.
                - `Drink` starts with a guard clause. If the item isn't a potion, it returns. Below that, the compiler knows the test passed, so `potion` is set and ready.

                Change `&&` to `||`. It's CS0165: on the right of `||`, the test has failed, so `weapon` was never set.
                """),
            new WorkedExample(
                "Boxes, nullables and generics",
                """
                object reward = 25;
                Console.WriteLine(reward is int);
                Console.WriteLine(reward is long);

                int? bonus = 5;
                int? none = null;
                Console.WriteLine(bonus is int amount ? $"Bonus: {amount}" : "No bonus");
                Console.WriteLine(none is int other ? $"Bonus: {other}" : "No bonus");

                Console.WriteLine(Describe(new Arrows(20)));
                Console.WriteLine(Describe(new Weapon("Ember blade", 14)));
                Console.WriteLine(Describe(7));

                static string Describe<T>(T thing) => thing is IStackable stack ? $"a stack of {stack.Count}" : $"a single {typeof(T).Name}";

                interface IStackable
                {
                    int Count { get; }
                }

                record Arrows(int Count) : IStackable;

                record Weapon(string Name, int Damage);
                """,
                """
                It prints:

                ```
                True
                False
                Bonus: 5
                No bonus
                a stack of 20
                a single Weapon
                a single Int32
                ```

                - The box holds an `int`, so `is int` is true. `is long` is false: unboxing needs the exact type.
                - `bonus` holds a value, so it matches `int amount`. `none` is null and matches nothing.
                - Inside `Describe<T>`, `thing is IStackable stack` works for any `T`. Arrows are stackable; a weapon and an `int` aren't.

                Change `none` to `int? none = 0;`. Now it prints `Bonus: 0`: zero is a value, and only null fails to match.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                object loot = 40;
                string slot = loot switch
                {
                    long big => $"long {big}",
                    int gold => $"int {gold}",
                    _ => "something else",
                };
                Console.WriteLine(slot);
                """,
                "What does this print?",
                ["int 40", "long 40", "something else", "Error CS8510"],
                0,
                "A boxed int only matches int. The long arm doesn't convert it, so it fails and the int arm matches."),
            new PredictQuestion(
                """
                static string Sort(Item item) => item switch
                {
                    Item => "pack",
                    Weapon weapon => $"rack: {weapon.Name}",
                };

                record Item(string Name);

                record Weapon(string Name, int Damage) : Item(Name);
                """,
                "What does the compiler say?",
                ["Error CS8510: every Weapon is an Item, so the second arm can never be reached", "Nothing: weapons go to the rack", "Only a warning that the arms overlap", "Error CS8121"],
                0,
                "Arms are tried from the top. The Item arm takes every weapon first, and the compiler can prove it."),
            new PredictQuestion(
                """
                Item? found = null;
                Console.WriteLine(found is Item ? "Something" : "Nothing");

                record Item(string Name);
                """,
                "What does this print?",
                ["Nothing", "Something", "Error: found might be null", "It crashes with a NullReferenceException"],
                0,
                "null never matches a type pattern, even the variable's own type."),
            new PredictQuestion(
                """
                if (item is Weapon weapon || weapon.Damage > 10)
                {
                    Console.WriteLine("Keep it.");
                }
                """,
                "What does the compiler say?",
                ["Error CS0165: on the right of ||, weapon might not be set", "Nothing: it works like &&", "Warning CS8602", "Error CS8121"],
                0,
                "The right side of || only runs when the left side was false, which is exactly when weapon wasn't set."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.15.1.e1",
                Tier = ExerciseTier.Core,
                Title = "Sort the loot",
                Prompt = """
                    `Sort` tests each type with `is` and then casts, testing twice. Rewrite it as a switch expression, `item switch`, with a declaration pattern in each arm (`Weapon weapon => ...` and so on) and `_` for everything else. It should print the same as now:

                    ```
                    Rack: Ember blade, 14 damage
                    Belt: Healing draught
                    Purse: 25 gold
                    Pack: Strange letter
                    ```
                    """,
                StarterCode = """
                    Item[] pack = [new Weapon("Ember blade", 14), new Potion("Healing draught", 30), new Gold(25), new Item("Strange letter")];
                    foreach (Item item in pack)
                    {
                        Console.WriteLine(Sort(item));
                    }

                    static string Sort(Item item)
                    {
                        if (item is Weapon)
                        {
                            return $"Rack: {((Weapon)item).Name}, {((Weapon)item).Damage} damage";
                        }

                        if (item is Potion)
                        {
                            return $"Belt: {((Potion)item).Name}";
                        }

                        if (item is Gold)
                        {
                            return $"Purse: {((Gold)item).Amount} gold";
                        }

                        return $"Pack: {item.Name}";
                    }

                    record Item(string Name);

                    record Weapon(string Name, int Damage) : Item(Name);

                    record Potion(string Name, int Heal) : Item(Name);

                    record Gold(int Amount) : Item("Gold");
                    """,
                ExpectedOutput = "Rack: Ember blade, 14 damage\nBelt: Healing draught\nPurse: 25 gold\nPack: Strange letter",
                MustContain = ["item switch", "Weapon weapon =>", "Potion potion =>", "Gold gold =>"],
                MustNotContain = ["(Weapon)", "(Potion)", "(Gold)"],
                Hint = "static string Sort(Item item) => item switch { ... };, with one arm per type and _ => $\"Pack: {item.Name}\" last.",
                Solution = """
                    Item[] pack = [new Weapon("Ember blade", 14), new Potion("Healing draught", 30), new Gold(25), new Item("Strange letter")];
                    foreach (Item item in pack)
                    {
                        Console.WriteLine(Sort(item));
                    }

                    static string Sort(Item item) => item switch
                    {
                        Weapon weapon => $"Rack: {weapon.Name}, {weapon.Damage} damage",
                        Potion potion => $"Belt: {potion.Name}",
                        Gold gold => $"Purse: {gold.Amount} gold",
                        _ => $"Pack: {item.Name}",
                    };

                    record Item(string Name);

                    record Weapon(string Name, int Damage) : Item(Name);

                    record Potion(string Name, int Heal) : Item(Name);

                    record Gold(int Amount) : Item("Gold");
                    """,
            },
            new Exercise
            {
                Id = "2.15.1.e2",
                Tier = ExerciseTier.Core,
                Title = "Only the coins",
                Prompt = "The rewards are a mix of coins, a map and a weight, and `(int)reward` crashes with an **InvalidCastException** on the map. Add up only the `int`s, using `reward is int gold` to test and unbox in one step. It should print `Gold: 65`.",
                StarterCode = """
                    object[] rewards = [25, "a map", 40, 12.5];
                    int total = 0;
                    foreach (object reward in rewards)
                    {
                        total += (int)reward;
                    }

                    Console.WriteLine($"Gold: {total}");
                    """,
                ExpectedOutput = "Gold: 65",
                MustContain = ["is int gold"],
                MustNotContain = ["(int)"],
                Hint = "Inside the loop: if (reward is int gold) { total += gold; }. The 12.5 is a double, so it doesn't match int.",
                Solution = """
                    object[] rewards = [25, "a map", 40, 12.5];
                    int total = 0;
                    foreach (object reward in rewards)
                    {
                        if (reward is int gold)
                        {
                            total += gold;
                        }
                    }

                    Console.WriteLine($"Gold: {total}");
                    """,
            },
            new Exercise
            {
                Id = "2.15.1.e3",
                Tier = ExerciseTier.Core,
                Title = "Specific first",
                Prompt = """
                    `Sort` is error **CS8510**: the `Item` arm comes first and catches everything, so the `Weapon` and `Potion` arms can never be reached. Put the specific arms first, and make the catch-all the last arm. It should print:

                    ```
                    Rack: Ember blade
                    Belt: Healing draught
                    Pack: Strange letter
                    ```
                    """,
                StarterCode = """
                    Item[] pack = [new Weapon("Ember blade", 14), new Potion("Healing draught", 30), new Item("Strange letter")];
                    foreach (Item item in pack)
                    {
                        Console.WriteLine(Sort(item));
                    }

                    static string Sort(Item item) => item switch
                    {
                        Item => $"Pack: {item.Name}",
                        Weapon weapon => $"Rack: {weapon.Name}",
                        Potion potion => $"Belt: {potion.Name}",
                    };

                    record Item(string Name);

                    record Weapon(string Name, int Damage) : Item(Name);

                    record Potion(string Name, int Heal) : Item(Name);
                    """,
                ExpectedOutput = "Rack: Ember blade\nBelt: Healing draught\nPack: Strange letter",
                MustContain = ["Weapon weapon =>", "Potion potion =>"],
                Hint = "Move the Item arm to the bottom. Arms are tried from the top, so derived types must come before their base type.",
                Solution = """
                    Item[] pack = [new Weapon("Ember blade", 14), new Potion("Healing draught", 30), new Item("Strange letter")];
                    foreach (Item item in pack)
                    {
                        Console.WriteLine(Sort(item));
                    }

                    static string Sort(Item item) => item switch
                    {
                        Weapon weapon => $"Rack: {weapon.Name}",
                        Potion potion => $"Belt: {potion.Name}",
                        _ => $"Pack: {item.Name}",
                    };

                    record Item(string Name);

                    record Weapon(string Name, int Damage) : Item(Name);

                    record Potion(string Name, int Heal) : Item(Name);
                    """,
            },
            new Exercise
            {
                Id = "2.15.1.e4",
                Tier = ExerciseTier.Core,
                Title = "Guard the door",
                Prompt = """
                    `Open` casts every item to a `Key`, so the program crashes with an **InvalidCastException** when someone tries the door with a sword. Replace the cast with a guard clause, `if (item is not Key key)`, that returns `You can't open a lock with the {name}.` for anything that isn't a key. It should print:

                    ```
                    The Iron key doesn't turn.
                    You can't open a lock with the Ember blade.
                    The Bone key opens the crypt.
                    ```
                    """,
                StarterCode = """
                    Item[] tries = [new Key("Iron key", "cellar"), new Weapon("Ember blade", 14), new Key("Bone key", "crypt")];
                    foreach (Item item in tries)
                    {
                        Console.WriteLine(Open(item, "crypt"));
                    }

                    static string Open(Item item, string door)
                    {
                        Key key = (Key)item;
                        if (key.Door != door)
                        {
                            return $"The {key.Name} doesn't turn.";
                        }

                        return $"The {key.Name} opens the {door}.";
                    }

                    record Item(string Name);

                    record Key(string Name, string Door) : Item(Name);

                    record Weapon(string Name, int Damage) : Item(Name);
                    """,
                ExpectedOutput = "The Iron key doesn't turn.\nYou can't open a lock with the Ember blade.\nThe Bone key opens the crypt.",
                MustContain = ["is not Key key"],
                MustNotContain = ["(Key)"],
                Hint = "After the guard clause returns for non-keys, key is set for the rest of the method, so the other two returns work as they are.",
                Solution = """
                    Item[] tries = [new Key("Iron key", "cellar"), new Weapon("Ember blade", 14), new Key("Bone key", "crypt")];
                    foreach (Item item in tries)
                    {
                        Console.WriteLine(Open(item, "crypt"));
                    }

                    static string Open(Item item, string door)
                    {
                        if (item is not Key key)
                        {
                            return $"You can't open a lock with the {item.Name}.";
                        }

                        if (key.Door != door)
                        {
                            return $"The {key.Name} doesn't turn.";
                        }

                        return $"The {key.Name} opens the {door}.";
                    }

                    record Item(string Name);

                    record Key(string Name, string Door) : Item(Name);

                    record Weapon(string Name, int Damage) : Item(Name);
                    """,
            },
            new Exercise
            {
                Id = "2.15.1.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Save the big potions",
                Prompt = """
                    Potions that heal 50 or more should be saved for the boss. Add an arm before the plain `Potion` arm, using `when potion.Heal >= 50`, that returns `Save for the boss:` and the potion's name. It should print:

                    ```
                    Drink now: Healing draught
                    Save for the boss: Elixir of the deep
                    Drink now: Tonic
                    Keep: Ember blade
                    ```
                    """,
                StarterCode = """
                    Item[] belt = [new Potion("Healing draught", 30), new Potion("Elixir of the deep", 60), new Potion("Tonic", 10), new Weapon("Ember blade", 14)];
                    foreach (Item item in belt)
                    {
                        Console.WriteLine(Plan(item));
                    }

                    static string Plan(Item item) => item switch
                    {
                        Potion potion => $"Drink now: {potion.Name}",
                        _ => $"Keep: {item.Name}",
                    };

                    record Item(string Name);

                    record Weapon(string Name, int Damage) : Item(Name);

                    record Potion(string Name, int Heal) : Item(Name);
                    """,
                ExpectedOutput = "Drink now: Healing draught\nSave for the boss: Elixir of the deep\nDrink now: Tonic\nKeep: Ember blade",
                MustContain = ["when potion.Heal >= 50"],
                Hint = "Potion potion when potion.Heal >= 50 => $\"Save for the boss: {potion.Name}\",. It must come first: the plain Potion arm would catch the elixir before it.",
                Solution = """
                    Item[] belt = [new Potion("Healing draught", 30), new Potion("Elixir of the deep", 60), new Potion("Tonic", 10), new Weapon("Ember blade", 14)];
                    foreach (Item item in belt)
                    {
                        Console.WriteLine(Plan(item));
                    }

                    static string Plan(Item item) => item switch
                    {
                        Potion potion when potion.Heal >= 50 => $"Save for the boss: {potion.Name}",
                        Potion potion => $"Drink now: {potion.Name}",
                        _ => $"Keep: {item.Name}",
                    };

                    record Item(string Name);

                    record Weapon(string Name, int Damage) : Item(Name);

                    record Potion(string Name, int Heal) : Item(Name);
                    """,
            },
            new Exercise
            {
                Id = "2.15.1.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Count every unit",
                Prompt = """
                    Write `static int Units<T>(T[] items)`. Anything stackable counts as its `Count`, and anything else counts as 1. Use `item is IStackable stack` to tell them apart: it works on a `T` whatever `T` is. It should print:

                    ```
                    Units in the pack: 34
                    Units in the quiver: 45
                    ```
                    """,
                StarterCode = """
                    Item[] pack = [new Arrows(20), new Weapon("Ember blade", 14), new Arrows(12), new Potion("Tonic", 10)];
                    Arrows[] quiver = [new Arrows(25), new Arrows(20)];
                    Console.WriteLine($"Units in the pack: {Units(pack)}");
                    Console.WriteLine($"Units in the quiver: {Units(quiver)}");

                    interface IStackable
                    {
                        int Count { get; }
                    }

                    record Item(string Name);

                    record Arrows(int Count) : Item("Arrows"), IStackable;

                    record Weapon(string Name, int Damage) : Item(Name);

                    record Potion(string Name, int Heal) : Item(Name);
                    """,
                ExpectedOutput = "Units in the pack: 34\nUnits in the quiver: 45",
                MustContain = ["is IStackable stack"],
                Hint = "Loop over T item in items, and add item is IStackable stack ? stack.Count : 1 to a total.",
                Solution = """
                    Item[] pack = [new Arrows(20), new Weapon("Ember blade", 14), new Arrows(12), new Potion("Tonic", 10)];
                    Arrows[] quiver = [new Arrows(25), new Arrows(20)];
                    Console.WriteLine($"Units in the pack: {Units(pack)}");
                    Console.WriteLine($"Units in the quiver: {Units(quiver)}");

                    static int Units<T>(T[] items)
                    {
                        int total = 0;
                        foreach (T item in items)
                        {
                            total += item is IStackable stack ? stack.Count : 1;
                        }

                        return total;
                    }

                    interface IStackable
                    {
                        int Count { get; }
                    }

                    record Item(string Name);

                    record Arrows(int Count) : Item("Arrows"), IStackable;

                    record Weapon(string Name, int Damage) : Item(Name);

                    record Potion(string Name, int Heal) : Item(Name);
                    """,
            },
            new Exercise
            {
                Id = "2.15.1.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Bonus or nothing",
                Prompt = "Some quests give a bonus and some don't, so the bonuses are `int?`s. `bonus.Value` crashes with an **InvalidOperationException** on the null one. Add up only the bonuses that have a value, with `bonus is int amount`. It should print `Total bonus: 17`.",
                StarterCode = """
                    int?[] bonuses = [5, null, 12];
                    int total = 0;
                    foreach (int? bonus in bonuses)
                    {
                        total += bonus.Value;
                    }

                    Console.WriteLine($"Total bonus: {total}");
                    """,
                ExpectedOutput = "Total bonus: 17",
                MustContain = ["is int amount"],
                MustNotContain = [".Value"],
                Hint = "A nullable value type matches its underlying type only when it holds a value, and the pattern gives you that value as a plain int.",
                Solution = """
                    int?[] bonuses = [5, null, 12];
                    int total = 0;
                    foreach (int? bonus in bonuses)
                    {
                        if (bonus is int amount)
                        {
                            total += amount;
                        }
                    }

                    Console.WriteLine($"Total bonus: {total}");
                    """,
            },
            new Exercise
            {
                Id = "2.15.1.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The combat round",
                Prompt = """
                    Write `static void Fight(Move[] turns)`. You start with 60 health and the wolf with 40. Handle each move with a `switch` statement on its type:

                    - a `Strike` whose damage is at least the wolf's health: print `Your {weapon} finds the wolf's throat: {damage} damage.` and then `The wolf falls.`, and stop the fight;
                    - any other `Strike`: take the damage off the wolf's health and print `Your {weapon} bites: {damage} damage. The wolf has {left} health left.`;
                    - a `Drink`: heal by its amount, never above 100, and print `You drink the {potion}: {health} health.`;
                    - a `Guard`: print `You raise your shield.`;
                    - a `Flee`: print `You flee into the trees.` and stop the fight.

                    It should print:

                    ```
                    Your axe bites: 14 damage. The wolf has 26 health left.
                    You raise your shield.
                    You drink the Healing draught: 90 health.
                    Your axe finds the wolf's throat: 30 damage.
                    The wolf falls.
                    -- Round two --
                    Your spear bites: 9 damage. The wolf has 31 health left.
                    You flee into the trees.
                    ```
                    """,
                StarterCode = """
                    Fight([new Strike("axe", 14), new Guard(), new Drink("Healing draught", 30), new Strike("axe", 30), new Strike("axe", 9)]);
                    Console.WriteLine("-- Round two --");
                    Fight([new Strike("spear", 9), new Flee(), new Strike("spear", 9)]);

                    static void Fight(Move[] turns)
                    {
                        int health = 60;
                        int wolf = 40;
                        foreach (Move move in turns)
                        {
                        }
                    }

                    abstract record Move;

                    record Strike(string Weapon, int Damage) : Move;

                    record Drink(string Potion, int Heal) : Move;

                    record Guard : Move;

                    record Flee : Move;
                    """,
                ExpectedOutput = "Your axe bites: 14 damage. The wolf has 26 health left.\nYou raise your shield.\nYou drink the Healing draught: 90 health.\nYour axe finds the wolf's throat: 30 damage.\nThe wolf falls.\n-- Round two --\nYour spear bites: 9 damage. The wolf has 31 health left.\nYou flee into the trees.",
                MustContain = ["switch (move)", "case Strike", " when "],
                Hint = "Inside the loop, switch (move) with case Strike strike when strike.Damage >= wolf: first, then case Strike strike:, case Drink drink:, case Guard: and case Flee:. To stop the whole fight from inside the switch, return from the method; to finish one case and go on to the next move, break.",
                Solution = """
                    Fight([new Strike("axe", 14), new Guard(), new Drink("Healing draught", 30), new Strike("axe", 30), new Strike("axe", 9)]);
                    Console.WriteLine("-- Round two --");
                    Fight([new Strike("spear", 9), new Flee(), new Strike("spear", 9)]);

                    static void Fight(Move[] turns)
                    {
                        int health = 60;
                        int wolf = 40;
                        foreach (Move move in turns)
                        {
                            switch (move)
                            {
                                case Strike strike when strike.Damage >= wolf:
                                    Console.WriteLine($"Your {strike.Weapon} finds the wolf's throat: {strike.Damage} damage.");
                                    Console.WriteLine("The wolf falls.");
                                    return;
                                case Strike strike:
                                    wolf -= strike.Damage;
                                    Console.WriteLine($"Your {strike.Weapon} bites: {strike.Damage} damage. The wolf has {wolf} health left.");
                                    break;
                                case Drink drink:
                                    health = Math.Min(health + drink.Heal, 100);
                                    Console.WriteLine($"You drink the {drink.Potion}: {health} health.");
                                    break;
                                case Guard:
                                    Console.WriteLine("You raise your shield.");
                                    break;
                                case Flee:
                                    Console.WriteLine("You flee into the trees.");
                                    return;
                            }
                        }
                    }

                    abstract record Move;

                    record Strike(string Weapon, int Damage) : Move;

                    record Drink(string Potion, int Heal) : Move;

                    record Guard : Move;

                    record Flee : Move;
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.15.1.d1",
                Prompt = "Only weapons with more than 10 damage are worth keeping, so this should print `Ember blade is worth keeping.`. The compiler says **CS0165**: Use of unassigned local variable 'weapon'.",
                BrokenCode = """
                    Item[] loot = [new Weapon("Rusty knife", 4), new Weapon("Ember blade", 14), new Potion("Tonic", 10)];
                    foreach (Item item in loot)
                    {
                        if (item is Weapon weapon || weapon.Damage > 10)
                        {
                            Console.WriteLine($"{weapon.Name} is worth keeping.");
                        }
                    }

                    record Item(string Name);

                    record Weapon(string Name, int Damage) : Item(Name);

                    record Potion(string Name, int Heal) : Item(Name);
                    """,
                ExpectedOutput = "Ember blade is worth keeping.",
                Hint = "The item must be a weapon *and* hit hard. With ||, the right side runs exactly when the item isn't a weapon.",
                Solution = """
                    Item[] loot = [new Weapon("Rusty knife", 4), new Weapon("Ember blade", 14), new Potion("Tonic", 10)];
                    foreach (Item item in loot)
                    {
                        if (item is Weapon weapon && weapon.Damage > 10)
                        {
                            Console.WriteLine($"{weapon.Name} is worth keeping.");
                        }
                    }

                    record Item(string Name);

                    record Weapon(string Name, int Damage) : Item(Name);

                    record Potion(string Name, int Heal) : Item(Name);
                    """,
            },
            new DebugDrill
            {
                Id = "2.15.1.d2",
                Prompt = "Weapons go on the rack and everything else in the pack, so this should print `Rack: Ember blade` and `Pack: Tonic`. The compiler says **CS8120**: the `case Weapon weapon` can never be reached.",
                BrokenCode = """
                    Item[] loot = [new Weapon("Ember blade", 14), new Potion("Tonic", 10)];
                    foreach (Item item in loot)
                    {
                        switch (item)
                        {
                            case Item:
                                Console.WriteLine($"Pack: {item.Name}");
                                break;
                            case Weapon weapon:
                                Console.WriteLine($"Rack: {weapon.Name}");
                                break;
                        }
                    }

                    record Item(string Name);

                    record Weapon(string Name, int Damage) : Item(Name);

                    record Potion(string Name, int Heal) : Item(Name);
                    """,
                ExpectedOutput = "Rack: Ember blade\nPack: Tonic",
                Hint = "Every weapon is an item, and cases are tried from the top. Put the weapon case first, and use default: for everything else.",
                Solution = """
                    Item[] loot = [new Weapon("Ember blade", 14), new Potion("Tonic", 10)];
                    foreach (Item item in loot)
                    {
                        switch (item)
                        {
                            case Weapon weapon:
                                Console.WriteLine($"Rack: {weapon.Name}");
                                break;
                            default:
                                Console.WriteLine($"Pack: {item.Name}");
                                break;
                        }
                    }

                    record Item(string Name);

                    record Weapon(string Name, int Damage) : Item(Name);

                    record Potion(string Name, int Heal) : Item(Name);
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What's the difference between `item is Weapon` and `item is Weapon weapon`?",
                null,
                ["The second also gives you the item as a Weapon, in a new variable", "The second only matches the exact type, not derived ones", "The first also matches null", "There's no difference"],
                0,
                "Both test the same way. The declaration pattern also stores the result, so you can use weapon's members with no cast."),
            new QuizQuestion(
                "`object loot = 25;`. Which of these is true?",
                null,
                ["loot is int", "loot is long", "loot is double", "loot is string"],
                0,
                "The box holds an int, and unboxing needs the exact type, so long and double don't match."),
            new QuizQuestion(
                "In a switch expression, why must a `Weapon` arm come before an `Item` arm?",
                null,
                ["The first matching arm wins, and the Item arm would take every weapon (CS8510 otherwise)", "Arms must be in alphabetical order", "Derived types must always come last", "It doesn't matter"],
                0,
                "Arms are tried from the top, and the compiler reports any arm that earlier ones always beat."),
            new QuizQuestion(
                "When does the arm `Potion potion when potion.Heal >= 50 => ...` run?",
                null,
                ["When the item is a Potion and its Heal is at least 50", "For every potion", "For anything with Heal of 50 or more", "Never: when isn't allowed in switch expressions"],
                0,
                "The pattern must match first, and then the when condition must be true. Otherwise the next arm is tried."),
            new QuizQuestion(
                "Can `weapon` be used after `if (item is not Weapon weapon) return;`?",
                null,
                ["Yes: the code only gets there when the test passed", "No: it only exists inside the if", "Only with a cast", "Only if item isn't null"],
                0,
                "This is the guard clause. Below it, the compiler knows weapon was set."),
        ],
        RecapCards =
        [
            new RecapCard("2.15.1.c1", "Type pattern or declaration pattern?", "item is Weapon only tests the type. item is Weapon weapon tests it and gives you a Weapon variable to use."),
            new RecapCard("2.15.1.c2", "Does null ever match a type pattern?", "No. That's why a declaration pattern's variable is never null."),
            new RecapCard("2.15.1.c3", "What order should type arms go in?", "Most specific first: derived types before their base type, or the compiler reports the later arm as unreachable."),
            new RecapCard("2.15.1.c4", "What does when add to a switch arm?", "A bool condition, checked after the pattern matches, which can use the pattern's variable. If it's false, the next arm is tried."),
        ],
    };
}
