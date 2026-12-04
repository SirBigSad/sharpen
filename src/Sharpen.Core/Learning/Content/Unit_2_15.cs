namespace Sharpen.Core.Learning.Content;

/// <summary>Unit 2.15, Pattern matching mastery: every kind of pattern C# has, from type patterns to list patterns, and how to use them in real code.</summary>
internal static class Unit_2_15
{
    public static IReadOnlyList<LessonContent> Lessons { get; } =
    [
        TypePatterns(),
        ConstantAndRelationalPatterns(),
        AndOrNot(),
        PropertyPatterns(),
        ExtendedPropertyPatterns(),
        PositionalPatterns(),
        ListPatterns(),
        VarAndDiscardPatterns(),
        Exhaustiveness(),
    ];

    private static LessonContent TypePatterns() => new()
    {
        LessonId = "2.15.1",
        Concept = """
            This unit is about **patterns**: small descriptions of a value's shape that C# can test for you. You've used a few already: constants and ranges (lesson 1.12.3), and `is Dragon dragon` and type switches (lessons 2.7.4 and 2.7.5). The unit covers every kind, starting with the one you'll use most, the **type pattern**.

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

            **Switches become decision trees.** A switch with type patterns is compiled into type tests in order, each jumping to its arm when it passes. The compiler builds the same kind of decision tree as for constants (lesson 1.12.3), and it uses the type hierarchy to spot arms that can never be reached: if `Item` comes first, every `Weapon` has already gone that way.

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

    private static LessonContent ConstantAndRelationalPatterns() => new()
    {
        LessonId = "2.15.2",
        Concept = """
            Lesson 1.12.3 gave you two kinds of pattern: `level is 60` and `health is < 25`. They're **constant patterns** and **relational patterns**, and they're the building blocks of almost every other pattern in this unit. This lesson looks at them properly: what can go in them, how they treat each type, and where they catch people out.

            Think of the gate into a walled town. The watch asks for the password, and only the exact word works: "Ember" gets you in, "ember" doesn't. That's a constant pattern. Then there's the sign by the gate, "Travellers of level 10 or above only". That's a relational pattern: not one value, but a whole range.

            **Constant patterns** match one exact value. The constant can be:

            - a number, such as `0` or `2.5`
            - a char, such as `'q'`
            - a string, such as `"north"`
            - `true` or `false`
            - an enum member, such as `HeroClass.Ranger`
            - `null`
            - the name of a `const`, such as `LevelCap`

            **Exact means exact.**

            - **Strings match letter for letter, case for case.** `"North"` doesn't match `"north"`. When case shouldn't matter, change the input's case first, with `ToLowerInvariant()` (lesson 1.11.10), and write the constants in lower case.
            - **Against `object`, the type must match too.** An `object` holding the int `25` matches `25`. One holding `25L`, a long, doesn't, and neither does the string `"25"`.
            - **A constant pattern never crashes on null.** `name is "Ayla"` is simply false when `name` is null. Only `null` matches null.

            **Relational patterns** use `<`, `<=`, `>` or `>=` with a constant: `health is <= 0`, `key is >= 'a'`, `rarity is >= Rarity.Rare`. They work on numbers, chars and enums. An enum compares by its numbers, so with the default numbering (lesson 1.16.1), members declared later count as bigger.

            - **Not strings.** `name is < "M"` doesn't compile.
            - **Null never matches.** With `int? bonus = null;`, both `bonus is > 0` and `bonus is <= 0` are false.
            - **NaN never matches either.** NaN, "not a number" (lesson 1.10.5), fails every comparison, so no relational pattern matches it. A constant pattern can, though: `chance is double.NaN` is true for NaN.

            **Constants only.** Every value in a pattern has to be known when the program compiles. A `const` works: `const int LowHealth = 25;` and then `health is < LowHealth`. An ordinary variable doesn't. When the limit really does change while the program runs, compare normally (`health < lowHealth`), or put the comparison in a `when`.

            **In switches**, arms are tried from the top, so order ranges so that no arm hides a later one. The compiler checks your work: it reports arms that can never be reached, and inputs that no arm handles. For doubles, that includes NaN: arms for `< 0.5` and `>= 0.5` leave NaN out, so you need a `double.NaN` arm or a `_`.

            **Errors to know:**

            - **CS8781**: Relational patterns may not be used for a value of type 'string'.
            - **CS8510** in a switch expression, **CS8120** in a switch statement: an arm that earlier arms already cover.
            - **CS8509**, a warning: some inputs have no arm. If one turns up, it's a SwitchExpressionException.
            - An ordinary variable inside a pattern: the compiler expects a constant value.
            """,
        UnderTheHood = """
            **Constant patterns are comparisons.** For whole numbers, chars and enums, `level is 60` compiles to the same `==` you'd write by hand. For strings, it's an ordinal comparison, character by character, so case counts. And `x is null` is always a plain null check: unlike `== null`, it never calls an `==` a type wrote for itself (lesson 2.10.4).

            **Against object, it's Equals.** When the input is an `object`, the compiler can't compare numbers directly, because it doesn't know what's in the box. So `reward is 25` checks that the box holds an `int` and that it equals 25. A boxed `long` fails the first check, just as it would in `25.Equals(reward)`.

            **Relational patterns are comparisons too.** `health is < 25` is `health < 25`, with `health` read once. On an `int?`, the compiler checks for a value first, which is why null never matches.

            **Why NaN is special.** By the IEEE 754 rules for floating-point numbers, NaN isn't less than, greater than or even equal to anything, itself included: `double.NaN == double.NaN` is false. Pattern matching makes an exception for the constant pattern: `chance is double.NaN` tests whether `chance` is NaN, like `double.IsNaN(chance)`. That's what lets the compiler treat NaN as one more value a switch must cover. A relational pattern against NaN, such as `chance is < double.NaN`, is error **CS8782**, because it could never match.

            **Planned in advance.** Because every value is a constant, the compiler plans the whole switch before the program runs. For many constant arms on whole numbers it can even use a **jump table**, which goes straight to the right arm instead of testing them one by one. The same planning lets it prove that an arm can't be reached, or that some inputs have no arm.
            """,
        Examples =
        [
            new WorkedExample(
                "Commands, letter for letter",
                """
                string[] commands = ["north", "attack", "North", "rest", "dance"];
                foreach (string command in commands)
                {
                    Console.WriteLine(Respond(command));
                }

                static string Respond(string command) => command switch
                {
                    "north" or "south" or "east" or "west" => $"You walk {command}.",
                    "attack" => "You draw your blade.",
                    "rest" => "You sit by the fire.",
                    _ => $"You don't know how to {command}.",
                };
                """,
                """
                It prints:

                ```
                You walk north.
                You draw your blade.
                You don't know how to North.
                You sit by the fire.
                You don't know how to dance.
                ```

                - Each arm starts with string constants. The first joins four of them with `or`, as in lesson 1.12.3.
                - `"North"` has a capital letter, so it matches none of the constants and falls through to `_`.
                - A typed command game has to expect that. The usual cure is to lower the case of the input once, before the switch.

                Change `command switch` to `command.ToLowerInvariant() switch`. Now `North` walks too, and prints `You walk North.`, because the message still uses the original `command`.
                """),
            new WorkedExample(
                "Constants with names, and enums in order",
                """
                const int LevelCap = 60;

                int[] levels = [1, 45, 60, 61];
                foreach (int level in levels)
                {
                    string progress = level switch
                    {
                        < 1 => "not a real level",
                        < LevelCap => $"{LevelCap - level} levels to go",
                        LevelCap => "at the cap",
                        _ => "past the cap",
                    };
                    Console.WriteLine($"Level {level}: {progress}");
                }

                Rarity[] drops = [Rarity.Common, Rarity.Rare, Rarity.Epic];
                foreach (Rarity drop in drops)
                {
                    string line = drop is >= Rarity.Rare ? "gets a flavour line" : "plain";
                    Console.WriteLine($"{drop}: {line}");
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
                Level 1: 59 levels to go
                Level 45: 15 levels to go
                Level 60: at the cap
                Level 61: past the cap
                Common: plain
                Rare: gets a flavour line
                Epic: gets a flavour line
                ```

                - `LevelCap` is a `const`, so it can go in a pattern, both in a relational one, `< LevelCap`, and as a constant pattern on its own.
                - `drop is >= Rarity.Rare` compares the enum's numbers: Common is 0 and Rare is 2, so Rare, Epic and Legendary all match. One pattern replaces three `==` tests, and it stays right if you add a member at the end.

                Delete `const` from the first line. Now `LevelCap` is an ordinary variable, and both patterns that use it stop compiling: the compiler expects a constant value.
                """),
            new WorkedExample(
                "Exact types, and NaN",
                """
                object[] rewards = [25, 25L, "25", 25.0];
                foreach (object reward in rewards)
                {
                    string verdict = reward is 25 ? "matches 25" : "no match";
                    Console.WriteLine($"{reward} ({reward.GetType().Name}): {verdict}");
                }

                double[] chances = [0.05, 0.5, 0.9, double.NaN];
                foreach (double chance in chances)
                {
                    string odds = chance switch
                    {
                        < 0.1 => "rare",
                        < 0.6 => "even",
                        >= 0.6 => "likely",
                        double.NaN => "not a number",
                    };
                    Console.WriteLine($"{chance}: {odds}");
                }
                """,
                """
                It prints:

                ```
                25 (Int32): matches 25
                25 (Int64): no match
                25 (String): no match
                25 (Double): no match
                0.05: rare
                0.5: even
                0.9: likely
                NaN: not a number
                ```

                - All four rewards print as `25`, but only the boxed `int` matches the constant `25`. Against `object`, the type has to match as well as the value.
                - The three relational arms cover every number, from minus infinity to plus infinity. NaN fails all three comparisons, so it needs its own arm, and `double.NaN` as a constant pattern does match it.
                - With that arm, every double is covered, so the switch needs no `_`.

                Delete the `double.NaN` arm. The compiler warns with CS8509, and when the loop reaches NaN, the program crashes with a SwitchExpressionException.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                object gold = 10L;
                Console.WriteLine(gold is 10 ? "ten" : "not ten");
                """,
                "What does this print?",
                ["not ten", "ten", "Error: gold is an object, so it can't be compared with 10", "It crashes with an InvalidCastException"],
                0,
                "The box holds a long. Against object, a constant pattern needs the same type as well as the same value, and 10 is an int."),
            new PredictQuestion(
                """
                string answer = "Yes";
                Console.WriteLine(answer switch
                {
                    "yes" or "y" => "Agreed.",
                    _ => "Refused.",
                });
                """,
                "What does this print?",
                ["Refused.", "Agreed.", "Warning CS8509, then a SwitchExpressionException", "Agreed. and then Refused."],
                0,
                "String constants match case for case. \"Yes\" isn't \"yes\", so the _ arm wins."),
            new PredictQuestion(
                """
                int? bonus = null;
                Console.WriteLine(bonus is < 5);
                Console.WriteLine(bonus is >= 5);
                """,
                "What does this print?",
                ["False, then False", "True, then False, because null counts as 0", "It crashes with an InvalidOperationException", "It doesn't compile: relational patterns don't work on int?"],
                0,
                "A relational pattern only matches a value. null isn't less than 5 or at least 5: it isn't a number at all."),
            new PredictQuestion(
                """
                string name = "Bram";
                Console.WriteLine(name is >= "A" and <= "M" ? "First half" : "Second half");
                """,
                "What does the compiler say?",
                ["Error CS8781: relational patterns may not be used for a string", "Nothing: it prints First half", "Nothing: it prints Second half", "Only a warning, then it prints Second half"],
                0,
                "Relational patterns work on numbers, chars and enums. To order strings, use string.Compare (lesson 1.9.7)."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.15.2.e1",
                Tier = ExerciseTier.Core,
                Title = "Commands by name",
                Prompt = """
                    `Respond` tests each command with `==` in a chain of `if`s. Rewrite it as a switch expression, `command switch`, with constant patterns: `"north" or "south" or "east" or "west"` walks, `"rest"` rests, and `_` handles anything else. It should print the same as now:

                    ```
                    You walk north.
                    You sit by the fire.
                    You walk west.
                    You don't know how to dance.
                    ```
                    """,
                StarterCode = """
                    string[] commands = ["north", "rest", "west", "dance"];
                    foreach (string command in commands)
                    {
                        Console.WriteLine(Respond(command));
                    }

                    static string Respond(string command)
                    {
                        if (command == "north" || command == "south" || command == "east" || command == "west")
                        {
                            return $"You walk {command}.";
                        }

                        if (command == "rest")
                        {
                            return "You sit by the fire.";
                        }

                        return $"You don't know how to {command}.";
                    }
                    """,
                ExpectedOutput = "You walk north.\nYou sit by the fire.\nYou walk west.\nYou don't know how to dance.",
                MustContain = ["command switch", "\"rest\" =>"],
                MustNotContain = ["=="],
                Hint = "static string Respond(string command) => command switch { ... };, with three arms. The first arm's pattern is the four directions joined with or.",
                Solution = """
                    string[] commands = ["north", "rest", "west", "dance"];
                    foreach (string command in commands)
                    {
                        Console.WriteLine(Respond(command));
                    }

                    static string Respond(string command) => command switch
                    {
                        "north" or "south" or "east" or "west" => $"You walk {command}.",
                        "rest" => "You sit by the fire.",
                        _ => $"You don't know how to {command}.",
                    };
                    """,
            },
            new Exercise
            {
                Id = "2.15.2.e2",
                Tier = ExerciseTier.Core,
                Title = "Rare and better",
                Prompt = """
                    Items of rarity Rare or better get a flavour line, but the test forgot Legendary, so the crown prints without one. Replace the whole condition with one relational pattern, `item.Rarity is >= Rarity.Rare`. It should print:

                    ```
                    Rusty knife
                    Ember blade: Still warm from the forge.
                    Crown of the Ash King: It remembers every head that wore it.
                    Tonic
                    ```
                    """,
                StarterCode = """
                    Item[] loot =
                    [
                        new Item("Rusty knife", Rarity.Common, ""),
                        new Item("Ember blade", Rarity.Rare, "Still warm from the forge."),
                        new Item("Crown of the Ash King", Rarity.Legendary, "It remembers every head that wore it."),
                        new Item("Tonic", Rarity.Uncommon, ""),
                    ];

                    foreach (Item item in loot)
                    {
                        if (item.Rarity == Rarity.Rare || item.Rarity == Rarity.Epic)
                        {
                            Console.WriteLine($"{item.Name}: {item.Flavour}");
                        }
                        else
                        {
                            Console.WriteLine(item.Name);
                        }
                    }

                    record Item(string Name, Rarity Rarity, string Flavour);

                    enum Rarity
                    {
                        Common,
                        Uncommon,
                        Rare,
                        Epic,
                        Legendary,
                    }
                    """,
                ExpectedOutput = "Rusty knife\nEmber blade: Still warm from the forge.\nCrown of the Ash King: It remembers every head that wore it.\nTonic",
                MustContain = ["is >= Rarity.Rare"],
                MustNotContain = ["||"],
                Hint = "Enum members compare by their numbers, in the order they're declared. Everything from Rare onwards is >= Rarity.Rare.",
                Solution = """
                    Item[] loot =
                    [
                        new Item("Rusty knife", Rarity.Common, ""),
                        new Item("Ember blade", Rarity.Rare, "Still warm from the forge."),
                        new Item("Crown of the Ash King", Rarity.Legendary, "It remembers every head that wore it."),
                        new Item("Tonic", Rarity.Uncommon, ""),
                    ];

                    foreach (Item item in loot)
                    {
                        if (item.Rarity is >= Rarity.Rare)
                        {
                            Console.WriteLine($"{item.Name}: {item.Flavour}");
                        }
                        else
                        {
                            Console.WriteLine(item.Name);
                        }
                    }

                    record Item(string Name, Rarity Rarity, string Flavour);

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
                Id = "2.15.2.e3",
                Tier = ExerciseTier.Core,
                Title = "A limit with a name",
                Prompt = """
                    This doesn't compile: a pattern needs constants, and `lowHealth` is an ordinary variable. Make it a constant, `const int LowHealth = 25;`, and use that in the pattern. It should print:

                    ```
                    Ayla: fine
                    Bram: in danger
                    Corin: fine
                    ```
                    """,
                StarterCode = """
                    int lowHealth = 25;
                    (string Name, int Health)[] party = [("Ayla", 80), ("Bram", 12), ("Corin", 25)];
                    foreach (var (name, health) in party)
                    {
                        string state = health is < lowHealth ? "in danger" : "fine";
                        Console.WriteLine($"{name}: {state}");
                    }
                    """,
                ExpectedOutput = "Ayla: fine\nBram: in danger\nCorin: fine",
                MustContain = ["const int LowHealth = 25;", "is < LowHealth"],
                Hint = "Constants are named in PascalCase (lesson 1.10.9). Corin has exactly 25, which isn't below 25.",
                Solution = """
                    const int LowHealth = 25;
                    (string Name, int Health)[] party = [("Ayla", 80), ("Bram", 12), ("Corin", 25)];
                    foreach (var (name, health) in party)
                    {
                        string state = health is < LowHealth ? "in danger" : "fine";
                        Console.WriteLine($"{name}: {state}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.15.2.e4",
                Tier = ExerciseTier.Core,
                Title = "Warded or not",
                Prompt = "Some foes carry a ward against fire and some don't, so the wards are `int?`s. `ward.Value` crashes with an **InvalidOperationException** on a null. A relational pattern doesn't, because null never matches it. Count the wards above 10 with `ward is > 10`. It should print `Heavily warded: 2`.",
                StarterCode = """
                    int?[] wards = [5, null, 12, 40, null, 10];
                    int heavy = 0;
                    foreach (int? ward in wards)
                    {
                        if (ward.Value > 10)
                        {
                            heavy++;
                        }
                    }

                    Console.WriteLine($"Heavily warded: {heavy}");
                    """,
                ExpectedOutput = "Heavily warded: 2",
                MustContain = ["is > 10"],
                MustNotContain = [".Value"],
                Hint = "if (ward is > 10). It's false for the nulls and for 10 itself, and true for 12 and 40.",
                Solution = """
                    int?[] wards = [5, null, 12, 40, null, 10];
                    int heavy = 0;
                    foreach (int? ward in wards)
                    {
                        if (ward is > 10)
                        {
                            heavy++;
                        }
                    }

                    Console.WriteLine($"Heavily warded: {heavy}");
                    """,
            },
            new Exercise
            {
                Id = "2.15.2.e5",
                Tier = ExerciseTier.Stretch,
                Title = "The hotbar",
                Prompt = """
                    Write `Key` as a switch expression on `key`. The keys `'1'` to `'6'` use that ability slot, `Ability {key}`, with a relational range, `>= '1' and <= '6'`. `'q'` is `Quaff a potion`, `'m'` is `Open the map`, and anything else is `Nothing bound to {key}`. It should print:

                    ```
                    Ability 3
                    Quaff a potion
                    Nothing bound to 9
                    Open the map
                    Nothing bound to x
                    ```
                    """,
                StarterCode = """
                    char[] presses = ['3', 'q', '9', 'm', 'x'];
                    foreach (char key in presses)
                    {
                        Console.WriteLine(Key(key));
                    }

                    static string Key(char key) => $"Nothing bound to {key}";
                    """,
                ExpectedOutput = "Ability 3\nQuaff a potion\nNothing bound to 9\nOpen the map\nNothing bound to x",
                MustContain = ["key switch", ">= '1' and <= '6'"],
                Hint = "Chars compare by their codes, and '1' to '9' come in order, so >= '1' and <= '6' takes exactly six keys. Four arms, with _ last.",
                Solution = """
                    char[] presses = ['3', 'q', '9', 'm', 'x'];
                    foreach (char key in presses)
                    {
                        Console.WriteLine(Key(key));
                    }

                    static string Key(char key) => key switch
                    {
                        >= '1' and <= '6' => $"Ability {key}",
                        'q' => "Quaff a potion",
                        'm' => "Open the map",
                        _ => $"Nothing bound to {key}",
                    };
                    """,
            },
            new Exercise
            {
                Id = "2.15.2.e6",
                Tier = ExerciseTier.Stretch,
                Title = "How hard it hit",
                Prompt = """
                    `Severity` describes a hit by the share of your health it took. It has no arm for NaN, so the compiler warns with CS8509, and the last reading, `0.0 / 0`, crashes with a **SwitchExpressionException**. Add an arm with the constant pattern `double.NaN` that returns `no reading`. Don't add a `_` arm: once NaN is covered, every double has an arm. It should print:

                    ```
                    0.08: a scratch
                    0.15: a heavy blow
                    0.3: a crushing blow
                    0.45: a deadly blow
                    NaN: no reading
                    ```
                    """,
                StarterCode = """
                    double[] shares = [0.08, 0.15, 0.3, 0.45, 0.0 / 0];
                    foreach (double share in shares)
                    {
                        Console.WriteLine($"{share}: {Severity(share)}");
                    }

                    static string Severity(double share) => share switch
                    {
                        < 0.1 => "a scratch",
                        < 0.2 => "a heavy blow",
                        < 0.4 => "a crushing blow",
                        >= 0.4 => "a deadly blow",
                    };
                    """,
                ExpectedOutput = "0.08: a scratch\n0.15: a heavy blow\n0.3: a crushing blow\n0.45: a deadly blow\nNaN: no reading",
                MustContain = ["double.NaN =>"],
                MustNotContain = ["_ =>"],
                Hint = "NaN fails every comparison, so none of the four arms takes it. The constant pattern double.NaN does match it.",
                Solution = """
                    double[] shares = [0.08, 0.15, 0.3, 0.45, 0.0 / 0];
                    foreach (double share in shares)
                    {
                        Console.WriteLine($"{share}: {Severity(share)}");
                    }

                    static string Severity(double share) => share switch
                    {
                        < 0.1 => "a scratch",
                        < 0.2 => "a heavy blow",
                        < 0.4 => "a crushing blow",
                        >= 0.4 => "a deadly blow",
                        double.NaN => "no reading",
                    };
                    """,
            },
            new Exercise
            {
                Id = "2.15.2.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Full stacks",
                Prompt = """
                    Arrows stack up to `Limits.MaxStack`. Write `Describe` as a switch expression that uses that constant in its patterns, not the number 20: below 0 is `impossible`, `0` is `empty`, `Limits.MaxStack` is `full`, more than that is `overfull`, and anything else is `{count} of {Limits.MaxStack}`. It should print:

                    ```
                    0: empty
                    7: 7 of 20
                    20: full
                    25: overfull
                    -1: impossible
                    ```
                    """,
                StarterCode = """
                    int[] counts = [0, 7, 20, 25, -1];
                    foreach (int count in counts)
                    {
                        Console.WriteLine($"{count}: {Describe(count)}");
                    }

                    static string Describe(int count) => $"{count} of {Limits.MaxStack}";

                    static class Limits
                    {
                        public const int MaxStack = 20;
                    }
                    """,
                ExpectedOutput = "0: empty\n7: 7 of 20\n20: full\n25: overfull\n-1: impossible",
                MustContain = ["count switch", "Limits.MaxStack =>", "> Limits.MaxStack =>"],
                MustNotContain = ["20 =>"],
                Hint = "A const field can be used in a pattern by its full name: Limits.MaxStack as a constant pattern, and > Limits.MaxStack as a relational one. Put _ last.",
                Solution = """
                    int[] counts = [0, 7, 20, 25, -1];
                    foreach (int count in counts)
                    {
                        Console.WriteLine($"{count}: {Describe(count)}");
                    }

                    static string Describe(int count) => count switch
                    {
                        < 0 => "impossible",
                        0 => "empty",
                        Limits.MaxStack => "full",
                        > Limits.MaxStack => "overfull",
                        _ => $"{count} of {Limits.MaxStack}",
                    };

                    static class Limits
                    {
                        public const int MaxStack = 20;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.15.2.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Con colours",
                Prompt = """
                    Before a fight, a foe's name is shown in a colour that says how dangerous it is. Your hero is level 10. Write two switch expressions:

                    - `Rate` switches on `enemy - hero`: -5 or lower is `Con.Grey`, -4 to -1 is `Con.Green`, 0 to 2 is `Con.Yellow`, 3 or 4 is `Con.Orange`, and 5 or more is `Con.Red`. Use relational patterns.
                    - `Xp` switches on the colour: Grey is worth 0, Green 6, Yellow 10, Orange 12 and Red 15. Give it a `_ => 0` arm too, for numbers with no name.

                    In the loop, add ` Careful!` to the line when `con is >= Con.Orange`, and finish with the total. It should print:

                    ```
                    Rat (level 4): Grey, 0 XP.
                    Wolf (level 8): Green, 6 XP.
                    Bandit (level 10): Yellow, 10 XP.
                    Ogre (level 13): Orange, 12 XP. Careful!
                    Drake (level 16): Red, 15 XP. Careful!
                    Total: 43 XP
                    ```
                    """,
                StarterCode = """
                    Foe[] foes = [new Foe("Rat", 4), new Foe("Wolf", 8), new Foe("Bandit", 10), new Foe("Ogre", 13), new Foe("Drake", 16)];
                    int hero = 10;
                    int total = 0;
                    foreach (Foe foe in foes)
                    {
                        Con con = Rate(hero, foe.Level);
                        int xp = Xp(con);
                        total += xp;
                        Console.WriteLine($"{foe.Name} (level {foe.Level}): {con}, {xp} XP.");
                    }

                    Console.WriteLine($"Total: {total} XP");

                    static Con Rate(int hero, int enemy) => Con.Yellow;

                    static int Xp(Con con) => 0;

                    record Foe(string Name, int Level);

                    enum Con
                    {
                        Grey,
                        Green,
                        Yellow,
                        Orange,
                        Red,
                    }
                    """,
                ExpectedOutput = "Rat (level 4): Grey, 0 XP.\nWolf (level 8): Green, 6 XP.\nBandit (level 10): Yellow, 10 XP.\nOgre (level 13): Orange, 12 XP. Careful!\nDrake (level 16): Red, 15 XP. Careful!\nTotal: 43 XP",
                MustContain = ["<= -5", "con is >= Con.Orange"],
                Hint = "Switch on (enemy - hero), in brackets, with arms <= -5, < 0, <= 2, <= 4 and _, in that order. For the warning, string warning = con is >= Con.Orange ? \" Careful!\" : \"\"; and put {warning} at the end of the line.",
                Solution = """
                    Foe[] foes = [new Foe("Rat", 4), new Foe("Wolf", 8), new Foe("Bandit", 10), new Foe("Ogre", 13), new Foe("Drake", 16)];
                    int hero = 10;
                    int total = 0;
                    foreach (Foe foe in foes)
                    {
                        Con con = Rate(hero, foe.Level);
                        int xp = Xp(con);
                        total += xp;
                        string warning = con is >= Con.Orange ? " Careful!" : "";
                        Console.WriteLine($"{foe.Name} (level {foe.Level}): {con}, {xp} XP.{warning}");
                    }

                    Console.WriteLine($"Total: {total} XP");

                    static Con Rate(int hero, int enemy) => (enemy - hero) switch
                    {
                        <= -5 => Con.Grey,
                        < 0 => Con.Green,
                        <= 2 => Con.Yellow,
                        <= 4 => Con.Orange,
                        _ => Con.Red,
                    };

                    static int Xp(Con con) => con switch
                    {
                        Con.Grey => 0,
                        Con.Green => 6,
                        Con.Yellow => 10,
                        Con.Orange => 12,
                        Con.Red => 15,
                        _ => 0,
                    };

                    record Foe(string Name, int Level);

                    enum Con
                    {
                        Grey,
                        Green,
                        Yellow,
                        Orange,
                        Red,
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.15.2.d1",
                Prompt = "This should print `healthy`, `wounded` and `near death`. The compiler says **CS8510**: The pattern is unreachable. It has already been handled by a previous arm of the switch expression or it is impossible to match.",
                BrokenCode = """
                    int[] healths = [90, 40, 10];
                    foreach (int health in healths)
                    {
                        Console.WriteLine(Band(health));
                    }

                    static string Band(int health) => health switch
                    {
                        >= 25 => "wounded",
                        >= 75 => "healthy",
                        _ => "near death",
                    };
                    """,
                ExpectedOutput = "healthy\nwounded\nnear death",
                Hint = "Every health of 75 or more is also 25 or more, and the first arm that matches wins. Which band has to be tested first?",
                Solution = """
                    int[] healths = [90, 40, 10];
                    foreach (int health in healths)
                    {
                        Console.WriteLine(Band(health));
                    }

                    static string Band(int health) => health switch
                    {
                        >= 75 => "healthy",
                        >= 25 => "wounded",
                        _ => "near death",
                    };
                    """,
            },
            new DebugDrill
            {
                Id = "2.15.2.d2",
                Prompt = "The player types `yes`, so this should print the question and then `The innkeeper hands you a key.` Instead the innkeeper waits for a proper answer.",
                BrokenCode = """
                    Console.WriteLine("Stay the night for 1 gold? (yes/no)");
                    string answer = Console.ReadLine() ?? "";
                    Console.WriteLine(answer switch
                    {
                        "Yes" => "The innkeeper hands you a key.",
                        "No" => "Suit yourself.",
                        _ => "The innkeeper waits for a proper answer.",
                    });
                    """,
                ExpectedOutput = "Stay the night for 1 gold? (yes/no)\nThe innkeeper hands you a key.",
                Input = ["yes"],
                Hint = "String constants match case for case. Lower the case of the answer before the switch, and write the constants in lower case, so Yes, yes and YES all work.",
                Solution = """
                    Console.WriteLine("Stay the night for 1 gold? (yes/no)");
                    string answer = Console.ReadLine() ?? "";
                    Console.WriteLine(answer.ToLowerInvariant() switch
                    {
                        "yes" => "The innkeeper hands you a key.",
                        "no" => "Suit yourself.",
                        _ => "The innkeeper waits for a proper answer.",
                    });
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Which of these can't go in a constant pattern?",
                null,
                ["An ordinary int variable", "A const int", "An enum member", "null"],
                0,
                "Patterns only hold values known when the program compiles: literals, const names, enum members and null."),
            new QuizQuestion(
                "`object reward = 25L;`. Is `reward is 25` true?",
                null,
                ["No: the box holds a long, and 25 is an int", "Yes: 25L and 25 are the same number", "It doesn't compile", "It crashes with an InvalidCastException"],
                0,
                "Against object, a constant pattern checks the type as well as the value."),
            new QuizQuestion(
                "Which types can relational patterns like `>= 10` be used on?",
                null,
                ["Numbers, chars and enums", "Any type, strings included", "Only int", "Only numbers"],
                0,
                "Strings can't be ordered with a relational pattern: that's CS8781."),
            new QuizQuestion(
                "`int? bonus = null;`. What's `bonus is > 0 or <= 0`?",
                null,
                ["false: null matches no relational pattern", "true: every number is one or the other", "It crashes with an InvalidOperationException", "It doesn't compile"],
                0,
                "Both patterns need a value. null isn't a number, so neither side matches."),
            new QuizQuestion(
                "A switch on a double has arms `< 0.5` and `>= 0.5`. Why does the compiler say some inputs aren't handled?",
                null,
                ["NaN fails both comparisons, so it needs a double.NaN arm or a _", "Doubles can never be exhaustive", "0.5 is in neither arm", "Relational patterns don't work on doubles"],
                0,
                "Every number is covered, but NaN isn't a number. A constant pattern, double.NaN, can match it."),
        ],
        RecapCards =
        [
            new RecapCard("2.15.2.c1", "What can a constant pattern hold?", "A literal (number, char, string, true or false), an enum member, null or the name of a const. Never an ordinary variable."),
            new RecapCard("2.15.2.c2", "Is \"North\" matched by the pattern \"north\"?", "No. String constants match exactly, case included. Lower the input's case first if case shouldn't matter."),
            new RecapCard("2.15.2.c3", "What do relational patterns work on, and what never matches them?", "Numbers, chars and enums, not strings. null and NaN never match a relational pattern."),
            new RecapCard("2.15.2.c4", "How do you match NaN in a switch?", "With the constant pattern double.NaN. Relational patterns never match NaN, so arms for numbers alone leave it uncovered."),
        ],
    };

    private static LessonContent AndOrNot() => new()
    {
        LessonId = "2.15.3",
        Concept = """
            Lesson 1.12.3 joined patterns with `and`, `or` and `not` to make ranges, such as `level is >= 10 and <= 19`. These three words are the **pattern combinators**, and they work with every kind of pattern, not just numbers. Now that you have type patterns too, one pattern can say "a weapon or a shield", "an int above zero" or "anything but a potion".

            Think of the quartermaster's rules for a camp's stores. "Blades or shields go to the armoury." "Coins go in the chest, and only real ones." "Anything that isn't food goes in the cart." Each rule is one test made of smaller tests, and each is about one thing at a time: the item in the quartermaster's hands.

            **The three combinators:**

            - `A or B` matches when either one does: `item is Weapon or Shield`.
            - `A and B` matches when both do: `reward is int and > 0`. The second pattern tests the same value, already known to be an int.
            - `not A` matches when `A` doesn't: `item is not Potion`, `name is not null`.

            **Binding order: `not`, then `and`, then `or`.** So `item is not Potion or Scroll` means `(not Potion) or Scroll`, which is just "anything that isn't a potion": scrolls included. To say "neither", use brackets: `item is not (Potion or Scroll)`. That's the same as `item is not Potion and not Scroll`. Pushing `not` inside the brackets swaps `or` for `and`, just as De Morgan's laws do for `!`, `||` and `&&` (lesson 1.4.7).

            **Naming the value.** A declaration pattern can go on the left of an `and`: `reward is int gold and > 0` tests both things and gives you `gold`. It can't go inside an `or`: after `Weapon weapon or Shield shield` matched, the compiler wouldn't know which variable had been set. Nor can it go inside a `not`, apart from the guard clause `if (item is not Weapon weapon) return;` from lesson 2.15.1. After an `or`, use the original variable: in a switch, that's the value you switched on.

            **`or` and `||`, `and` and `&&`.** A pattern is a test of one value, written once: `item is Weapon or Shield`. `||` and `&&` join whole bool expressions, so use them to combine tests of different things: `item is Weapon && hero.Level >= 10`. Mixing them up, as in `gold is > 0 && < 1000`, doesn't compile.

            **In switch arms**, combinators let one arm cover several cases:

            ```
            string action = item switch
            {
                Weapon or Shield => "equip",
                Potion or Scroll => "use",
                null => "empty slot",
                _ => "stow",
            };
            ```

            Arms are still tried from the top, and the compiler still checks them: an arm that an earlier `or` already covers can never be reached.

            **Errors to know:**

            - **CS8780**: A variable may not be declared within a 'not' or 'or' pattern.
            - **CS8510** in a switch expression, **CS8120** in a switch statement: an earlier arm, perhaps with an `or`, already covers this one.
            - **CS1525**: Invalid expression term '<', from `&&` or `||` inside a pattern. Use `and` and `or`.
            - `not` without brackets compiles, and means something else.
            """,
        UnderTheHood = """
            **Still one decision tree.** Combinators don't add anything new at run time. `item is Weapon or Shield` becomes two type tests that stop at the first success, and `reward is int and > 0` becomes a type test, then a comparison that only runs if the type test passed. `not` swaps which way the tree goes: `is not null` is a plain null check.

            **The order isn't promised.** For several patterns joined the same way, the language doesn't promise to test them left to right. The compiler may test the right-hand side first if that makes a better tree. With plain types and constants you can't tell the difference, but it's one reason patterns are meant to be pure tests that change nothing.

            **What the compiler knows afterwards.** In `int gold and > 0`, the right side sees the value as an `int`, and `gold` is an `int`. After `Weapon or Shield`, all the compiler knows is that the value is whatever type it was before, here `Item`: it can't promise you a `Weapon`. That's exactly why a variable can't be declared inside an `or`. **Definite assignment**, the rule behind CS0165, needs every variable to be certainly set wherever it's used.

            **The compiler simplifies.** `not (Potion or Scroll)` and `not Potion and not Scroll` describe the same set of values, so they build the same tree. The compiler uses that same reasoning about sets of values to spot arms that can never be reached and inputs that no arm handles, however you wrote the patterns.
            """,
        Examples =
        [
            new WorkedExample(
                "Equip, use or stow",
                """
                Item[] pack = [new Weapon("Ember blade", 14), new Shield("Oak buckler", 3), new Potion("Tonic", 10), new Scroll("Scroll of light"), new Gem("Moonstone")];
                foreach (Item item in pack)
                {
                    string action = item switch
                    {
                        Weapon or Shield => "equip",
                        Potion or Scroll => "use",
                        _ => "stow",
                    };
                    Console.WriteLine($"{item.Name}: {action}");
                }

                abstract record Item(string Name);

                record Weapon(string Name, int Damage) : Item(Name);

                record Shield(string Name, int Armour) : Item(Name);

                record Potion(string Name, int Heal) : Item(Name);

                record Scroll(string Name) : Item(Name);

                record Gem(string Name) : Item(Name);
                """,
                """
                It prints:

                ```
                Ember blade: equip
                Oak buckler: equip
                Tonic: use
                Scroll of light: use
                Moonstone: stow
                ```

                - Each arm joins two type patterns with `or`, so five kinds of item need only three arms.
                - The arms don't name the value. They don't need to: `item.Name` is on the `Item` base record, and the action doesn't depend on anything else.

                Change the first arm to `Weapon weapon or Shield shield => "equip"`. It's CS8780: when the arm matches, only one of the two could have been set.
                """),
            new WorkedExample(
                "Brackets change everything",
                """
                Item[] pack = [new Potion("Tonic", 10), new Scroll("Scroll of light"), new Weapon("Ember blade", 14)];
                foreach (Item item in pack)
                {
                    bool loose = item is not Potion or Scroll;
                    bool neither = item is not (Potion or Scroll);
                    bool both = item is not Potion and not Scroll;
                    Console.WriteLine($"{item.Name}: {loose}, {neither}, {both}");
                }

                abstract record Item(string Name);

                record Weapon(string Name, int Damage) : Item(Name);

                record Potion(string Name, int Heal) : Item(Name);

                record Scroll(string Name) : Item(Name);
                """,
                """
                It prints:

                ```
                Tonic: False, False, False
                Scroll of light: True, False, False
                Ember blade: True, True, True
                ```

                - `loose` binds as `(not Potion) or Scroll`. The scroll isn't a potion, so it's true for the scroll: probably not what whoever wrote it meant.
                - `neither` puts the brackets where they belong: not (a potion or a scroll).
                - `both` says the same thing the De Morgan way, and agrees with `neither` on every item.

                Read each line aloud with the brackets the compiler adds: not first, then and, then or. That habit catches this bug before it ships.
                """),
            new WorkedExample(
                "Naming the value with and",
                """
                object?[] rewards = [25, -3, "a map", null, 40];
                int total = 0;
                foreach (object? reward in rewards)
                {
                    if (reward is int gold and > 0)
                    {
                        total += gold;
                    }
                    else if (reward is not null and not int)
                    {
                        Console.WriteLine($"Not coins: {reward}");
                    }
                }

                Console.WriteLine($"Gold: {total}");
                """,
                """
                It prints:

                ```
                Not coins: a map
                Gold: 65
                ```

                - `int gold and > 0` tests the type, then the value, and names it. Inside the `if`, `gold` is a real `int`, so it adds straight to `total`.
                - `-3` is an int but fails `> 0`, and it fails `not int` too, so nothing happens. The same goes for `null`, which fails both `int` and `not null`.
                - Only the map is neither null nor an int.

                Delete `and > 0`. Now the debt of 3 is added too, and it prints `Gold: 62`.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int level = 12;
                Console.WriteLine(level is >= 1 and <= 9 or >= 60);
                Console.WriteLine(level is not (>= 1 and <= 9));
                """,
                "What does this print?",
                ["False, then True", "True, then False", "False, then False", "Nothing: the first line needs brackets to compile"],
                0,
                "and binds before or, so the first line is (1 to 9) or (60 and up), and 12 is in neither. The second is everything outside 1 to 9."),
            new PredictQuestion(
                """
                object reward = 0;
                Console.WriteLine(reward is int gold and > 0 ? $"Gold: {gold}" : "No gold");
                """,
                "What does this print?",
                ["No gold", "Gold: 0", "Error CS0165: gold might not be set", "It crashes, because 0 isn't above 0"],
                0,
                "0 is an int, but it fails > 0, so the whole pattern fails. gold is only used in the branch where it matched, so it compiles."),
            new PredictQuestion(
                """
                static string Sort(Item item) => item switch
                {
                    Weapon or Shield => "equip",
                    Shield => "block",
                    _ => "stow",
                };
                """,
                "What does the compiler say?",
                ["Error CS8510: the Shield arm can never be reached", "Nothing: shields go to block", "Error CS8780", "Warning CS8509"],
                0,
                "The first arm takes every shield, so the second has nothing left to match."),
            new PredictQuestion(
                """
                string? title = "";
                Console.WriteLine(title is not null and not "" ? title : "(none)");
                """,
                "What does this print?",
                ["(none)", "An empty line", "Nothing: it doesn't compile", "null"],
                0,
                "The empty string isn't null, but it fails not \"\", so the whole pattern fails."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.15.3.e1",
                Tier = ExerciseTier.Core,
                Title = "Gear in one test",
                Prompt = """
                    `item is Weapon || item is Shield` names `item` twice. Say the same with one pattern, `item is Weapon or Shield`. It should still print:

                    ```
                    Equip: Ember blade
                    Equip: Oak buckler
                    2 pieces of gear
                    ```
                    """,
                StarterCode = """
                    Item[] pack = [new Weapon("Ember blade", 14), new Potion("Tonic", 10), new Shield("Oak buckler", 3)];
                    int gear = 0;
                    foreach (Item item in pack)
                    {
                        if (item is Weapon || item is Shield)
                        {
                            gear++;
                            Console.WriteLine($"Equip: {item.Name}");
                        }
                    }

                    Console.WriteLine($"{gear} pieces of gear");

                    abstract record Item(string Name);

                    record Weapon(string Name, int Damage) : Item(Name);

                    record Shield(string Name, int Armour) : Item(Name);

                    record Potion(string Name, int Heal) : Item(Name);
                    """,
                ExpectedOutput = "Equip: Ember blade\nEquip: Oak buckler\n2 pieces of gear",
                MustContain = ["is Weapon or Shield"],
                MustNotContain = ["||"],
                Hint = "or joins two patterns for the same value, so item is written once.",
                Solution = """
                    Item[] pack = [new Weapon("Ember blade", 14), new Potion("Tonic", 10), new Shield("Oak buckler", 3)];
                    int gear = 0;
                    foreach (Item item in pack)
                    {
                        if (item is Weapon or Shield)
                        {
                            gear++;
                            Console.WriteLine($"Equip: {item.Name}");
                        }
                    }

                    Console.WriteLine($"{gear} pieces of gear");

                    abstract record Item(string Name);

                    record Weapon(string Name, int Damage) : Item(Name);

                    record Shield(string Name, int Armour) : Item(Name);

                    record Potion(string Name, int Heal) : Item(Name);
                    """,
            },
            new Exercise
            {
                Id = "2.15.3.e2",
                Tier = ExerciseTier.Core,
                Title = "Neither potion nor scroll",
                Prompt = """
                    Potions and scrolls stay on your belt, and everything else gets packed away. But the scroll is being packed away too. Put brackets in the pattern so it means "neither a potion nor a scroll". It should print:

                    ```
                    Pack away: Ember blade
                    Pack away: Moonstone
                    ```
                    """,
                StarterCode = """
                    Item[] belt = [new Potion("Tonic", 10), new Scroll("Scroll of light"), new Weapon("Ember blade", 14), new Gem("Moonstone")];
                    foreach (Item item in belt)
                    {
                        if (item is not Potion or Scroll)
                        {
                            Console.WriteLine($"Pack away: {item.Name}");
                        }
                    }

                    abstract record Item(string Name);

                    record Weapon(string Name, int Damage) : Item(Name);

                    record Potion(string Name, int Heal) : Item(Name);

                    record Scroll(string Name) : Item(Name);

                    record Gem(string Name) : Item(Name);
                    """,
                ExpectedOutput = "Pack away: Ember blade\nPack away: Moonstone",
                MustContain = ["is not (Potion or Scroll)"],
                Hint = "not binds before or, so the pattern is (not Potion) or Scroll. Put the or inside brackets, and the not outside them.",
                Solution = """
                    Item[] belt = [new Potion("Tonic", 10), new Scroll("Scroll of light"), new Weapon("Ember blade", 14), new Gem("Moonstone")];
                    foreach (Item item in belt)
                    {
                        if (item is not (Potion or Scroll))
                        {
                            Console.WriteLine($"Pack away: {item.Name}");
                        }
                    }

                    abstract record Item(string Name);

                    record Weapon(string Name, int Damage) : Item(Name);

                    record Potion(string Name, int Heal) : Item(Name);

                    record Scroll(string Name) : Item(Name);

                    record Gem(string Name) : Item(Name);
                    """,
            },
            new Exercise
            {
                Id = "2.15.3.e3",
                Tier = ExerciseTier.Core,
                Title = "Only real coins",
                Prompt = "A cursed purse holds debts as negative numbers, and they're being added to your gold. Add `and > 0` to the pattern, so only positive ints count. It should print `Gold: 65`.",
                StarterCode = """
                    object[] rewards = [25, -3, "a map", 40, -10];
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
                ExpectedOutput = "Gold: 65",
                MustContain = ["is int gold and > 0"],
                Hint = "The declaration pattern stays on the left of the and. The relational pattern on the right tests the same value, now known to be an int.",
                Solution = """
                    object[] rewards = [25, -3, "a map", 40, -10];
                    int total = 0;
                    foreach (object reward in rewards)
                    {
                        if (reward is int gold and > 0)
                        {
                            total += gold;
                        }
                    }

                    Console.WriteLine($"Gold: {total}");
                    """,
            },
            new Exercise
            {
                Id = "2.15.3.e4",
                Tier = ExerciseTier.Core,
                Title = "Travel in bad weather",
                Prompt = """
                    Rewrite `Hours` as a switch expression, `weather switch`, with `or` in its arms: `Weather.Storm or Weather.Snow` is 8 hours, `Weather.Rain or Weather.Fog` is 6, and anything else is 4. It should print the same as now:

                    ```
                    Clear: 4 hours to Ashford
                    Fog: 6 hours to Ashford
                    Snow: 8 hours to Ashford
                    Cloudy: 4 hours to Ashford
                    ```
                    """,
                StarterCode = """
                    Weather[] days = [Weather.Clear, Weather.Fog, Weather.Snow, Weather.Cloudy];
                    foreach (Weather weather in days)
                    {
                        Console.WriteLine($"{weather}: {Hours(weather)} hours to Ashford");
                    }

                    static int Hours(Weather weather)
                    {
                        if (weather == Weather.Storm || weather == Weather.Snow)
                        {
                            return 8;
                        }

                        if (weather == Weather.Rain || weather == Weather.Fog)
                        {
                            return 6;
                        }

                        return 4;
                    }

                    enum Weather
                    {
                        Clear,
                        Cloudy,
                        Rain,
                        Fog,
                        Storm,
                        Snow,
                    }
                    """,
                ExpectedOutput = "Clear: 4 hours to Ashford\nFog: 6 hours to Ashford\nSnow: 8 hours to Ashford\nCloudy: 4 hours to Ashford",
                MustContain = ["weather switch", "Weather.Storm or Weather.Snow"],
                MustNotContain = ["||", "=="],
                Hint = "static int Hours(Weather weather) => weather switch { ... };, with three arms. Enum members are constants, so or can join them.",
                Solution = """
                    Weather[] days = [Weather.Clear, Weather.Fog, Weather.Snow, Weather.Cloudy];
                    foreach (Weather weather in days)
                    {
                        Console.WriteLine($"{weather}: {Hours(weather)} hours to Ashford");
                    }

                    static int Hours(Weather weather) => weather switch
                    {
                        Weather.Storm or Weather.Snow => 8,
                        Weather.Rain or Weather.Fog => 6,
                        _ => 4,
                    };

                    enum Weather
                    {
                        Clear,
                        Cloudy,
                        Rain,
                        Fog,
                        Storm,
                        Snow,
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.15.3.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Letters in the loot",
                Prompt = """
                    The loot holds some notes, but one of them is blank and shouldn't count. Change the pattern to `thing is string note and not ""`, so only strings with something in them match. It should print:

                    ```
                    Note: A map of the marsh
                    Note: A torn letter
                    2 notes
                    ```
                    """,
                StarterCode = """
                    object?[] loot = ["A map of the marsh", 12, "", null, "A torn letter"];
                    int notes = 0;
                    foreach (object? thing in loot)
                    {
                        if (thing is string note)
                        {
                            notes++;
                            Console.WriteLine($"Note: {note}");
                        }
                    }

                    Console.WriteLine($"{notes} notes");
                    """,
                ExpectedOutput = "Note: A map of the marsh\nNote: A torn letter\n2 notes",
                MustContain = ["is string note and not \"\""],
                Hint = "After string note and, the next pattern tests a string, so a string constant works there. null already fails string, so it needs nothing extra.",
                Solution = """
                    object?[] loot = ["A map of the marsh", 12, "", null, "A torn letter"];
                    int notes = 0;
                    foreach (object? thing in loot)
                    {
                        if (thing is string note and not "")
                        {
                            notes++;
                            Console.WriteLine($"Note: {note}");
                        }
                    }

                    Console.WriteLine($"{notes} notes");
                    """,
            },
            new Exercise
            {
                Id = "2.15.3.e6",
                Tier = ExerciseTier.Stretch,
                Title = "De Morgan in patterns",
                Prompt = """
                    Rewrite `item is not Weapon and not Shield` as one `not` in front of brackets: `item is not (Weapon or Shield)`. By De Morgan's laws they mean the same, so it should still print:

                    ```
                    Not gear: Tonic
                    Not gear: Moonstone
                    ```
                    """,
                StarterCode = """
                    Item[] pack = [new Weapon("Ember blade", 14), new Potion("Tonic", 10), new Shield("Oak buckler", 3), new Gem("Moonstone")];
                    foreach (Item item in pack)
                    {
                        if (item is not Weapon and not Shield)
                        {
                            Console.WriteLine($"Not gear: {item.Name}");
                        }
                    }

                    abstract record Item(string Name);

                    record Weapon(string Name, int Damage) : Item(Name);

                    record Shield(string Name, int Armour) : Item(Name);

                    record Potion(string Name, int Heal) : Item(Name);

                    record Gem(string Name) : Item(Name);
                    """,
                ExpectedOutput = "Not gear: Tonic\nNot gear: Moonstone",
                MustContain = ["is not (Weapon or Shield)"],
                MustNotContain = ["and not"],
                Hint = "Taking not outside the brackets turns each and into an or: not A and not B is not (A or B).",
                Solution = """
                    Item[] pack = [new Weapon("Ember blade", 14), new Potion("Tonic", 10), new Shield("Oak buckler", 3), new Gem("Moonstone")];
                    foreach (Item item in pack)
                    {
                        if (item is not (Weapon or Shield))
                        {
                            Console.WriteLine($"Not gear: {item.Name}");
                        }
                    }

                    abstract record Item(string Name);

                    record Weapon(string Name, int Damage) : Item(Name);

                    record Shield(string Name, int Armour) : Item(Name);

                    record Potion(string Name, int Heal) : Item(Name);

                    record Gem(string Name) : Item(Name);
                    """,
            },
            new Exercise
            {
                Id = "2.15.3.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Suspicious values",
                Prompt = """
                    A save file's values are being checked. Add an arm before the `int` arm, `int and (< 0 or > 999) => "suspicious gold"`, and widen the string arm to `string or char`. It should print:

                    ```
                    50: gold
                    -5: suspicious gold
                    x: text
                    map: text
                    1200: suspicious gold
                    3.5: something else
                    ```
                    """,
                StarterCode = """
                    object[] values = [50, -5, 'x', "map", 1200, 3.5];
                    foreach (object value in values)
                    {
                        Console.WriteLine($"{value}: {Check(value)}");
                    }

                    static string Check(object value) => value switch
                    {
                        int => "gold",
                        string => "text",
                        _ => "something else",
                    };
                    """,
                ExpectedOutput = "50: gold\n-5: suspicious gold\nx: text\nmap: text\n1200: suspicious gold\n3.5: something else",
                MustContain = ["int and (< 0 or > 999)", "string or char"],
                Hint = "The brackets matter: without them, int and < 0 or > 999 would bind as (int and < 0) or > 999. The new arm must come before the plain int arm, or it could never be reached.",
                Solution = """
                    object[] values = [50, -5, 'x', "map", 1200, 3.5];
                    foreach (object value in values)
                    {
                        Console.WriteLine($"{value}: {Check(value)}");
                    }

                    static string Check(object value) => value switch
                    {
                        int and (< 0 or > 999) => "suspicious gold",
                        int => "gold",
                        string or char => "text",
                        _ => "something else",
                    };
                    """,
            },
            new Exercise
            {
                Id = "2.15.3.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The loot filter",
                Prompt = """
                    Write `Filter` as a switch expression on `item`, with these rules in this order:

                    - a `QuestItem` is `keep (quest)`;
                    - a `Weapon or Armour` whose rarity is Rare or better is `keep` (use a `when` with `item.Rarity is >= Rarity.Rare`);
                    - any other `Weapon or Armour` is `salvage`;
                    - a `Potion or Scroll` is `keep`;
                    - anything else is `sell`.

                    The loop and the tally are written for you. It should print:

                    ```
                    Ember blade: keep
                    Rusty knife: salvage
                    Oak buckler: salvage
                    Dragonscale vest: keep
                    Tonic: keep
                    Scroll of light: keep
                    Signet of the Warden: keep (quest)
                    Cracked pot: sell
                    Kept 5, salvaged 2, sold 1
                    ```
                    """,
                StarterCode = """
                    Item[] loot =
                    [
                        new Weapon("Ember blade", Rarity.Rare),
                        new Weapon("Rusty knife", Rarity.Common),
                        new Armour("Oak buckler", Rarity.Uncommon),
                        new Armour("Dragonscale vest", Rarity.Epic),
                        new Potion("Tonic", Rarity.Common),
                        new Scroll("Scroll of light", Rarity.Uncommon),
                        new QuestItem("Signet of the Warden", Rarity.Rare),
                        new Junk("Cracked pot", Rarity.Common),
                    ];

                    int kept = 0;
                    int salvaged = 0;
                    int sold = 0;
                    foreach (Item item in loot)
                    {
                        string verdict = Filter(item);
                        Console.WriteLine($"{item.Name}: {verdict}");
                        switch (verdict)
                        {
                            case "keep" or "keep (quest)":
                                kept++;
                                break;
                            case "salvage":
                                salvaged++;
                                break;
                            default:
                                sold++;
                                break;
                        }
                    }

                    Console.WriteLine($"Kept {kept}, salvaged {salvaged}, sold {sold}");

                    static string Filter(Item item) => "sell";

                    abstract record Item(string Name, Rarity Rarity);

                    record Weapon(string Name, Rarity Rarity) : Item(Name, Rarity);

                    record Armour(string Name, Rarity Rarity) : Item(Name, Rarity);

                    record Potion(string Name, Rarity Rarity) : Item(Name, Rarity);

                    record Scroll(string Name, Rarity Rarity) : Item(Name, Rarity);

                    record QuestItem(string Name, Rarity Rarity) : Item(Name, Rarity);

                    record Junk(string Name, Rarity Rarity) : Item(Name, Rarity);

                    enum Rarity
                    {
                        Common,
                        Uncommon,
                        Rare,
                        Epic,
                        Legendary,
                    }
                    """,
                ExpectedOutput = "Ember blade: keep\nRusty knife: salvage\nOak buckler: salvage\nDragonscale vest: keep\nTonic: keep\nScroll of light: keep\nSignet of the Warden: keep (quest)\nCracked pot: sell\nKept 5, salvaged 2, sold 1",
                MustContain = ["item switch", "Weapon or Armour", "Potion or Scroll", " when "],
                Hint = "Five arms. The second is Weapon or Armour when item.Rarity is >= Rarity.Rare => \"keep\", and the plain Weapon or Armour arm must come after it, or it would take every weapon first.",
                Solution = """
                    Item[] loot =
                    [
                        new Weapon("Ember blade", Rarity.Rare),
                        new Weapon("Rusty knife", Rarity.Common),
                        new Armour("Oak buckler", Rarity.Uncommon),
                        new Armour("Dragonscale vest", Rarity.Epic),
                        new Potion("Tonic", Rarity.Common),
                        new Scroll("Scroll of light", Rarity.Uncommon),
                        new QuestItem("Signet of the Warden", Rarity.Rare),
                        new Junk("Cracked pot", Rarity.Common),
                    ];

                    int kept = 0;
                    int salvaged = 0;
                    int sold = 0;
                    foreach (Item item in loot)
                    {
                        string verdict = Filter(item);
                        Console.WriteLine($"{item.Name}: {verdict}");
                        switch (verdict)
                        {
                            case "keep" or "keep (quest)":
                                kept++;
                                break;
                            case "salvage":
                                salvaged++;
                                break;
                            default:
                                sold++;
                                break;
                        }
                    }

                    Console.WriteLine($"Kept {kept}, salvaged {salvaged}, sold {sold}");

                    static string Filter(Item item) => item switch
                    {
                        QuestItem => "keep (quest)",
                        Weapon or Armour when item.Rarity is >= Rarity.Rare => "keep",
                        Weapon or Armour => "salvage",
                        Potion or Scroll => "keep",
                        _ => "sell",
                    };

                    abstract record Item(string Name, Rarity Rarity);

                    record Weapon(string Name, Rarity Rarity) : Item(Name, Rarity);

                    record Armour(string Name, Rarity Rarity) : Item(Name, Rarity);

                    record Potion(string Name, Rarity Rarity) : Item(Name, Rarity);

                    record Scroll(string Name, Rarity Rarity) : Item(Name, Rarity);

                    record QuestItem(string Name, Rarity Rarity) : Item(Name, Rarity);

                    record Junk(string Name, Rarity Rarity) : Item(Name, Rarity);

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
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.15.3.d1",
                Prompt = "Weapons go in the main hand and shields in the off hand, so this should print `Ember blade: main hand`, `Oak buckler: off hand` and `Tonic: pack`. The compiler says **CS8510**: The pattern is unreachable. It has already been handled by a previous arm of the switch expression or it is impossible to match.",
                BrokenCode = """
                    Item[] pack = [new Weapon("Ember blade", 14), new Shield("Oak buckler", 3), new Potion("Tonic", 10)];
                    foreach (Item item in pack)
                    {
                        Console.WriteLine($"{item.Name}: {Slot(item)}");
                    }

                    static string Slot(Item item) => item switch
                    {
                        Weapon or Shield => "main hand",
                        Shield => "off hand",
                        _ => "pack",
                    };

                    abstract record Item(string Name);

                    record Weapon(string Name, int Damage) : Item(Name);

                    record Shield(string Name, int Armour) : Item(Name);

                    record Potion(string Name, int Heal) : Item(Name);
                    """,
                ExpectedOutput = "Ember blade: main hand\nOak buckler: off hand\nTonic: pack",
                Hint = "The first arm takes shields as well as weapons. Shields and weapons go to different places, so they don't belong in one arm.",
                Solution = """
                    Item[] pack = [new Weapon("Ember blade", 14), new Shield("Oak buckler", 3), new Potion("Tonic", 10)];
                    foreach (Item item in pack)
                    {
                        Console.WriteLine($"{item.Name}: {Slot(item)}");
                    }

                    static string Slot(Item item) => item switch
                    {
                        Weapon => "main hand",
                        Shield => "off hand",
                        _ => "pack",
                    };

                    abstract record Item(string Name);

                    record Weapon(string Name, int Damage) : Item(Name);

                    record Shield(string Name, int Armour) : Item(Name);

                    record Potion(string Name, int Heal) : Item(Name);
                    """,
            },
            new DebugDrill
            {
                Id = "2.15.3.d2",
                Prompt = "A fair purse holds more than 0 and less than 1000 gold. The compiler says **CS1525**: Invalid expression term '<'.",
                BrokenCode = """
                    int[] purses = [40, 0, 1500, 250];
                    foreach (int gold in purses)
                    {
                        if (gold is > 0 && < 1000)
                        {
                            Console.WriteLine($"{gold} gold: a fair purse");
                        }
                        else
                        {
                            Console.WriteLine($"{gold} gold: check it");
                        }
                    }
                    """,
                ExpectedOutput = "40 gold: a fair purse\n0 gold: check it\n1500 gold: check it\n250 gold: a fair purse",
                Hint = "&& needs a whole bool on each side, and < 1000 on its own isn't one. Inside a pattern, the word does the joining.",
                Solution = """
                    int[] purses = [40, 0, 1500, 250];
                    foreach (int gold in purses)
                    {
                        if (gold is > 0 and < 1000)
                        {
                            Console.WriteLine($"{gold} gold: a fair purse");
                        }
                        else
                        {
                            Console.WriteLine($"{gold} gold: check it");
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "In what order do the pattern combinators bind?",
                null,
                ["not, then and, then or", "or, then and, then not", "Left to right", "and, then or, then not"],
                0,
                "So not A or B is (not A) or B. Brackets change the grouping."),
            new QuizQuestion(
                "Which means the same as `item is not (Potion or Scroll)`?",
                null,
                ["item is not Potion and not Scroll", "item is not Potion or Scroll", "item is not Potion or not Scroll", "item is Potion and Scroll"],
                0,
                "De Morgan's laws: moving not inside the brackets turns or into and."),
            new QuizQuestion(
                "When should you use `||` instead of `or`?",
                null,
                ["To join tests of different things, such as item is Weapon || hero.Level >= 10", "Never: or replaced it", "Inside a pattern, to join two constants", "Only in switch statements"],
                0,
                "or joins patterns for one value. || joins whole bool expressions, which can be about anything."),
            new QuizQuestion(
                "Which pattern matches weapons and shields, and nothing else?",
                null,
                ["Weapon or Shield", "Weapon and Shield", "not Weapon or Shield", "not (Weapon and Shield)"],
                0,
                "or matches if either side does. Nothing is both a Weapon and a Shield, and the not versions match potions too."),
            new QuizQuestion(
                "Why can't you write `Weapon weapon or Shield shield`?",
                null,
                ["After an or matches, the compiler can't know which variable was set (CS8780)", "Variables are never allowed in patterns", "Two variables can't share a line", "It works, but only in switch statements"],
                0,
                "Every variable must be certainly set wherever it's used. After an or, only one side matched."),
        ],
        RecapCards =
        [
            new RecapCard("2.15.3.c1", "What do and, or and not do in a pattern?", "They combine patterns for one value: A or B matches if either does, A and B if both do, and not A if A doesn't."),
            new RecapCard("2.15.3.c2", "What does item is not Potion or Scroll really mean?", "(not Potion) or Scroll: everything except potions. For \"neither\", write item is not (Potion or Scroll)."),
            new RecapCard("2.15.3.c3", "Where can a pattern variable go with and, or and not?", "On the left of an and, as in reward is int gold and > 0. Not inside an or, and not inside a not, except the is not X x guard clause."),
            new RecapCard("2.15.3.c4", "or or ||?", "or joins patterns for one value, written once. || joins whole bool expressions, so use it to test different things."),
        ],
    };

    private static LessonContent PropertyPatterns() => new()
    {
        LessonId = "2.15.4",
        Concept = """
            So far, patterns have looked at a value from the outside: its type, or the value itself. A **property pattern** looks inside an object, at its properties:

            ```
            if (foe is { Health: 0 })
            {
                Console.WriteLine($"The {foe.Name} is dead.");
            }
            ```

            Think of a wanted poster. It doesn't give a name; it gives details: "red cloak, scar over the left eye, limps". The guard at the gate checks each traveller against each detail, and only someone who fits them all is stopped. A property pattern is that poster: a list of properties, each with a pattern of its own.

            **Writing one.** Curly braces around `Property: pattern` pairs, separated by commas:

            ```
            foe is { Health: > 0, Fleeing: true }
            ```

            **The rules:**

            - It only matches an object that isn't null, and then only if **every** listed property matches. The comma means "and". Properties you don't list aren't checked.
            - Each value is a whole pattern: a constant, a range, `and`, `or` and `not`, a type, or another property pattern.
            - Properties and fields both work, as long as they can be read from where you are (lesson 2.4.1).
            - **A type can go in front.** `item is Weapon { Damage: >= 20 }` tests the type first, then reads `Damage` from the weapon. Add a name at the end to keep it: `item is Weapon { Damage: >= 20 } weapon`.
            - **`{ }` with nothing inside** matches anything that isn't null. `title is { } text` is a null check that also names the value: the same test as `is not null`, with a variable.
            - **Patterns nest.** `hero is { Weapon: { Damage: >= 20 } }` looks inside the hero's weapon. If the weapon is null, it simply doesn't match. The next lesson shortens this.

            **In switches**, property patterns let each arm describe the state it handles:

            ```
            string state = foe switch
            {
                { Health: 0 } => "dead",
                { Fleeing: true } => "running",
                { Health: < 10 } => "staggering",
                _ => "ready to fight",
            };
            ```

            Order matters as usual: a dead wolf that's also "fleeing" is reported dead, because that arm comes first.

            **Values must be constants.** `{ Health: maxHealth }` doesn't compile. To compare two properties with each other, name the object and add a `when`: `Foe { Health: > 0 } foe when foe.Health * 4 < foe.MaxHealth`.

            **Errors to know:**

            - A misspelt name: 'Foe' does not contain a definition for 'Hp'.
            - **CS8503**: A property subpattern requires a reference to the property or field to be matched, e.g. '{ Name: value }'. You wrote a value with no `Name:` in front.
            - **CS8510** and **CS8120**: an arm that earlier arms already cover, such as `{ Health: 0 }` after `{ Health: < 10 }`.
            - An ordinary variable as a value: the compiler expects a constant.
            """,
        UnderTheHood = """
            **What it compiles to.** `foe is { Health: 0, Fleeing: true }` becomes roughly `foe != null && foe.Health == 0 && foe.Fleeing == true`, with each property read through its getter. With a type in front, the type test comes first, using the one check from lesson 2.15.1, and the properties are read from the result.

            **The order isn't promised.** The language lets the compiler read the properties in any order, and stop as soon as one fails. A failed match may never read some of them at all.

            **Read once, used many times.** In a switch, several arms often test the same property. The compiler is allowed to assume that reading a property twice gives the same answer, so it can read `foe.Health` once and use that value for every arm that mentions it. That's a big part of why switches on properties are fast.

            **So keep getters pure.** Both points come from one assumption: a property used in a pattern is a plain read that changes nothing. A getter that counts its calls, rolls a die or writes to a log would behave differently depending on how the compiler arranged the tests. Auto-properties and simple computed properties (lesson 2.2.6) are exactly what patterns expect.

            **`{ }` is just the null check.** With no properties to test, a property pattern is only its null check, which is why `{ }` and `not null` match the same values. On a non-nullable struct such as an `int`, there's nothing to check at all: `{ }` always matches.
            """,
        Examples =
        [
            new WorkedExample(
                "Reading the battlefield",
                """
                Foe[] foes = [new Foe("Grey wolf", 0, false), new Foe("Bandit", 12, true), new Foe("Ash wraith", 40, false), new Foe("Ogre", 5, false)];
                foreach (Foe foe in foes)
                {
                    Console.WriteLine($"{foe.Name}: {Read(foe)}");
                }

                static string Read(Foe foe) => foe switch
                {
                    { Health: 0 } => "dead",
                    { Fleeing: true } => "running for the trees",
                    { Health: < 10 } => "staggering",
                    _ => "ready to fight",
                };

                record Foe(string Name, int Health, bool Fleeing);
                """,
                """
                It prints:

                ```
                Grey wolf: dead
                Bandit: running for the trees
                Ash wraith: ready to fight
                Ogre: staggering
                ```

                - Each arm looks at one property. The wolf has 0 health, so the first arm wins.
                - The bandit isn't dead, but it is fleeing.
                - The ogre has 5 health and isn't fleeing, so it reaches the third arm. `{ Health: < 10 }` would include 0 too, but the dead have already been handled.

                Move the `{ Health: < 10 }` arm to the top. It's CS8510: every foe with 0 health has less than 10, so the dead arm could never be reached.
                """),
            new WorkedExample(
                "A type, its properties and a name",
                """
                Item[] loot = [new Weapon("Rusty knife", 4), new Weapon("Ember blade", 22), new Potion("Tonic", 10), new Potion("Elixir of the deep", 60)];
                foreach (Item item in loot)
                {
                    if (item is Weapon { Damage: >= 20 } weapon)
                    {
                        Console.WriteLine($"A fine weapon: {weapon.Name}, {weapon.Damage} damage");
                    }
                    else if (item is Potion { Heal: >= 50 })
                    {
                        Console.WriteLine($"Save for the boss: {item.Name}");
                    }
                }

                string?[] titles = ["the Bold", null];
                foreach (string? title in titles)
                {
                    Console.WriteLine(title is { } text ? $"Ayla {text}" : "Ayla");
                }

                abstract record Item(string Name);

                record Weapon(string Name, int Damage) : Item(Name);

                record Potion(string Name, int Heal) : Item(Name);
                """,
                """
                It prints:

                ```
                A fine weapon: Ember blade, 22 damage
                Save for the boss: Elixir of the deep
                Ayla the Bold
                Ayla
                ```

                - `Weapon { Damage: >= 20 } weapon` does three jobs: it tests the type, tests the damage, and names the result. The rusty knife is a weapon, but fails the damage test.
                - `Potion { Heal: >= 50 }` has no name at the end, because the line only needs `item.Name`, which every item has.
                - `title is { } text` matches any string that isn't null, and gives you `text` as a plain `string`.

                Try `item is { Damage: >= 20 }` without the type. It doesn't compile: an `Item` has no `Damage`, so the type has to come first.
                """),
            new WorkedExample(
                "Looking inside a property",
                """
                Hero[] party =
                [
                    new Hero("Ayla", new Weapon("Ember blade", 22), 80),
                    new Hero("Bram", null, 60),
                    new Hero("Corin", new Weapon("Oak staff", 9), 15),
                ];

                foreach (Hero hero in party)
                {
                    string state = hero switch
                    {
                        { Health: < 20 } => "needs healing",
                        { Weapon: null } => "unarmed",
                        { Weapon: { Damage: >= 20 } } => "ready for the boss",
                        _ => "ready",
                    };
                    Console.WriteLine($"{hero.Name}: {state}");
                }

                record Weapon(string Name, int Damage);

                record Hero(string Name, Weapon? Weapon, int Health);
                """,
                """
                It prints:

                ```
                Ayla: ready for the boss
                Bram: unarmed
                Corin: needs healing
                ```

                - `{ Weapon: null }` uses a constant pattern on a property: Bram's weapon is null.
                - `{ Weapon: { Damage: >= 20 } }` nests a second property pattern inside the first. It reads Ayla's weapon, checks it isn't null, then reads its damage.
                - Corin's staff would only make him `ready`, but his health is checked first.

                Give Corin 50 health. He reaches the last arm and prints `Corin: ready`: his staff does 9 damage, so the nested pattern fails.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Foe wolf = new("Grey wolf", 30, false);
                Console.WriteLine(wolf is { Health: 30, Name: "Dire wolf" });

                record Foe(string Name, int Health, bool Fleeing);
                """,
                "What does this print?",
                ["False", "True", "Grey wolf", "Nothing: it doesn't compile"],
                0,
                "Every listed property must match. The health does, but the name doesn't."),
            new PredictQuestion(
                """
                Foe? foe = null;
                Console.WriteLine(foe is { Health: 0 } ? "dead" : "not dead");
                """,
                "What does this print?",
                ["not dead", "dead", "It crashes with a NullReferenceException", "Nothing: CS8602 stops it compiling"],
                0,
                "A property pattern checks for null first, and null simply doesn't match. Nothing is read from it."),
            new PredictQuestion(
                """
                Foe foe = new("Bandit", 5, true);
                Console.WriteLine(foe switch
                {
                    { Health: < 10 } => "staggering",
                    { Fleeing: true } => "running",
                    _ => "ready",
                });
                """,
                "What does this print?",
                ["staggering", "running", "staggering and running", "ready"],
                0,
                "The bandit fits both of the first two arms, and the first one that matches wins."),
            new PredictQuestion(
                """
                int maxHealth = 40;
                Console.WriteLine(foe is { Health: maxHealth });
                """,
                "What happens?",
                ["It doesn't compile: the value in a pattern must be a constant", "It prints True when the foe is at full health", "It prints False every time", "It crashes when it runs"],
                0,
                "Patterns only hold constants. To compare with a variable, write foe.Health == maxHealth, or use when."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.15.4.e1",
                Tier = ExerciseTier.Core,
                Title = "Dead or alive",
                Prompt = """
                    Replace `foe.Health == 0` with a property pattern, `foe is { Health: 0 }`. It should still print:

                    ```
                    The Grey wolf is dead.
                    The Bandit still stands, with 12 health.
                    ```
                    """,
                StarterCode = """
                    Foe[] foes = [new Foe("Grey wolf", 0), new Foe("Bandit", 12)];
                    foreach (Foe foe in foes)
                    {
                        if (foe.Health == 0)
                        {
                            Console.WriteLine($"The {foe.Name} is dead.");
                        }
                        else
                        {
                            Console.WriteLine($"The {foe.Name} still stands, with {foe.Health} health.");
                        }
                    }

                    record Foe(string Name, int Health);
                    """,
                ExpectedOutput = "The Grey wolf is dead.\nThe Bandit still stands, with 12 health.",
                MustContain = ["is { Health: 0 }"],
                MustNotContain = ["=="],
                Hint = "Inside the braces, the property's name, a colon, and the pattern for it: here the constant 0.",
                Solution = """
                    Foe[] foes = [new Foe("Grey wolf", 0), new Foe("Bandit", 12)];
                    foreach (Foe foe in foes)
                    {
                        if (foe is { Health: 0 })
                        {
                            Console.WriteLine($"The {foe.Name} is dead.");
                        }
                        else
                        {
                            Console.WriteLine($"The {foe.Name} still stands, with {foe.Health} health.");
                        }
                    }

                    record Foe(string Name, int Health);
                    """,
            },
            new Exercise
            {
                Id = "2.15.4.e2",
                Tier = ExerciseTier.Core,
                Title = "A worthy blade",
                Prompt = """
                    Replace the test with one pattern that checks the type and the damage and names the weapon: `item is Weapon { Damage: >= 20 } weapon`. It should still print:

                    ```
                    Worthy: Ember blade (22)
                    Worthy: Warhammer (30)
                    ```
                    """,
                StarterCode = """
                    Item[] loot = [new Weapon("Rusty knife", 4), new Weapon("Ember blade", 22), new Potion("Tonic", 10), new Weapon("Warhammer", 30)];
                    foreach (Item item in loot)
                    {
                        if (item is Weapon weapon && weapon.Damage >= 20)
                        {
                            Console.WriteLine($"Worthy: {weapon.Name} ({weapon.Damage})");
                        }
                    }

                    abstract record Item(string Name);

                    record Weapon(string Name, int Damage) : Item(Name);

                    record Potion(string Name, int Heal) : Item(Name);
                    """,
                ExpectedOutput = "Worthy: Ember blade (22)\nWorthy: Warhammer (30)",
                MustContain = ["is Weapon { Damage: >= 20 } weapon"],
                MustNotContain = ["&&"],
                Hint = "Type, then the braces, then the name: the name always comes last.",
                Solution = """
                    Item[] loot = [new Weapon("Rusty knife", 4), new Weapon("Ember blade", 22), new Potion("Tonic", 10), new Weapon("Warhammer", 30)];
                    foreach (Item item in loot)
                    {
                        if (item is Weapon { Damage: >= 20 } weapon)
                        {
                            Console.WriteLine($"Worthy: {weapon.Name} ({weapon.Damage})");
                        }
                    }

                    abstract record Item(string Name);

                    record Weapon(string Name, int Damage) : Item(Name);

                    record Potion(string Name, int Heal) : Item(Name);
                    """,
            },
            new Exercise
            {
                Id = "2.15.4.e3",
                Tier = ExerciseTier.Core,
                Title = "Read the foe",
                Prompt = """
                    Write `Read` as a switch expression on `foe`, with a property pattern in each arm: `{ Health: 0 }` is `dead`, `{ Health: < 10 }` is `staggering`, `{ Enraged: true }` is `furious`, and anything else is `steady`. It should print:

                    ```
                    Grey wolf: dead
                    Bandit: staggering
                    Ogre: furious
                    Ash wraith: steady
                    ```
                    """,
                StarterCode = """
                    Foe[] foes = [new Foe("Grey wolf", 0, false), new Foe("Bandit", 6, true), new Foe("Ogre", 50, true), new Foe("Ash wraith", 40, false)];
                    foreach (Foe foe in foes)
                    {
                        Console.WriteLine($"{foe.Name}: {Read(foe)}");
                    }

                    static string Read(Foe foe) => "steady";

                    record Foe(string Name, int Health, bool Enraged);
                    """,
                ExpectedOutput = "Grey wolf: dead\nBandit: staggering\nOgre: furious\nAsh wraith: steady",
                MustContain = ["foe switch", "{ Health: 0 }", "{ Enraged: true }"],
                Hint = "The bandit is enraged too, but its health is checked first, so the order of the arms decides what it is.",
                Solution = """
                    Foe[] foes = [new Foe("Grey wolf", 0, false), new Foe("Bandit", 6, true), new Foe("Ogre", 50, true), new Foe("Ash wraith", 40, false)];
                    foreach (Foe foe in foes)
                    {
                        Console.WriteLine($"{foe.Name}: {Read(foe)}");
                    }

                    static string Read(Foe foe) => foe switch
                    {
                        { Health: 0 } => "dead",
                        { Health: < 10 } => "staggering",
                        { Enraged: true } => "furious",
                        _ => "steady",
                    };

                    record Foe(string Name, int Health, bool Enraged);
                    """,
            },
            new Exercise
            {
                Id = "2.15.4.e4",
                Tier = ExerciseTier.Core,
                Title = "A title worth showing",
                Prompt = """
                    Titles are shown in brackets after the name, but an empty title prints empty brackets. Show the title only when it isn't null and has at least one letter, with `title is { Length: > 0 }`. It should print:

                    ```
                    Ayla (the Bold)
                    Ayla
                    Ayla
                    Ayla (Wolfbane)
                    ```
                    """,
                StarterCode = """
                    string?[] titles = ["the Bold", null, "", "Wolfbane"];
                    foreach (string? title in titles)
                    {
                        if (title is not null)
                        {
                            Console.WriteLine($"Ayla ({title})");
                        }
                        else
                        {
                            Console.WriteLine("Ayla");
                        }
                    }
                    """,
                ExpectedOutput = "Ayla (the Bold)\nAyla\nAyla\nAyla (Wolfbane)",
                MustContain = ["is { Length: > 0 }"],
                Hint = "A string's Length is a property like any other, so a property pattern can test it. null fails the pattern before Length is read.",
                Solution = """
                    string?[] titles = ["the Bold", null, "", "Wolfbane"];
                    foreach (string? title in titles)
                    {
                        if (title is { Length: > 0 })
                        {
                            Console.WriteLine($"Ayla ({title})");
                        }
                        else
                        {
                            Console.WriteLine("Ayla");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.15.4.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Armed or not",
                Prompt = """
                    Bram has no weapon, so `hero.Weapon!.Name` crashes with a **NullReferenceException**: the `!` only silenced the warning. Use a nested pattern that checks the weapon isn't null and names it, `hero is { Weapon: { } weapon }`, and print `{name} has nothing to swing.` otherwise. It should print:

                    ```
                    Ayla swings the Ember blade for 22.
                    Bram has nothing to swing.
                    Corin swings the Oak staff for 9.
                    ```
                    """,
                StarterCode = """
                    Hero[] party = [new Hero("Ayla", new Weapon("Ember blade", 22)), new Hero("Bram", null), new Hero("Corin", new Weapon("Oak staff", 9))];
                    foreach (Hero hero in party)
                    {
                        Console.WriteLine($"{hero.Name} swings the {hero.Weapon!.Name} for {hero.Weapon.Damage}.");
                    }

                    record Weapon(string Name, int Damage);

                    record Hero(string Name, Weapon? Weapon);
                    """,
                ExpectedOutput = "Ayla swings the Ember blade for 22.\nBram has nothing to swing.\nCorin swings the Oak staff for 9.",
                MustContain = ["{ Weapon: { } weapon }"],
                MustNotContain = ["!."],
                Hint = "The inner { } matches any weapon that isn't null, and the name after it gives you that weapon as a plain Weapon, with no ? and no !.",
                Solution = """
                    Hero[] party = [new Hero("Ayla", new Weapon("Ember blade", 22)), new Hero("Bram", null), new Hero("Corin", new Weapon("Oak staff", 9))];
                    foreach (Hero hero in party)
                    {
                        if (hero is { Weapon: { } weapon })
                        {
                            Console.WriteLine($"{hero.Name} swings the {weapon.Name} for {weapon.Damage}.");
                        }
                        else
                        {
                            Console.WriteLine($"{hero.Name} has nothing to swing.");
                        }
                    }

                    record Weapon(string Name, int Damage);

                    record Hero(string Name, Weapon? Weapon);
                    """,
            },
            new Exercise
            {
                Id = "2.15.4.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Repair costs",
                Prompt = """
                    Repairs cost more for better gear. Rewrite `Repair` as a switch expression with property patterns, in the same order as the `if`s: `{ Rarity: Rarity.Legendary }` is 50, `{ Slot: "weapon", Rarity: >= Rarity.Rare }` is 20, `{ Slot: "weapon" }` is 8, `{ Rarity: >= Rarity.Rare }` is 12, and anything else is 4. It should still print:

                    ```
                    Ember blade: 20 gold
                    Rusty knife: 8 gold
                    Dragonscale vest: 12 gold
                    Leather cap: 4 gold
                    Crown of the Ash King: 50 gold
                    Total: 94 gold
                    ```
                    """,
                StarterCode = """
                    Item[] gear =
                    [
                        new Item("Ember blade", "weapon", Rarity.Rare),
                        new Item("Rusty knife", "weapon", Rarity.Common),
                        new Item("Dragonscale vest", "chest", Rarity.Epic),
                        new Item("Leather cap", "head", Rarity.Common),
                        new Item("Crown of the Ash King", "head", Rarity.Legendary),
                    ];

                    int total = 0;
                    foreach (Item item in gear)
                    {
                        int cost = Repair(item);
                        total += cost;
                        Console.WriteLine($"{item.Name}: {cost} gold");
                    }

                    Console.WriteLine($"Total: {total} gold");

                    static int Repair(Item item)
                    {
                        if (item.Rarity == Rarity.Legendary)
                        {
                            return 50;
                        }

                        if (item.Slot == "weapon" && item.Rarity >= Rarity.Rare)
                        {
                            return 20;
                        }

                        if (item.Slot == "weapon")
                        {
                            return 8;
                        }

                        if (item.Rarity >= Rarity.Rare)
                        {
                            return 12;
                        }

                        return 4;
                    }

                    record Item(string Name, string Slot, Rarity Rarity);

                    enum Rarity
                    {
                        Common,
                        Uncommon,
                        Rare,
                        Epic,
                        Legendary,
                    }
                    """,
                ExpectedOutput = "Ember blade: 20 gold\nRusty knife: 8 gold\nDragonscale vest: 12 gold\nLeather cap: 4 gold\nCrown of the Ash King: 50 gold\nTotal: 94 gold",
                MustContain = ["item switch", "{ Slot: \"weapon\", Rarity: >= Rarity.Rare }"],
                MustNotContain = ["&&", "=="],
                Hint = "One arm per if, in the same order. Two properties in one pattern are joined by a comma, which means both must match.",
                Solution = """
                    Item[] gear =
                    [
                        new Item("Ember blade", "weapon", Rarity.Rare),
                        new Item("Rusty knife", "weapon", Rarity.Common),
                        new Item("Dragonscale vest", "chest", Rarity.Epic),
                        new Item("Leather cap", "head", Rarity.Common),
                        new Item("Crown of the Ash King", "head", Rarity.Legendary),
                    ];

                    int total = 0;
                    foreach (Item item in gear)
                    {
                        int cost = Repair(item);
                        total += cost;
                        Console.WriteLine($"{item.Name}: {cost} gold");
                    }

                    Console.WriteLine($"Total: {total} gold");

                    static int Repair(Item item) => item switch
                    {
                        { Rarity: Rarity.Legendary } => 50,
                        { Slot: "weapon", Rarity: >= Rarity.Rare } => 20,
                        { Slot: "weapon" } => 8,
                        { Rarity: >= Rarity.Rare } => 12,
                        _ => 4,
                    };

                    record Item(string Name, string Slot, Rarity Rarity);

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
                Id = "2.15.4.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Interrupt the wind-up",
                Prompt = """
                    A foe winding up a heavy blow can sometimes be interrupted. `Advice` only looks at the intent, so it never says so. Make it a switch on the whole `foe`, with property patterns, and add a first arm, `{ Intent: Intent.WindUp, Interruptible: true }`, that returns `Interrupt the {name}!`. It should print:

                    ```
                    Interrupt the Bandit!
                    Brace for the Ogre's blow.
                    Let the Wolf go.
                    Strike the Wraith.
                    ```
                    """,
                StarterCode = """
                    Foe[] foes = [new Foe("Bandit", Intent.WindUp, true), new Foe("Ogre", Intent.WindUp, false), new Foe("Wolf", Intent.Flee, false), new Foe("Wraith", Intent.Attack, false)];
                    foreach (Foe foe in foes)
                    {
                        Console.WriteLine(Advice(foe));
                    }

                    static string Advice(Foe foe) => foe.Intent switch
                    {
                        Intent.WindUp => $"Brace for the {foe.Name}'s blow.",
                        Intent.Flee => $"Let the {foe.Name} go.",
                        _ => $"Strike the {foe.Name}.",
                    };

                    record Foe(string Name, Intent Intent, bool Interruptible);

                    enum Intent
                    {
                        Attack,
                        WindUp,
                        Flee,
                    }
                    """,
                ExpectedOutput = "Interrupt the Bandit!\nBrace for the Ogre's blow.\nLet the Wolf go.\nStrike the Wraith.",
                MustContain = ["foe switch", "Interruptible: true"],
                Hint = "Switch on foe, not foe.Intent. Then each arm becomes a property pattern: { Intent: Intent.Flee } and so on, with the two-property arm first.",
                Solution = """
                    Foe[] foes = [new Foe("Bandit", Intent.WindUp, true), new Foe("Ogre", Intent.WindUp, false), new Foe("Wolf", Intent.Flee, false), new Foe("Wraith", Intent.Attack, false)];
                    foreach (Foe foe in foes)
                    {
                        Console.WriteLine(Advice(foe));
                    }

                    static string Advice(Foe foe) => foe switch
                    {
                        { Intent: Intent.WindUp, Interruptible: true } => $"Interrupt the {foe.Name}!",
                        { Intent: Intent.WindUp } => $"Brace for the {foe.Name}'s blow.",
                        { Intent: Intent.Flee } => $"Let the {foe.Name} go.",
                        _ => $"Strike the {foe.Name}.",
                    };

                    record Foe(string Name, Intent Intent, bool Interruptible);

                    enum Intent
                    {
                        Attack,
                        WindUp,
                        Flee,
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.15.4.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Plan the encounter",
                Prompt = """
                    Write `Plan` as a switch expression on `encounter`, using nested property patterns and no `if` or `&&`. The rules, in order:

                    - the hero has under 20 health and the foe isn't a boss: `flee` (fleeing always works against anything but a boss);
                    - the hero has under 20 health: `drink a potion`;
                    - the foe is `Threat.Trivial`: `auto-resolve`;
                    - the foe is elite or worse and the hero's `Companion` is null: `find a companion first`;
                    - anything else: `fight`.

                    It should print:

                    ```
                    Ayla (80) vs Rat: auto-resolve
                    Ayla (15) vs Wolf: flee
                    Ayla (15) vs Ash Tyrant: drink a potion
                    Bram (90) vs Ogre chief: find a companion first
                    Bram (90) vs Bandit: fight
                    Ayla (80) vs Ash Tyrant: fight
                    ```
                    """,
                StarterCode = """
                    Hero ayla = new("Ayla", 80, "Wren");
                    Hero hurt = ayla with { Health = 15 };
                    Hero bram = new("Bram", 90, null);
                    Encounter[] encounters =
                    [
                        new(ayla, new Foe("Rat", Threat.Trivial)),
                        new(hurt, new Foe("Wolf", Threat.Normal)),
                        new(hurt, new Foe("Ash Tyrant", Threat.Boss)),
                        new(bram, new Foe("Ogre chief", Threat.Elite)),
                        new(bram, new Foe("Bandit", Threat.Normal)),
                        new(ayla, new Foe("Ash Tyrant", Threat.Boss)),
                    ];

                    foreach (Encounter encounter in encounters)
                    {
                        Console.WriteLine($"{encounter.Hero.Name} ({encounter.Hero.Health}) vs {encounter.Foe.Name}: {Plan(encounter)}");
                    }

                    static string Plan(Encounter encounter) => "fight";

                    record Hero(string Name, int Health, string? Companion);

                    record Foe(string Name, Threat Threat);

                    record Encounter(Hero Hero, Foe Foe);

                    enum Threat
                    {
                        Trivial,
                        Normal,
                        Elite,
                        Boss,
                    }
                    """,
                ExpectedOutput = "Ayla (80) vs Rat: auto-resolve\nAyla (15) vs Wolf: flee\nAyla (15) vs Ash Tyrant: drink a potion\nBram (90) vs Ogre chief: find a companion first\nBram (90) vs Bandit: fight\nAyla (80) vs Ash Tyrant: fight",
                MustContain = ["encounter switch", "Health: < 20", "Companion: null"],
                MustNotContain = ["&&", "if ("],
                Hint = "The first arm is { Hero: { Health: < 20 }, Foe: { Threat: not Threat.Boss } }. For elite or worse, enums take relational patterns: Threat: >= Threat.Elite.",
                Solution = """
                    Hero ayla = new("Ayla", 80, "Wren");
                    Hero hurt = ayla with { Health = 15 };
                    Hero bram = new("Bram", 90, null);
                    Encounter[] encounters =
                    [
                        new(ayla, new Foe("Rat", Threat.Trivial)),
                        new(hurt, new Foe("Wolf", Threat.Normal)),
                        new(hurt, new Foe("Ash Tyrant", Threat.Boss)),
                        new(bram, new Foe("Ogre chief", Threat.Elite)),
                        new(bram, new Foe("Bandit", Threat.Normal)),
                        new(ayla, new Foe("Ash Tyrant", Threat.Boss)),
                    ];

                    foreach (Encounter encounter in encounters)
                    {
                        Console.WriteLine($"{encounter.Hero.Name} ({encounter.Hero.Health}) vs {encounter.Foe.Name}: {Plan(encounter)}");
                    }

                    static string Plan(Encounter encounter) => encounter switch
                    {
                        { Hero: { Health: < 20 }, Foe: { Threat: not Threat.Boss } } => "flee",
                        { Hero: { Health: < 20 } } => "drink a potion",
                        { Foe: { Threat: Threat.Trivial } } => "auto-resolve",
                        { Foe: { Threat: >= Threat.Elite }, Hero: { Companion: null } } => "find a companion first",
                        _ => "fight",
                    };

                    record Hero(string Name, int Health, string? Companion);

                    record Foe(string Name, Threat Threat);

                    record Encounter(Hero Hero, Foe Foe);

                    enum Threat
                    {
                        Trivial,
                        Normal,
                        Elite,
                        Boss,
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.15.4.d1",
                Prompt = "This should print `Grey wolf: dead`, `Bandit: staggering` and `Ogre: steady`. The compiler says **CS8510**: The pattern is unreachable. It has already been handled by a previous arm of the switch expression or it is impossible to match.",
                BrokenCode = """
                    Foe[] foes = [new Foe("Grey wolf", 0), new Foe("Bandit", 6), new Foe("Ogre", 40)];
                    foreach (Foe foe in foes)
                    {
                        string state = foe switch
                        {
                            { Health: < 10 } => "staggering",
                            { Health: 0 } => "dead",
                            _ => "steady",
                        };
                        Console.WriteLine($"{foe.Name}: {state}");
                    }

                    record Foe(string Name, int Health);
                    """,
                ExpectedOutput = "Grey wolf: dead\nBandit: staggering\nOgre: steady",
                Hint = "0 is less than 10, so the first arm takes the dead as well. The narrower test has to come first.",
                Solution = """
                    Foe[] foes = [new Foe("Grey wolf", 0), new Foe("Bandit", 6), new Foe("Ogre", 40)];
                    foreach (Foe foe in foes)
                    {
                        string state = foe switch
                        {
                            { Health: 0 } => "dead",
                            { Health: < 10 } => "staggering",
                            _ => "steady",
                        };
                        Console.WriteLine($"{foe.Name}: {state}");
                    }

                    record Foe(string Name, int Health);
                    """,
            },
            new DebugDrill
            {
                Id = "2.15.4.d2",
                Prompt = "A foe is easy prey if it's badly hurt (under 10 health) or running away. Only the bandit is called easy prey, but the wolf and the ogre are too. It should print `Bandit: easy prey`, `Wolf: easy prey`, `Ogre: easy prey` and `Wraith: a real fight`.",
                BrokenCode = """
                    Foe[] foes = [new Foe("Bandit", 6, true), new Foe("Wolf", 30, true), new Foe("Ogre", 8, false), new Foe("Wraith", 40, false)];
                    foreach (Foe foe in foes)
                    {
                        if (foe is { Health: < 10, Fleeing: true })
                        {
                            Console.WriteLine($"{foe.Name}: easy prey");
                        }
                        else
                        {
                            Console.WriteLine($"{foe.Name}: a real fight");
                        }
                    }

                    record Foe(string Name, int Health, bool Fleeing);
                    """,
                ExpectedOutput = "Bandit: easy prey\nWolf: easy prey\nOgre: easy prey\nWraith: a real fight",
                Hint = "The comma inside a property pattern means \"and\": both must match. For \"either\", write two property patterns and join them with or.",
                Solution = """
                    Foe[] foes = [new Foe("Bandit", 6, true), new Foe("Wolf", 30, true), new Foe("Ogre", 8, false), new Foe("Wraith", 40, false)];
                    foreach (Foe foe in foes)
                    {
                        if (foe is { Health: < 10 } or { Fleeing: true })
                        {
                            Console.WriteLine($"{foe.Name}: easy prey");
                        }
                        else
                        {
                            Console.WriteLine($"{foe.Name}: a real fight");
                        }
                    }

                    record Foe(string Name, int Health, bool Fleeing);
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does the empty property pattern `{ }` match?",
                null,
                ["Anything that isn't null", "Only objects with no properties", "Nothing at all", "Anything, null included"],
                0,
                "With no properties to test, only the null check is left. title is { } text is a null check that names the value."),
            new QuizQuestion(
                "When does `foe is { Health: 0, Fleeing: true }` match?",
                null,
                ["When the foe isn't null, its Health is 0 and it's fleeing", "When its Health is 0 or it's fleeing", "When either property exists", "Never: you can only test one property at a time"],
                0,
                "The comma means and. For either, write { Health: 0 } or { Fleeing: true }."),
            new QuizQuestion(
                "`Foe? foe = null;`. What does `foe is { Health: 0 }` do?",
                null,
                ["It's false: null never matches a property pattern", "It throws a NullReferenceException", "It's true, because a missing foe has no health", "It doesn't compile"],
                0,
                "The null check comes first, and nothing is read from a null."),
            new QuizQuestion(
                "What does `item is Weapon { Damage: > 10 } weapon` do?",
                null,
                ["Tests that item is a Weapon, then that its Damage is over 10, and names it weapon", "Creates a new Weapon with Damage 10", "Tests Damage first, then the type", "Sets weapon whether or not it matches"],
                0,
                "Type, property pattern, name: the name is only set when everything matched."),
            new QuizQuestion(
                "Which of these can't be the value in a property pattern?",
                null,
                ["An ordinary variable, such as { Health: maxHealth }", "A range, such as { Health: < 10 }", "Another property pattern, such as { Weapon: { Damage: 5 } }", "null, as in { Weapon: null }"],
                0,
                "Values in patterns must be constants. Compare with a variable in a when instead."),
        ],
        RecapCards =
        [
            new RecapCard("2.15.4.c1", "What is a property pattern?", "{ Property: pattern, ... }: it matches an object that isn't null when every listed property matches its own pattern."),
            new RecapCard("2.15.4.c2", "What does { } match, and why use it?", "Anything that isn't null. x is { } y is a null check that also gives you y."),
            new RecapCard("2.15.4.c3", "How do you test a type and its properties and keep the result?", "Type, then the property pattern, then a name: item is Weapon { Damage: >= 20 } weapon."),
            new RecapCard("2.15.4.c4", "Comma or or between property tests?", "A comma inside the braces means both must match. Two patterns joined with or, { A: 1 } or { B: 2 }, mean either."),
        ],
    };

    private static LessonContent ExtendedPropertyPatterns() => new()
    {
        LessonId = "2.15.5",
        Concept = """
            Nested property patterns get deep fast: `hero is { Weapon: { Damage: >= 20 } }`. C# 10 added a shorter way to write them, the **extended property pattern**: a dotted path straight to the property you care about.

            ```
            if (hero is { Weapon.Damage: >= 20 })
            ```

            That's exactly the same pattern as `{ Weapon: { Damage: >= 20 } }`, written the way you'd say it: "the hero's weapon's damage is at least 20".

            Think of giving directions. "Go to the inn, then go upstairs, then take the second door" and "inn, upstairs, second door" are the same route; the second is just quicker to say. And if the inn has burned down, you don't fall through the floor. You simply don't get there.

            **The rules:**

            - `{ A.B.C: pattern }` means `{ A: { B: { C: pattern } } }`. The compiler turns one into the other.
            - **Null anywhere along the path means no match.** Each step is checked before the next is read, so `{ Companion.Loyalty: >= 50 }` is simply false for a hero with no companion. No NullReferenceException, and no `?.` needed.
            - **Every step is a property or a field.** `{ Name.Length: > 10 }` is fine. Method calls and indexers aren't allowed: `{ Name.ToUpper(): "AYLA" }` doesn't compile.
            - **Paths and plain properties mix** in one pattern: `{ Health: > 0, Weapon.Damage: >= 20 }`. Every entry must match, as before.
            - **The same start can appear twice**: `{ Weapon.Damage: >= 20, Weapon.Name: not "Rusty knife" }`.
            - **Through a nullable value type**, the path reads the value inside. With `DateOnly? LastRest`, `{ LastRest.Month: 11 }` checks for a value, then reads its `Month`.
            - A type in front and a name at the end still work: `hero is Ranger { Pet.Name: "Ash" } ranger`.

            **Patterns or `?.`?** For a single test, `hero.Weapon?.Damage >= 20` works too: when the weapon is null, the left side is a null `int?`, and the comparison is false. The pattern wins when you test several things at once, and in switch arms, where each arm reads as a description:

            ```
            string note = quest switch
            {
                { Reward.Item.Rarity: >= Rarity.Rare } => "rare reward",
                { Giver.Faction: Faction.Wardens } => "Warden business",
                _ => "an ordinary job",
            };
            ```

            **The `not` trap.** `hero is not { Companion.Loyalty: >= 50 }` is true for a hero with no companion at all, because the whole pattern fails for them. If you mean "has a companion whose loyalty is below 50", say exactly that: `{ Companion.Loyalty: < 50 }`.

            Code style tools suggest the dotted form wherever you've nested a single property (the rule is called IDE0170), so you'll see it everywhere in modern code.

            **Errors to know:**

            - A misspelt step: 'Weapon' does not contain a definition for 'Dmg'.
            - A method call or an indexer in a path: not allowed. Test the property, or use a list pattern (lesson 2.15.7) for elements.
            - **CS8510**: an arm that earlier arms already cover.
            """,
        UnderTheHood = """
            **Pure rewriting.** There's no new machinery: the compiler rewrites every dotted path into nested property patterns before it does anything else. `{ Weapon.Damage: >= 20, Weapon.Name: not "Rusty knife" }` becomes two nested patterns that both start from `Weapon`: one testing its `Damage`, one its `Name`.

            **Each step is read once.** Both entries in that example start with `Weapon`, and the compiler treats them as the same read. It gets `hero.Weapon` once, checks it for null once, and then reads `Damage` and `Name` from it. In a switch, that sharing reaches across arms, so twenty arms that all start with `Quest.Giver` still read the giver once.

            **Null checks where they're needed.** A step whose type is a class or a nullable type gets a null check before the next step is read. A step whose type is a plain struct, such as `DateOnly` or `int`, can't be null, so it gets none. Through a nullable struct, the check is for a value, and the path continues from the value inside, which is why `LastRest.Month` reads `Month` from a `DateOnly`, not from the `DateOnly?`.

            **Why not methods?** A method can do anything: roll dice, write to a file, return something different each time. The compiler relies on being able to reorder and share reads in a pattern, which is only safe for reads that don't change anything. Properties and fields are meant to be exactly that, so they're the only steps a path can take.
            """,
        Examples =
        [
            new WorkedExample(
                "Shorter paths",
                """
                Hero[] party =
                [
                    new Hero("Ayla", new Weapon("Ember blade", 22), new Companion("Wren", 70)),
                    new Hero("Bram", null, new Companion("Moss", 30)),
                    new Hero("Corin", new Weapon("Oak staff", 9), null),
                ];

                foreach (Hero hero in party)
                {
                    if (hero is { Weapon.Damage: >= 20 })
                    {
                        Console.WriteLine($"{hero.Name} is ready for the boss.");
                    }

                    if (hero is { Companion.Loyalty: < 50 })
                    {
                        Console.WriteLine($"{hero.Name}'s companion is losing faith.");
                    }
                }

                record Weapon(string Name, int Damage);

                record Companion(string Name, int Loyalty);

                record Hero(string Name, Weapon? Weapon, Companion? Companion);
                """,
                """
                It prints:

                ```
                Ayla is ready for the boss.
                Bram's companion is losing faith.
                ```

                - `{ Weapon.Damage: >= 20 }` reads like a sentence. Bram has no weapon, so the path stops at null and the pattern quietly fails.
                - Corin has no companion, so `{ Companion.Loyalty: < 50 }` fails for him too. Only Bram's companion, with 30 loyalty, matches.
                - Neither test needs `?.`, `!` or a separate null check.

                Rewrite the first test as `{ Weapon: { Damage: >= 20 } }`. It behaves exactly the same: it's the same pattern.
                """),
            new WorkedExample(
                "A quest board",
                """
                Quest[] board =
                [
                    new Quest("Z01-Q003", "Wolves at the mill", new Npc("Hedda", Faction.Wardens), new Reward(40, null)),
                    new Quest("Z01-Q007", "The drowned bell", new Npc("Old Tam", Faction.Fishers), new Reward(90, new Item("Bell-iron ring", Rarity.Rare))),
                    new Quest("Z01-Q012", "Ash in the well", new Npc("Captain Rook", Faction.Wardens), new Reward(120, new Item("Warden's cloak", Rarity.Uncommon))),
                ];

                foreach (Quest quest in board)
                {
                    string note = quest switch
                    {
                        { Reward.Item.Rarity: >= Rarity.Rare } => "rare reward",
                        { Giver.Faction: Faction.Wardens, Reward.Gold: >= 100 } => "the Wardens pay well",
                        { Giver.Faction: Faction.Wardens } => "Warden business",
                        _ => "an ordinary job",
                    };
                    Console.WriteLine($"{quest.Id} {quest.Title}: {note}");
                }

                record Item(string Name, Rarity Rarity);

                record Reward(int Gold, Item? Item);

                record Npc(string Name, Faction Faction);

                record Quest(string Id, string Title, Npc Giver, Reward Reward);

                enum Faction
                {
                    Wardens,
                    Fishers,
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
                Z01-Q003 Wolves at the mill: Warden business
                Z01-Q007 The drowned bell: rare reward
                Z01-Q012 Ash in the well: the Wardens pay well
                ```

                - `Reward.Item.Rarity` is three steps deep. The first quest's reward has no item, so that arm fails for it without a crash.
                - The second arm mixes two paths, and both must match: a Warden quest paying 100 gold or more.
                - The quest ids tell the truth: Z01-Q012 is zone 1, quest 12, so a list of them sorts and searches easily.

                Give the first quest an item: `new Reward(40, new Item("Mill key", Rarity.Common))`. Its note doesn't change, because a common item fails `>= Rarity.Rare`.
                """),
            new WorkedExample(
                "Patterns, ?. and nullable structs",
                """
                Hero[] party = [new Hero("Ayla", new Weapon("Ember blade", 22), new DateOnly(2026, 11, 30)), new Hero("Bram", null, null)];
                foreach (Hero hero in party)
                {
                    bool byPattern = hero is { Weapon.Damage: >= 20 };
                    bool byOperator = hero.Weapon?.Damage >= 20;
                    string rest = hero is { LastRest.Month: 11 } ? "rested in November" : "no rest in November";
                    Console.WriteLine($"{hero.Name}: {byPattern}, {byOperator}, {rest}");
                }

                record Weapon(string Name, int Damage);

                record Hero(string Name, Weapon? Weapon, DateOnly? LastRest);
                """,
                """
                It prints:

                ```
                Ayla: True, True, rested in November
                Bram: False, False, no rest in November
                ```

                - The pattern and the `?.` version agree. For Bram, `hero.Weapon?.Damage` is a null `int?`, and comparing a null with 20 gives false.
                - `LastRest` is a `DateOnly?`. The path checks that it holds a date, then reads `Month` from the date inside.

                Add a second test to the pattern: `{ Weapon.Damage: >= 20, LastRest.Month: 11 }`. With `?.`, the same test needs two comparisons and an `&&`.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Hero bram = new("Bram", null);
                Console.WriteLine(bram is { Weapon.Damage: > 10 } ? "armed" : "unarmed");

                record Weapon(string Name, int Damage);

                record Hero(string Name, Weapon? Weapon);
                """,
                "What does this print?",
                ["unarmed", "armed", "It crashes with a NullReferenceException", "Nothing: warning CS8602 stops it"],
                0,
                "The path stops at the null weapon, so the pattern doesn't match. Nothing is read from null."),
            new PredictQuestion(
                """
                Hero ayla = new("Ayla", new Weapon("Ember blade", 22));
                Console.WriteLine(ayla is { Name.Length: > 4 });
                Console.WriteLine(ayla is { Weapon.Name.Length: > 4 });
                """,
                "What does this print?",
                ["False, then True", "True, then True", "True, then False", "Nothing: a path can only have one dot"],
                0,
                "\"Ayla\" has exactly 4 letters, which isn't more than 4. \"Ember blade\" has 11. Paths can be as deep as you like."),
            new PredictQuestion(
                """
                Hero[] party = [new Hero("Ayla", new Companion("Wren", 70)), new Hero("Corin", null)];
                foreach (Hero hero in party)
                {
                    if (hero is not { Companion.Loyalty: >= 50 })
                    {
                        Console.WriteLine(hero.Name);
                    }
                }
                """,
                "What does this print?",
                ["Corin", "Nothing", "Ayla", "Ayla and Corin"],
                0,
                "Corin has no companion, so the pattern fails for him, and not turns that into true."),
            new PredictQuestion(
                """
                Console.WriteLine(hero is { Name.ToUpper(): "AYLA" });
                """,
                "What happens?",
                ["It doesn't compile: a path can only use properties and fields", "It prints True for Ayla", "It prints False every time", "It compiles with a warning"],
                0,
                "Method calls aren't allowed in a path. Compare the name with the right case, or lower the input's case first."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.15.5.e1",
                Tier = ExerciseTier.Core,
                Title = "Flatten the path",
                Prompt = """
                    Rewrite the nested pattern `{ Weapon: { Damage: >= 20 } }` as an extended property pattern, `{ Weapon.Damage: >= 20 }`. It should still print:

                    ```
                    Ayla is ready for the boss.
                    Dagny is ready for the boss.
                    ```
                    """,
                StarterCode = """
                    Hero[] party = [new Hero("Ayla", new Weapon("Ember blade", 22)), new Hero("Bram", null), new Hero("Corin", new Weapon("Oak staff", 9)), new Hero("Dagny", new Weapon("Warhammer", 30))];
                    foreach (Hero hero in party)
                    {
                        if (hero is { Weapon: { Damage: >= 20 } })
                        {
                            Console.WriteLine($"{hero.Name} is ready for the boss.");
                        }
                    }

                    record Weapon(string Name, int Damage);

                    record Hero(string Name, Weapon? Weapon);
                    """,
                ExpectedOutput = "Ayla is ready for the boss.\nDagny is ready for the boss.",
                MustContain = ["{ Weapon.Damage: >= 20 }"],
                MustNotContain = ["Weapon: {"],
                Hint = "Join the two property names with a dot, and drop the inner braces.",
                Solution = """
                    Hero[] party = [new Hero("Ayla", new Weapon("Ember blade", 22)), new Hero("Bram", null), new Hero("Corin", new Weapon("Oak staff", 9)), new Hero("Dagny", new Weapon("Warhammer", 30))];
                    foreach (Hero hero in party)
                    {
                        if (hero is { Weapon.Damage: >= 20 })
                        {
                            Console.WriteLine($"{hero.Name} is ready for the boss.");
                        }
                    }

                    record Weapon(string Name, int Damage);

                    record Hero(string Name, Weapon? Weapon);
                    """,
            },
            new Exercise
            {
                Id = "2.15.5.e2",
                Tier = ExerciseTier.Core,
                Title = "Loyal companions",
                Prompt = """
                    Corin has no companion, so `hero.Companion!.Loyalty` crashes with a **NullReferenceException**. Test with an extended property pattern instead, `hero is { Companion.Loyalty: >= 50 }`. It should print:

                    ```
                    Ayla has a loyal companion.
                    Dagny has a loyal companion.
                    ```
                    """,
                StarterCode = """
                    Hero[] party =
                    [
                        new Hero("Ayla", new Companion("Wren", 70)),
                        new Hero("Bram", new Companion("Moss", 30)),
                        new Hero("Corin", null),
                        new Hero("Dagny", new Companion("Fen", 50)),
                    ];

                    foreach (Hero hero in party)
                    {
                        if (hero.Companion!.Loyalty >= 50)
                        {
                            Console.WriteLine($"{hero.Name} has a loyal companion.");
                        }
                    }

                    record Companion(string Name, int Loyalty);

                    record Hero(string Name, Companion? Companion);
                    """,
                ExpectedOutput = "Ayla has a loyal companion.\nDagny has a loyal companion.",
                MustContain = ["Companion.Loyalty: >= 50"],
                MustNotContain = ["!."],
                Hint = "The path checks Companion for null before reading Loyalty, so Corin simply doesn't match.",
                Solution = """
                    Hero[] party =
                    [
                        new Hero("Ayla", new Companion("Wren", 70)),
                        new Hero("Bram", new Companion("Moss", 30)),
                        new Hero("Corin", null),
                        new Hero("Dagny", new Companion("Fen", 50)),
                    ];

                    foreach (Hero hero in party)
                    {
                        if (hero is { Companion.Loyalty: >= 50 })
                        {
                            Console.WriteLine($"{hero.Name} has a loyal companion.");
                        }
                    }

                    record Companion(string Name, int Loyalty);

                    record Hero(string Name, Companion? Companion);
                    """,
            },
            new Exercise
            {
                Id = "2.15.5.e3",
                Tier = ExerciseTier.Core,
                Title = "Names that fit the strip",
                Prompt = """
                    The status strip only has room for 10 letters. When a foe's name is longer than that, show its first 10 letters and `...`. Test the length with `foe is { Name.Length: > 10 }`, and cut the name with `foe.Name[..10]`. It should print:

                    ```
                    Grey wolf
                    Ash wraith...
                    Bandit
                    Ogre chief...
                    ```
                    """,
                StarterCode = """
                    Foe[] foes = [new Foe("Grey wolf"), new Foe("Ash wraith of the Hollow"), new Foe("Bandit"), new Foe("Ogre chieftain")];
                    foreach (Foe foe in foes)
                    {
                        Console.WriteLine(foe.Name);
                    }

                    record Foe(string Name);
                    """,
                ExpectedOutput = "Grey wolf\nAsh wraith...\nBandit\nOgre chief...",
                MustContain = ["Name.Length: > 10"],
                Hint = "string shown = foe is { Name.Length: > 10 } ? foe.Name[..10] + \"...\" : foe.Name;. A range on a string (lesson 1.9.6) gives a new, shorter string.",
                Solution = """
                    Foe[] foes = [new Foe("Grey wolf"), new Foe("Ash wraith of the Hollow"), new Foe("Bandit"), new Foe("Ogre chieftain")];
                    foreach (Foe foe in foes)
                    {
                        string shown = foe is { Name.Length: > 10 } ? foe.Name[..10] + "..." : foe.Name;
                        Console.WriteLine(shown);
                    }

                    record Foe(string Name);
                    """,
            },
            new Exercise
            {
                Id = "2.15.5.e4",
                Tier = ExerciseTier.Core,
                Title = "Well-paid Warden work",
                Prompt = """
                    List only Warden quests that pay 100 gold or more. The test only checks the faction. Replace it with one pattern with two paths, `quest is { Giver.Faction: Faction.Wardens, Reward.Gold: >= 100 }`. It should print:

                    ```
                    Z01-Q012 Ash in the well
                    Z02-Q004 The broken watchtower
                    ```
                    """,
                StarterCode = """
                    Quest[] board =
                    [
                        new Quest("Z01-Q003", "Wolves at the mill", new Npc("Hedda", Faction.Wardens), new Reward(40)),
                        new Quest("Z01-Q007", "The drowned bell", new Npc("Old Tam", Faction.Fishers), new Reward(150)),
                        new Quest("Z01-Q012", "Ash in the well", new Npc("Captain Rook", Faction.Wardens), new Reward(120)),
                        new Quest("Z02-Q004", "The broken watchtower", new Npc("Hedda", Faction.Wardens), new Reward(100)),
                    ];

                    foreach (Quest quest in board)
                    {
                        if (quest.Giver.Faction == Faction.Wardens)
                        {
                            Console.WriteLine($"{quest.Id} {quest.Title}");
                        }
                    }

                    record Reward(int Gold);

                    record Npc(string Name, Faction Faction);

                    record Quest(string Id, string Title, Npc Giver, Reward Reward);

                    enum Faction
                    {
                        Wardens,
                        Fishers,
                    }
                    """,
                ExpectedOutput = "Z01-Q012 Ash in the well\nZ02-Q004 The broken watchtower",
                MustContain = ["Giver.Faction: Faction.Wardens", "Reward.Gold: >= 100"],
                MustNotContain = ["=="],
                Hint = "Two paths in one pair of braces, separated by a comma: both have to match. The watchtower pays exactly 100, which counts.",
                Solution = """
                    Quest[] board =
                    [
                        new Quest("Z01-Q003", "Wolves at the mill", new Npc("Hedda", Faction.Wardens), new Reward(40)),
                        new Quest("Z01-Q007", "The drowned bell", new Npc("Old Tam", Faction.Fishers), new Reward(150)),
                        new Quest("Z01-Q012", "Ash in the well", new Npc("Captain Rook", Faction.Wardens), new Reward(120)),
                        new Quest("Z02-Q004", "The broken watchtower", new Npc("Hedda", Faction.Wardens), new Reward(100)),
                    ];

                    foreach (Quest quest in board)
                    {
                        if (quest is { Giver.Faction: Faction.Wardens, Reward.Gold: >= 100 })
                        {
                            Console.WriteLine($"{quest.Id} {quest.Title}");
                        }
                    }

                    record Reward(int Gold);

                    record Npc(string Name, Faction Faction);

                    record Quest(string Id, string Title, Npc Giver, Reward Reward);

                    enum Faction
                    {
                        Wardens,
                        Fishers,
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.15.5.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Rare rewards only",
                Prompt = """
                    Some rewards have no item, so `quest.Reward.Item!.Rarity` crashes with a **NullReferenceException** on the first quest. Use a three-step path, `quest is { Reward.Item.Rarity: >= Rarity.Rare }`. It should print:

                    ```
                    The drowned bell: Bell-iron ring
                    The ninth door: Crown of the Ash King
                    ```
                    """,
                StarterCode = """
                    Quest[] board =
                    [
                        new Quest("Wolves at the mill", new Reward(40, null)),
                        new Quest("The drowned bell", new Reward(90, new Item("Bell-iron ring", Rarity.Rare))),
                        new Quest("Ash in the well", new Reward(120, new Item("Warden's cloak", Rarity.Uncommon))),
                        new Quest("The ninth door", new Reward(300, new Item("Crown of the Ash King", Rarity.Legendary))),
                    ];

                    foreach (Quest quest in board)
                    {
                        if (quest.Reward.Item!.Rarity >= Rarity.Rare)
                        {
                            Console.WriteLine($"{quest.Title}: {quest.Reward.Item.Name}");
                        }
                    }

                    record Item(string Name, Rarity Rarity);

                    record Reward(int Gold, Item? Item);

                    record Quest(string Title, Reward Reward);

                    enum Rarity
                    {
                        Common,
                        Uncommon,
                        Rare,
                        Epic,
                        Legendary,
                    }
                    """,
                ExpectedOutput = "The drowned bell: Bell-iron ring\nThe ninth door: Crown of the Ash King",
                MustContain = ["Reward.Item.Rarity: >= Rarity.Rare"],
                MustNotContain = ["!."],
                Hint = "The path stops at a null item instead of reading through it. Inside the if, read the name with quest.Reward.Item?.Name, which needs no !.",
                Solution = """
                    Quest[] board =
                    [
                        new Quest("Wolves at the mill", new Reward(40, null)),
                        new Quest("The drowned bell", new Reward(90, new Item("Bell-iron ring", Rarity.Rare))),
                        new Quest("Ash in the well", new Reward(120, new Item("Warden's cloak", Rarity.Uncommon))),
                        new Quest("The ninth door", new Reward(300, new Item("Crown of the Ash King", Rarity.Legendary))),
                    ];

                    foreach (Quest quest in board)
                    {
                        if (quest is { Reward.Item.Rarity: >= Rarity.Rare })
                        {
                            Console.WriteLine($"{quest.Title}: {quest.Reward.Item?.Name}");
                        }
                    }

                    record Item(string Name, Rarity Rarity);

                    record Reward(int Gold, Item? Item);

                    record Quest(string Title, Reward Reward);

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
                Id = "2.15.5.e6",
                Tier = ExerciseTier.Stretch,
                Title = "The status strip",
                Prompt = """
                    Write `Status` as a switch expression on `hero`, mixing plain properties and paths. In order: `{ Health: <= 0 }` is `down`, `{ Resource.Amount: 0 }` is `out of {kind}` (the resource's `Kind`), `{ Health: < 30, Resource.Amount: < 20 }` is `in trouble`, and anything else is `fighting fit`. It should print:

                    ```
                    Ayla: out of mana
                    Bram: in trouble
                    Corin: down
                    Dagny: fighting fit
                    ```
                    """,
                StarterCode = """
                    Hero[] party =
                    [
                        new Hero("Ayla", 80, new Resource("mana", 0)),
                        new Hero("Bram", 20, new Resource("rage", 10)),
                        new Hero("Corin", 0, new Resource("focus", 50)),
                        new Hero("Dagny", 25, new Resource("faith", 60)),
                    ];

                    foreach (Hero hero in party)
                    {
                        Console.WriteLine($"{hero.Name}: {Status(hero)}");
                    }

                    static string Status(Hero hero) => "fighting fit";

                    record Resource(string Kind, int Amount);

                    record Hero(string Name, int Health, Resource Resource);
                    """,
                ExpectedOutput = "Ayla: out of mana\nBram: in trouble\nCorin: down\nDagny: fighting fit",
                MustContain = ["hero switch", "Resource.Amount: 0", "Health: < 30, Resource.Amount: < 20"],
                Hint = "Four arms. The second one's text uses the hero's resource: $\"out of {hero.Resource.Kind}\". Dagny has 25 health, but her faith is above 20, so she isn't in trouble.",
                Solution = """
                    Hero[] party =
                    [
                        new Hero("Ayla", 80, new Resource("mana", 0)),
                        new Hero("Bram", 20, new Resource("rage", 10)),
                        new Hero("Corin", 0, new Resource("focus", 50)),
                        new Hero("Dagny", 25, new Resource("faith", 60)),
                    ];

                    foreach (Hero hero in party)
                    {
                        Console.WriteLine($"{hero.Name}: {Status(hero)}");
                    }

                    static string Status(Hero hero) => hero switch
                    {
                        { Health: <= 0 } => "down",
                        { Resource.Amount: 0 } => $"out of {hero.Resource.Kind}",
                        { Health: < 30, Resource.Amount: < 20 } => "in trouble",
                        _ => "fighting fit",
                    };

                    record Resource(string Kind, int Amount);

                    record Hero(string Name, int Health, Resource Resource);
                    """,
            },
            new Exercise
            {
                Id = "2.15.5.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Ready for the raid",
                Prompt = """
                    Replace the two `?.` comparisons and the `&&` with one pattern: `hero is { Weapon.Damage: >= 20, Companion.Loyalty: >= 50 }`. It should still print:

                    ```
                    Ready for the raid: Ayla
                    Ready for the raid: Dagny
                    ```
                    """,
                StarterCode = """
                    Hero[] party =
                    [
                        new Hero("Ayla", new Weapon("Ember blade", 22), new Companion("Wren", 70)),
                        new Hero("Bram", null, new Companion("Moss", 80)),
                        new Hero("Corin", new Weapon("Warhammer", 30), null),
                        new Hero("Dagny", new Weapon("Ash spear", 24), new Companion("Fen", 55)),
                    ];

                    foreach (Hero hero in party)
                    {
                        if (hero.Weapon?.Damage >= 20 && hero.Companion?.Loyalty >= 50)
                        {
                            Console.WriteLine($"Ready for the raid: {hero.Name}");
                        }
                    }

                    record Weapon(string Name, int Damage);

                    record Companion(string Name, int Loyalty);

                    record Hero(string Name, Weapon? Weapon, Companion? Companion);
                    """,
                ExpectedOutput = "Ready for the raid: Ayla\nReady for the raid: Dagny",
                MustContain = ["Weapon.Damage: >= 20, Companion.Loyalty: >= 50"],
                MustNotContain = ["?.", "&&"],
                Hint = "Both paths go inside one pair of braces, separated by a comma. Each stops quietly at a null.",
                Solution = """
                    Hero[] party =
                    [
                        new Hero("Ayla", new Weapon("Ember blade", 22), new Companion("Wren", 70)),
                        new Hero("Bram", null, new Companion("Moss", 80)),
                        new Hero("Corin", new Weapon("Warhammer", 30), null),
                        new Hero("Dagny", new Weapon("Ash spear", 24), new Companion("Fen", 55)),
                    ];

                    foreach (Hero hero in party)
                    {
                        if (hero is { Weapon.Damage: >= 20, Companion.Loyalty: >= 50 })
                        {
                            Console.WriteLine($"Ready for the raid: {hero.Name}");
                        }
                    }

                    record Weapon(string Name, int Damage);

                    record Companion(string Name, int Loyalty);

                    record Hero(string Name, Weapon? Weapon, Companion? Companion);
                    """,
            },
            new Exercise
            {
                Id = "2.15.5.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Talk at the campfire",
                Prompt = """
                    Each evening at camp, a companion has something to say, depending on their loyalty and their personal quest. Write `CampTalk` as a switch expression on `companion`, with extended property patterns such as `Quest.Beat: 0`, and no `if`, `&&` or `!`. The rules, in order:

                    - loyalty below 20: `{name} sits apart from the fire.`
                    - no personal quest: `{name} sharpens a blade in silence.`
                    - the quest is at beat 0: `{name} has something to ask you.`
                    - the quest is at beat 5 or later: `{name} talks about home, now the debt is paid.`
                    - loyalty 80 or more and the quest at beat 3 or later: `{name} trusts you with a secret.`
                    - any other quest: `{name} wants to talk about {title}.` (name the quest in this arm, with `Quest: { } quest`, to read its title).

                    It should print:

                    ```
                    Wren trusts you with a secret.
                    Moss sits apart from the fire.
                    Fen sharpens a blade in silence.
                    Ilse has something to ask you.
                    Tobin talks about home, now the debt is paid.
                    Rook wants to talk about the wolves at the mill.
                    ```
                    """,
                StarterCode = """
                    Companion[] camp =
                    [
                        new Companion("Wren", 85, new PersonalQuest("the drowned bell", 3)),
                        new Companion("Moss", 10, new PersonalQuest("ash in the well", 2)),
                        new Companion("Fen", 50, null),
                        new Companion("Ilse", 60, new PersonalQuest("her brother's sword", 0)),
                        new Companion("Tobin", 70, new PersonalQuest("the miller's debt", 5)),
                        new Companion("Rook", 55, new PersonalQuest("the wolves at the mill", 2)),
                    ];

                    foreach (Companion companion in camp)
                    {
                        Console.WriteLine(CampTalk(companion));
                    }

                    static string CampTalk(Companion companion) => $"{companion.Name} sharpens a blade in silence.";

                    record PersonalQuest(string Title, int Beat);

                    record Companion(string Name, int Loyalty, PersonalQuest? Quest);
                    """,
                ExpectedOutput = "Wren trusts you with a secret.\nMoss sits apart from the fire.\nFen sharpens a blade in silence.\nIlse has something to ask you.\nTobin talks about home, now the debt is paid.\nRook wants to talk about the wolves at the mill.",
                MustContain = ["companion switch", "Quest.Beat: 0", "Quest.Beat: >= 5", "Quest: { } quest"],
                MustNotContain = ["if (", "&&", "!."],
                Hint = "Six arms, one per rule. The fifth is { Loyalty: >= 80, Quest.Beat: >= 3 }. The last, { Quest: { } quest }, covers every companion the others didn't, so no _ is needed.",
                Solution = """
                    Companion[] camp =
                    [
                        new Companion("Wren", 85, new PersonalQuest("the drowned bell", 3)),
                        new Companion("Moss", 10, new PersonalQuest("ash in the well", 2)),
                        new Companion("Fen", 50, null),
                        new Companion("Ilse", 60, new PersonalQuest("her brother's sword", 0)),
                        new Companion("Tobin", 70, new PersonalQuest("the miller's debt", 5)),
                        new Companion("Rook", 55, new PersonalQuest("the wolves at the mill", 2)),
                    ];

                    foreach (Companion companion in camp)
                    {
                        Console.WriteLine(CampTalk(companion));
                    }

                    static string CampTalk(Companion companion) => companion switch
                    {
                        { Loyalty: < 20 } => $"{companion.Name} sits apart from the fire.",
                        { Quest: null } => $"{companion.Name} sharpens a blade in silence.",
                        { Quest.Beat: 0 } => $"{companion.Name} has something to ask you.",
                        { Quest.Beat: >= 5 } => $"{companion.Name} talks about home, now the debt is paid.",
                        { Loyalty: >= 80, Quest.Beat: >= 3 } => $"{companion.Name} trusts you with a secret.",
                        { Quest: { } quest } => $"{companion.Name} wants to talk about {quest.Title}.",
                    };

                    record PersonalQuest(string Title, int Beat);

                    record Companion(string Name, int Loyalty, PersonalQuest? Quest);
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.15.5.d1",
                Prompt = "This should print `Ayla is ready for the boss.` and nothing for Bram, who has no weapon. Instead it crashes with a **NullReferenceException**.",
                BrokenCode = """
                    Hero[] party = [new Hero("Ayla", new Weapon("Ember blade", 22)), new Hero("Bram", null)];
                    foreach (Hero hero in party)
                    {
                        if (hero.Weapon!.Damage >= 20)
                        {
                            Console.WriteLine($"{hero.Name} is ready for the boss.");
                        }
                    }

                    record Weapon(string Name, int Damage);

                    record Hero(string Name, Weapon? Weapon);
                    """,
                ExpectedOutput = "Ayla is ready for the boss.",
                Hint = "The ! only told the compiler not to warn; Bram's weapon is still null when it's read. A path in a pattern stops at the null instead of reading through it.",
                Solution = """
                    Hero[] party = [new Hero("Ayla", new Weapon("Ember blade", 22)), new Hero("Bram", null)];
                    foreach (Hero hero in party)
                    {
                        if (hero is { Weapon.Damage: >= 20 })
                        {
                            Console.WriteLine($"{hero.Name} is ready for the boss.");
                        }
                    }

                    record Weapon(string Name, int Damage);

                    record Hero(string Name, Weapon? Weapon);
                    """,
            },
            new DebugDrill
            {
                Id = "2.15.5.d2",
                Prompt = "This should list the heroes whose companion is losing faith: a companion with loyalty below 50. It should print only `Bram: talk to Moss`, but when it reaches Corin, who has no companion, it crashes with a **NullReferenceException**.",
                BrokenCode = """
                    Hero[] party =
                    [
                        new Hero("Ayla", new Companion("Wren", 70)),
                        new Hero("Bram", new Companion("Moss", 30)),
                        new Hero("Corin", null),
                    ];

                    foreach (Hero hero in party)
                    {
                        if (hero is not { Companion.Loyalty: >= 50 })
                        {
                            Console.WriteLine($"{hero.Name}: talk to {hero.Companion!.Name}");
                        }
                    }

                    record Companion(string Name, int Loyalty);

                    record Hero(string Name, Companion? Companion);
                    """,
                ExpectedOutput = "Bram: talk to Moss",
                Hint = "not { Companion.Loyalty: >= 50 } is also true when there's no companion at all. Say what you mean: a companion whose loyalty is below 50. Name the companion in the pattern to drop the !.",
                Solution = """
                    Hero[] party =
                    [
                        new Hero("Ayla", new Companion("Wren", 70)),
                        new Hero("Bram", new Companion("Moss", 30)),
                        new Hero("Corin", null),
                    ];

                    foreach (Hero hero in party)
                    {
                        if (hero is { Companion: { Loyalty: < 50 } companion })
                        {
                            Console.WriteLine($"{hero.Name}: talk to {companion.Name}");
                        }
                    }

                    record Companion(string Name, int Loyalty);

                    record Hero(string Name, Companion? Companion);
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Which pattern is exactly the same as `{ Weapon.Damage: >= 20 }`?",
                null,
                ["{ Weapon: { Damage: >= 20 } }", "{ Weapon: >= 20 }", "{ Damage: >= 20 }", "{ Weapon?.Damage: >= 20 }"],
                0,
                "The compiler rewrites each dotted path into nested property patterns."),
            new QuizQuestion(
                "A hero's `Weapon` is null. What does `hero is { Weapon.Damage: > 0 }` give?",
                null,
                ["false", "true", "A NullReferenceException", "A compile error"],
                0,
                "Each step is null-checked before the next is read, and a null step means no match."),
            new QuizQuestion(
                "Which of these can't appear in an extended property path?",
                null,
                ["A method call, such as Name.Trim()", "A property of a property, such as Weapon.Name", "A string's Length", "A field"],
                0,
                "Every step must be a readable property or field. Method calls and indexers aren't allowed."),
            new QuizQuestion(
                "Corin has no companion. Is `corin is not { Companion.Loyalty: >= 50 }` true?",
                null,
                ["Yes: the pattern fails at the null companion, and not makes that true", "No: null never matches anything", "It throws a NullReferenceException", "It doesn't compile with not"],
                0,
                "That's the not trap. For \"has a companion with low loyalty\", write { Companion.Loyalty: < 50 }."),
            new QuizQuestion(
                "With `DateOnly? LastRest`, what does `{ LastRest.Month: 11 }` do?",
                null,
                ["Checks LastRest holds a date, then tests the Month of that date", "Doesn't compile: DateOnly? has no Month", "Throws when LastRest is null", "Tests the Month of the nullable itself, which is always 0"],
                0,
                "Through a nullable value type, the path checks for a value and continues from the value inside."),
        ],
        RecapCards =
        [
            new RecapCard("2.15.5.c1", "What is an extended property pattern?", "A dotted path in a property pattern, such as { Weapon.Damage: >= 20 }. It's the same as { Weapon: { Damage: >= 20 } }."),
            new RecapCard("2.15.5.c2", "What happens at a null step in a path?", "The pattern doesn't match. Each step is null-checked before the next is read, so nothing crashes."),
            new RecapCard("2.15.5.c3", "What can a path step be?", "Only a readable property or field. No method calls and no indexers."),
            new RecapCard("2.15.5.c4", "Why is is not { A.B: x } a trap?", "It's also true when A is null. To mean \"A exists and B isn't x\", write { A.B: not x } or the opposite range."),
        ],
    };

    private static LessonContent PositionalPatterns() => new()
    {
        LessonId = "2.15.6",
        Concept = """
            Lesson 2.3.7 taught you to take an object apart with a `Deconstruct` method, and positional records (lesson 2.9.5) get one for free. A **positional pattern** uses the same idea to match: it takes the value apart and tests each piece, in order.

            ```
            if (spot is (0, 0))
            {
                Console.WriteLine("You're back at the waystone.");
            }
            ```

            It works on **tuples** (lesson 1.16.5) and on any type with a suitable `Deconstruct`.

            Think of a lock with three dials. Nobody names the dials; everyone knows the first is on the left. "3, 7, 1" means left dial 3, middle 7, right 1. A positional pattern reads the same way: by position.

            **The rules:**

            - Brackets, with one pattern per piece, in the order of the tuple's elements or the `Deconstruct`'s `out` parameters: `hit is (>= 30, true)`.
            - Each piece is a whole pattern: a constant, a range, `and`, `or` and `not`, a type, a property pattern, another positional pattern, or `_` to skip it.
            - **The count must match.** A tuple with two elements needs exactly two pieces, or it's **CS8502**. A type needs a `Deconstruct` with that many `out` parameters.
            - **To keep a piece, give it a type and a name**: `(int damage, true)`. Lesson 2.15.8 shows a shorter way.
            - **A type can go in front**: `move is Strike(_, >= 20)` tests that the move is a `Strike`, then takes it apart. That's how you match a record stored as its base type.
            - **Names can label the pieces**: `hit is (Damage: >= 30, Critical: true)`. They must match the tuple's element names or the `Deconstruct`'s parameter names, or it's **CS8517** (for a `Deconstruct`) or **CS8516** (for a tuple).
            - A positional pattern never matches null.

            **Switching on a tuple** matches several values at once. Make the tuple on the spot and lay the arms out like a table:

            ```
            string result = (attack, ward) switch
            {
                (Element.Fire, Element.Frost) => "melts through",
                (Element.Frost, Element.Fire) => "fizzles out",
                (_, Element.None) => "hits cleanly",
                _ => "glances off",
            };
            ```

            Each row is one rule, and `_` stands for "anything" in its column. That replaces a nest of `if`s with something you can check at a glance.

            **Positional or property?** Positional patterns are short, but they depend on order: `(30, true)` doesn't say which is the damage. Use them when the order is obvious, as with coordinates, dice or a tuple you made a line earlier. When a reader would have to look up what each position means, a property pattern with names is kinder.

            **Errors to know:**

            - **CS8502**: Matching the tuple type requires a certain number of subpatterns, and the pattern has a different number.
            - No suitable 'Deconstruct' was found: the type has no `Deconstruct` with that many `out` parameters.
            - **CS8516** and **CS8517**: a name in the pattern that doesn't match the tuple's elements or the `Deconstruct`'s parameters.
            - **CS8510**: a row of the table that earlier rows already cover.
            """,
        UnderTheHood = """
            **Tuples are read directly.** A tuple's elements are fields, `Item1`, `Item2` and so on, so a positional pattern on a tuple just reads them. When you switch on a tuple you made on the spot, as in `(attack, ward) switch`, the compiler doesn't even need to build the tuple: it can test `attack` and `ward` directly.

            **Other types call Deconstruct.** For a record or a class, the compiler checks for null, calls `Deconstruct` once with hidden variables for the `out` parameters, and then tests those variables. Like property getters, `Deconstruct` is assumed to be a plain read: in a switch, the compiler may call it once and use the pieces for every arm.

            **Types first.** `move is Strike(_, >= 20)` is a type test, then the `Deconstruct` call on the result, then the tests on the pieces. A `_` piece costs nothing beyond the `Deconstruct` call itself: it isn't tested at all.

            **Tables are checked.** The compiler checks a tuple switch row by row against every combination. For `(bool, bool)`, it knows there are exactly four, so `(true, true)`, `(true, false)`, `(false, _)` cover everything with no `_` row. For enums and numbers, the combinations are endless, so a final `_` row is usually needed. And a row that earlier rows already cover is CS8510, which catches rules in the wrong order.
            """,
        Examples =
        [
            new WorkedExample(
                "Where am I?",
                """
                (int X, int Y)[] steps = [(0, 0), (0, -2), (3, 0), (2, 5), (-1, -1)];
                foreach (var spot in steps)
                {
                    string where = spot switch
                    {
                        (0, 0) => "at the waystone",
                        (0, < 0) => "due north",
                        (0, > 0) => "due south",
                        (> 0, 0) => "due east",
                        (< 0, 0) => "due west",
                        _ => "off the road",
                    };
                    Console.WriteLine($"{spot}: {where}");
                }
                """,
                """
                It prints:

                ```
                (0, 0): at the waystone
                (0, -2): due north
                (3, 0): due east
                (2, 5): off the road
                (-1, -1): off the road
                ```

                - Each arm has two pieces: one for `X`, one for `Y`. On this map, as on a screen, Y grows going south.
                - `(0, < 0)` means "X is exactly 0 and Y is below 0": straight up the north road.
                - Anything with neither piece at 0 is off the roads, and falls to `_`.

                Change the first arm to `(0, 0, 0)`. It's CS8502: the tuple has two elements, and the pattern has three pieces.
                """),
            new WorkedExample(
                "Records take themselves apart",
                """
                Hit[] hits = [new Hit(0, false), new Hit(34, true), new Hit(12, true), new Hit(18, false)];
                foreach (Hit hit in hits)
                {
                    Console.WriteLine(Describe(hit));
                }

                static string Describe(Hit hit) => hit switch
                {
                    (0, _) => "You miss.",
                    (>= 30, true) => $"A crushing critical: {hit.Damage} damage!",
                    (int damage, true) => $"A critical: {damage} damage.",
                    (int damage, false) => $"You hit for {damage}.",
                };

                record Hit(int Damage, bool Critical);
                """,
                """
                It prints:

                ```
                You miss.
                A crushing critical: 34 damage!
                A critical: 12 damage.
                You hit for 18.
                ```

                - `Hit` is a positional record, so it has a `Deconstruct(out int Damage, out bool Critical)`, and every arm uses it.
                - `(int damage, true)` keeps the first piece in a variable and tests the second.
                - The last two arms cover every hit the first two didn't: any damage, critical or not. So the switch needs no `_`.

                Write the second arm as `(Damage: >= 30, Critical: true)`. It's the same pattern, with labels. Then misspell a label as `Dmg`, and read CS8517.
                """),
            new WorkedExample(
                "A type and its pieces",
                """
                Move[] turns = [new Strike("axe", 24), new Strike("dagger", 6), new Drink("Tonic", 30), new Cast("Firebolt", 12, Element.Fire)];
                foreach (Move move in turns)
                {
                    string line = move switch
                    {
                        Strike(string weapon, >= 20) => $"Your {weapon} bites deep.",
                        Strike(string weapon, _) => $"Your {weapon} grazes it.",
                        Drink(string potion, int heal) => $"You drink the {potion} and heal {heal}.",
                        Cast(_, _, Element.Fire) => "Flames leap from your hands.",
                        _ => "You hesitate.",
                    };
                    Console.WriteLine(line);
                }

                abstract record Move;

                record Strike(string Weapon, int Damage) : Move;

                record Drink(string Potion, int Heal) : Move;

                record Cast(string Spell, int Cost, Element Element) : Move;

                enum Element
                {
                    None,
                    Fire,
                    Frost,
                }
                """,
                """
                It prints:

                ```
                Your axe bites deep.
                Your dagger grazes it.
                You drink the Tonic and heal 30.
                Flames leap from your hands.
                ```

                - `Strike(string weapon, >= 20)` is a type test, then a positional pattern on the strike. The type name goes straight before the brackets.
                - `Cast(_, _, Element.Fire)` skips the spell's name and cost, and only tests its element.
                - `string weapon` is a declaration pattern, so it matches any string that isn't null, and names it.

                Add `new Cast("Frost lance", 10, Element.Frost)` to the turns. It reaches `_` and prints `You hesitate.`, because only fire spells have an arm.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                (int Damage, bool Critical) hit = (30, false);
                Console.WriteLine(hit is (>= 30, true));
                """,
                "What does this print?",
                ["False", "True", "30", "Nothing: tuples can't be matched with patterns"],
                0,
                "Both pieces must match. The damage does, but the hit isn't a critical."),
            new PredictQuestion(
                """
                bool armed = true;
                bool rested = true;
                Console.WriteLine((armed, rested) switch
                {
                    (true, _) => "A",
                    (_, true) => "B",
                    _ => "C",
                });
                """,
                "What does this print?",
                ["A", "B", "A and B", "C"],
                0,
                "Both of the first two rows match (true, true), and the first matching row wins."),
            new PredictQuestion(
                """
                Hit? hit = null;
                Console.WriteLine(hit is (_, _) ? "a hit" : "no hit");

                record Hit(int Damage, bool Critical);
                """,
                "What does this print?",
                ["no hit", "a hit", "It crashes with a NullReferenceException", "Nothing: _ can't be used in a positional pattern"],
                0,
                "A positional pattern checks for null before it calls Deconstruct, and null never matches."),
            new PredictQuestion(
                """
                (int X, int Y) spot = (2, 3);
                Console.WriteLine(spot is (2, 3, _));
                """,
                "What does the compiler say?",
                ["Error CS8502: the tuple has 2 elements, but the pattern has 3 pieces", "Nothing: it prints True, and _ matches the missing piece", "Nothing: it prints False", "Error CS8517"],
                0,
                "The number of pieces must match the tuple exactly. _ skips a piece; it can't stand for one that isn't there."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.15.6.e1",
                Tier = ExerciseTier.Core,
                Title = "Back at the waystone",
                Prompt = """
                    Replace `spot.X == 0 && spot.Y == 0` with a positional pattern, `spot is (0, 0)`. It should still print:

                    ```
                    (3, 1): on the road
                    (0, 0): back at the waystone
                    ```
                    """,
                StarterCode = """
                    (int X, int Y)[] trail = [(3, 1), (0, 0)];
                    foreach (var spot in trail)
                    {
                        string where = spot.X == 0 && spot.Y == 0 ? "back at the waystone" : "on the road";
                        Console.WriteLine($"{spot}: {where}");
                    }
                    """,
                ExpectedOutput = "(3, 1): on the road\n(0, 0): back at the waystone",
                MustContain = ["spot is (0, 0)"],
                MustNotContain = ["&&", "=="],
                Hint = "One piece per element, in order: X first, then Y.",
                Solution = """
                    (int X, int Y)[] trail = [(3, 1), (0, 0)];
                    foreach (var spot in trail)
                    {
                        string where = spot is (0, 0) ? "back at the waystone" : "on the road";
                        Console.WriteLine($"{spot}: {where}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.15.6.e2",
                Tier = ExerciseTier.Core,
                Title = "Two dice",
                Prompt = """
                    Write `Read` as a switch on the tuple `(first, second)`: `(6, 6)` is `Double six: a critical!`, `(1, 1)` is `Snake eyes: you fumble.`, any roll with a 1 in it, `(1, _) or (_, 1)`, is `A one: half damage.`, and anything else is `A normal blow.` It should print:

                    ```
                    6 and 6: Double six: a critical!
                    3 and 1: A one: half damage.
                    1 and 1: Snake eyes: you fumble.
                    4 and 5: A normal blow.
                    1 and 6: A one: half damage.
                    ```
                    """,
                StarterCode = """
                    (int, int)[] rolls = [(6, 6), (3, 1), (1, 1), (4, 5), (1, 6)];
                    foreach (var (first, second) in rolls)
                    {
                        Console.WriteLine($"{first} and {second}: {Read(first, second)}");
                    }

                    static string Read(int first, int second) => "A normal blow.";
                    """,
                ExpectedOutput = "6 and 6: Double six: a critical!\n3 and 1: A one: half damage.\n1 and 1: Snake eyes: you fumble.\n4 and 5: A normal blow.\n1 and 6: A one: half damage.",
                MustContain = ["(first, second) switch", "(6, 6) =>", "(1, _) or (_, 1)"],
                Hint = "Snake eyes has a 1 in it too, so its row must come before the row for any 1.",
                Solution = """
                    (int, int)[] rolls = [(6, 6), (3, 1), (1, 1), (4, 5), (1, 6)];
                    foreach (var (first, second) in rolls)
                    {
                        Console.WriteLine($"{first} and {second}: {Read(first, second)}");
                    }

                    static string Read(int first, int second) => (first, second) switch
                    {
                        (6, 6) => "Double six: a critical!",
                        (1, 1) => "Snake eyes: you fumble.",
                        (1, _) or (_, 1) => "A one: half damage.",
                        _ => "A normal blow.",
                    };
                    """,
            },
            new Exercise
            {
                Id = "2.15.6.e3",
                Tier = ExerciseTier.Core,
                Title = "Spells by cost",
                Prompt = """
                    `Cast` is a positional record. Rewrite `Kind` as a switch expression, `cast switch`, with positional patterns: `(_, 0)` is `a cantrip`, `(_, > 30)` is `a great working`, and anything else is `a spell`. It should print:

                    ```
                    Spark: a cantrip
                    Firebolt: a spell
                    Meteor: a great working
                    ```
                    """,
                StarterCode = """
                    Cast[] spells = [new Cast("Spark", 0), new Cast("Firebolt", 12), new Cast("Meteor", 45)];
                    foreach (Cast cast in spells)
                    {
                        Console.WriteLine($"{cast.Spell}: {Kind(cast)}");
                    }

                    static string Kind(Cast cast)
                    {
                        if (cast.Cost == 0)
                        {
                            return "a cantrip";
                        }

                        return cast.Cost > 30 ? "a great working" : "a spell";
                    }

                    record Cast(string Spell, int Cost);
                    """,
                ExpectedOutput = "Spark: a cantrip\nFirebolt: a spell\nMeteor: a great working",
                MustContain = ["cast switch", "(_, 0) =>", "(_, > 30) =>"],
                MustNotContain = ["=="],
                Hint = "The first piece is the spell's name, which none of the rules care about, so it's _ in every arm.",
                Solution = """
                    Cast[] spells = [new Cast("Spark", 0), new Cast("Firebolt", 12), new Cast("Meteor", 45)];
                    foreach (Cast cast in spells)
                    {
                        Console.WriteLine($"{cast.Spell}: {Kind(cast)}");
                    }

                    static string Kind(Cast cast) => cast switch
                    {
                        (_, 0) => "a cantrip",
                        (_, > 30) => "a great working",
                        _ => "a spell",
                    };

                    record Cast(string Spell, int Cost);
                    """,
            },
            new Exercise
            {
                Id = "2.15.6.e4",
                Tier = ExerciseTier.Core,
                Title = "Fire and frost",
                Prompt = """
                    `Effect` gives the same answer for everything. Write it as a switch on the tuple `(attack, ward)`, as a table: Fire against Frost `melts through`, Frost against Fire `fizzles out`, anything against no ward, `(_, Element.None)`, `hits cleanly`, and anything else `glances off`. It should print:

                    ```
                    Fire against Frost: melts through
                    Frost against Fire: fizzles out
                    Fire against None: hits cleanly
                    Frost against Frost: glances off
                    ```
                    """,
                StarterCode = """
                    (Element, Element)[] clashes = [(Element.Fire, Element.Frost), (Element.Frost, Element.Fire), (Element.Fire, Element.None), (Element.Frost, Element.Frost)];
                    foreach (var (attack, ward) in clashes)
                    {
                        Console.WriteLine($"{attack} against {ward}: {Effect(attack, ward)}");
                    }

                    static string Effect(Element attack, Element ward) => "glances off";

                    enum Element
                    {
                        None,
                        Fire,
                        Frost,
                    }
                    """,
                ExpectedOutput = "Fire against Frost: melts through\nFrost against Fire: fizzles out\nFire against None: hits cleanly\nFrost against Frost: glances off",
                MustContain = ["(attack, ward) switch", "(_, Element.None) =>"],
                Hint = "Four rows. (Element.Fire, Element.Frost) => \"melts through\" is the first.",
                Solution = """
                    (Element, Element)[] clashes = [(Element.Fire, Element.Frost), (Element.Frost, Element.Fire), (Element.Fire, Element.None), (Element.Frost, Element.Frost)];
                    foreach (var (attack, ward) in clashes)
                    {
                        Console.WriteLine($"{attack} against {ward}: {Effect(attack, ward)}");
                    }

                    static string Effect(Element attack, Element ward) => (attack, ward) switch
                    {
                        (Element.Fire, Element.Frost) => "melts through",
                        (Element.Frost, Element.Fire) => "fizzles out",
                        (_, Element.None) => "hits cleanly",
                        _ => "glances off",
                    };

                    enum Element
                    {
                        None,
                        Fire,
                        Frost,
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.15.6.e5",
                Tier = ExerciseTier.Stretch,
                Title = "The bear's turn",
                Prompt = """
                    The enemy's turn should reveal its pattern. Write `Describe` as a switch on `move`, with a type and a positional pattern in each arm:

                    - `WindUp(string attack, 1)`: `The bear will {attack} next round! Interrupt it!`
                    - any other `WindUp`: `The bear rears up to {attack}.`
                    - `Claw(>= 20)`: `A savage claw.`
                    - any other `Claw`: `It claws you for {damage}.`
                    - anything else: `It watches you.`

                    It should print:

                    ```
                    The bear rears up to maul.
                    It claws you for 8.
                    The bear will maul next round! Interrupt it!
                    A savage claw.
                    It watches you.
                    ```
                    """,
                StarterCode = """
                    BearMove[] turns = [new WindUp("maul", 2), new Claw(8), new WindUp("maul", 1), new Claw(24), new Howl()];
                    foreach (BearMove move in turns)
                    {
                        Console.WriteLine(Describe(move));
                    }

                    static string Describe(BearMove move) => "It watches you.";

                    abstract record BearMove;

                    record Claw(int Damage) : BearMove;

                    record WindUp(string Attack, int Rounds) : BearMove;

                    record Howl : BearMove;
                    """,
                ExpectedOutput = "The bear rears up to maul.\nIt claws you for 8.\nThe bear will maul next round! Interrupt it!\nA savage claw.\nIt watches you.",
                MustContain = ["move switch", "WindUp(string attack, 1)", "Claw(>= 20)"],
                Hint = "Specific before general: the WindUp with 1 round left comes before WindUp(string attack, _), and Claw(>= 20) before Claw(int damage).",
                Solution = """
                    BearMove[] turns = [new WindUp("maul", 2), new Claw(8), new WindUp("maul", 1), new Claw(24), new Howl()];
                    foreach (BearMove move in turns)
                    {
                        Console.WriteLine(Describe(move));
                    }

                    static string Describe(BearMove move) => move switch
                    {
                        WindUp(string attack, 1) => $"The bear will {attack} next round! Interrupt it!",
                        WindUp(string attack, _) => $"The bear rears up to {attack}.",
                        Claw(>= 20) => "A savage claw.",
                        Claw(int damage) => $"It claws you for {damage}.",
                        _ => "It watches you.",
                    };

                    abstract record BearMove;

                    record Claw(int Damage) : BearMove;

                    record WindUp(string Attack, int Rounds) : BearMove;

                    record Howl : BearMove;
                    """,
            },
            new Exercise
            {
                Id = "2.15.6.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Label the pieces",
                Prompt = """
                    `(>= 30, true)` doesn't say which piece is which. Label both pieces with the record's parameter names: `(Damage: >= 30, Critical: true)`. It should still print:

                    ```
                    A crushing critical!
                    An ordinary blow.
                    An ordinary blow.
                    ```
                    """,
                StarterCode = """
                    Hit[] hits = [new Hit(34, true), new Hit(34, false), new Hit(12, true)];
                    foreach (Hit hit in hits)
                    {
                        Console.WriteLine(hit is (>= 30, true) ? "A crushing critical!" : "An ordinary blow.");
                    }

                    record Hit(int Damage, bool Critical);
                    """,
                ExpectedOutput = "A crushing critical!\nAn ordinary blow.\nAn ordinary blow.",
                MustContain = ["(Damage: >= 30, Critical: true)"],
                Hint = "A label goes before its piece, with a colon, just like a named argument. The labels must be the Deconstruct's parameter names, which for a positional record are the names in its brackets.",
                Solution = """
                    Hit[] hits = [new Hit(34, true), new Hit(34, false), new Hit(12, true)];
                    foreach (Hit hit in hits)
                    {
                        Console.WriteLine(hit is (Damage: >= 30, Critical: true) ? "A crushing critical!" : "An ordinary blow.");
                    }

                    record Hit(int Damage, bool Critical);
                    """,
            },
            new Exercise
            {
                Id = "2.15.6.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Teach a class to come apart",
                Prompt = """
                    `Position` is a class, not a record, so it has no `Deconstruct`, and the positional patterns don't compile. Add one to the class, `public void Deconstruct(out int x, out int y)`, that hands back `X` and `Y`. It should print:

                    ```
                    0,0: at the waystone
                    4,0: on the east road
                    2,3: in the wilds
                    ```
                    """,
                StarterCode = """
                    Position[] trail = [new Position(0, 0), new Position(4, 0), new Position(2, 3)];
                    foreach (Position spot in trail)
                    {
                        string where = spot switch
                        {
                            (0, 0) => "at the waystone",
                            (_, 0) => "on the east road",
                            _ => "in the wilds",
                        };
                        Console.WriteLine($"{spot.X},{spot.Y}: {where}");
                    }

                    class Position
                    {
                        public Position(int x, int y)
                        {
                            X = x;
                            Y = y;
                        }

                        public int X { get; }

                        public int Y { get; }
                    }
                    """,
                ExpectedOutput = "0,0: at the waystone\n4,0: on the east road\n2,3: in the wilds",
                MustContain = ["public void Deconstruct(out int x, out int y)"],
                Hint = "Inside it, set each out parameter: x = X; and y = Y;. The patterns find the method by its name and its number of out parameters.",
                Solution = """
                    Position[] trail = [new Position(0, 0), new Position(4, 0), new Position(2, 3)];
                    foreach (Position spot in trail)
                    {
                        string where = spot switch
                        {
                            (0, 0) => "at the waystone",
                            (_, 0) => "on the east road",
                            _ => "in the wilds",
                        };
                        Console.WriteLine($"{spot.X},{spot.Y}: {where}");
                    }

                    class Position
                    {
                        public Position(int x, int y)
                        {
                            X = x;
                            Y = y;
                        }

                        public int X { get; }

                        public int Y { get; }

                        public void Deconstruct(out int x, out int y)
                        {
                            x = X;
                            y = Y;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.15.6.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The round table",
                Prompt = """
                    Each round, your choice meets the wolf's intent. Write `Resolve` as a switch on the tuple `(choice, intent)` that returns a tuple: the damage you deal and the damage you take. The rows, in order:

                    - Strike against WindUp: `(12, 18)`
                    - Strike against Attack: `(12, 5)`
                    - Strike against anything else: `(12, 0)`
                    - Defend against WindUp: `(0, 9)`
                    - Interrupt against WindUp: `(6, 0)`
                    - Interrupt against Attack: `(0, 5)`
                    - anything else: `(0, 0)`

                    The loop is written for you: it stops when the wolf falls. It should print:

                    ```
                    Round 1: Strike against Attack. You deal 12 and take 5. You 55, wolf 30.
                    Round 2: Defend against WindUp. You deal 0 and take 9. You 46, wolf 30.
                    Round 3: Interrupt against WindUp. You deal 6 and take 0. You 46, wolf 24.
                    Round 4: Strike against Rest. You deal 12 and take 0. You 46, wolf 12.
                    Round 5: Strike against WindUp. You deal 12 and take 18. You 28, wolf 0.
                    The wolf falls.
                    ```
                    """,
                StarterCode = """
                    (Choice, Intent)[] rounds =
                    [
                        (Choice.Strike, Intent.Attack),
                        (Choice.Defend, Intent.WindUp),
                        (Choice.Interrupt, Intent.WindUp),
                        (Choice.Strike, Intent.Rest),
                        (Choice.Strike, Intent.WindUp),
                        (Choice.Defend, Intent.Attack),
                    ];

                    int hero = 60;
                    int wolf = 42;
                    int round = 0;
                    foreach (var (choice, intent) in rounds)
                    {
                        round++;
                        var (dealt, taken) = Resolve(choice, intent);
                        hero -= taken;
                        wolf -= dealt;
                        Console.WriteLine($"Round {round}: {choice} against {intent}. You deal {dealt} and take {taken}. You {hero}, wolf {wolf}.");
                        if (wolf <= 0)
                        {
                            Console.WriteLine("The wolf falls.");
                            break;
                        }
                    }

                    static (int Dealt, int Taken) Resolve(Choice choice, Intent intent) => (0, 0);

                    enum Choice
                    {
                        Strike,
                        Defend,
                        Interrupt,
                    }

                    enum Intent
                    {
                        Attack,
                        WindUp,
                        Rest,
                    }
                    """,
                ExpectedOutput = "Round 1: Strike against Attack. You deal 12 and take 5. You 55, wolf 30.\nRound 2: Defend against WindUp. You deal 0 and take 9. You 46, wolf 30.\nRound 3: Interrupt against WindUp. You deal 6 and take 0. You 46, wolf 24.\nRound 4: Strike against Rest. You deal 12 and take 0. You 46, wolf 12.\nRound 5: Strike against WindUp. You deal 12 and take 18. You 28, wolf 0.\nThe wolf falls.",
                MustContain = ["(choice, intent) switch", "(Choice.Strike, _) =>"],
                Hint = "Each row's pattern is a tuple pattern and its result is a tuple: (Choice.Strike, Intent.WindUp) => (12, 18),. The row (Choice.Strike, _) must come after the two more specific Strike rows.",
                Solution = """
                    (Choice, Intent)[] rounds =
                    [
                        (Choice.Strike, Intent.Attack),
                        (Choice.Defend, Intent.WindUp),
                        (Choice.Interrupt, Intent.WindUp),
                        (Choice.Strike, Intent.Rest),
                        (Choice.Strike, Intent.WindUp),
                        (Choice.Defend, Intent.Attack),
                    ];

                    int hero = 60;
                    int wolf = 42;
                    int round = 0;
                    foreach (var (choice, intent) in rounds)
                    {
                        round++;
                        var (dealt, taken) = Resolve(choice, intent);
                        hero -= taken;
                        wolf -= dealt;
                        Console.WriteLine($"Round {round}: {choice} against {intent}. You deal {dealt} and take {taken}. You {hero}, wolf {wolf}.");
                        if (wolf <= 0)
                        {
                            Console.WriteLine("The wolf falls.");
                            break;
                        }
                    }

                    static (int Dealt, int Taken) Resolve(Choice choice, Intent intent) => (choice, intent) switch
                    {
                        (Choice.Strike, Intent.WindUp) => (12, 18),
                        (Choice.Strike, Intent.Attack) => (12, 5),
                        (Choice.Strike, _) => (12, 0),
                        (Choice.Defend, Intent.WindUp) => (0, 9),
                        (Choice.Interrupt, Intent.WindUp) => (6, 0),
                        (Choice.Interrupt, Intent.Attack) => (0, 5),
                        _ => (0, 0),
                    };

                    enum Choice
                    {
                        Strike,
                        Defend,
                        Interrupt,
                    }

                    enum Intent
                    {
                        Attack,
                        WindUp,
                        Rest,
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.15.6.d1",
                Prompt = "This should print `At the waystone.` The compiler says **CS8502**: the tuple type has 2 elements, so the pattern needs 2 subpatterns, but 3 are present.",
                BrokenCode = """
                    (int X, int Y) spot = (0, 0);
                    if (spot is (0, 0, 0))
                    {
                        Console.WriteLine("At the waystone.");
                    }
                    """,
                ExpectedOutput = "At the waystone.",
                Hint = "A pattern needs one piece per element: no more, no fewer. This map is flat.",
                Solution = """
                    (int X, int Y) spot = (0, 0);
                    if (spot is (0, 0))
                    {
                        Console.WriteLine("At the waystone.");
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.15.6.d2",
                Prompt = "Fire melts through a frost ward, so this should print `melts through`, `burns`, `hits cleanly` and `glances off`. The compiler says **CS8510**: The pattern is unreachable. It has already been handled by a previous arm of the switch expression or it is impossible to match.",
                BrokenCode = """
                    (Element, Element)[] clashes = [(Element.Fire, Element.Frost), (Element.Fire, Element.Fire), (Element.Frost, Element.None), (Element.Frost, Element.Fire)];
                    foreach (var (attack, ward) in clashes)
                    {
                        Console.WriteLine(Effect(attack, ward));
                    }

                    static string Effect(Element attack, Element ward) => (attack, ward) switch
                    {
                        (_, Element.None) => "hits cleanly",
                        (Element.Fire, _) => "burns",
                        (Element.Fire, Element.Frost) => "melts through",
                        _ => "glances off",
                    };

                    enum Element
                    {
                        None,
                        Fire,
                        Frost,
                    }
                    """,
                ExpectedOutput = "melts through\nburns\nhits cleanly\nglances off",
                Hint = "(Element.Fire, _) matches every fire attack, frost wards included. A row that's more specific has to come before the general row it's part of.",
                Solution = """
                    (Element, Element)[] clashes = [(Element.Fire, Element.Frost), (Element.Fire, Element.Fire), (Element.Frost, Element.None), (Element.Frost, Element.Fire)];
                    foreach (var (attack, ward) in clashes)
                    {
                        Console.WriteLine(Effect(attack, ward));
                    }

                    static string Effect(Element attack, Element ward) => (attack, ward) switch
                    {
                        (_, Element.None) => "hits cleanly",
                        (Element.Fire, Element.Frost) => "melts through",
                        (Element.Fire, _) => "burns",
                        _ => "glances off",
                    };

                    enum Element
                    {
                        None,
                        Fire,
                        Frost,
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does a type need before a positional pattern can match it?",
                null,
                ["A Deconstruct method with as many out parameters as the pattern has pieces", "A constructor with the same parameters", "To be a struct", "Nothing: every type works"],
                0,
                "Positional records and tuples have one already. Any class can add its own (lesson 2.3.7)."),
            new QuizQuestion(
                "What is `(attack, ward) switch { ... }` for?",
                null,
                ["Matching two values at once, one row per rule", "Switching on attack, then on ward, in two passes", "Creating a tuple to return", "It isn't valid C#"],
                0,
                "The tuple is made on the spot, and each arm is a positional pattern with one piece per value."),
            new QuizQuestion(
                "In `hit is (Damage: >= 30, Critical: true)`, what must the labels match?",
                null,
                ["The Deconstruct's parameter names (or a tuple's element names)", "Any property names on the type", "Nothing: labels are just comments", "The names of local variables"],
                0,
                "A wrong label is CS8517 for a Deconstruct and CS8516 for a tuple. Positions still decide which piece is which."),
            new QuizQuestion(
                "`Hit? hit = null;`. What's `hit is (_, _)`?",
                null,
                ["false", "true, because _ matches anything", "A NullReferenceException", "A compile error"],
                0,
                "A positional pattern checks for null before taking the value apart. _ matches any piece, but there are no pieces."),
            new QuizQuestion(
                "When is a property pattern a better choice than a positional one?",
                null,
                ["When a reader would have to look up what each position means", "Never: positional patterns are always shorter", "Only for structs", "When the type has a Deconstruct"],
                0,
                "(30, true) hides which piece is which. { Damage: 30, Critical: true } says it."),
        ],
        RecapCards =
        [
            new RecapCard("2.15.6.c1", "What is a positional pattern?", "A pattern in brackets that takes a value apart, by Deconstruct or a tuple's elements, and tests each piece in order: hit is (>= 30, true)."),
            new RecapCard("2.15.6.c2", "How do you match a derived record by its pieces?", "Put the type in front: move is Strike(string weapon, >= 20) tests the type, then deconstructs it."),
            new RecapCard("2.15.6.c3", "How do you match several values at once?", "Switch on a tuple made on the spot: (attack, ward) switch { (Element.Fire, Element.Frost) => ..., _ => ... }."),
            new RecapCard("2.15.6.c4", "What does CS8502 mean?", "The pattern has a different number of pieces from the tuple's elements. Use _ to skip a piece, but every piece must be there."),
        ],
    };

    private static LessonContent ListPatterns() => new()
    {
        LessonId = "2.15.7",
        Concept = """
            A **list pattern** matches a sequence element by element, written in square brackets like the collection expressions from lesson 1.15.1:

            ```
            if (rolls is [6, 6])
            {
                Console.WriteLine("Double six!");
            }
            ```

            It works on arrays, on strings (a string is a sequence of chars), and on any type that has a `Length` or `Count` and can be read with `[i]`. `List<T>`, which arrives in unit 3.1, is one of those.

            Think of a door sealed with runes. It opens for a sequence: fire first, then any rune at all, then frost last. The order matters, the count matters, and some places in the sequence don't care what's there. A list pattern describes a sequence the same way.

            **The rules:**

            - `[]` matches an empty sequence. `[_]` matches exactly one element, and `[_, _]` exactly two.
            - Each element is a whole pattern: a constant, a range, `and`, `or` and `not`, a type, a property pattern, or `_` for "anything".
            - **`..`, the slice pattern**, matches zero or more elements. `[6, ..]` starts with a 6. `[.., "bash"]` ends with "bash". `["go", .., "north"]` starts with "go" and ends with "north", with anything in between.
            - **One slice at most** in each list pattern. "Contains a bash somewhere" can't be written as `[.., "bash", ..]`: that's **CS8980**.
            - **The count is part of the pattern.** Without a slice, the length must be exact. With one, it's a minimum: `[_, _, ..]` means "at least two".
            - **To keep an element, give it a type and a name**: `["go", string direction]`. Lesson 2.15.8 shows a shorter way.
            - **To keep the slice, put a pattern after `..`**: `["take", .. string[] rest]`. For an array, the slice is a new, shorter array; for a string, it's a shorter string.
            - A list pattern never matches null.

            **Strings are lists of chars**, so `name is ['A', ..]` tests the first letter, and `word is [.., 's']` the last.

            **Commands are the classic use.** Split what the player typed into words, then let a switch read the shapes:

            ```
            string reply = words switch
            {
                ["look"] => "You look around.",
                ["go", string direction] => $"You walk {direction}.",
                ["go"] => "Go where?",
                _ => "You can't do that here.",
            };
            ```

            Each arm says exactly which sentences it understands, and the compiler checks that no arm hides another.

            **Errors to know:**

            - **CS8980**: Slice patterns may only be used once and directly inside a list pattern.
            - A list pattern on a value with no `Length` or `Count` and no indexer, such as an `int`, doesn't compile.
            - **CS8510**: an arm that earlier arms cover, such as `[_]` after `[_, ..]`.
            """,
        UnderTheHood = """
            **Length first, then indexes.** A list pattern compiles to a null check, one read of `Length` (or `Count`), a comparison with the number of elements in the pattern, and then indexing. `[6, 6]` is roughly `rolls != null && rolls.Length == 2 && rolls[0] == 6 && rolls[1] == 6`.

            **After the slice, count from the end.** Elements before `..` are read from the front, `[0]`, `[1]` and so on. Elements after it are read from the back, with the "from the end" index of lesson 1.15.2: in `[6, .., 1]`, the last element is `rolls[^1]`, which is `rolls[rolls.Length - 1]`. That's how a slice can sit in the middle without the compiler knowing how long it is.

            **A bare `..` is free; a kept slice isn't.** `..` on its own is only part of the length check: nothing is copied. `.. string[] rest` asks for the slice itself, and getting it means taking a range of the array, which copies those elements into a new array (lesson 1.15.2). For a string, it's a new, shorter string. Keep slices when you need them, and use bare `..` when you don't.

            **Switches branch on the length.** In a switch full of list patterns, the compiler reads `Length` once and uses it like a switch on a number, so `[]`, `[_]` and `[_, _, ..]` arms cost one comparison each, not one pass over the elements. Then it only reads the elements the remaining arms actually test.

            **No enumerating.** List patterns never loop over a sequence; they only use `Length` and `[i]`. That's why a type that can only be looped over with `foreach`, with no length and no indexer, can't be matched with one.
            """,
        Examples =
        [
            new WorkedExample(
                "Reading commands",
                """
                string[] lines = ["look", "go north", "take rusty key", "go", "dance"];
                foreach (string line in lines)
                {
                    string[] words = line.Split(' ');
                    string reply = words switch
                    {
                        ["look"] => "You look around.",
                        ["go", string direction] => $"You walk {direction}.",
                        ["go"] => "Go where?",
                        ["take", .. string[] rest] => $"You take the {string.Join(' ', rest)}.",
                        _ => $"You can't {line} here.",
                    };
                    Console.WriteLine(reply);
                }
                """,
                """
                It prints:

                ```
                You look around.
                You walk north.
                You take the rusty key.
                Go where?
                You can't dance here.
                ```

                - `["look"]` matches a sequence of exactly one word: "look".
                - `["go", string direction]` matches exactly two words, the first being "go", and names the second.
                - `["take", .. string[] rest]` matches "take" followed by any number of words, and keeps them in `rest`, a new array holding `rusty` and `key`.
                - "dance" is one word, but not one any arm knows, so it reaches `_`.

                Add `"go north quickly"` to the lines. It's three words, so `["go", string direction]` doesn't match, and it falls to `_`.
                """),
            new WorkedExample(
                "First, last and the length",
                """
                int[][] throws = [[], [6], [6, 6, 2], [1, 4, 6], [3, 5]];
                foreach (int[] dice in throws)
                {
                    string verdict = dice switch
                    {
                        [] => "no dice",
                        [6] => "a lone six",
                        [6, 6, ..] => "double six to start!",
                        [1, .., 6] => "from worst to best",
                        [_, _] => "two dice",
                        _ => "an ordinary throw",
                    };
                    Console.WriteLine($"[{string.Join(", ", dice)}]: {verdict}");
                }
                """,
                """
                It prints:

                ```
                []: no dice
                [6]: a lone six
                [6, 6, 2]: double six to start!
                [1, 4, 6]: from worst to best
                [3, 5]: two dice
                ```

                - `[]` and `[6]` have no slice, so they need exactly zero and exactly one element.
                - `[6, 6, ..]` needs at least two, the first two being sixes.
                - `[1, .., 6]` reads the first element from the front and the last from the back, whatever is between.
                - `[_, _]` is any throw of exactly two dice.

                Add `[6, 6]` to the throws. It prints `double six to start!`: the slice matches zero elements too.
                """),
            new WorkedExample(
                "Strings are lists of chars",
                """
                string[] names = ["Ash wraith", "Grey wolf", "A", ""];
                foreach (string name in names)
                {
                    string note = name switch
                    {
                        [] => "no name at all",
                        [_] => "a single letter",
                        ['A', ..] => "starts with A",
                        [.., 'f'] => "ends with f",
                        _ => "nothing special",
                    };
                    Console.WriteLine($"'{name}': {note}");
                }
                """,
                """
                It prints:

                ```
                'Ash wraith': starts with A
                'Grey wolf': ends with f
                'A': a single letter
                '': no name at all
                ```

                - A string has a `Length` and an indexer that gives chars, so every list pattern works on it, with char constants as the elements.
                - "A" has one letter, so `[_]` takes it before `['A', ..]` is tried. Order still matters.
                - The empty string is a sequence of no chars, so it matches `[]`.

                Swap the `[_]` and `['A', ..]` arms. Now "A" prints `starts with A`: one letter that is an A fits both.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int[] rolls = [6, 2, 6];
                Console.WriteLine(rolls is [6, ..]);
                Console.WriteLine(rolls is [6, 6, ..]);
                """,
                "What does this print?",
                ["True, then False", "True, then True: there are two sixes", "False, then False", "Nothing: .. can't come last"],
                0,
                "[6, ..] only needs the first to be 6. [6, 6, ..] needs the first two to be sixes, and the second is a 2."),
            new PredictQuestion(
                """
                string[] words = ["go"];
                Console.WriteLine(words switch
                {
                    ["go", string direction] => $"You walk {direction}.",
                    ["go"] => "Go where?",
                    _ => "What?",
                });
                """,
                "What does this print?",
                ["Go where?", "You walk .", "What?", "It crashes with an IndexOutOfRangeException"],
                0,
                "The first arm needs exactly two words. Nothing reads a second word that isn't there."),
            new PredictQuestion(
                """
                int[] empty = [];
                Console.WriteLine(empty is [..]);
                Console.WriteLine(empty is [_, ..]);
                """,
                "What does this print?",
                ["True, then False", "False, then False", "True, then True", "False, then True"],
                0,
                "A slice matches zero or more elements, so [..] matches any array that isn't null. [_, ..] needs at least one."),
            new PredictQuestion(
                """
                string[] moves = ["strike", "bash", "parry"];
                Console.WriteLine(moves is [.., "bash", ..]);
                """,
                "What does the compiler say?",
                ["Error CS8980: only one slice is allowed in a list pattern", "Nothing: it prints True", "Nothing: it prints False", "Warning CS8509"],
                0,
                "A list pattern can't search. To find a bash anywhere, use a loop or Array.IndexOf (lesson 1.8.8)."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.15.7.e1",
                Tier = ExerciseTier.Core,
                Title = "An empty pack",
                Prompt = """
                    Replace `pack.Length == 0` with the empty list pattern, `pack is []`. It should still print:

                    ```
                    Your pack is empty.
                    You carry 2 things.
                    ```
                    """,
                StarterCode = """
                    string[][] packs = [[], ["Tonic", "Rope"]];
                    foreach (string[] pack in packs)
                    {
                        if (pack.Length == 0)
                        {
                            Console.WriteLine("Your pack is empty.");
                        }
                        else
                        {
                            Console.WriteLine($"You carry {pack.Length} things.");
                        }
                    }
                    """,
                ExpectedOutput = "Your pack is empty.\nYou carry 2 things.",
                MustContain = ["pack is []"],
                MustNotContain = ["Length == 0"],
                Hint = "[] with nothing inside matches a sequence with no elements.",
                Solution = """
                    string[][] packs = [[], ["Tonic", "Rope"]];
                    foreach (string[] pack in packs)
                    {
                        if (pack is [])
                        {
                            Console.WriteLine("Your pack is empty.");
                        }
                        else
                        {
                            Console.WriteLine($"You carry {pack.Length} things.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.15.7.e2",
                Tier = ExerciseTier.Core,
                Title = "From here to there",
                Prompt = """
                    `route[0]` and `route[^1]` give "Ashford to Ashford" for a route with one stop. Use a list pattern that needs at least two stops and names both ends, `route is [string first, .., string last]`, and print `A short walk` otherwise. It should print:

                    ```
                    Ashford to Hollow
                    A short walk
                    Mill to Marsh
                    ```
                    """,
                StarterCode = """
                    string[][] routes = [["Ashford", "Mill", "Hollow"], ["Ashford"], ["Mill", "Marsh"]];
                    foreach (string[] route in routes)
                    {
                        Console.WriteLine($"{route[0]} to {route[^1]}");
                    }
                    """,
                ExpectedOutput = "Ashford to Hollow\nA short walk\nMill to Marsh",
                MustContain = ["[string first, .., string last]"],
                Hint = "Two named elements and a slice between them: the pattern only matches when there are at least two stops.",
                Solution = """
                    string[][] routes = [["Ashford", "Mill", "Hollow"], ["Ashford"], ["Mill", "Marsh"]];
                    foreach (string[] route in routes)
                    {
                        if (route is [string first, .., string last])
                        {
                            Console.WriteLine($"{first} to {last}");
                        }
                        else
                        {
                            Console.WriteLine("A short walk");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.15.7.e3",
                Tier = ExerciseTier.Core,
                Title = "Look and go",
                Prompt = """
                    Write `Respond` as a switch on `words` with list patterns: `["look"]` is `You look around.`, `["go", string direction]` is `You walk {direction}.`, `["go"]` is `Go where?`, and anything else is `You can't do that.` It should print:

                    ```
                    You look around.
                    You walk north.
                    Go where?
                    You can't do that.
                    ```
                    """,
                StarterCode = """
                    string[] lines = ["look", "go north", "go", "dance"];
                    foreach (string line in lines)
                    {
                        Console.WriteLine(Respond(line.Split(' ')));
                    }

                    static string Respond(string[] words) => "You can't do that.";
                    """,
                ExpectedOutput = "You look around.\nYou walk north.\nGo where?\nYou can't do that.",
                MustContain = ["words switch", "[\"go\", string direction]", "[\"look\"]"],
                MustNotContain = ["words["],
                Hint = "Four arms. The list pattern checks the number of words for you, so nothing needs words[0] or words.Length.",
                Solution = """
                    string[] lines = ["look", "go north", "go", "dance"];
                    foreach (string line in lines)
                    {
                        Console.WriteLine(Respond(line.Split(' ')));
                    }

                    static string Respond(string[] words) => words switch
                    {
                        ["look"] => "You look around.",
                        ["go", string direction] => $"You walk {direction}.",
                        ["go"] => "Go where?",
                        _ => "You can't do that.",
                    };
                    """,
            },
            new Exercise
            {
                Id = "2.15.7.e4",
                Tier = ExerciseTier.Core,
                Title = "Shield Breaker",
                Prompt = """
                    The combo Shield Breaker fires when your last three moves were strike, strike, bash. The check only looks at the last move, and it crashes with an **IndexOutOfRangeException** on an empty history. Use `history is [.., "strike", "strike", "bash"]`. It should print:

                    ```
                    Combo: Shield Breaker!
                    No combo
                    Combo: Shield Breaker!
                    No combo
                    ```
                    """,
                StarterCode = """
                    string[][] histories = [["bash", "strike", "strike", "bash"], ["strike", "bash"], ["strike", "strike", "bash"], []];
                    foreach (string[] history in histories)
                    {
                        Console.WriteLine(history[^1] == "bash" ? "Combo: Shield Breaker!" : "No combo");
                    }
                    """,
                ExpectedOutput = "Combo: Shield Breaker!\nNo combo\nCombo: Shield Breaker!\nNo combo",
                MustContain = ["[.., \"strike\", \"strike\", \"bash\"]"],
                Hint = "The slice comes first, so the three named moves are read from the end. A history shorter than three moves simply doesn't match.",
                Solution = """
                    string[][] histories = [["bash", "strike", "strike", "bash"], ["strike", "bash"], ["strike", "strike", "bash"], []];
                    foreach (string[] history in histories)
                    {
                        Console.WriteLine(history is [.., "strike", "strike", "bash"] ? "Combo: Shield Breaker!" : "No combo");
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.15.7.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Opening rolls",
                Prompt = """
                    Write `Opening` as a switch on `rolls`, with ranges inside the list patterns. In order: `[]` is `No rolls yet`, `[20, ..]` is `A perfect start!`, `[>= 15, >= 15, ..]` is `Two strong rolls`, `[< 5, ..]` is `A stumble`, and anything else is `An ordinary start`. It should print:

                    ```
                    [20, 3]: A perfect start!
                    [16, 17, 2]: Two strong rolls
                    [3, 18]: A stumble
                    []: No rolls yet
                    [15]: An ordinary start
                    ```
                    """,
                StarterCode = """
                    int[][] games = [[20, 3], [16, 17, 2], [3, 18], [], [15]];
                    foreach (int[] rolls in games)
                    {
                        Console.WriteLine($"[{string.Join(", ", rolls)}]: {Opening(rolls)}");
                    }

                    static string Opening(int[] rolls) => "An ordinary start";
                    """,
                ExpectedOutput = "[20, 3]: A perfect start!\n[16, 17, 2]: Two strong rolls\n[3, 18]: A stumble\n[]: No rolls yet\n[15]: An ordinary start",
                MustContain = ["rolls switch", "[20, ..]", "[>= 15, >= 15, ..]"],
                Hint = "Each element in a list pattern can be any pattern, so >= 15 works there. [15] has only one roll, so it can't match a pattern that needs two.",
                Solution = """
                    int[][] games = [[20, 3], [16, 17, 2], [3, 18], [], [15]];
                    foreach (int[] rolls in games)
                    {
                        Console.WriteLine($"[{string.Join(", ", rolls)}]: {Opening(rolls)}");
                    }

                    static string Opening(int[] rolls) => rolls switch
                    {
                        [] => "No rolls yet",
                        [20, ..] => "A perfect start!",
                        [>= 15, >= 15, ..] => "Two strong rolls",
                        [< 5, ..] => "A stumble",
                        _ => "An ordinary start",
                    };
                    """,
            },
            new Exercise
            {
                Id = "2.15.7.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Take the rest",
                Prompt = """
                    Add two arms before `_`: `["take"]` is `Take what?`, and `["take", .. string[] rest]` is `You take the {rest joined with spaces}.` Use `string.Join(' ', rest)`. It should print:

                    ```
                    You take the rusty key.
                    You take the lantern.
                    Take what?
                    You can't do that.
                    ```
                    """,
                StarterCode = """
                    string[] lines = ["take rusty key", "take lantern", "take", "sing"];
                    foreach (string line in lines)
                    {
                        string[] words = line.Split(' ');
                        Console.WriteLine(words switch
                        {
                            _ => "You can't do that.",
                        });
                    }
                    """,
                ExpectedOutput = "You take the rusty key.\nYou take the lantern.\nTake what?\nYou can't do that.",
                MustContain = ["[\"take\"] =>", ".. string[] rest"],
                Hint = "[\"take\"] must come first: [\"take\", .. string[] rest] matches a lone \"take\" too, with an empty rest.",
                Solution = """
                    string[] lines = ["take rusty key", "take lantern", "take", "sing"];
                    foreach (string line in lines)
                    {
                        string[] words = line.Split(' ');
                        Console.WriteLine(words switch
                        {
                            ["take"] => "Take what?",
                            ["take", .. string[] rest] => $"You take the {string.Join(' ', rest)}.",
                            _ => "You can't do that.",
                        });
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.15.7.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The rune door",
                Prompt = """
                    The rune door opens for any word that starts with `a`, ends with `h`, and has at least one letter between them. The check lets `ah` through. Use a list pattern on the string, `word is ['a', _, .., 'h']`, instead of `StartsWith` and `EndsWith`. It should print:

                    ```
                    ah: the door stays shut
                    ash: the door opens
                    arch: the door opens
                    ashes: the door stays shut
                    ```
                    """,
                StarterCode = """
                    string[] words = ["ah", "ash", "arch", "ashes"];
                    foreach (string word in words)
                    {
                        bool opens = word.StartsWith('a') && word.EndsWith('h');
                        Console.WriteLine($"{word}: the door {(opens ? "opens" : "stays shut")}");
                    }
                    """,
                ExpectedOutput = "ah: the door stays shut\nash: the door opens\narch: the door opens\nashes: the door stays shut",
                MustContain = ["['a', _, .., 'h']"],
                MustNotContain = ["StartsWith", "EndsWith"],
                Hint = "In a string, each element is a char, so the constants are 'a' and 'h'. The _ after 'a' is the letter that must be there; the slice is any more after it.",
                Solution = """
                    string[] words = ["ah", "ash", "arch", "ashes"];
                    foreach (string word in words)
                    {
                        bool opens = word is ['a', _, .., 'h'];
                        Console.WriteLine($"{word}: the door {(opens ? "opens" : "stays shut")}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.15.7.e8",
                Tier = ExerciseTier.Challenge,
                Title = "A command interpreter",
                Prompt = """
                    Emberfall takes typed commands. The loop reads lines until input runs out: `Console.ReadLine() is string line` is a declaration pattern, so it stops at the null that ends the input. Write `Respond` as one switch on `words`, with these arms in order:

                    - no words: `Say something.`
                    - `look` or `l`: `You see a muddy crossroads.`
                    - `go` or `walk`, then a direction: `You walk {direction}.`
                    - `take` alone: `Take what?`
                    - `take` and more words: `You take the {words joined with spaces}.`
                    - `attack` and a target: `You attack the {target} with your fists.`
                    - `attack`, a target, `with`, and a weapon: `You attack the {target} with the {weapon}.`
                    - any other first word: `You don't know how to {verb}.`

                    It should print:

                    ```
                    You see a muddy crossroads.
                    You walk north.
                    You take the rusty iron key.
                    Take what?
                    You attack the wolf with your fists.
                    You attack the wolf with the axe.
                    Say something.
                    You don't know how to dance.
                    ```
                    """,
                StarterCode = """
                    while (Console.ReadLine() is string line)
                    {
                        string[] words = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                        Console.WriteLine(Respond(words));
                    }

                    static string Respond(string[] words) => "Say something.";
                    """,
                ExpectedOutput = "You see a muddy crossroads.\nYou walk north.\nYou take the rusty iron key.\nTake what?\nYou attack the wolf with your fists.\nYou attack the wolf with the axe.\nSay something.\nYou don't know how to dance.",
                Input = ["look", "walk north", "take rusty iron key", "take", "attack wolf", "attack wolf with axe", "", "dance"],
                MustContain = ["words switch", "\"go\" or \"walk\"", ".. string[]", "[string verb, ..]"],
                MustNotContain = ["words["],
                Hint = "An element can be an or pattern: [\"look\" or \"l\"]. The last arm, [string verb, ..], catches any sentence with at least one word, and [] catches the empty line, so no _ is needed.",
                Solution = """
                    while (Console.ReadLine() is string line)
                    {
                        string[] words = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                        Console.WriteLine(Respond(words));
                    }

                    static string Respond(string[] words) => words switch
                    {
                        [] => "Say something.",
                        ["look" or "l"] => "You see a muddy crossroads.",
                        ["go" or "walk", string direction] => $"You walk {direction}.",
                        ["take"] => "Take what?",
                        ["take", .. string[] item] => $"You take the {string.Join(' ', item)}.",
                        ["attack", string target] => $"You attack the {target} with your fists.",
                        ["attack", string target, "with", string weapon] => $"You attack the {target} with the {weapon}.",
                        [string verb, ..] => $"You don't know how to {verb}.",
                    };
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.15.7.d1",
                Prompt = "A riposte needs your last two moves to be parry and then strike. The compiler says **CS8980**: Slice patterns may only be used once and directly inside a list pattern. It should print `Riposte!`, `No riposte` and `No riposte`.",
                BrokenCode = """
                    string[][] histories = [["bash", "parry", "strike"], ["parry", "bash", "strike"], ["strike"]];
                    foreach (string[] history in histories)
                    {
                        Console.WriteLine(history is [.., "parry", .., "strike"] ? "Riposte!" : "No riposte");
                    }
                    """,
                ExpectedOutput = "Riposte!\nNo riposte\nNo riposte",
                Hint = "The two moves must be the last two, side by side, so nothing goes between them. One slice at the front is all the pattern needs.",
                Solution = """
                    string[][] histories = [["bash", "parry", "strike"], ["parry", "bash", "strike"], ["strike"]];
                    foreach (string[] history in histories)
                    {
                        Console.WriteLine(history is [.., "parry", "strike"] ? "Riposte!" : "No riposte");
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.15.7.d2",
                Prompt = "This should print `empty`, `one thing` and `several things`. The compiler says **CS8510**: The pattern is unreachable. It has already been handled by a previous arm of the switch expression or it is impossible to match.",
                BrokenCode = """
                    string[][] packs = [[], ["Tonic"], ["Tonic", "Rope", "Torch"]];
                    foreach (string[] pack in packs)
                    {
                        Console.WriteLine(Count(pack));
                    }

                    static string Count(string[] pack) => pack switch
                    {
                        [] => "empty",
                        [_, ..] => "several things",
                        [_] => "one thing",
                    };
                    """,
                ExpectedOutput = "empty\none thing\nseveral things",
                Hint = "[_, ..] means \"at least one\", so it takes the single-item pack too. The exact length has to be tested before the minimum.",
                Solution = """
                    string[][] packs = [[], ["Tonic"], ["Tonic", "Rope", "Torch"]];
                    foreach (string[] pack in packs)
                    {
                        Console.WriteLine(Count(pack));
                    }

                    static string Count(string[] pack) => pack switch
                    {
                        [] => "empty",
                        [_] => "one thing",
                        [_, ..] => "several things",
                    };
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What's the difference between `[]` and `[..]`?",
                null,
                ["[] matches only an empty sequence; [..] matches any sequence that isn't null", "They're the same", "[..] matches only an empty sequence", "[] matches anything; [..] needs at least one element"],
                0,
                "A slice matches zero or more elements, so on its own it doesn't care about the length."),
            new QuizQuestion(
                "How many `..` slices can one list pattern have?",
                null,
                ["At most one", "As many as you like", "Exactly one", "Two: one at each end"],
                0,
                "A second slice is CS8980. With only one, the compiler always knows which elements to read from the front and which from the back."),
            new QuizQuestion(
                "Does `[\"go\", string direction]` match the words `go north fast`?",
                null,
                ["No: without a slice, the length must be exactly two", "Yes: direction becomes \"north fast\"", "Yes: direction becomes \"north\" and the rest is ignored", "It throws an exception"],
                0,
                "To allow more words, add a slice: [\"go\", string direction, ..]."),
            new QuizQuestion(
                "Which of these can a list pattern match?",
                null,
                ["Arrays, strings, and any type with a Length or Count and an indexer", "Only arrays", "Anything you can use in a foreach", "Only collections of numbers"],
                0,
                "List patterns use Length and [i], never foreach, so the type must have both."),
            new QuizQuestion(
                "What does `.. string[] rest` cost that a bare `..` doesn't?",
                null,
                ["It copies the slice into a new array", "Nothing: both are free", "It sorts the slice", "It loops over the whole array twice"],
                0,
                "A bare slice is just part of the length check. Keeping the slice means taking a range, which copies."),
        ],
        RecapCards =
        [
            new RecapCard("2.15.7.c1", "What is a list pattern?", "A pattern in square brackets that matches a sequence element by element, such as [6, 6]. It works on arrays, strings and anything with a length and an indexer."),
            new RecapCard("2.15.7.c2", "What does .. do in a list pattern?", "It's the slice pattern: it matches zero or more elements. Only one is allowed, and it turns the exact length into a minimum."),
            new RecapCard("2.15.7.c3", "How do you keep an element or the slice?", "Name the element with a type, as in [\"go\", string direction], or put a pattern after the slice, as in [\"take\", .. string[] rest]."),
            new RecapCard("2.15.7.c4", "Does a list pattern search for an element anywhere?", "No. It matches positions from the front and the back. To find something anywhere, use a loop or Array.IndexOf."),
        ],
    };

    private static LessonContent VarAndDiscardPatterns() => new()
    {
        LessonId = "2.15.8",
        Concept = """
            Two patterns match absolutely everything. The **var pattern**, `var name`, matches any value, null included, and gives it a name. The **discard pattern**, `_`, matches any value and keeps nothing. You've used `_` since lesson 1.12.2 as the last arm of a switch. Both matter most *inside* other patterns, where they let you name or skip the pieces.

            Think of a card game with wild cards. A wild card fits any slot. A var pattern is a wild card you write a name on, so you can talk about it afterwards. A discard is a wild card you don't bother to name, because you don't care what it was.

            **var patterns:**

            - `var x` always matches, and its type is the type of whatever it's matching. In a `(string, int)` tuple, `(var name, var health)` gives a `string` and an `int`.
            - They name pieces with no test: `(var x, var y)`, `[var first, .., var last]`, `{ Health: var health }`, `Strike(var weapon, >= 20)`.
            - `var (x, y)` is short for `(var x, var y)`.
            - A slice can be kept the same way: `[var first, .. var rest]`.
            - **With `when`, they compare things patterns can't.** Patterns only hold constants, so they can't compare two properties, or a property with a variable. Name the values, then compare them: `{ Health: var health, MaxHealth: var max } when health * 4 <= max`.

            **var or a type?** `int damage` and `string title` are declaration patterns: they test (type, and not null) and then name. `var` tests nothing. The difference shows with null: `{ Title: string title }` fails when `Title` is null, while `{ Title: var title }` matches and gives you a `string?` that might be null. Use a type when you want the test, and `var` when you just want the name.

            **Discards:**

            - In a switch expression, `_` as an arm is the catch-all.
            - Inside other patterns, `_` skips a piece: `(_, 0)`, `[_, _]`, `Cast(_, _, Element.Fire)`.
            - **Not on its own in `is` or `case`.** In a switch statement, write `default:`, or `case var _:` if you need a pattern. A bare `case _:` is **CS8523**. Long before patterns, a type or constant could be named `_`, so a bare `_` there would be ambiguous.

            **Patterns that always match** come last. An arm after a `var` or `_` arm can never be reached: **CS8510**. A `var` arm at the end of a switch is a catch-all that keeps the value, which is handy for messages: `var other => $"Unknown: {other}"`.

            **At the top of an `is`**, `var` can name the result of a calculation so you can test it twice without working it out twice: `if (Damage(hit) is var damage && damage > 0)`. It's always true; the `&&` does the testing.

            **Errors to know:**

            - **CS8523**: The discard pattern is not permitted as a case label in a switch statement. Use 'case var _:' for a discard pattern.
            - **CS8510**: an arm after one that always matches.
            """,
        UnderTheHood = """
            **No test at all.** A var pattern compiles to an assignment and nothing else: whatever is there is copied into the variable. A discard compiles to nothing. That's why both match null: there's no check that null could fail.

            **Pieces still have to be fetched.** In `Strike(var weapon, _)`, the compiler still checks the type and calls `Deconstruct`, because that's how the pieces are reached. The `_` piece is simply never tested. In a list pattern, a `_` element isn't even read, while a `var` element is read so it can be named.

            **The type comes from the input.** The variable's type is whatever the compiler knows about that piece, nullability included. For a `string?` property, `var title` is a `string?`, and the nullable checker (lesson 2.13.3) will warn if you use it without a check. A declaration pattern, `string title`, gives a plain `string`, because the test already ruled null out.

            **Why `_` is restricted.** Before C# 8, `case _:` could only mean "a constant named `_`", and `x is _` "a type named `_`". When the discard pattern arrived, the language kept old code meaning what it always had: a bare `_` is a discard only where nothing older could have been meant, such as the arms of a switch expression and the pieces of other patterns. `var _` is never ambiguous, so it works everywhere.

            **The compiler knows they're irrefutable.** A pattern that can't fail is called **irrefutable**. The compiler uses that when it checks a switch: an arm after an irrefutable one is unreachable, and a switch whose last arm is irrefutable can never run out of arms.
            """,
        Examples =
        [
            new WorkedExample(
                "Naming the pieces",
                """
                (string Name, int Health, int MaxHealth)[] party = [("Ayla", 80, 120), ("Bram", 12, 90), ("Corin", 0, 60)];
                foreach (var hero in party)
                {
                    string state = hero switch
                    {
                        (var name, 0, _) => $"{name} is down.",
                        (var name, var health, var max) when health * 4 < max => $"{name} is badly hurt: {health} of {max}.",
                        var (name, health, _) => $"{name} stands with {health} health.",
                    };
                    Console.WriteLine(state);
                }
                """,
                """
                It prints:

                ```
                Ayla stands with 80 health.
                Bram is badly hurt: 12 of 90.
                Corin is down.
                ```

                - `(var name, 0, _)` names the first piece, tests the second, and skips the third.
                - The second arm names all three, then `when` compares two of them. A pattern can't say "less than a quarter of the maximum", but a `when` can.
                - `var (name, health, _)` matches every hero that's left, so it ends the switch with no `_` arm, and still names what it needs.

                Move the last arm to the top. The other two become CS8510: nothing gets past an arm that always matches.
                """),
            new WorkedExample(
                "Comparing two properties",
                """
                Foe[] foes = [new Foe("Ogre", 30, 120), new Foe("Wolf", 35, 40), new Foe("Wraith", 0, 80)];
                foreach (Foe foe in foes)
                {
                    string read = foe switch
                    {
                        { Health: 0 } => "dead",
                        { Health: var health, MaxHealth: var max } when health * 4 <= max => $"bloodied ({health}/{max})",
                        _ => "steady",
                    };
                    Console.WriteLine($"{foe.Name}: {read}");
                }

                record Foe(string Name, int Health, int MaxHealth);
                """,
                """
                It prints:

                ```
                Ogre: bloodied (30/120)
                Wolf: steady
                Wraith: dead
                ```

                - `{ Health: var health, MaxHealth: var max }` always matches a foe that isn't null. Its job is to name the two properties.
                - The `when` does the real test: the ogre has exactly a quarter of its health, and `<=` counts that.
                - The wolf has 35 of 40, so the `when` is false and the switch moves on to `_`.

                Try writing the second arm as `{ Health: <= MaxHealth / 4 }`. It doesn't compile: a pattern can only compare with constants, never with another property.
                """),
            new WorkedExample(
                "Discards and slices in lists",
                """
                int[][] throws = [[6, 2, 6], [3], [5, 5, 5, 1], []];
                foreach (int[] dice in throws)
                {
                    string read = dice switch
                    {
                        [var first, _, var last] when first == last => $"bookends of {first}",
                        [var only] => $"just a {only}",
                        [var first, .. var middle, var last] => $"{first} to {last}, with {middle.Length} between",
                        _ => "no dice",
                    };
                    Console.WriteLine(read);
                }
                """,
                """
                It prints:

                ```
                bookends of 6
                just a 3
                5 to 1, with 2 between
                no dice
                ```

                - `[var first, _, var last]` needs exactly three dice, names the outer two and skips the middle one. The `when` checks they're equal.
                - `.. var middle` keeps the slice: for `[5, 5, 5, 1]` it's a new array, `[5, 5]`.
                - The empty throw matches none of the list patterns, so `_` takes it.

                Add `[2, 2]` to the throws. It prints `2 to 2, with 0 between`: the slice can be empty, and the first arm needs exactly three.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Hero bram = new("Bram", null);
                Console.WriteLine(bram is { Title: string } ? "titled" : "untitled");
                Console.WriteLine(bram is { Title: var title } ? "matched" : "no match");

                record Hero(string Name, string? Title);
                """,
                "What does this print?",
                ["untitled, then matched", "untitled, then no match", "titled, then matched", "It crashes on the null title"],
                0,
                "A type pattern fails on null. var tests nothing, so it matches, and title is a null string?."),
            new PredictQuestion(
                """
                (int, int) roll = (3, 4);
                Console.WriteLine(roll switch
                {
                    (var a, var b) when a > b => "first is higher",
                    (var a, var b) when a == b => "a tie",
                    _ => "second is higher",
                });
                """,
                "What does this print?",
                ["second is higher", "first is higher", "a tie", "Nothing: CS8510, because the first arm always matches"],
                0,
                "The patterns always match, but the when conditions don't. A false when sends the switch on to the next arm."),
            new PredictQuestion(
                """
                string command = "dance";
                switch (command)
                {
                    case "look":
                        Console.WriteLine("You look around.");
                        break;
                    case _:
                        Console.WriteLine("You can't do that.");
                        break;
                }
                """,
                "What does the compiler say?",
                ["Error CS8523: a bare discard isn't allowed as a case label", "Nothing: it prints You can't do that.", "Warning CS8509", "Error CS8510"],
                0,
                "In a switch statement, use default: or case var _:. The bare _ only works in switch expressions and inside other patterns."),
            new PredictQuestion(
                """
                static string Read((string Name, int Health) foe) => foe switch
                {
                    var (name, health) => $"{name}: {health}",
                    (var name, 0) => $"{name} is dead",
                };
                """,
                "What does the compiler say?",
                ["Error CS8510: the second arm can never be reached", "Nothing: dead foes use the second arm", "Warning CS8509", "Nothing, but it crashes for dead foes"],
                0,
                "var (name, health) matches every tuple, so nothing reaches the arm below it."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.15.8.e1",
                Tier = ExerciseTier.Core,
                Title = "First and last",
                Prompt = """
                    Replace the length check and the two indexes with one list pattern that names both ends: `rolls is [var first, .., var last]`. It should print:

                    ```
                    First 4, last 6
                    Too few rolls
                    First 1, last 3
                    ```
                    """,
                StarterCode = """
                    int[][] games = [[4, 2, 6], [5], [1, 3]];
                    foreach (int[] rolls in games)
                    {
                        if (rolls.Length >= 2)
                        {
                            Console.WriteLine($"First {rolls[0]}, last {rolls[^1]}");
                        }
                        else
                        {
                            Console.WriteLine("Too few rolls");
                        }
                    }
                    """,
                ExpectedOutput = "First 4, last 6\nToo few rolls\nFirst 1, last 3",
                MustContain = ["[var first, .., var last]"],
                MustNotContain = ["rolls[", "Length"],
                Hint = "Two var elements with a slice between them need at least two rolls, so the pattern does the length check too.",
                Solution = """
                    int[][] games = [[4, 2, 6], [5], [1, 3]];
                    foreach (int[] rolls in games)
                    {
                        if (rolls is [var first, .., var last])
                        {
                            Console.WriteLine($"First {first}, last {last}");
                        }
                        else
                        {
                            Console.WriteLine("Too few rolls");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.15.8.e2",
                Tier = ExerciseTier.Core,
                Title = "Bloodied",
                Prompt = """
                    A foe is bloodied when its health is at most a quarter of its maximum. Add an arm after the `{ Health: 0 }` arm that names both properties with var patterns, `{ Health: var health, MaxHealth: var max }`, and checks them with `when health * 4 <= max`. It should return `bloodied`. It should print:

                    ```
                    Ogre: bloodied
                    Wolf: steady
                    Wraith: dead
                    Bandit: bloodied
                    ```
                    """,
                StarterCode = """
                    Foe[] foes = [new Foe("Ogre", 30, 120), new Foe("Wolf", 35, 40), new Foe("Wraith", 0, 80), new Foe("Bandit", 5, 50)];
                    foreach (Foe foe in foes)
                    {
                        string read = foe switch
                        {
                            { Health: 0 } => "dead",
                            _ => "steady",
                        };
                        Console.WriteLine($"{foe.Name}: {read}");
                    }

                    record Foe(string Name, int Health, int MaxHealth);
                    """,
                ExpectedOutput = "Ogre: bloodied\nWolf: steady\nWraith: dead\nBandit: bloodied",
                MustContain = ["Health: var health", "MaxHealth: var max", "when health * 4 <= max"],
                Hint = "The var patterns always match; the when does the test. The arm must come before _, or it could never be reached.",
                Solution = """
                    Foe[] foes = [new Foe("Ogre", 30, 120), new Foe("Wolf", 35, 40), new Foe("Wraith", 0, 80), new Foe("Bandit", 5, 50)];
                    foreach (Foe foe in foes)
                    {
                        string read = foe switch
                        {
                            { Health: 0 } => "dead",
                            { Health: var health, MaxHealth: var max } when health * 4 <= max => "bloodied",
                            _ => "steady",
                        };
                        Console.WriteLine($"{foe.Name}: {read}");
                    }

                    record Foe(string Name, int Health, int MaxHealth);
                    """,
            },
            new Exercise
            {
                Id = "2.15.8.e3",
                Tier = ExerciseTier.Core,
                Title = "A catch-all with names",
                Prompt = """
                    The last arm only says `Someone stands.` Replace `_` with a var pattern that names the pieces it needs, `var (name, health, _)`, and return `{name} stands with {health} health.` It should print:

                    ```
                    Ayla stands with 80 health.
                    Bram is down.
                    Corin stands with 45 health.
                    ```
                    """,
                StarterCode = """
                    (string Name, int Health, int Gold)[] party = [("Ayla", 80, 12), ("Bram", 0, 40), ("Corin", 45, 3)];
                    foreach (var hero in party)
                    {
                        string state = hero switch
                        {
                            (var name, 0, _) => $"{name} is down.",
                            _ => "Someone stands.",
                        };
                        Console.WriteLine(state);
                    }
                    """,
                ExpectedOutput = "Ayla stands with 80 health.\nBram is down.\nCorin stands with 45 health.",
                MustContain = ["var (name, health, _) =>"],
                Hint = "var (name, health, _) is short for (var name, var health, _). It matches every tuple, so it can replace _ as the last arm.",
                Solution = """
                    (string Name, int Health, int Gold)[] party = [("Ayla", 80, 12), ("Bram", 0, 40), ("Corin", 45, 3)];
                    foreach (var hero in party)
                    {
                        string state = hero switch
                        {
                            (var name, 0, _) => $"{name} is down.",
                            var (name, health, _) => $"{name} stands with {health} health.",
                        };
                        Console.WriteLine(state);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.15.8.e4",
                Tier = ExerciseTier.Core,
                Title = "What dropped?",
                Prompt = """
                    `Drop` is a positional record. Write `Describe` as a switch on `drop`, using `_` for the pieces each arm doesn't need and `var` for the ones it prints:

                    - `(_, Rarity.Legendary, _)`: `A legend!`
                    - `(var name, >= Rarity.Rare, _)`: `{name}, a rare find`
                    - `(_, _, > 100)`: `A heavy purse`
                    - `var (name, _, gold)`: `{name}, worth {gold} gold`

                    It should print:

                    ```
                    A legend!
                    Bell-iron ring, a rare find
                    A heavy purse
                    Wolf pelt, worth 4 gold
                    ```
                    """,
                StarterCode = """
                    Drop[] drops = [new Drop("Crown of the Ash King", Rarity.Legendary, 500), new Drop("Bell-iron ring", Rarity.Rare, 90), new Drop("Silver pile", Rarity.Common, 150), new Drop("Wolf pelt", Rarity.Common, 4)];
                    foreach (Drop drop in drops)
                    {
                        Console.WriteLine(Describe(drop));
                    }

                    static string Describe(Drop drop) => "";

                    record Drop(string Name, Rarity Rarity, int Gold);

                    enum Rarity
                    {
                        Common,
                        Uncommon,
                        Rare,
                        Epic,
                        Legendary,
                    }
                    """,
                ExpectedOutput = "A legend!\nBell-iron ring, a rare find\nA heavy purse\nWolf pelt, worth 4 gold",
                MustContain = ["drop switch", "(_, Rarity.Legendary, _)", "var (name, _, gold)"],
                Hint = "Four arms, in the order given. The last one always matches a drop that isn't null, so the switch needs no _ arm.",
                Solution = """
                    Drop[] drops = [new Drop("Crown of the Ash King", Rarity.Legendary, 500), new Drop("Bell-iron ring", Rarity.Rare, 90), new Drop("Silver pile", Rarity.Common, 150), new Drop("Wolf pelt", Rarity.Common, 4)];
                    foreach (Drop drop in drops)
                    {
                        Console.WriteLine(Describe(drop));
                    }

                    static string Describe(Drop drop) => drop switch
                    {
                        (_, Rarity.Legendary, _) => "A legend!",
                        (var name, >= Rarity.Rare, _) => $"{name}, a rare find",
                        (_, _, > 100) => "A heavy purse",
                        var (name, _, gold) => $"{name}, worth {gold} gold",
                    };

                    record Drop(string Name, Rarity Rarity, int Gold);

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
                Id = "2.15.8.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Via the middle",
                Prompt = """
                    Write `Describe` as a switch on `route` with four list patterns and no `_`: `[]` is `No route`, `[var only]` is `Staying in {only}`, `[var start, var end]` is `{start} to {end}, direct`, and `[var start, .. var stops, var end]` is `{start} to {end}, via {stops joined with ", "}`. It should print:

                    ```
                    Ashford to Hollow, via Mill, Marsh
                    Mill to Marsh, direct
                    Staying in Ashford
                    No route
                    ```
                    """,
                StarterCode = """
                    string[][] routes = [["Ashford", "Mill", "Marsh", "Hollow"], ["Mill", "Marsh"], ["Ashford"], []];
                    foreach (string[] route in routes)
                    {
                        Console.WriteLine(Describe(route));
                    }

                    static string Describe(string[] route) => "No route";
                    """,
                ExpectedOutput = "Ashford to Hollow, via Mill, Marsh\nMill to Marsh, direct\nStaying in Ashford\nNo route",
                MustContain = ["route switch", ".. var stops"],
                MustNotContain = ["_ =>"],
                Hint = "The two-stop arm must come before the slice arm, because a slice can be empty. Join the stops with string.Join(\", \", stops).",
                Solution = """
                    string[][] routes = [["Ashford", "Mill", "Marsh", "Hollow"], ["Mill", "Marsh"], ["Ashford"], []];
                    foreach (string[] route in routes)
                    {
                        Console.WriteLine(Describe(route));
                    }

                    static string Describe(string[] route) => route switch
                    {
                        [] => "No route",
                        [var only] => $"Staying in {only}",
                        [var start, var end] => $"{start} to {end}, direct",
                        [var start, .. var stops, var end] => $"{start} to {end}, via {string.Join(", ", stops)}",
                    };
                    """,
            },
            new Exercise
            {
                Id = "2.15.8.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Quests for your level",
                Prompt = """
                    `heroLevel` is a parameter, not a constant, so the relational patterns don't compile. Name the quest's level with a var pattern and compare it in a `when`: `{ Level: var level } when level <= heroLevel - 5` is `trivial`, then `fair` up to `heroLevel + 2`, `hard` up to `heroLevel + 5`, and `deadly` beyond. It should print:

                    ```
                    Rats in the cellar: trivial
                    The drowned bell: fair
                    Ash in the well: hard
                    The ninth door: deadly
                    ```
                    """,
                StarterCode = """
                    int heroLevel = 12;
                    Quest[] log = [new Quest("Rats in the cellar", 3), new Quest("The drowned bell", 11), new Quest("Ash in the well", 15), new Quest("The ninth door", 20)];
                    foreach (Quest quest in log)
                    {
                        Console.WriteLine($"{quest.Title}: {Rate(quest, heroLevel)}");
                    }

                    static string Rate(Quest quest, int heroLevel) => quest.Level switch
                    {
                        <= heroLevel - 5 => "trivial",
                        <= heroLevel + 2 => "fair",
                        <= heroLevel + 5 => "hard",
                        _ => "deadly",
                    };

                    record Quest(string Title, int Level);
                    """,
                ExpectedOutput = "Rats in the cellar: trivial\nThe drowned bell: fair\nAsh in the well: hard\nThe ninth door: deadly",
                MustContain = ["var level", " when "],
                Hint = "Switch on quest, and start three arms with { Level: var level } when ..., each with its own limit. The patterns always match; the whens choose the arm.",
                Solution = """
                    int heroLevel = 12;
                    Quest[] log = [new Quest("Rats in the cellar", 3), new Quest("The drowned bell", 11), new Quest("Ash in the well", 15), new Quest("The ninth door", 20)];
                    foreach (Quest quest in log)
                    {
                        Console.WriteLine($"{quest.Title}: {Rate(quest, heroLevel)}");
                    }

                    static string Rate(Quest quest, int heroLevel) => quest switch
                    {
                        { Level: var level } when level <= heroLevel - 5 => "trivial",
                        { Level: var level } when level <= heroLevel + 2 => "fair",
                        { Level: var level } when level <= heroLevel + 5 => "hard",
                        _ => "deadly",
                    };

                    record Quest(string Title, int Level);
                    """,
            },
            new Exercise
            {
                Id = "2.15.8.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Name the unknown",
                Prompt = """
                    The save file loader says `Unknown entry` without saying what it was. Replace `default:` with `case var other:`, which also matches everything left, and print `Unknown entry: {other}`. It should print:

                    ```
                    Gold: 40
                    Item: Ember blade
                    An empty slot
                    Unknown entry: 2.5
                    ```
                    """,
                StarterCode = """
                    object?[] entries = [40, "Ember blade", null, 2.5];
                    foreach (object? entry in entries)
                    {
                        switch (entry)
                        {
                            case int gold:
                                Console.WriteLine($"Gold: {gold}");
                                break;
                            case string name:
                                Console.WriteLine($"Item: {name}");
                                break;
                            case null:
                                Console.WriteLine("An empty slot");
                                break;
                            default:
                                Console.WriteLine("Unknown entry");
                                break;
                        }
                    }
                    """,
                ExpectedOutput = "Gold: 40\nItem: Ember blade\nAn empty slot\nUnknown entry: 2.5",
                MustContain = ["case var other:"],
                MustNotContain = ["default:"],
                Hint = "A var pattern works as a case label, and it names the value, unlike default:. It has to be the last case.",
                Solution = """
                    object?[] entries = [40, "Ember blade", null, 2.5];
                    foreach (object? entry in entries)
                    {
                        switch (entry)
                        {
                            case int gold:
                                Console.WriteLine($"Gold: {gold}");
                                break;
                            case string name:
                                Console.WriteLine($"Item: {name}");
                                break;
                            case null:
                                Console.WriteLine("An empty slot");
                                break;
                            case var other:
                                Console.WriteLine($"Unknown entry: {other}");
                                break;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.15.8.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Fair loot",
                Prompt = """
                    Drops are rolled from 0 to 999. Write two switch expressions and the bookkeeping:

                    - `Base` switches on `roll`: below 700 is `Drop.Coin`, below 920 `Drop.Common`, below 985 `Drop.Uncommon`, below 999 `Drop.Rare`, and anything else `Drop.Epic`.
                    - `Fair` makes bad luck run out. It switches on the tuple `(Base(roll), dry)`, where `dry` counts kills since the last rare: anything below Rare after 90 or more dry kills becomes `Drop.Rare`; anything below Uncommon after 40 or more becomes `Drop.Uncommon`; otherwise the drop stands, with a last arm `(var drop, _) => drop`.
                    - In the loop, after printing, reset `dry` to 0 when the drop is Rare or better, and add 1 otherwise.

                    It should print:

                    ```
                    Kill 1: roll 120, 88 without a rare: Uncommon
                    Kill 2: roll 800, 89 without a rare: Uncommon
                    Kill 3: roll 400, 90 without a rare: Rare
                    Kill 4: roll 960, 0 without a rare: Uncommon
                    Kill 5: roll 999, 1 without a rare: Epic
                    Kill 6: roll 650, 0 without a rare: Coin
                    ```
                    """,
                StarterCode = """
                    int[] rolls = [120, 800, 400, 960, 999, 650];
                    int dry = 88;
                    int kill = 0;
                    foreach (int roll in rolls)
                    {
                        kill++;
                        Drop drop = Fair(roll, dry);
                        Console.WriteLine($"Kill {kill}: roll {roll}, {dry} without a rare: {drop}");
                    }

                    static Drop Base(int roll) => Drop.Coin;

                    static Drop Fair(int roll, int dry) => Base(roll);

                    enum Drop
                    {
                        Coin,
                        Common,
                        Uncommon,
                        Rare,
                        Epic,
                    }
                    """,
                ExpectedOutput = "Kill 1: roll 120, 88 without a rare: Uncommon\nKill 2: roll 800, 89 without a rare: Uncommon\nKill 3: roll 400, 90 without a rare: Rare\nKill 4: roll 960, 0 without a rare: Uncommon\nKill 5: roll 999, 1 without a rare: Epic\nKill 6: roll 650, 0 without a rare: Coin",
                MustContain = ["roll switch", "(Base(roll), dry) switch", "(var drop, _) => drop"],
                Hint = "Fair's first two arms are (< Drop.Rare, >= 90) => Drop.Rare and (< Drop.Uncommon, >= 40) => Drop.Uncommon. For the loop, dry = drop is >= Drop.Rare ? 0 : dry + 1;.",
                Solution = """
                    int[] rolls = [120, 800, 400, 960, 999, 650];
                    int dry = 88;
                    int kill = 0;
                    foreach (int roll in rolls)
                    {
                        kill++;
                        Drop drop = Fair(roll, dry);
                        Console.WriteLine($"Kill {kill}: roll {roll}, {dry} without a rare: {drop}");
                        dry = drop is >= Drop.Rare ? 0 : dry + 1;
                    }

                    static Drop Base(int roll) => roll switch
                    {
                        < 700 => Drop.Coin,
                        < 920 => Drop.Common,
                        < 985 => Drop.Uncommon,
                        < 999 => Drop.Rare,
                        _ => Drop.Epic,
                    };

                    static Drop Fair(int roll, int dry) => (Base(roll), dry) switch
                    {
                        (< Drop.Rare, >= 90) => Drop.Rare,
                        (< Drop.Uncommon, >= 40) => Drop.Uncommon,
                        (var drop, _) => drop,
                    };

                    enum Drop
                    {
                        Coin,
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
                Id = "2.15.8.d1",
                Prompt = "This should print `You can't dance here.` The compiler says **CS8523**: The discard pattern is not permitted as a case label in a switch statement. Use 'case var _:' for a discard pattern, or 'case @_:' for a constant named '_'.",
                BrokenCode = """
                    string command = "dance";
                    switch (command)
                    {
                        case "look":
                            Console.WriteLine("You look around.");
                            break;
                        case _:
                            Console.WriteLine($"You can't {command} here.");
                            break;
                    }
                    """,
                ExpectedOutput = "You can't dance here.",
                Hint = "A switch statement has its own catch-all label, which needs no pattern at all.",
                Solution = """
                    string command = "dance";
                    switch (command)
                    {
                        case "look":
                            Console.WriteLine("You look around.");
                            break;
                        default:
                            Console.WriteLine($"You can't {command} here.");
                            break;
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.15.8.d2",
                Prompt = "This should print `Wolf is dead.` and `Ogre has 40 health.` The compiler says **CS8510**: The pattern is unreachable. It has already been handled by a previous arm of the switch expression or it is impossible to match.",
                BrokenCode = """
                    (string Name, int Health)[] foes = [("Wolf", 0), ("Ogre", 40)];
                    foreach (var foe in foes)
                    {
                        Console.WriteLine(Describe(foe));
                    }

                    static string Describe((string Name, int Health) foe) => foe switch
                    {
                        var (name, health) => $"{name} has {health} health.",
                        (var name, 0) => $"{name} is dead.",
                    };
                    """,
                ExpectedOutput = "Wolf is dead.\nOgre has 40 health.",
                Hint = "var (name, health) matches every foe, dead or alive. The arm that always matches has to be the last one.",
                Solution = """
                    (string Name, int Health)[] foes = [("Wolf", 0), ("Ogre", 40)];
                    foreach (var foe in foes)
                    {
                        Console.WriteLine(Describe(foe));
                    }

                    static string Describe((string Name, int Health) foe) => foe switch
                    {
                        (var name, 0) => $"{name} is dead.",
                        var (name, health) => $"{name} has {health} health.",
                    };
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does the pattern `var x` match?",
                null,
                ["Anything, null included, and names it x", "Anything except null", "Only values whose type is var", "Nothing until x is assigned"],
                0,
                "A var pattern does no test at all. It only gives the value a name."),
            new QuizQuestion(
                "With `string? Title`, how do `{ Title: string t }` and `{ Title: var t }` differ?",
                null,
                ["The first fails when Title is null; the second matches and t may be null", "They're the same", "The second doesn't compile", "The first matches null too"],
                0,
                "A declaration pattern tests the type, which null fails. var tests nothing, so t is a string? that might be null."),
            new QuizQuestion(
                "In a switch statement, what can you write instead of `case _:`?",
                null,
                ["default: or case var _:", "case null:", "case *:", "Nothing: a switch statement has no catch-all"],
                0,
                "A bare _ there is CS8523, because _ could be the name of a constant."),
            new QuizQuestion(
                "Why use `{ Level: var level } when level <= heroLevel - 5` instead of `{ Level: <= heroLevel - 5 }`?",
                null,
                ["A pattern can only hold constants, and heroLevel is a variable", "when is faster than a relational pattern", "Relational patterns don't work on properties", "There's no reason: both compile"],
                0,
                "var names the value; when can then compare it with anything."),
            new QuizQuestion(
                "What is `var (x, y)` short for?",
                null,
                ["(var x, var y)", "var x, var y as two separate patterns", "A tuple type", "(x, y) with types worked out at run time"],
                0,
                "Both name the two pieces of a positional pattern without testing them."),
        ],
        RecapCards =
        [
            new RecapCard("2.15.8.c1", "What do var x and _ match?", "Anything, null included. var x also names the value; _ keeps nothing."),
            new RecapCard("2.15.8.c2", "When do you need var with when?", "To compare things a pattern can't, such as two properties or a property and a variable: { Health: var h, MaxHealth: var m } when h * 4 <= m."),
            new RecapCard("2.15.8.c3", "var title or string title in a pattern?", "string title tests: it fails on null and gives a string. var title only names: it matches null and gives a string?."),
            new RecapCard("2.15.8.c4", "Where can't a bare _ be a pattern?", "As a case label in a switch statement (CS8523) or on its own after is. Use default: or var _ there."),
        ],
    };

    private static LessonContent Exhaustiveness() => new()
    {
        LessonId = "2.15.9",
        Concept = """
            A switch expression must produce a value for every input: an expression can't just do nothing. A switch is **exhaustive** when every possible input has an arm, and the compiler checks that for you. You've met its warning since lesson 1.12.2. This lesson is about how the compiler decides, how to read what it tells you, and how to write switches that stay complete as your game grows.

            Think of a ferry's price board: "Adults 2 silver, children 1, dogs free." Then a traveller arrives with a goat, and nobody knows what to charge. The exhaustiveness check is a careful clerk reading the board before the ferry opens and asking, "What about goats?"

            **How the compiler checks.** It treats the input's type as a set of possible values, and each arm as taking part of the set. Anything left over gets warning **CS8509**, and the warning names an example: "For example, the pattern '0' is not covered."

            - **bool**: `true` and `false` cover everything.
            - **Numbers**: ranges can cover everything, as in `< 0`, `0` and `> 0`. For doubles, NaN is part of the set (lesson 2.15.2).
            - **Enums**: naming every member isn't enough, because an enum can hold numbers with no name (lesson 1.16.1). That's warning **CS8524**, and it's why enum switches end with `_`.
            - **Tuples**: every combination. `(bool, bool)` has four, which `(true, _)`, `(false, true)` and `(false, false)` cover.
            - **Lists**: by length and elements. `[]` and `[_, ..]` together cover every array.
            - **Classes**: a class can always gain a new derived class, so the compiler never assumes it knows them all. A switch on a base type needs a `_` or `var` arm. Unit 2.16 shows closed hierarchies and union types, where the compiler does know every case.
            - **null**: when the input can be null, such as a `string?`, null is part of the set. Missing it is **CS8655**: The switch expression does not handle some null inputs. If an arm checks for null itself, such as `{ } => ...`, the compiler takes the hint that null can arrive, and warns even for a `string`.
            - **`when` doesn't count.** The compiler can't see inside a `when`, so it assumes the condition might be false. Values that only a `when` arm could take are still "not covered": that's **CS8846**, which adds "However, a pattern with a 'when' clause might successfully match this value."

            **At run time**, these are only warnings, so the program runs. If an input with no arm turns up, the switch throws a **SwitchExpressionException**. Treat each warning as a real input with nowhere to go.

            **Switch statements aren't checked.** A switch statement with no matching case and no `default` simply does nothing. Only switch expressions, which must produce a value, are checked.

            **Choosing your last arm.** A `_` arm silences every warning at once, which is also its danger: add a new rarity, and `_` quietly takes it. Where you can, cover the cases exactly (bools, number ranges, tuples, lists) and let the compiler tell you when one goes missing. Where you can't (enums, classes), keep the `_` arm, and keep each such switch in one place, or replace it with polymorphism (lesson 2.7.6).

            **Warnings to know:**

            - **CS8509**: The switch expression does not handle all possible values of its input type (it is not exhaustive).
            - **CS8524**: the same, involving an unnamed enum value.
            - **CS8655**: The switch expression does not handle some null inputs.
            - **CS8846**: not exhaustive, though a pattern with a `when` clause might match.
            - And the opposite error, **CS8510**: an arm with nothing left to take.
            """,
        UnderTheHood = """
            **Leaves with no arm.** The compiler builds one decision tree from all the arms (lesson 1.12.2). Every path through it ends at a leaf: an arm, or "no arm matched". If a "no arm matched" leaf can be reached, the switch isn't exhaustive. To write the warning, the compiler walks back up the path to that leaf and turns the tests along it into an example pattern, which is why the warning can say exactly what's missing.

            **Sets of values.** To know whether a leaf can be reached, the compiler keeps track of which values could still be there at each step. For an int, that's a set of ranges, starting as the whole range from `int.MinValue` to `int.MaxValue`. After `< 0`, the rest is `0` to `int.MaxValue`; after `0`, it's `1` to `int.MaxValue`; after `> 0`, it's empty. An enum is tracked as the numbers it's stored as, which is why naming every member still leaves numbers over.

            **The hidden last arm.** For each "no arm matched" leaf, the compiled code throws a `SwitchExpressionException`, with the input in its `UnmatchedValue` property. It's the arm the compiler writes when you didn't.

            **Null is the nullable checker's job.** The main check sets null aside. The nullable checker (lesson 2.13.3) knows whether the input could be null, so it reports missing null separately, as CS8655, and only when null could really arrive: the input is nullable, or an arm tested for null and so said it might be.

            **Why `when` is opaque.** A `when` can call methods, read variables and do anything at all. The compiler can't work out which values make it true, so for the exhaustiveness check it treats a `when` arm as if it might not match anything. Write a range as a relational pattern, not as a `when`, and the compiler can check it.
            """,
        Examples =
        [
            new WorkedExample(
                "Covered with no catch-all",
                """
                (bool Armed, bool Rested)[] states = [(true, true), (true, false), (false, true), (false, false)];
                foreach (var (armed, rested) in states)
                {
                    string advice = (armed, rested) switch
                    {
                        (true, true) => "Push on into the crypt.",
                        (true, false) => "Rest first.",
                        (false, _) => "Find a weapon.",
                    };
                    Console.WriteLine($"Armed {armed}, rested {rested}: {advice}");
                }

                int[] changes = [-12, 0, 7];
                foreach (int change in changes)
                {
                    Console.WriteLine(change switch
                    {
                        < 0 => $"Lost {-change} gold",
                        0 => "No change",
                        > 0 => $"Gained {change} gold",
                    });
                }
                """,
                """
                It prints:

                ```
                Armed True, rested True: Push on into the crypt.
                Armed True, rested False: Rest first.
                Armed False, rested True: Find a weapon.
                Armed False, rested False: Find a weapon.
                Lost 12 gold
                No change
                Gained 7 gold
                ```

                - The tuple switch covers all four combinations: two named exactly, and two by `(false, _)`. There's no `_` arm and no warning.
                - The three ranges cover every int, and the compiler can prove it.
                - Both switches stay honest: if a rule goes missing, the compiler says which input has nowhere to go.

                Delete the `(true, false)` row. The compiler warns with CS8509, and the warning names the missing combination: `(true, false)`.
                """),
            new WorkedExample(
                "Enums and their unnamed numbers",
                """
                Rarity[] drops = [Rarity.Common, Rarity.Epic, (Rarity)7];
                foreach (Rarity drop in drops)
                {
                    Console.WriteLine($"{drop}: {Multiplier(drop)}");
                }

                static double Multiplier(Rarity rarity) => rarity switch
                {
                    Rarity.Common => 1.0,
                    Rarity.Uncommon => 1.35,
                    Rarity.Rare => 1.8,
                    Rarity.Epic => 2.4,
                    Rarity.Legendary => 3.2,
                    _ => 1.0,
                };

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
                Common: 1
                Epic: 2.4
                7: 1
                ```

                - These are item budget multipliers: a rare item gets 1.8 times the budget of a common one.
                - `(Rarity)7` has no name, so it prints as `7`. An old save, or a bad cast, can produce one.
                - Every member has an arm, but the `_` arm is still needed, for numbers like 7.

                Delete the `_` arm. The compiler warns with CS8524, and the program crashes with a SwitchExpressionException when it reaches the 7.
                """),
            new WorkedExample(
                "null and when",
                """
                string?[] titles = ["the Bold", null, ""];
                foreach (string? title in titles)
                {
                    Console.WriteLine(title switch
                    {
                        null or "" => "Ayla",
                        var text => $"Ayla {text}",
                    });
                }

                int[] healths = [80, 10];
                foreach (int health in healths)
                {
                    Console.WriteLine(health switch
                    {
                        < 25 => "in danger",
                        >= 25 => "fine",
                    });
                }
                """,
                """
                It prints:

                ```
                Ayla the Bold
                Ayla
                Ayla
                fine
                in danger
                ```

                - `title` is a `string?`, so null is a possible input, and `null or ""` handles it. The `var` arm takes everything else.
                - The health switch covers every int with two relational patterns, so it needs no `_`.

                Change the health arms to `var h when h < 25` and `var h when h >= 25`. Together they still cover every int, but the compiler can't see inside a `when`, so it warns with CS8846.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                static string Sign(int n) => n switch
                {
                    < 0 => "negative",
                    > 0 => "positive",
                };
                """,
                "What does the compiler say?",
                ["Warning CS8509: for example, the pattern '0' is not covered", "Nothing: every int is negative or positive", "Error CS8510", "Warning CS8524"],
                0,
                "Zero is neither below nor above zero. The compiler names it as the example."),
            new PredictQuestion(
                """
                bool key = false;
                bool torch = false;
                Console.WriteLine((key, torch) switch
                {
                    (true, _) => "You open the door.",
                    (_, true) => "You see the lock.",
                });
                """,
                "What happens?",
                ["A warning that (false, false) isn't covered, then a SwitchExpressionException", "It prints nothing", "It prints You see the lock.", "Error CS8510"],
                0,
                "Neither row matches (false, false). It's only a warning, so the program runs and crashes on exactly that input."),
            new PredictQuestion(
                """
                Rarity drop = Rarity.Epic;
                switch (drop)
                {
                    case Rarity.Common:
                        Console.WriteLine("Sell it.");
                        break;
                    case Rarity.Rare:
                        Console.WriteLine("Keep it.");
                        break;
                }

                Console.WriteLine("Done.");
                """,
                "What does this print?",
                ["Done.", "Warning CS8509, then Done.", "It crashes with a SwitchExpressionException", "Sell it., then Done."],
                0,
                "A switch statement isn't checked, and with no matching case and no default, it does nothing."),
            new PredictQuestion(
                """
                static string Mood(int loyalty) => loyalty switch
                {
                    var l when l < 50 => "wary",
                    var l when l >= 50 => "loyal",
                };
                """,
                "What does the compiler say?",
                ["Warning CS8846: not exhaustive, though a when clause might match", "Nothing: every int is below 50 or not", "Error CS8510", "Warning CS8655"],
                0,
                "The compiler can't see inside when conditions. Write < 50 and >= 50 as relational patterns, and it can prove they cover everything."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.15.9.e1",
                Tier = ExerciseTier.Core,
                Title = "Close the gap",
                Prompt = """
                    The switch has no arm for 0, so the compiler warns with CS8509, and the program crashes with a **SwitchExpressionException** on the second change. Add the missing arm, `0 => "No change"`, and no `_`: with it, the three arms cover every int. It should print:

                    ```
                    Lost 12 gold
                    No change
                    Gained 7 gold
                    ```
                    """,
                StarterCode = """
                    int[] changes = [-12, 0, 7];
                    foreach (int change in changes)
                    {
                        Console.WriteLine(change switch
                        {
                            < 0 => $"Lost {-change} gold",
                            > 0 => $"Gained {change} gold",
                        });
                    }
                    """,
                ExpectedOutput = "Lost 12 gold\nNo change\nGained 7 gold",
                MustContain = ["0 => \"No change\""],
                MustNotContain = ["_ =>"],
                Hint = "Below zero, zero, above zero: three arms and nothing left over.",
                Solution = """
                    int[] changes = [-12, 0, 7];
                    foreach (int change in changes)
                    {
                        Console.WriteLine(change switch
                        {
                            < 0 => $"Lost {-change} gold",
                            0 => "No change",
                            > 0 => $"Gained {change} gold",
                        });
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.15.9.e2",
                Tier = ExerciseTier.Core,
                Title = "Key and torch",
                Prompt = """
                    The crypt door's table is missing a row, so the last state crashes with a **SwitchExpressionException**. Add a row for having neither, `Dark, and locked.`, without a `_` arm. It should print:

                    ```
                    You enter the crypt.
                    Too dark to find the lock.
                    The door is locked.
                    Dark, and locked.
                    ```
                    """,
                StarterCode = """
                    (bool HasKey, bool HasTorch)[] states = [(true, true), (true, false), (false, true), (false, false)];
                    foreach (var (hasKey, hasTorch) in states)
                    {
                        Console.WriteLine((hasKey, hasTorch) switch
                        {
                            (true, true) => "You enter the crypt.",
                            (true, false) => "Too dark to find the lock.",
                            (false, true) => "The door is locked.",
                        });
                    }
                    """,
                ExpectedOutput = "You enter the crypt.\nToo dark to find the lock.\nThe door is locked.\nDark, and locked.",
                MustContain = ["(false, false) =>"],
                MustNotContain = ["_ =>"],
                Hint = "Two bools have four combinations. Which one has no row? The warning's example names it.",
                Solution = """
                    (bool HasKey, bool HasTorch)[] states = [(true, true), (true, false), (false, true), (false, false)];
                    foreach (var (hasKey, hasTorch) in states)
                    {
                        Console.WriteLine((hasKey, hasTorch) switch
                        {
                            (true, true) => "You enter the crypt.",
                            (true, false) => "Too dark to find the lock.",
                            (false, true) => "The door is locked.",
                            (false, false) => "Dark, and locked.",
                        });
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.15.9.e3",
                Tier = ExerciseTier.Core,
                Title = "The number with no name",
                Prompt = """
                    Every rarity has an arm, but an old save holds `(Rarity)9`, and the switch crashes with a **SwitchExpressionException** on it. The compiler warned about exactly this with CS8524. Add a last arm, `_ => "an unknown rarity"`. It should print:

                    ```
                    Common: plain
                    Rare: gets a flavour line
                    9: an unknown rarity
                    ```
                    """,
                StarterCode = """
                    Rarity[] drops = [Rarity.Common, Rarity.Rare, (Rarity)9];
                    foreach (Rarity drop in drops)
                    {
                        Console.WriteLine($"{drop}: {Line(drop)}");
                    }

                    static string Line(Rarity rarity) => rarity switch
                    {
                        Rarity.Common or Rarity.Uncommon => "plain",
                        Rarity.Rare or Rarity.Epic or Rarity.Legendary => "gets a flavour line",
                    };

                    enum Rarity
                    {
                        Common,
                        Uncommon,
                        Rare,
                        Epic,
                        Legendary,
                    }
                    """,
                ExpectedOutput = "Common: plain\nRare: gets a flavour line\n9: an unknown rarity",
                MustContain = ["_ => \"an unknown rarity\""],
                Hint = "An enum variable can hold any number of its underlying type, named or not. Only a catch-all arm covers the unnamed ones.",
                Solution = """
                    Rarity[] drops = [Rarity.Common, Rarity.Rare, (Rarity)9];
                    foreach (Rarity drop in drops)
                    {
                        Console.WriteLine($"{drop}: {Line(drop)}");
                    }

                    static string Line(Rarity rarity) => rarity switch
                    {
                        Rarity.Common or Rarity.Uncommon => "plain",
                        Rarity.Rare or Rarity.Epic or Rarity.Legendary => "gets a flavour line",
                        _ => "an unknown rarity",
                    };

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
                Id = "2.15.9.e4",
                Tier = ExerciseTier.Core,
                Title = "null is an input too",
                Prompt = """
                    `title` is a `string?`, and the switch has no arm for null: that's warning CS8655, and a **SwitchExpressionException** on the second title. Add `null` to the first arm, as `null or ""`. It should print:

                    ```
                    Ayla the Bold
                    Ayla
                    Ayla
                    ```
                    """,
                StarterCode = """
                    string?[] titles = ["the Bold", null, ""];
                    foreach (string? title in titles)
                    {
                        Console.WriteLine(title switch
                        {
                            "" => "Ayla",
                            string text => $"Ayla {text}",
                        });
                    }
                    """,
                ExpectedOutput = "Ayla the Bold\nAyla\nAyla",
                MustContain = ["null or \"\" =>"],
                Hint = "string text never matches null, because a declaration pattern tests the type, and null has none. So null has nowhere to go until an arm names it.",
                Solution = """
                    string?[] titles = ["the Bold", null, ""];
                    foreach (string? title in titles)
                    {
                        Console.WriteLine(title switch
                        {
                            null or "" => "Ayla",
                            string text => $"Ayla {text}",
                        });
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.15.9.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Let the compiler check it",
                Prompt = """
                    Both arms use `when`, so the compiler can't prove they cover every int, and warns with CS8846. Rewrite them as relational patterns, `< 50` and `>= 50`, with no `when` and no `_`. It should print:

                    ```
                    Wren is loyal.
                    Moss is wary.
                    ```
                    """,
                StarterCode = """
                    (string Name, int Loyalty)[] companions = [("Wren", 70), ("Moss", 30)];
                    foreach (var (name, loyalty) in companions)
                    {
                        string mood = loyalty switch
                        {
                            var l when l < 50 => "wary",
                            var l when l >= 50 => "loyal",
                        };
                        Console.WriteLine($"{name} is {mood}.");
                    }
                    """,
                ExpectedOutput = "Wren is loyal.\nMoss is wary.",
                MustContain = ["< 50 =>", ">= 50 =>"],
                MustNotContain = ["when", "_ =>"],
                Hint = "A relational pattern says the same as the when, but in a form the compiler can reason about.",
                Solution = """
                    (string Name, int Loyalty)[] companions = [("Wren", 70), ("Moss", 30)];
                    foreach (var (name, loyalty) in companions)
                    {
                        string mood = loyalty switch
                        {
                            < 50 => "wary",
                            >= 50 => "loyal",
                        };
                        Console.WriteLine($"{name} is {mood}.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.15.9.e6",
                Tier = ExerciseTier.Stretch,
                Title = "A new kind of item",
                Prompt = """
                    Someone added a new kind of item, `Trinket`, and the switch crashes with a **SwitchExpressionException** on it. A base type can always gain new kinds, so this switch needs a catch-all. Add `_ => "stow"`. It should print:

                    ```
                    Ember blade: equip
                    Tonic: drink
                    Lucky coin: stow
                    ```
                    """,
                StarterCode = """
                    Item[] pack = [new Weapon("Ember blade"), new Potion("Tonic"), new Trinket("Lucky coin")];
                    foreach (Item item in pack)
                    {
                        Console.WriteLine($"{item.Name}: {Use(item)}");
                    }

                    static string Use(Item item) => item switch
                    {
                        Weapon => "equip",
                        Potion => "drink",
                    };

                    abstract record Item(string Name);

                    record Weapon(string Name) : Item(Name);

                    record Potion(string Name) : Item(Name);

                    record Trinket(string Name) : Item(Name);
                    """,
                ExpectedOutput = "Ember blade: equip\nTonic: drink\nLucky coin: stow",
                MustContain = ["_ => \"stow\""],
                Hint = "The compiler warned with CS8509 before anyone added Trinket: it never assumes it knows every derived type.",
                Solution = """
                    Item[] pack = [new Weapon("Ember blade"), new Potion("Tonic"), new Trinket("Lucky coin")];
                    foreach (Item item in pack)
                    {
                        Console.WriteLine($"{item.Name}: {Use(item)}");
                    }

                    static string Use(Item item) => item switch
                    {
                        Weapon => "equip",
                        Potion => "drink",
                        _ => "stow",
                    };

                    abstract record Item(string Name);

                    record Weapon(string Name) : Item(Name);

                    record Potion(string Name) : Item(Name);

                    record Trinket(string Name) : Item(Name);
                    """,
            },
            new Exercise
            {
                Id = "2.15.9.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Every length",
                Prompt = """
                    The switch handles empty packs and packs of two or more, but not a pack of exactly one, so the second pack crashes. Add a `[var only]` arm that returns `Just a {only}`, with no `_` arm. Then lengths 0, 1 and 2 or more are all covered. It should print:

                    ```
                    Nothing at all
                    Just a Tonic
                    Rope and 2 more
                    ```
                    """,
                StarterCode = """
                    string[][] packs = [[], ["Tonic"], ["Rope", "Torch", "Tonic"]];
                    foreach (string[] pack in packs)
                    {
                        Console.WriteLine(pack switch
                        {
                            [] => "Nothing at all",
                            [var first, _, .. var rest] => $"{first} and {rest.Length + 1} more",
                        });
                    }
                    """,
                ExpectedOutput = "Nothing at all\nJust a Tonic\nRope and 2 more",
                MustContain = ["[var only] =>"],
                MustNotContain = ["_ =>"],
                Hint = "The compiler's warning names the missing shape: a list of one element.",
                Solution = """
                    string[][] packs = [[], ["Tonic"], ["Rope", "Torch", "Tonic"]];
                    foreach (string[] pack in packs)
                    {
                        Console.WriteLine(pack switch
                        {
                            [] => "Nothing at all",
                            [var only] => $"Just a {only}",
                            [var first, _, .. var rest] => $"{first} and {rest.Length + 1} more",
                        });
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.15.9.e8",
                Tier = ExerciseTier.Challenge,
                Title = "A table the compiler can check",
                Prompt = """
                    Write `Outcome` as a switch on `(roll, advantage)` that covers every int and both bools, with no `_` arm and no `when`, so the compiler can check it completely. The rows, in order:

                    - a roll below 1 or above 20, with or without advantage: `invalid roll`
                    - a 1: `fumble`
                    - a 20, or an 18 or 19 with advantage: `critical hit` (one row, two positional patterns joined with `or`)
                    - 10 or more: `hit`
                    - 2 to 9: `miss`

                    It should print:

                    ```
                    Roll 0: invalid roll
                    Roll 1 with advantage: fumble
                    Roll 5 with advantage: miss
                    Roll 12: hit
                    Roll 18 with advantage: critical hit
                    Roll 18: hit
                    Roll 20: critical hit
                    Roll 25 with advantage: invalid roll
                    ```
                    """,
                StarterCode = """
                    (int Roll, bool Advantage)[] throws = [(0, false), (1, true), (5, true), (12, false), (18, true), (18, false), (20, false), (25, true)];
                    foreach (var (roll, advantage) in throws)
                    {
                        string note = advantage ? " with advantage" : "";
                        Console.WriteLine($"Roll {roll}{note}: {Outcome(roll, advantage)}");
                    }

                    static string Outcome(int roll, bool advantage) => "miss";
                    """,
                ExpectedOutput = "Roll 0: invalid roll\nRoll 1 with advantage: fumble\nRoll 5 with advantage: miss\nRoll 12: hit\nRoll 18 with advantage: critical hit\nRoll 18: hit\nRoll 20: critical hit\nRoll 25 with advantage: invalid roll",
                MustContain = ["(roll, advantage) switch", "(20, _) or (18 or 19, true)"],
                MustNotContain = ["_ =>", "when"],
                Hint = "The first row is (< 1 or > 20, _). The last is (>= 2 and <= 9, _): by then, every other roll has gone, and the compiler can see that nothing is left.",
                Solution = """
                    (int Roll, bool Advantage)[] throws = [(0, false), (1, true), (5, true), (12, false), (18, true), (18, false), (20, false), (25, true)];
                    foreach (var (roll, advantage) in throws)
                    {
                        string note = advantage ? " with advantage" : "";
                        Console.WriteLine($"Roll {roll}{note}: {Outcome(roll, advantage)}");
                    }

                    static string Outcome(int roll, bool advantage) => (roll, advantage) switch
                    {
                        (< 1 or > 20, _) => "invalid roll",
                        (1, _) => "fumble",
                        (20, _) or (18 or 19, true) => "critical hit",
                        (>= 10, _) => "hit",
                        (>= 2 and <= 9, _) => "miss",
                    };
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.15.9.d1",
                Prompt = "This should print `The road runs north.`, `The road runs east.` and `The road runs west.` It compiles with warning **CS8509**, then crashes with a **SwitchExpressionException** when the party heads west.",
                BrokenCode = """
                    Direction[] route = [Direction.North, Direction.East, Direction.West];
                    foreach (Direction direction in route)
                    {
                        string word = direction switch
                        {
                            Direction.North => "north",
                            Direction.East => "east",
                            Direction.South => "south",
                        };
                        Console.WriteLine($"The road runs {word}.");
                    }

                    enum Direction
                    {
                        North,
                        East,
                        South,
                        West,
                    }
                    """,
                ExpectedOutput = "The road runs north.\nThe road runs east.\nThe road runs west.",
                Hint = "One member has no arm. Add it, and a _ arm too, for numbers with no name.",
                Solution = """
                    Direction[] route = [Direction.North, Direction.East, Direction.West];
                    foreach (Direction direction in route)
                    {
                        string word = direction switch
                        {
                            Direction.North => "north",
                            Direction.East => "east",
                            Direction.South => "south",
                            Direction.West => "west",
                            _ => "nowhere",
                        };
                        Console.WriteLine($"The road runs {word}.");
                    }

                    enum Direction
                    {
                        North,
                        East,
                        South,
                        West,
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.15.9.d2",
                Prompt = "This should print `gained`, `unchanged` and `lost`. The compiler warns with **CS8846**: The switch expression does not handle all possible values of its input type (it is not exhaustive). However, a pattern with a 'when' clause might successfully match this value. Then it crashes with a **SwitchExpressionException** on the 0.",
                BrokenCode = """
                    int[] changes = [5, 0, -3];
                    foreach (int change in changes)
                    {
                        Console.WriteLine(change switch
                        {
                            var c when c > 0 => "gained",
                            var c when c < 0 => "lost",
                        });
                    }
                    """,
                ExpectedOutput = "gained\nunchanged\nlost",
                Hint = "Write the tests as relational patterns, so the compiler can check them, and it will show you the value that has no arm.",
                Solution = """
                    int[] changes = [5, 0, -3];
                    foreach (int change in changes)
                    {
                        Console.WriteLine(change switch
                        {
                            > 0 => "gained",
                            0 => "unchanged",
                            < 0 => "lost",
                        });
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Which switch on a `bool` needs no `_` arm?",
                null,
                ["One with a true arm and a false arm", "None: every switch expression needs _", "One with only a true arm", "Any switch on a bool"],
                0,
                "true and false are every value a bool can have, and the compiler knows it."),
            new QuizQuestion(
                "A switch names every member of an enum. Why does the compiler still warn (CS8524)?",
                null,
                ["An enum can hold numbers with no name, which no arm matches", "Enums can never be switched on", "The arms are in the wrong order", "It doesn't: naming every member is enough"],
                0,
                "(Rarity)9 is a valid Rarity value. A _ arm covers it."),
            new QuizQuestion(
                "What happens when a switch expression gets an input no arm matches?",
                null,
                ["It throws a SwitchExpressionException", "It returns the default value", "It skips the line", "It uses the last arm"],
                0,
                "The compiler adds a hidden last arm that throws, with the input in UnmatchedValue."),
            new QuizQuestion(
                "Why can't arms with `when` make a switch exhaustive?",
                null,
                ["The compiler can't see inside a when, so it assumes it might be false", "when arms are always skipped", "when only works in switch statements", "They can, if there are enough of them"],
                0,
                "Write the same test as a relational pattern, and the compiler can check it."),
            new QuizQuestion(
                "Why does a switch on an abstract base record need a `_` arm, even if every derived record has one?",
                null,
                ["A new derived type can always be added, so the compiler never assumes it knows them all", "Abstract types can't be matched", "Records need _ in every switch", "It doesn't need one"],
                0,
                "Class hierarchies are open. Unit 2.16 shows closed hierarchies and unions, which change that."),
        ],
        RecapCards =
        [
            new RecapCard("2.15.9.c1", "What does exhaustive mean for a switch expression?", "Every possible input has an arm. If one might not, the compiler warns (CS8509), and at run time that input throws a SwitchExpressionException."),
            new RecapCard("2.15.9.c2", "Which inputs can be covered without a _ arm?", "bools, number ranges, tuples of those, and lists by length. Enums and class hierarchies always need a catch-all."),
            new RecapCard("2.15.9.c3", "What do CS8524, CS8655 and CS8846 add?", "CS8524: an unnamed enum value isn't covered. CS8655: null isn't. CS8846: only a when arm could take some value, and when doesn't count."),
            new RecapCard("2.15.9.c4", "Is a switch statement checked for missing cases?", "No. Only switch expressions, which must produce a value. A switch statement with no match and no default does nothing."),
        ],
    };
}
