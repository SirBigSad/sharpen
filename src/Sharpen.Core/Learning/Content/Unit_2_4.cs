namespace Sharpen.Core.Learning.Content;

/// <summary>Unit 2.4, Encapsulation and access: deciding what each piece of code may touch, and designing what the outside world sees.</summary>
internal static class Unit_2_4
{
    public static IReadOnlyList<LessonContent> Lessons { get; } =
    [
        AccessModifiers(),
        PrivateAndPublic(),
        InternalAndFileLocalTypes(),
        ProtectedAndPrivateProtected(),
        InformationHiding(),
        Immutability(),
        DesigningAPublicSurface(),
    ];

    private static LessonContent AccessModifiers() => new()
    {
        LessonId = "2.4.1",
        Concept = """
            An **access modifier** is a keyword that decides which code is allowed to use a type or a member. You've typed `public` many times already. This unit explains what it does, and why its opposite, `private`, matters just as much.

            Access modifiers are the tools of **encapsulation**: bundling an object's data together with the code that looks after it, and stopping everything else from reaching in. A `Hero` that controls its own health can promise that health never drops below 0. If any line in the program could change health directly, nobody could promise anything.

            **An everyday picture.** Think of an inn. The common room is open to every traveller. The kitchen is for the inn's own staff. The family recipe book is for the innkeeper's children, wherever they end up working. The staff noticeboard is for anyone employed at this inn. Each door has a rule about who may go through it, and those rules keep the place running.

            **The six access levels:**

            - `public`: any code at all.
            - `private`: only code inside the same type.
            - `internal`: any code in the same **assembly**, the compiled `.dll` or `.exe` (lesson 1.18.1).
            - `protected`: the class itself, and classes **derived** from it (inheritance is unit 2.6).
            - `protected internal`: any code in the same assembly, plus derived classes anywhere.
            - `private protected`: derived classes, but only inside the same assembly.

            Types have one more option, `file`, which keeps a type inside one source file. Lessons 2.4.2 to 2.4.4 take these levels in turn.

            **Where they go.** The modifier comes first in a declaration:

            ```
            public class Hero
            {
                private int _gold;

                public void Loot(int amount)
                {
                    _gold += amount;
                }
            }
            ```

            **The defaults.** Leave the modifier out and C# picks the narrowest sensible level:

            - Members of a class (fields, properties, methods and constructors) are `private`.
            - Types that aren't inside another type are `internal`.

            Professional code usually writes the modifier anyway, so nobody reading it has to remember the defaults.

            **A member is never more visible than its type.** A `public` method inside an `internal` class can only be reached by code that can see the class.

            **The errors to know:**

            - **CS0122**: 'Hero._gold' is inaccessible due to its protection level. The member exists, but it's hidden from where you are. Use one of the class's public members instead.
            - **CS1527**: a type that isn't inside another type can't be `private`, `protected`, `protected internal` or `private protected`. Only `public`, `internal` or `file` make sense there.
            - **CS0107**: more than one protection modifier, as in `public private int _gold;`. Pick one. (`protected internal` and `private protected` are the two pairs that count as a single level.)
            - **CS0106**: the modifier isn't valid for this item. A local variable inside a method can't be `public`, because nothing outside the method can see it anyway.
            """,
        UnderTheHood = """
            Access modifiers survive compilation. In an assembly's **metadata**, every type, field, property and method carries a flag saying how visible it is. The runtime has its own names for them:

            - `Public` for public, and `Private` for private.
            - `Assembly` for internal.
            - `Family` for protected, because derived classes are the class's family.
            - `FamORAssem` for protected internal: family **or** assembly.
            - `FamANDAssem` for private protected: family **and** assembly.

            When the compiler binds a name like `hero._gold`, it first finds the member, then checks its flag against where your code sits. If your code isn't allowed in, you get CS0122. The member really exists, which is why the error says "inaccessible" rather than "doesn't exist" (that would be CS0103 or CS1061).

            The runtime checks as well. C# never produces code that breaks the rules, but hand-written IL could. If it tries to use another type's private member, the runtime refuses to run it and throws a `FieldAccessException` or `MethodAccessException`.

            Access modifiers are **not security**, though. Reflection (unit 13.5) can read private fields on purpose, and anyone can open an assembly in a decompiler and read your private code. Access modifiers protect your design from accidents, not your secrets from people. Never put a password in a private field and think it's hidden.

            They also cost nothing at run time. A public property that returns a private field is usually inlined by the JIT, so reading it is as fast as reading the field directly.
            """,
        Examples =
        [
            new WorkedExample(
                "Public doors, private data",
                """
                var hero = new Hero();
                hero.Loot(30);
                hero.Loot(12);
                Console.WriteLine($"Gold: {hero.Gold}");

                class Hero
                {
                    private int _gold;

                    public int Gold => _gold;

                    public void Loot(int amount)
                    {
                        _gold += amount;
                    }
                }
                """,
                """
                This prints `Gold: 42`.

                - `private int _gold;` can only be used by code between `Hero`'s braces. The `_` at the front is the convention for private fields (lesson 1.18.8), so you can spot them at a glance.
                - `public int Gold => _gold;` is a read-only window onto the field. Anyone can read it; nobody outside can change it through it.
                - `public void Loot` is the only way for outside code to change the gold.

                The top-level code only touches the public members, so it compiles. Try adding `hero._gold = 9999;` before the last line: you'll get CS0122.
                """),
            new WorkedExample(
                "What you get when you write nothing",
                """
                var chest = new Chest();
                chest.Open();

                class Chest
                {
                    int _coins = 25;

                    public void Open()
                    {
                        Console.WriteLine($"The chest holds {_coins} coins.");
                    }
                }
                """,
                """
                This prints `The chest holds 25 coins.`

                - `class Chest` has no modifier, and it isn't inside another type, so it's `internal`.
                - `int _coins` has no modifier, and it's a member of a class, so it's `private`.

                Writing `internal class Chest` and `private int _coins = 25;` would compile to exactly the same program. The explicit version is clearer, because nobody has to remember the defaults.

                Try deleting `public` from the `Open` method. Line 2 then fails with CS0122, because a method with no modifier is private too.
                """),
            new WorkedExample(
                "Private helpers",
                """
                var sword = new Sword(12);
                Console.WriteLine(sword.Swing());
                Console.WriteLine(sword.Swing());
                Console.WriteLine(sword.Swing());

                class Sword(int damage)
                {
                    private int _swings;

                    public string Swing()
                    {
                        _swings++;
                        return IsCritical() ? $"Critical! {damage * 2} damage" : $"{damage} damage";
                    }

                    private bool IsCritical() => _swings % 3 == 0;
                }
                """,
                """
                This prints `12 damage`, `12 damage`, then `Critical! 24 damage`.

                Methods can be private too. `IsCritical` is a helper: it's how `Sword` decides about critical hits today, and it's nobody else's business. Callers only see `Swing`.

                That gives you freedom. Tomorrow you could change the rule to every fourth swing, or base it on a lucky number, and no code outside `Sword` would need to change. Lesson 2.4.5 is all about this idea.

                Try calling `sword.IsCritical()` from the top-level code to see the CS0122 error for a method.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var hero = new Hero();
                Console.WriteLine(hero.Level);

                class Hero
                {
                    int Level = 1;
                }
                """,
                "What happens?",
                ["Error CS0122, because a member with no modifier is private", "It prints 1", "It prints 0", "Error CS0103, because Level doesn't exist"],
                0,
                "Level exists, but a field written without a modifier is private, so only code inside Hero can use it."),
            new PredictQuestion(
                """
                var vault = new Vault();
                Console.WriteLine(vault.Gold);

                class Vault
                {
                    private int _gold = 100;

                    public int Gold => _gold;
                }
                """,
                "What does this print?",
                ["100", "Error CS0122, because _gold is private", "0", "Nothing"],
                0,
                "The public property Gold is written inside Vault, so it's allowed to read the private field and hand back its value."),
            new PredictQuestion(
                """
                Console.WriteLine("Drawing the map");

                private class Map
                {
                }
                """,
                "What happens?",
                ["Error CS1527, because a type that isn't inside another type can't be private", "It prints Drawing the map", "It prints Drawing the map, and Map can only be used in this file", "Error CS0122"],
                0,
                "A type at the top of a file can be public, internal or file. private only makes sense for something inside a type."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.4.1.e1",
                Tier = ExerciseTier.Core,
                Title = "Lock the field",
                Prompt = "Anyone can change `_gold` directly, because it's `public`. Make the field `private`. The program should still print `Gold: 50`, because it only uses the public members.",
                StarterCode = """
                    var hero = new Hero();
                    hero.Loot(50);
                    Console.WriteLine($"Gold: {hero.Gold}");

                    class Hero
                    {
                        public int _gold;

                        public int Gold => _gold;

                        public void Loot(int amount)
                        {
                            _gold += amount;
                        }
                    }
                    """,
                ExpectedOutput = "Gold: 50",
                MustContain = ["private int _gold"],
                Hint = "Change one word on the field's line.",
                Solution = """
                    var hero = new Hero();
                    hero.Loot(50);
                    Console.WriteLine($"Gold: {hero.Gold}");

                    class Hero
                    {
                        private int _gold;

                        public int Gold => _gold;

                        public void Loot(int amount)
                        {
                            _gold += amount;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.4.1.e2",
                Tier = ExerciseTier.Core,
                Title = "Use the way in",
                Prompt = "Line 2 fails with **CS0122: 'Hero._health' is inaccessible due to its protection level**. Keep the field private, and change line 2 to use the public `Drink` method instead, so the program prints `Health: 80`.",
                StarterCode = """
                    var hero = new Hero();
                    hero._health = hero._health + 30;
                    Console.WriteLine($"Health: {hero.Health}");

                    class Hero
                    {
                        private int _health = 50;

                        public int Health => _health;

                        public void Drink(int healing)
                        {
                            _health += healing;
                        }
                    }
                    """,
                ExpectedOutput = "Health: 80",
                MustContain = ["private int _health", "Drink(30)"],
                MustNotContain = ["hero._health"],
                Hint = "Outside code can't touch _health, but it can call Drink and pass it the amount to heal.",
                Solution = """
                    var hero = new Hero();
                    hero.Drink(30);
                    Console.WriteLine($"Health: {hero.Health}");

                    class Hero
                    {
                        private int _health = 50;

                        public int Health => _health;

                        public void Drink(int healing)
                        {
                            _health += healing;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.4.1.e3",
                Tier = ExerciseTier.Core,
                Title = "Spell it out",
                Prompt = "This fails with **CS0122**, because `Burn` has no modifier and so is private. Write every modifier out: make the class `internal`, the field `private` and the method `public`. The program should print `The lantern flickers. Oil left: 2`, then `The lantern flickers. Oil left: 1`.",
                StarterCode = """
                    var lantern = new Lantern();
                    lantern.Burn();
                    lantern.Burn();

                    class Lantern
                    {
                        int _oil = 3;

                        void Burn()
                        {
                            _oil--;
                            Console.WriteLine($"The lantern flickers. Oil left: {_oil}");
                        }
                    }
                    """,
                ExpectedOutput = "The lantern flickers. Oil left: 2\nThe lantern flickers. Oil left: 1",
                MustContain = ["internal class Lantern", "private int _oil", "public void Burn"],
                Hint = "Each modifier goes at the very start of its declaration: before class, before int and before void.",
                Solution = """
                    var lantern = new Lantern();
                    lantern.Burn();
                    lantern.Burn();

                    internal class Lantern
                    {
                        private int _oil = 3;

                        public void Burn()
                        {
                            _oil--;
                            Console.WriteLine($"The lantern flickers. Oil left: {_oil}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.4.1.e4",
                Tier = ExerciseTier.Core,
                Title = "A private helper",
                Prompt = "The shop is having a sale: everything costs 10% less. Add a private method `private int ApplyDiscount(int price)` that returns `price * 90 / 100`, and use it in both public methods, passing `_swordPrice` and `_shieldPrice`. The program should print `Sword: 90` and `Shield: 45`.",
                StarterCode = """
                    var shop = new Shop();
                    Console.WriteLine(shop.SwordPrice());
                    Console.WriteLine(shop.ShieldPrice());

                    class Shop
                    {
                        private int _swordPrice = 100;
                        private int _shieldPrice = 50;

                        public string SwordPrice() => $"Sword: {_swordPrice}";

                        public string ShieldPrice() => $"Shield: {_shieldPrice}";
                    }
                    """,
                ExpectedOutput = "Sword: 90\nShield: 45",
                MustContain = ["private int ApplyDiscount(int price)", "ApplyDiscount(_swordPrice)", "ApplyDiscount(_shieldPrice)"],
                Hint = "Write the helper once, then put ApplyDiscount(_swordPrice) inside the braces of the first interpolated string, and the same for the shield.",
                Solution = """
                    var shop = new Shop();
                    Console.WriteLine(shop.SwordPrice());
                    Console.WriteLine(shop.ShieldPrice());

                    class Shop
                    {
                        private int _swordPrice = 100;
                        private int _shieldPrice = 50;

                        public string SwordPrice() => $"Sword: {ApplyDiscount(_swordPrice)}";

                        public string ShieldPrice() => $"Shield: {ApplyDiscount(_shieldPrice)}";

                        private int ApplyDiscount(int price) => price * 90 / 100;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.4.1.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Add a window",
                Prompt = "The last line can't read the private `_rooms` field (**CS0122**). Don't make the field public. Instead, add a public read-only property `RoomsFree` that returns `_rooms`, and use it in the last line, so the program prints `Rooms free: 4`.",
                StarterCode = """
                    var inn = new Inn();
                    inn.RentRoom();
                    Console.WriteLine($"Rooms free: {inn._rooms}");

                    class Inn
                    {
                        private int _rooms = 5;

                        public void RentRoom()
                        {
                            _rooms--;
                        }
                    }
                    """,
                ExpectedOutput = "Rooms free: 4",
                MustContain = ["private int _rooms", "public int RoomsFree", "inn.RoomsFree"],
                Hint = "A computed property like public int RoomsFree => _rooms; lets anyone read the number without being able to change it.",
                Solution = """
                    var inn = new Inn();
                    inn.RentRoom();
                    Console.WriteLine($"Rooms free: {inn.RoomsFree}");

                    class Inn
                    {
                        private int _rooms = 5;

                        public int RoomsFree => _rooms;

                        public void RentRoom()
                        {
                            _rooms--;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.4.1.e6",
                Tier = ExerciseTier.Stretch,
                Title = "One level at a time",
                Prompt = "The compiler says **CS0107: More than one protection modifier**. The field should be private. Fix it so the program prints `Gold: 15`.",
                StarterCode = """
                    var purse = new Purse();
                    purse.Add(15);
                    Console.WriteLine($"Gold: {purse.Gold}");

                    class Purse
                    {
                        public private int _gold;

                        public int Gold => _gold;

                        public void Add(int amount) => _gold += amount;
                    }
                    """,
                ExpectedOutput = "Gold: 15",
                MustContain = ["private int _gold"],
                MustNotContain = ["public private"],
                Hint = "A member has exactly one access level. Which of the two words should stay?",
                Solution = """
                    var purse = new Purse();
                    purse.Add(15);
                    Console.WriteLine($"Gold: {purse.Gold}");

                    class Purse
                    {
                        private int _gold;

                        public int Gold => _gold;

                        public void Add(int amount) => _gold += amount;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.4.1.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Not that private",
                Prompt = "The compiler says **CS1527: Elements defined in a namespace cannot be explicitly declared as private, protected, protected internal, or private protected**. A class that isn't inside another type can't be private. Make `Quest` internal, so the program prints `Quest: Clear the cellar`.",
                StarterCode = """
                    var quest = new Quest();
                    Console.WriteLine(quest.Title);

                    private class Quest
                    {
                        public string Title => "Quest: Clear the cellar";
                    }
                    """,
                ExpectedOutput = "Quest: Clear the cellar",
                MustContain = ["internal class Quest"],
                Hint = "Swap private for the access level a top-level type gets by default.",
                Solution = """
                    var quest = new Quest();
                    Console.WriteLine(quest.Title);

                    internal class Quest
                    {
                        public string Title => "Quest: Clear the cellar";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.4.1.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Lock the chest",
                Prompt = """
                    Write the inside of the `Chest` class so the program prints `0`, `0`, `40` and `0`.

                    - The chest starts locked, holding the gold passed to its constructor. Keep both facts in `private` fields: an `int` for the gold and a `bool` for the lock.
                    - `public void Unlock(string key)` unlocks it, but only when the key is `ember`.
                    - `public int Take()` returns 0 while the chest is locked. Once it's unlocked, it hands over all the gold and leaves the chest empty.
                    """,
                StarterCode = """
                    var chest = new Chest(40);
                    Console.WriteLine(chest.Take());
                    chest.Unlock("rust");
                    Console.WriteLine(chest.Take());
                    chest.Unlock("ember");
                    Console.WriteLine(chest.Take());
                    Console.WriteLine(chest.Take());

                    class Chest(int gold)
                    {
                        // Add the private fields, then Unlock and Take.
                    }
                    """,
                ExpectedOutput = "0\n0\n40\n0",
                MustContain = ["private int", "private bool", "public void Unlock(string key)", "public int Take()"],
                Hint = "Start the lock field as true and the gold field from the constructor's gold. In Take, return 0 early while locked; otherwise remember the gold in a local variable, set the field to 0, and return the local.",
                Solution = """
                    var chest = new Chest(40);
                    Console.WriteLine(chest.Take());
                    chest.Unlock("rust");
                    Console.WriteLine(chest.Take());
                    chest.Unlock("ember");
                    Console.WriteLine(chest.Take());
                    Console.WriteLine(chest.Take());

                    class Chest(int gold)
                    {
                        private int _gold = gold;
                        private bool _locked = true;

                        public void Unlock(string key)
                        {
                            if (key == "ember")
                            {
                                _locked = false;
                            }
                        }

                        public int Take()
                        {
                            if (_locked)
                            {
                                return 0;
                            }

                            int taken = _gold;
                            _gold = 0;
                            return taken;
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.4.1.d1",
                Prompt = "This should print `Ayla`. The compiler says **CS0122: 'Hero._name' is inaccessible due to its protection level**. The class already offers a way to read the name.",
                BrokenCode = """
                    var hero = new Hero("Ayla");
                    Console.WriteLine(hero._name);

                    class Hero(string name)
                    {
                        private string _name = name;

                        public string Name => _name;
                    }
                    """,
                ExpectedOutput = "Ayla",
                Hint = "Don't widen the field. Look for a public member that returns it.",
                Solution = """
                    var hero = new Hero("Ayla");
                    Console.WriteLine(hero.Name);

                    class Hero(string name)
                    {
                        private string _name = name;

                        public string Name => _name;
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.4.1.d2",
                Prompt = "This should print `The fire crackles.` The compiler says **CS0122: 'Campfire.Light()' is inaccessible due to its protection level**, yet nothing in the code says private. Why?",
                BrokenCode = """
                    var fire = new Campfire();
                    fire.Light();

                    class Campfire
                    {
                        void Light()
                        {
                            Console.WriteLine("The fire crackles.");
                        }
                    }
                    """,
                ExpectedOutput = "The fire crackles.",
                Hint = "A method with no modifier is private. Who needs to be able to light the fire?",
                Solution = """
                    var fire = new Campfire();
                    fire.Light();

                    class Campfire
                    {
                        public void Light()
                        {
                            Console.WriteLine("The fire crackles.");
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What access does a field get when you write no modifier?",
                null,
                ["private", "public", "internal", "protected"],
                0,
                "Members of a class are private unless you say otherwise."),
            new QuizQuestion(
                "What does CS0122 mean?",
                null,
                ["Your code uses a member that its access modifier hides from you", "The member doesn't exist", "The member's name is misspelt", "The class has no constructor"],
                0,
                "The member exists, which is why the error says inaccessible. Go through a public member instead."),
            new QuizQuestion(
                "Which access levels can a type that isn't inside another type have?",
                null,
                ["public, internal or file", "Any of the six", "Only public", "private or public"],
                0,
                "private, protected and the two-word levels only make sense for members and for types inside other types. Anything else is CS1527."),
            new QuizQuestion(
                "A public method sits inside an internal class. Who can call it?",
                null,
                ["Only code in the same assembly, because a member is never more visible than its type", "Any code anywhere", "Only code inside the class", "Nobody, because it's an error"],
                0,
                "To reach the method you have to be able to see the class first, and the class is internal."),
            new QuizQuestion(
                "Do access modifiers stop someone reading a private field?",
                null,
                ["No. They're design rules the compiler checks, not security", "Yes, private fields are encrypted", "Yes, nothing can ever read them", "Only in release builds"],
                0,
                "Reflection and decompilers can read private members. Access modifiers prevent accidents, not snooping."),
        ],
        RecapCards =
        [
            new RecapCard("2.4.1.c1", "What is an access modifier?", "A keyword such as public or private that decides which code can use a type or member."),
            new RecapCard("2.4.1.c2", "What are the defaults?", "Members of a class are private. Types that aren't inside another type are internal."),
            new RecapCard("2.4.1.c3", "What does CS0122 mean?", "The member exists, but its access modifier hides it from your code. Use a public member instead."),
            new RecapCard("2.4.1.c4", "Name the six access levels", "public, private, internal, protected, protected internal and private protected. Types can also be file."),
        ],
    };

    private static LessonContent PrivateAndPublic() => new()
    {
        LessonId = "2.4.2",
        Concept = """
            Most classes you write will only ever need two access levels: `private` for the inside and `public` for the outside. Getting that split right is most of encapsulation.

            **The rule of thumb:** fields are private. Methods and properties start private, and become public when a caller genuinely needs them. Widening a member later is easy. Narrowing one is hard, because other code may already depend on it.

            **An everyday picture.** A shopkeeper's counter is public: you ask for a lantern and hand over your coins. The till behind the counter is private. You never lean over and take your own change, even though you can see exactly where it is. The shopkeeper does it, and that's why the shopkeeper can promise the till always adds up.

            **Private means private to the class, not to the object.** Code inside `Hero` can use the private members of *any* `Hero`, not just its own:

            ```
            public void GiveAllGoldTo(Hero other)
            {
                other._gold += _gold;
                _gold = 0;
            }
            ```

            That's allowed, because the code is written inside `Hero`, and `Hero` is trusted with every hero's details. It's how objects of one class compare, copy and trade with each other without making anything public.

            **Different access for reading and writing.** A property's `get` and `set` can have different access. The most useful pattern in C# is public reading with private writing:

            ```
            public int Gold { get; private set; }
            ```

            Anyone can read `Gold`. Only code inside the class can change it, usually through methods like `Loot` and `TrySpend` that keep the rules. Outside code that tries `hero.Gold = 500;` gets **CS0272**.

            The rules for accessor modifiers:

            - Only one of the two accessors can have a modifier.
            - It must be **more restrictive** than the property itself. `public int Gold { get; public set; }` is error **CS0273**.
            - The property needs both accessors before either can have one.

            **Public fields?** Avoid them. A public field lets any code set any value at any time, and turning it into a property later changes how other code is compiled (lesson 2.4.5). A property costs nothing, so use one.

            **Names show access at a glance.** Private fields are `_camelCase`, like `_gold`. Public members are `PascalCase`, like `Gold` and `Loot` (lesson 1.18.8). When you see `_gold` in a line of code, you know you're inside the class.

            **Private constructors.** Constructors can be private too. Then code outside the class can't use `new` with them. You'll see why that's useful when you meet static factory methods in unit 2.5.

            **The errors to know:**

            - **CS0122**: the member is private (or otherwise hidden) from where you are.
            - **CS0272**: the property's `set` accessor is inaccessible, usually because it's a `private set`. Call one of the class's methods instead.
            - **CS0273**: an accessor's modifier isn't more restrictive than its property.
            """,
        UnderTheHood = """
            Access is checked by **where the code is written**, not by which object it touches. When the compiler meets `other._gold`, it asks one question: is this line inside `Hero`? It can't know which hero `other` will point to when the program runs, so the rule has to be about types. Every line inside `Hero` may use every private member of every `Hero`.

            An auto-property like this one:

            ```
            public int Gold { get; private set; }
            ```

            compiles to three pieces:

            1. A private field with a name you can't type in C#: `<Gold>k__BackingField`.
            2. A public method, `get_Gold`, that returns the field.
            3. A private method, `set_Gold`, that changes it.

            Each method carries its own access flag in the metadata, which is exactly how one property can be public to read and private to write. Outside code that writes `hero.Gold = 5` would need to call `set_Gold`, which is private, so the compiler reports CS0272.

            Is the extra method call slow? No. The JIT **inlines** tiny methods like these, copying their body into the caller, so reading `hero.Gold` ends up as fast as reading a field. Encapsulation is free.
            """,
        Examples =
        [
            new WorkedExample(
                "Public reading, private writing",
                """
                var hero = new Hero();
                hero.GainXp(120);
                hero.GainXp(60);
                Console.WriteLine($"Level {hero.Level}, {hero.Xp} XP");

                class Hero
                {
                    private const int XpPerLevel = 165;

                    public int Level { get; private set; } = 1;
                    public int Xp { get; private set; }

                    public void GainXp(int amount)
                    {
                        Xp += amount;
                        if (Xp >= XpPerLevel)
                        {
                            Xp -= XpPerLevel;
                            Level++;
                        }
                    }
                }
                """,
                """
                This prints `Level 2, 15 XP`.

                - `Level` and `Xp` can be read by anyone, but their setters are private. The only way to change them is `GainXp`, which keeps them in step with each other.
                - The first call takes XP to 120. The second takes it to 180, which passes 165, so the hero levels up and keeps the 15 left over.
                - `XpPerLevel` is a constant (lesson 1.10.9). It's private because no caller needs it.

                Try adding `hero.Level = 60;` before the last line. The compiler stops you with CS0272: no shortcuts to the level cap.
                """),
            new WorkedExample(
                "Private means this class, not this object",
                """
                var ayla = new Hero("Ayla", 50);
                var bram = new Hero("Bram", 20);
                ayla.ShareGoldWith(bram);
                Console.WriteLine(ayla.Describe());
                Console.WriteLine(bram.Describe());

                class Hero(string name, int gold)
                {
                    private int _gold = gold;

                    public void ShareGoldWith(Hero other)
                    {
                        int half = _gold / 2;
                        _gold -= half;
                        other._gold += half;
                    }

                    public string Describe() => $"{name} has {_gold} gold";
                }
                """,
                """
                This prints `Ayla has 25 gold` and `Bram has 45 gold`.

                Look at `other._gold += half;`. It changes the private field of a *different* object. That's allowed, because the line is written inside `Hero`, and private is about which class the code is in.

                From the top-level code, `bram._gold` would still be CS0122. Only `Hero`'s own code is trusted with heroes' gold.
                """),
            new WorkedExample(
                "Why not a public field?",
                """
                var hero = new Hero();
                hero.TakeDamage(30);
                hero.TakeDamage(90);
                Console.WriteLine($"Health: {hero.Health}");

                class Hero
                {
                    public int Health { get; private set; } = 100;

                    public void TakeDamage(int amount)
                    {
                        Health = Math.Max(0, Health - amount);
                    }
                }
                """,
                """
                This prints `Health: 0`, not `Health: -20`.

                The first hit takes health to 70. The second would take it to -20, but `Math.Max(0, ...)` keeps it at 0. That rule, "health is never negative", always holds, because `TakeDamage` is the only way to change `Health`.

                If `Health` were a public field, any line in the program could set it to -20 or 5000, and every one of them would have to remember the rule. A rule an object always keeps true is called an **invariant**, and lesson 2.4.5 goes deeper.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var a = new Counter();
                var b = new Counter();
                a.CopyInto(b);
                Console.WriteLine(b.Value);

                class Counter
                {
                    private int _count = 7;

                    public int Value => _count;

                    public void CopyInto(Counter other) => other._count = _count * 2;
                }
                """,
                "What does this print?",
                ["14", "Error CS0122, because other._count belongs to another object", "7", "0"],
                0,
                "Private is per class, not per object. CopyInto is inside Counter, so it may change any Counter's _count."),
            new PredictQuestion(
                """
                var hero = new Hero();
                hero.Gold = 500;
                Console.WriteLine(hero.Gold);

                class Hero
                {
                    public int Gold { get; private set; }
                }
                """,
                "What happens?",
                ["Error CS0272, because the set accessor is private", "It prints 500", "It prints 0", "Error CS0122, because Gold is private"],
                0,
                "Reading Gold is fine everywhere, but setting it needs the private setter, which only Hero's own code can use."),
            new PredictQuestion(
                """
                Console.WriteLine("Ready");

                class Hero
                {
                    private int Level { get; public set; }
                }
                """,
                "What happens?",
                ["Error CS0273, because an accessor can only be more restrictive than its property", "It prints Ready", "It prints Ready, and Level can be set from anywhere", "Error CS0122"],
                0,
                "An accessor modifier can only narrow the property's access. A public setter on a private property would widen it."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.4.2.e1",
                Tier = ExerciseTier.Core,
                Title = "No more cheating",
                Prompt = "Anyone can set `Gold` to whatever they like, and line 3 does. Make the setter private so only `Hero` can change `Gold`, then delete the cheating line. The program should print `Gold: 35`.",
                StarterCode = """
                    var hero = new Hero();
                    hero.Loot(20);
                    hero.Gold = 9999;
                    hero.Loot(15);
                    Console.WriteLine($"Gold: {hero.Gold}");

                    class Hero
                    {
                        public int Gold { get; set; }

                        public void Loot(int amount)
                        {
                            Gold += amount;
                        }
                    }
                    """,
                ExpectedOutput = "Gold: 35",
                MustContain = ["private set"],
                MustNotContain = ["9999"],
                Hint = "Write private in front of set. The compiler will then reject line 3 with CS0272, which tells you which line to delete.",
                Solution = """
                    var hero = new Hero();
                    hero.Loot(20);
                    hero.Loot(15);
                    Console.WriteLine($"Gold: {hero.Gold}");

                    class Hero
                    {
                        public int Gold { get; private set; }

                        public void Loot(int amount)
                        {
                            Gold += amount;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.4.2.e2",
                Tier = ExerciseTier.Core,
                Title = "Hand it all over",
                Prompt = "Add a public method `GiveAllGoldTo(Hero other)` that moves all of this hero's gold to the other hero by changing `other._gold` directly. The program should print `Ayla: 0` and `Bram: 70`.",
                StarterCode = """
                    var ayla = new Hero("Ayla", 40);
                    var bram = new Hero("Bram", 30);
                    ayla.GiveAllGoldTo(bram);
                    Console.WriteLine(ayla.Describe());
                    Console.WriteLine(bram.Describe());

                    class Hero(string name, int gold)
                    {
                        private int _gold = gold;

                        public string Describe() => $"{name}: {_gold}";

                        // Add GiveAllGoldTo here.
                    }
                    """,
                ExpectedOutput = "Ayla: 0\nBram: 70",
                MustContain = ["public void GiveAllGoldTo(Hero other)", "other._gold"],
                Hint = "Inside Hero, other._gold is allowed even though it's private. Add this hero's _gold to it, then set this hero's _gold to 0.",
                Solution = """
                    var ayla = new Hero("Ayla", 40);
                    var bram = new Hero("Bram", 30);
                    ayla.GiveAllGoldTo(bram);
                    Console.WriteLine(ayla.Describe());
                    Console.WriteLine(bram.Describe());

                    class Hero(string name, int gold)
                    {
                        private int _gold = gold;

                        public string Describe() => $"{name}: {_gold}";

                        public void GiveAllGoldTo(Hero other)
                        {
                            other._gold += _gold;
                            _gold = 0;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.4.2.e3",
                Tier = ExerciseTier.Core,
                Title = "Record it properly",
                Prompt = "The compiler says **CS0272: The property or indexer 'KillLog.Kills' cannot be used in this context because the set accessor is inaccessible**. Use the class's own method to record each kill, so the program prints `Wolves slain: 2`.",
                StarterCode = """
                    var log = new KillLog();
                    log.Kills++;
                    log.Kills++;
                    Console.WriteLine($"Wolves slain: {log.Kills}");

                    class KillLog
                    {
                        public int Kills { get; private set; }

                        public void RecordKill()
                        {
                            Kills++;
                        }
                    }
                    """,
                ExpectedOutput = "Wolves slain: 2",
                MustContain = ["log.RecordKill()"],
                MustNotContain = ["log.Kills++"],
                Hint = "Kills++ needs the setter, which is private. RecordKill is public and does the same job from inside the class.",
                Solution = """
                    var log = new KillLog();
                    log.RecordKill();
                    log.RecordKill();
                    Console.WriteLine($"Wolves slain: {log.Kills}");

                    class KillLog
                    {
                        public int Kills { get; private set; }

                        public void RecordKill()
                        {
                            Kills++;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.4.2.e4",
                Tier = ExerciseTier.Core,
                Title = "Names that show access",
                Prompt = "This works, but its names break the .NET conventions, so a reader can't tell what's private. Rename the private field to `_mana` and the public method to `Cast`, everywhere they're used. The output stays `20`.",
                StarterCode = """
                    var mage = new Mage();
                    mage.cast();
                    mage.cast();
                    Console.WriteLine(mage.ManaLeft);

                    class Mage
                    {
                        private int Mana = 50;

                        public int ManaLeft => Mana;

                        public void cast()
                        {
                            Mana -= 15;
                        }
                    }
                    """,
                ExpectedOutput = "20",
                MustContain = ["private int _mana", "public void Cast()", "mage.Cast()"],
                MustNotContain = ["cast()"],
                Hint = "Private fields are _camelCase and public methods are PascalCase. Rename each one in every place it appears: the field in three places, the method in three.",
                Solution = """
                    var mage = new Mage();
                    mage.Cast();
                    mage.Cast();
                    Console.WriteLine(mage.ManaLeft);

                    class Mage
                    {
                        private int _mana = 50;

                        public int ManaLeft => _mana;

                        public void Cast()
                        {
                            _mana -= 15;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.4.2.e5",
                Tier = ExerciseTier.Stretch,
                Title = "A lantern from scratch",
                Prompt = "Write the `Lantern` class. It has a property `Oil` that starts at 3, can be read by anyone and can only be changed inside the class. Its public method `Burn()` uses one unit of oil, but never lets `Oil` go below 0. The program should print `Oil: 2`, `Oil: 1`, `Oil: 0`, `Oil: 0` and `Oil: 0`.",
                StarterCode = """
                    var lantern = new Lantern();
                    for (int i = 0; i < 5; i++)
                    {
                        lantern.Burn();
                        Console.WriteLine($"Oil: {lantern.Oil}");
                    }

                    class Lantern
                    {
                        // Add Oil and Burn here.
                    }
                    """,
                ExpectedOutput = "Oil: 2\nOil: 1\nOil: 0\nOil: 0\nOil: 0",
                MustContain = ["private set"],
                Hint = "public int Oil { get; private set; } = 3; gives you the property. In Burn, only take oil away when there's some left.",
                Solution = """
                    var lantern = new Lantern();
                    for (int i = 0; i < 5; i++)
                    {
                        lantern.Burn();
                        Console.WriteLine($"Oil: {lantern.Oil}");
                    }

                    class Lantern
                    {
                        public int Oil { get; private set; } = 3;

                        public void Burn()
                        {
                            if (Oil > 0)
                            {
                                Oil--;
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.4.2.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Narrower, not wider",
                Prompt = "The compiler says **CS0273: The accessibility modifier of the 'Hero.Level.set' accessor must be more restrictive than the property or indexer 'Hero.Level'**. The setter should only be usable inside `Hero`. Fix it so the program prints `Level 3`.",
                StarterCode = """
                    var hero = new Hero();
                    hero.LevelUp();
                    hero.LevelUp();
                    Console.WriteLine($"Level {hero.Level}");

                    class Hero
                    {
                        public int Level { get; public set; } = 1;

                        public void LevelUp() => Level++;
                    }
                    """,
                ExpectedOutput = "Level 3",
                MustContain = ["private set"],
                Hint = "The property is already public, so a public setter adds nothing. Which modifier narrows the setter to the class?",
                Solution = """
                    var hero = new Hero();
                    hero.LevelUp();
                    hero.LevelUp();
                    Console.WriteLine($"Level {hero.Level}");

                    class Hero
                    {
                        public int Level { get; private set; } = 1;

                        public void LevelUp() => Level++;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.4.2.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Swap weapons",
                Prompt = "Add a public method `SwapWeaponsWith(Hero other)` that swaps this hero's private `_weapon` with the other hero's. The program should print `Ayla wields the axe` and `Bram wields the bow`.",
                StarterCode = """
                    var ayla = new Hero("Ayla", "bow");
                    var bram = new Hero("Bram", "axe");
                    ayla.SwapWeaponsWith(bram);
                    Console.WriteLine(ayla.Describe());
                    Console.WriteLine(bram.Describe());

                    class Hero(string name, string weapon)
                    {
                        private string _weapon = weapon;

                        public string Describe() => $"{name} wields the {_weapon}";
                    }
                    """,
                ExpectedOutput = "Ayla wields the axe\nBram wields the bow",
                MustContain = ["public void SwapWeaponsWith(Hero other)", "other._weapon"],
                Hint = "Deconstruction (lesson 1.16.6) swaps two values in one line: (a, b) = (b, a). Use _weapon and other._weapon.",
                Solution = """
                    var ayla = new Hero("Ayla", "bow");
                    var bram = new Hero("Bram", "axe");
                    ayla.SwapWeaponsWith(bram);
                    Console.WriteLine(ayla.Describe());
                    Console.WriteLine(bram.Describe());

                    class Hero(string name, string weapon)
                    {
                        private string _weapon = weapon;

                        public string Describe() => $"{name} wields the {_weapon}";

                        public void SwapWeaponsWith(Hero other) => (_weapon, other._weapon) = (other._weapon, _weapon);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.4.2.e8",
                Tier = ExerciseTier.Challenge,
                Title = "A purse that keeps its rules",
                Prompt = """
                    Write the `Purse` class so the program prints `True`, `False` and `Gold: 18`.

                    - `Gold` starts at 0. Anyone can read it; only the purse can change it.
                    - `Earn(int amount)` adds gold, but ignores amounts below 1.
                    - `bool TrySpend(int amount)` takes the gold and returns `true` if the purse holds enough. Otherwise it changes nothing and returns `false`. It also returns `false` for amounts below 1.
                    """,
                StarterCode = """
                    var purse = new Purse();
                    purse.Earn(30);
                    Console.WriteLine(purse.TrySpend(12));
                    Console.WriteLine(purse.TrySpend(25));
                    purse.Earn(-50);
                    Console.WriteLine($"Gold: {purse.Gold}");

                    class Purse
                    {
                        // Add Gold, Earn and TrySpend here.
                    }
                    """,
                ExpectedOutput = "True\nFalse\nGold: 18",
                MustContain = ["private set", "public void Earn(int amount)", "public bool TrySpend(int amount)"],
                Hint = "TrySpend works like int.TryParse: it tries, and the bool says whether it worked. Check first and return false early; only then subtract and return true.",
                Solution = """
                    var purse = new Purse();
                    purse.Earn(30);
                    Console.WriteLine(purse.TrySpend(12));
                    Console.WriteLine(purse.TrySpend(25));
                    purse.Earn(-50);
                    Console.WriteLine($"Gold: {purse.Gold}");

                    class Purse
                    {
                        public int Gold { get; private set; }

                        public void Earn(int amount)
                        {
                            if (amount > 0)
                            {
                                Gold += amount;
                            }
                        }

                        public bool TrySpend(int amount)
                        {
                            if (amount < 1 || amount > Gold)
                            {
                                return false;
                            }

                            Gold -= amount;
                            return true;
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.4.2.d1",
                Prompt = "This should print `Health: 75`. The compiler says **CS0272: The property or indexer 'Hero.Health' cannot be used in this context because the set accessor is inaccessible**.",
                BrokenCode = """
                    var hero = new Hero();
                    hero.Health -= 25;
                    Console.WriteLine($"Health: {hero.Health}");

                    class Hero
                    {
                        public int Health { get; private set; } = 100;

                        public void TakeDamage(int amount)
                        {
                            Health = Math.Max(0, Health - amount);
                        }
                    }
                    """,
                ExpectedOutput = "Health: 75",
                Hint = "Outside code can read Health but not set it. Which public method changes it, and keeps the rules while it does?",
                Solution = """
                    var hero = new Hero();
                    hero.TakeDamage(25);
                    Console.WriteLine($"Health: {hero.Health}");

                    class Hero
                    {
                        public int Health { get; private set; } = 100;

                        public void TakeDamage(int amount)
                        {
                            Health = Math.Max(0, Health - amount);
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.4.2.d2",
                Prompt = "Sharing should leave both heroes with 30 gold, but Ayla keeps all 60 and Bram gets nothing. The program should print `Ayla: 30 gold` and `Bram: 30 gold`.",
                BrokenCode = """
                    var ayla = new Hero("Ayla", 60);
                    var bram = new Hero("Bram", 0);
                    ayla.ShareGoldWith(bram);
                    Console.WriteLine(ayla.Describe());
                    Console.WriteLine(bram.Describe());

                    class Hero(string name, int gold)
                    {
                        private int _gold = gold;

                        public void ShareGoldWith(Hero other)
                        {
                            int half = _gold / 2;
                            _gold -= half;
                            _gold += half;
                        }

                        public string Describe() => $"{name}: {_gold} gold";
                    }
                    """,
                ExpectedOutput = "Ayla: 30 gold\nBram: 30 gold",
                Hint = "The method takes half away and then gives it straight back to the same hero. Private fields belong to the class, so a Hero method can reach the other hero's _gold.",
                Solution = """
                    var ayla = new Hero("Ayla", 60);
                    var bram = new Hero("Bram", 0);
                    ayla.ShareGoldWith(bram);
                    Console.WriteLine(ayla.Describe());
                    Console.WriteLine(bram.Describe());

                    class Hero(string name, int gold)
                    {
                        private int _gold = gold;

                        public void ShareGoldWith(Hero other)
                        {
                            int half = _gold / 2;
                            _gold -= half;
                            other._gold += half;
                        }

                        public string Describe() => $"{name}: {_gold} gold";
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Can a Hero method change another Hero object's private field?",
                null,
                ["Yes. Private means private to the class, not to one object", "No, only its own", "Only if the field is static", "Only through a property"],
                0,
                "Access is checked by where the code is written. Code inside Hero may use the private members of any Hero."),
            new QuizQuestion(
                "What does this property allow?",
                "public int Gold { get; private set; }",
                ["Anyone can read Gold, but only code inside the class can change it", "Nobody outside the class can read or change it", "Anyone can change it, but only the class can read it", "Gold can only be set in an object initializer"],
                0,
                "The get accessor takes the property's access, public. The set accessor is narrowed to private."),
            new QuizQuestion(
                "What's the professional default for a new field?",
                null,
                ["private, with a property or method in front of it if callers need it", "public, so everything can use it", "internal", "protected"],
                0,
                "Start private and widen on purpose. Fields in particular stay private, behind properties."),
            new QuizQuestion(
                "Why does `public int Level { get; public set; }` fail with CS0273?",
                null,
                ["An accessor's modifier must be more restrictive than the property's", "Properties can't be public", "set must come before get", "Auto-properties can't have accessor modifiers"],
                0,
                "An accessor modifier exists to narrow access. public on a public property narrows nothing."),
            new QuizQuestion(
                "What's the conventional name for a private field holding a hero's mana?",
                null,
                ["_mana", "Mana", "mana_", "MANA"],
                0,
                "Private fields are _camelCase, so a reader can tell at a glance that it's private."),
        ],
        RecapCards =
        [
            new RecapCard("2.4.2.c1", "Is private per object or per class?", "Per class. Code inside Hero can use the private members of any Hero object."),
            new RecapCard("2.4.2.c2", "How do you make a property readable everywhere but changeable only inside its class?", "Give it a private setter: public int Gold { get; private set; }"),
            new RecapCard("2.4.2.c3", "What does CS0272 mean?", "You tried to set a property whose set accessor is hidden from you, usually a private set. Call one of the class's methods instead."),
            new RecapCard("2.4.2.c4", "The rules for accessor modifiers", "Only one accessor can have one, it must be more restrictive than the property (CS0273), and the property needs both accessors."),
        ],
    };

    private static LessonContent InternalAndFileLocalTypes() => new()
    {
        LessonId = "2.4.3",
        Concept = """
            So far every program you've written has been compiled into one **assembly**: one `.dll` or `.exe` (lesson 1.18.1). Real apps are built from several. Sharpen itself has two main ones: `Sharpen.Core`, which compiles and runs your code and holds every lesson, and `Sharpen.App`, the app you're tapping on. In Part 10 you'll split Emberfall the same way, into Engine, Content, Game and Tools projects.

            Once there's more than one assembly, a new question appears: which of my types should the other assemblies see?

            **internal** means "any code in this assembly, and nothing outside it". It's the default for a type that isn't inside another type, so `class Hero` and `internal class Hero` mean the same thing. Make `public` only the types and members that other assemblies are meant to use. Everything else, the helpers and the plumbing, stays internal, and you can change it freely without breaking anyone.

            **An everyday picture.** An inn's staff noticeboard. Anyone who works at the inn can read it, whatever their job. Guests can't, and don't need to.

            Even this lesson is internal: it's a class called `Unit_2_4` inside Sharpen.Core, and nothing outside Sharpen.Core needs to see it.

            **Inside one assembly, public and internal behave the same.** A Sharpen program is a single assembly, so you won't see internal block anything yet. It starts doing real work when you write class libraries (unit 10.8).

            **Consistency.** A member can't expose a type that's less visible than itself. If a `public` class had a `public` method returning an `internal` type, code in another assembly could call the method but couldn't name what came back. So the compiler refuses:

            - **CS0050**: a method's return type is less accessible than the method.
            - **CS0051**: a parameter's type is less accessible than the method.
            - **CS0052**: a field's type is less accessible than the field.
            - **CS0053**: a property's type is less accessible than the property.

            The fix is always one of two: make the member (or its class) narrower, or make the type wider. Private members can use internal types freely, because nobody outside sees them.

            **Friends.** An assembly can name another assembly that may see its internals, with the attribute `[assembly: InternalsVisibleTo("Sharpen.Core.Tests")]`. Test projects are the usual friend, and Sharpen.Core names its own tests exactly this way.

            **File-local types.** C# 11 added an even narrower level for types: `file`.

            ```
            file class RarityNames
            {
                public string NameOf(int rarity) => rarity == 2 ? "rare" : "common";
            }
            ```

            A `file` type can only be used in the source file where it's declared, so two files can each have their own `file class Helper` without clashing. It's ideal for a small helper that belongs to one file, and code generators (unit 13.6) use it to avoid name clashes.

            The rules for `file`:

            - It goes on types only, never on members.
            - It replaces the access modifier, so `file internal class` is an error.
            - Only a type that isn't inside another type can be `file`.
            - An ordinary type can't use a `file` type in a public signature, such as a public method's return type, because code in other files couldn't name it. Using one inside a method body is always fine.
            """,
        UnderTheHood = """
            When another project references your assembly, the compiler reads your metadata to learn what's inside. Internal types are listed there too, flagged `Assembly`, but the compiler treats them as off limits and reports CS0122 if that project tries to use one. The exception is a project named in your assembly's `InternalsVisibleTo` attribute: the compiler lets that one in, and so does the runtime.

            Sharpen compiles your program together with its own support code into a single assembly, called `SharpenProgram`. That's why internal never gets in your way here.

            **How file-local types work.** Two files can both declare `file class Helper`, yet an assembly can't hold two types with the same full name. So the compiler quietly renames them. In the metadata, each file-local type gets a generated name built from its own name and its file, using characters such as `<` and `>` that C# code can't type. The two helpers become two differently named types, and neither can be named from anywhere else.

            At run time there's nothing special about them: a file-local type is an ordinary internal type with an unusual name. All of the "this file only" checking happens in the compiler.

            **Why the consistency errors exist.** CS0050 to CS0053 make sure a public surface never mentions something its users can't see. Without them, another assembly could receive an object it couldn't name, store in a variable of the right type, or pass back. The compiler catches the mistake in your project, before anyone else is affected.
            """,
        Examples =
        [
            new WorkedExample(
                "A public front, an internal back room",
                """
                var smith = new Blacksmith();
                Console.WriteLine(smith.Repair("rusty sword", 40));
                Console.WriteLine(smith.Repair("cracked shield", 90));

                public class Blacksmith
                {
                    private PriceList _prices = new();

                    public string Repair(string item, int damage) =>
                        $"Repairing the {item} costs {_prices.RepairCost(damage)} gold.";
                }

                internal class PriceList
                {
                    public int RepairCost(int damage) => 2 + damage / 10;
                }
                """,
                """
                This prints `Repairing the rusty sword costs 6 gold.` and `Repairing the cracked shield costs 11 gold.`

                - `Blacksmith` is public: it's the part other assemblies would use.
                - `PriceList` is internal: it's how the blacksmith works out prices today, and nobody outside needs it.
                - The public class keeps an internal type in a **private** field. That's fine, because nothing outside the class can see the field.

                Try making `_prices` public. You'll get CS0052, because a public field would expose the internal `PriceList` to the world.
                """),
            new WorkedExample(
                "A file-local helper",
                """
                var ayla = new Hero("Ayla", 3);
                var bram = new Hero("Bram", 12);
                Console.WriteLine(ayla.Describe());
                Console.WriteLine(bram.Describe());

                class Hero(string name, int level)
                {
                    public string Describe() => $"{name}, {new TitleBook().TitleFor(level)}";
                }

                file class TitleBook
                {
                    public string TitleFor(int level) => level < 10 ? "a fresh recruit" : "a seasoned blade";
                }
                """,
                """
                This prints `Ayla, a fresh recruit` and `Bram, a seasoned blade`.

                - `file class TitleBook` can only be used in this file. If another file in the same project had its own `TitleBook`, the two would never clash.
                - `Hero` is an ordinary internal class, and it uses `TitleBook` *inside a method body*, which is always allowed.
                - The top-level statements are in the same file, so they could use `TitleBook` too.

                Try changing `Describe` to return a `TitleBook`. The compiler refuses, because an ordinary class's public method can't mention a file-local type.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var log = new QuestLog();
                Console.WriteLine(log.Count);

                public class QuestLog
                {
                    internal int Count { get; } = 3;
                }
                """,
                "What does this print?",
                ["3", "Error CS0122, because Count is internal", "0", "An error, because a public class can't have internal members"],
                0,
                "The top-level code is in the same assembly as QuestLog, and internal means anything in the same assembly."),
            new PredictQuestion(
                """
                Console.WriteLine("Loaded");

                public class Party
                {
                    public Companion Leader { get; } = new();
                }

                internal class Companion
                {
                }
                """,
                "What happens?",
                ["Error CS0053, because a public property can't expose an internal type", "It prints Loaded", "It prints Loaded, but Leader is null", "Error CS0122"],
                0,
                "Another assembly could see Party.Leader but not the Companion type it holds. Make Party internal or Companion public."),
            new PredictQuestion(
                """
                var guide = new Guide();
                Console.WriteLine(guide.Tip());

                file class Guide
                {
                    public string Tip() => "Rest at inns.";
                }
                """,
                "What happens?",
                ["It prints Rest at inns.", "An error, because top-level statements can't use file-local types", "An error, because a file class can't have public methods", "It prints nothing"],
                0,
                "The top-level statements are in the same file as Guide, so they can use it. Its members can have any access the class needs."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.4.3.e1",
                Tier = ExerciseTier.Core,
                Title = "Say the default",
                Prompt = "`Tavern` is already internal, because that's the default for a type that isn't inside another type. Say so explicitly by writing the modifier. The output stays `The Rusty Kettle: 4 rooms, 1 gold a night`.",
                StarterCode = """
                    var tavern = new Tavern();
                    Console.WriteLine(tavern.Sign());

                    class Tavern
                    {
                        public string Sign() => "The Rusty Kettle: 4 rooms, 1 gold a night";
                    }
                    """,
                ExpectedOutput = "The Rusty Kettle: 4 rooms, 1 gold a night",
                MustContain = ["internal class Tavern"],
                Hint = "The modifier goes in front of the word class.",
                Solution = """
                    var tavern = new Tavern();
                    Console.WriteLine(tavern.Sign());

                    internal class Tavern
                    {
                        public string Sign() => "The Rusty Kettle: 4 rooms, 1 gold a night";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.4.3.e2",
                Tier = ExerciseTier.Core,
                Title = "Narrow the class",
                Prompt = "The compiler says **CS0050: Inconsistent accessibility: return type 'Monster' is less accessible than method 'Bestiary.Find()'**. This program is a single assembly, so nothing needs `Bestiary` to be public. Make `Bestiary` internal, so the program prints `A cave wolf: quick, hungry, afraid of fire.`",
                StarterCode = """
                    var bestiary = new Bestiary();
                    Console.WriteLine(bestiary.Find().Describe());

                    public class Bestiary
                    {
                        public Monster Find() => new Monster();
                    }

                    internal class Monster
                    {
                        public string Describe() => "A cave wolf: quick, hungry, afraid of fire.";
                    }
                    """,
                ExpectedOutput = "A cave wolf: quick, hungry, afraid of fire.",
                MustContain = ["internal class Bestiary"],
                Hint = "If Bestiary is internal, its public method can only be reached from inside the assembly, where Monster is visible too.",
                Solution = """
                    var bestiary = new Bestiary();
                    Console.WriteLine(bestiary.Find().Describe());

                    internal class Bestiary
                    {
                        public Monster Find() => new Monster();
                    }

                    internal class Monster
                    {
                        public string Describe() => "A cave wolf: quick, hungry, afraid of fire.";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.4.3.e3",
                Tier = ExerciseTier.Core,
                Title = "Widen the type",
                Prompt = "The compiler says **CS0051: Inconsistent accessibility: parameter type 'Wound' is less accessible than method 'Healer.Treat(Wound)'**. This time, fix it the other way: keep `Healer` public and make `Wound` public too. The program should print `You bind the wound and restore 12 health.`",
                StarterCode = """
                    var healer = new Healer();
                    Console.WriteLine(healer.Treat(new Wound(12)));

                    public class Healer
                    {
                        public string Treat(Wound wound) => $"You bind the wound and restore {wound.Size} health.";
                    }

                    internal class Wound(int size)
                    {
                        public int Size => size;
                    }
                    """,
                ExpectedOutput = "You bind the wound and restore 12 health.",
                MustContain = ["public class Healer", "public class Wound"],
                Hint = "A public method can only take parameters whose types are at least as visible as the method.",
                Solution = """
                    var healer = new Healer();
                    Console.WriteLine(healer.Treat(new Wound(12)));

                    public class Healer
                    {
                        public string Treat(Wound wound) => $"You bind the wound and restore {wound.Size} health.";
                    }

                    public class Wound(int size)
                    {
                        public int Size => size;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.4.3.e4",
                Tier = ExerciseTier.Core,
                Title = "Keep the helper in its file",
                Prompt = "`RarityNames` is only a helper for this file. Make it file-local. The output stays `Wolf pelt (uncommon)`.",
                StarterCode = """
                    var drop = new Drop("Wolf pelt", 1);
                    Console.WriteLine(drop.Describe());

                    class Drop(string name, int rarity)
                    {
                        public string Describe() => $"{name} ({new RarityNames().NameOf(rarity)})";
                    }

                    class RarityNames
                    {
                        public string NameOf(int rarity) => rarity switch
                        {
                            0 => "common",
                            1 => "uncommon",
                            2 => "rare",
                            _ => "epic",
                        };
                    }
                    """,
                ExpectedOutput = "Wolf pelt (uncommon)",
                MustContain = ["file class RarityNames"],
                Hint = "file goes where an access modifier would go, in front of class.",
                Solution = """
                    var drop = new Drop("Wolf pelt", 1);
                    Console.WriteLine(drop.Describe());

                    class Drop(string name, int rarity)
                    {
                        public string Describe() => $"{name} ({new RarityNames().NameOf(rarity)})";
                    }

                    file class RarityNames
                    {
                        public string NameOf(int rarity) => rarity switch
                        {
                            0 => "common",
                            1 => "uncommon",
                            2 => "rare",
                            _ => "epic",
                        };
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.4.3.e5",
                Tier = ExerciseTier.Stretch,
                Title = "file stands alone",
                Prompt = "A file-local type can't also have an access modifier, so the compiler rejects `file internal`. Fix the declaration so `Map` is file-local and the program prints `North: the Ashen Road. East: the river.`",
                StarterCode = """
                    var map = new Map();
                    Console.WriteLine(map.Describe());

                    file internal class Map
                    {
                        public string Describe() => "North: the Ashen Road. East: the river.";
                    }
                    """,
                ExpectedOutput = "North: the Ashen Road. East: the river.",
                MustContain = ["file class Map"],
                MustNotContain = ["file internal"],
                Hint = "file is the type's whole access level. Delete the other modifier.",
                Solution = """
                    var map = new Map();
                    Console.WriteLine(map.Describe());

                    file class Map
                    {
                        public string Describe() => "North: the Ashen Road. East: the river.";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.4.3.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Keep the ledger behind the bar",
                Prompt = "The compiler says **CS0053: Inconsistent accessibility: property type 'Ledger' is less accessible than property 'Inn.Book'**. Nobody outside `Inn` needs the ledger itself, only the takings. Keep both classes as they are, and make the `Book` property private. The program should print `Takings: 2 gold`.",
                StarterCode = """
                    var inn = new Inn();
                    inn.RentRoom();
                    inn.RentRoom();
                    Console.WriteLine($"Takings: {inn.Takings} gold");

                    public class Inn
                    {
                        public Ledger Book { get; } = new();

                        public int Takings => Book.Gold;

                        public void RentRoom() => Book.Record(1);
                    }

                    internal class Ledger
                    {
                        public int Gold { get; private set; }

                        public void Record(int amount) => Gold += amount;
                    }
                    """,
                ExpectedOutput = "Takings: 2 gold",
                MustContain = ["public class Inn", "private Ledger Book", "internal class Ledger"],
                Hint = "A private property can have any type, because nothing outside the class can see it.",
                Solution = """
                    var inn = new Inn();
                    inn.RentRoom();
                    inn.RentRoom();
                    Console.WriteLine($"Takings: {inn.Takings} gold");

                    public class Inn
                    {
                        private Ledger Book { get; } = new();

                        public int Takings => Book.Gold;

                        public void RentRoom() => Book.Record(1);
                    }

                    internal class Ledger
                    {
                        public int Gold { get; private set; }

                        public void Record(int amount) => Gold += amount;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.4.3.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Use it inside, not in the signature",
                Prompt = "`Compass` is file-local, so the ordinary class `Explorer` can't return one from a public method, and the compiler refuses. Keep `Compass` file-local. Change `Heading()` to return a `string`, using a `Compass` inside the method, and print it directly. The program should print `Heading north-east`.",
                StarterCode = """
                    var explorer = new Explorer();
                    Console.WriteLine(explorer.Heading().Point());

                    class Explorer
                    {
                        public Compass Heading() => new Compass();
                    }

                    file class Compass
                    {
                        public string Point() => "north-east";
                    }
                    """,
                ExpectedOutput = "Heading north-east",
                MustContain = ["file class Compass", "public string Heading()"],
                Hint = "Inside Heading, new Compass().Point() gives you the direction. Build the text with string interpolation.",
                Solution = """
                    var explorer = new Explorer();
                    Console.WriteLine(explorer.Heading());

                    class Explorer
                    {
                        public string Heading() => $"Heading {new Compass().Point()}";
                    }

                    file class Compass
                    {
                        public string Point() => "north-east";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.4.3.e8",
                Tier = ExerciseTier.Challenge,
                Title = "A public shop, a private price book",
                Prompt = """
                    Write two classes so the program prints `A potion costs 5 gold.`, `A rope costs 2 gold.` and `Nobody here sells a dragon.`

                    - `public class Shop` with a public method `Buy(string item)` that returns the line to print.
                    - `file class PriceBook` with a method `PriceOf(string item)` that returns 5 for `potion`, 2 for `rope`, and 0 for anything else.

                    `Shop` should use a `PriceBook` inside `Buy`, so the price book never appears in the shop's public surface.
                    """,
                StarterCode = """
                    var shop = new Shop();
                    Console.WriteLine(shop.Buy("potion"));
                    Console.WriteLine(shop.Buy("rope"));
                    Console.WriteLine(shop.Buy("dragon"));

                    // Write Shop and PriceBook here.
                    """,
                ExpectedOutput = "A potion costs 5 gold.\nA rope costs 2 gold.\nNobody here sells a dragon.",
                MustContain = ["public class Shop", "file class PriceBook"],
                Hint = "A switch expression (lesson 1.12.2) makes PriceOf one line. In Buy, store the price in a local variable, then choose the text with ?: depending on whether it's above 0.",
                Solution = """
                    var shop = new Shop();
                    Console.WriteLine(shop.Buy("potion"));
                    Console.WriteLine(shop.Buy("rope"));
                    Console.WriteLine(shop.Buy("dragon"));

                    public class Shop
                    {
                        public string Buy(string item)
                        {
                            int price = new PriceBook().PriceOf(item);
                            return price > 0 ? $"A {item} costs {price} gold." : $"Nobody here sells a {item}.";
                        }
                    }

                    file class PriceBook
                    {
                        public int PriceOf(string item) => item switch
                        {
                            "potion" => 5,
                            "rope" => 2,
                            _ => 0,
                        };
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.4.3.d1",
                Prompt = "The compiler says **CS0050: Inconsistent accessibility: return type 'Reward' is less accessible than method 'Quest.Complete()'**. Fix it so the program prints `Reward: 40 gold and a wolf-fang charm`.",
                BrokenCode = """
                    var quest = new Quest();
                    Console.WriteLine(quest.Complete().Describe());

                    public class Quest
                    {
                        public Reward Complete() => new Reward();
                    }

                    internal class Reward
                    {
                        public string Describe() => "Reward: 40 gold and a wolf-fang charm";
                    }
                    """,
                ExpectedOutput = "Reward: 40 gold and a wolf-fang charm",
                Hint = "Either make Quest narrower or make Reward wider. In a one-assembly program, internal is plenty for both.",
                Solution = """
                    var quest = new Quest();
                    Console.WriteLine(quest.Complete().Describe());

                    internal class Quest
                    {
                        public Reward Complete() => new Reward();
                    }

                    internal class Reward
                    {
                        public string Describe() => "Reward: 40 gold and a wolf-fang charm";
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.4.3.d2",
                Prompt = "Someone wanted `RestRules` to be visible only in this file, so they wrote `private class`. The compiler says **CS1527: Elements defined in a namespace cannot be explicitly declared as private, protected, protected internal, or private protected**. Use the modifier that really means \"this file only\". The program should print `You rest by the fire and recover 12 health.`",
                BrokenCode = """
                    var camp = new Campfire();
                    Console.WriteLine(camp.Rest(40));

                    class Campfire
                    {
                        public string Rest(int missing) => $"You rest by the fire and recover {new RestRules().Recovered(missing)} health.";
                    }

                    private class RestRules
                    {
                        public int Recovered(int missing) => missing * 30 / 100;
                    }
                    """,
                ExpectedOutput = "You rest by the fire and recover 12 health.",
                Hint = "C# 11 added a modifier for types that belong to one source file.",
                Solution = """
                    var camp = new Campfire();
                    Console.WriteLine(camp.Rest(40));

                    class Campfire
                    {
                        public string Rest(int missing) => $"You rest by the fire and recover {new RestRules().Recovered(missing)} health.";
                    }

                    file class RestRules
                    {
                        public int Recovered(int missing) => missing * 30 / 100;
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Who can use an internal class?",
                null,
                ["Any code in the same assembly", "Only code in the same file", "Only classes derived from it", "Any code in any assembly"],
                0,
                "internal draws the line around the assembly: the compiled .dll or .exe."),
            new QuizQuestion(
                "What access does a type get when it has no modifier and isn't inside another type?",
                null,
                ["internal", "public", "private", "file"],
                0,
                "Top-level types default to internal: visible in their own assembly only."),
            new QuizQuestion(
                "Why does a public method of a public class returning an internal type fail with CS0050?",
                null,
                ["Code in other assemblies could call the method but couldn't use the type it returns", "Internal types can never be returned from methods", "Methods can only return public types", "It doesn't fail; internal and public are the same"],
                0,
                "A public surface must only mention types its users can see. Make the method's class narrower or the type wider."),
            new QuizQuestion(
                "What does `file class Helper` mean?",
                null,
                ["Helper can only be used in the source file it's declared in", "Helper is saved to a file when the program runs", "Helper can only read and write files", "Helper is public to every file"],
                0,
                "file-local types are for helpers that belong to one file, and two files can each have their own Helper."),
            new QuizQuestion(
                "In a one-file Sharpen program, why do public and internal behave the same?",
                null,
                ["The whole program is one assembly", "Sharpen ignores access modifiers", "internal is just another word for public", "Top-level statements make everything public"],
                0,
                "internal hides things from other assemblies, and a Sharpen program doesn't have any others."),
        ],
        RecapCards =
        [
            new RecapCard("2.4.3.c1", "What does internal mean?", "Visible to any code in the same assembly, hidden from other assemblies. It's the default for types that aren't inside another type."),
            new RecapCard("2.4.3.c2", "What is a file-local type?", "A type declared with file. Only code in the same source file can use it, so two files can each have a helper with the same name."),
            new RecapCard("2.4.3.c3", "What do CS0050 to CS0053 mean?", "Inconsistent accessibility: a member exposes a type that's less visible than the member. Make the member narrower or the type wider."),
            new RecapCard("2.4.3.c4", "What is InternalsVisibleTo for?", "An assembly attribute that lets one named assembly, usually the test project, see your internal types."),
        ],
    };

    private static LessonContent ProtectedAndPrivateProtected() => new()
    {
        LessonId = "2.4.4",
        Concept = """
            Sometimes a class wants to share a detail with its "children" but not with the rest of the world. That's what `protected` is for.

            **A first look at inheritance.** You'll learn inheritance properly in unit 2.6. For this lesson you only need one piece of syntax:

            ```
            class Warrior : Hero
            {
            }
            ```

            The colon means `Warrior` **derives from** `Hero`. A warrior *is a* hero: it has everything a hero has, plus whatever `Warrior` adds. `Hero` is the **base class** and `Warrior` is the **derived class**.

            **protected** means: this class, and any class derived from it. Outside code can't see it.

            ```
            class Hero
            {
                protected int Power { get; set; } = 10;
            }

            class Warrior : Hero
            {
                public void Rage() => Power += 5;
            }
            ```

            `Rage` is allowed to use `Power`, because `Warrior` derives from `Hero`. From the top-level statements, `warrior.Power` is **CS0122**, just like a private member.

            **Private really means private.** A derived class can't use its base class's private members. They're still part of every `Warrior` object, but only `Hero`'s own code can name them. When a derived class needs something, the base class decides how much to share, usually with a protected property or method.

            **An everyday picture.** A family recipe book. Your children may read it and add to it, wherever they live now. The neighbours can't. Your diary, though, is yours alone: not even your children get to read it.

            **The two-word levels.** C# has two access levels made of two words:

            - `protected internal`: derived classes anywhere, **or** any code in the same assembly. It's wider than both words on their own.
            - `private protected`: derived classes, **and** only in the same assembly. It's narrower than both. It arrived in C# 7.2.

            In a one-assembly program, `protected internal` behaves like `internal`, and `private protected` behaves like `protected`. The difference appears when classes in other assemblies derive from yours.

            **The most useful pattern** is public reading with protected writing:

            ```
            public int Health { get; protected set; }
            ```

            Everyone can see a hero's health, but only the hero family can change it.

            **The protected rule that surprises people.** Inside `Warrior`, you can use `Power` on `this`, or on another `Warrior`. You can't use it through a variable of type `Hero`: that hero might really be a `Mage`, and a mage's insides are none of a warrior's business. That's error **CS1540**.

            **Prefer protected methods and properties to protected fields.** Derived classes may be written by other people, years later. If they can change a field directly, they can break the base class's rules. A protected method lets the base class stay in control.

            **The errors to know:**

            - **CS0122**: the member is protected or private, and your code isn't in a class that's allowed to see it.
            - **CS1540**: Cannot access protected member via a qualifier of the base type; the qualifier must be of the derived type (or derived from it).
            """,
        UnderTheHood = """
            A `Warrior` object in memory holds all of `Hero`'s fields, including the private ones, followed by the fields `Warrior` adds. Inheritance shares the data. Access modifiers only decide which code may *name* each piece.

            In the metadata, protected is `Family`, protected internal is `FamORAssem` and private protected is `FamANDAssem` (lesson 2.4.1). The runtime has understood "family and assembly" since the first version of .NET. C# simply had no keyword for it until `private protected` arrived in C# 7.2.

            **Why CS1540 exists.** Suppose `Hero` has a protected `Mana`, and `Mage` derives from `Hero`. If CS1540 weren't a rule, anyone could write a tiny `Spy : Hero` class with a method that takes a `Hero`, pass a mage into it, and change the mage's mana. Protected would protect nothing. So the compiler insists that, through a variable, a derived class can only touch protected members of objects of *its own kind*: `this`, or a variable whose type is the derived class or something derived from it.

            **Protected is part of your surface.** Once other people derive from your class, removing or changing a protected member breaks their code, just like a public one. So designers treat protected as "public, to a smaller audience", and keep it as small as their public members.
            """,
        Examples =
        [
            new WorkedExample(
                "A derived class uses a protected member",
                """
                var warrior = new Warrior();
                warrior.Rage();
                warrior.Rage();
                Console.WriteLine(warrior.Describe());

                class Hero
                {
                    protected int Power { get; set; } = 10;

                    public string Describe() => $"Power: {Power}";
                }

                class Warrior : Hero
                {
                    public void Rage()
                    {
                        Power += 5;
                    }
                }
                """,
                """
                This prints `Power: 20`.

                - `class Warrior : Hero` makes `Warrior` a kind of `Hero`. A `Warrior` object has `Power` and `Describe`, inherited from `Hero`, plus its own `Rage`.
                - `Rage` changes `Power`. That's allowed because `Power` is protected and `Warrior` derives from `Hero`.
                - The top-level code calls `Describe`, which is public and inherited.

                Try adding `warrior.Power = 99;` to the top-level code. You'll get CS0122: protected members are for the family, not the outside world.
                """),
            new WorkedExample(
                "Public to read, protected to change",
                """
                var mage = new Mage();
                mage.CastFireball();
                Console.WriteLine($"Mage mana: {mage.Mana}");

                var cleric = new Cleric();
                cleric.Heal();
                cleric.Pray();
                Console.WriteLine($"Cleric mana: {cleric.Mana}");

                class Caster
                {
                    public int Mana { get; protected set; } = 100;
                }

                class Mage : Caster
                {
                    public void CastFireball() => Mana -= 30;
                }

                class Cleric : Caster
                {
                    public void Heal() => Mana -= 40;

                    public void Pray() => Mana = Math.Min(100, Mana + 25);
                }
                """,
                """
                This prints `Mage mana: 70` and `Cleric mana: 85`.

                `Mana` has a public getter and a protected setter. The top-level code can read it, but only `Caster` and the classes derived from it can change it.

                Both derived classes spend mana in their own way. The cleric heals for 40, going down to 60, then prays to get 25 back, reaching 85. Every change goes through code in the `Caster` family, so the family's rules are the only ones that apply.
                """),
            new WorkedExample(
                "The two-word levels in one assembly",
                """
                var ranger = new Ranger();
                ranger.Aim();
                Console.WriteLine($"Focus: {ranger.Focus}");
                Console.WriteLine(ranger.Report());

                class Hero
                {
                    protected internal int Focus { get; set; } = 50;
                    private protected int Fatigue { get; set; }
                }

                class Ranger : Hero
                {
                    public void Aim()
                    {
                        Focus -= 20;
                        Fatigue += 1;
                    }

                    public string Report() => $"Fatigue: {Fatigue}";
                }
                """,
                """
                This prints `Focus: 30` and `Fatigue: 1`.

                - `Focus` is protected internal: derived classes **or** the same assembly. The top-level code is in the same assembly, so it can read `ranger.Focus` directly.
                - `Fatigue` is private protected: derived classes **and** the same assembly. `Ranger` qualifies, but the top-level code isn't a derived class.

                Try printing `ranger.Fatigue` from the top-level code. That's CS0122.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var rogue = new Rogue();
                Console.WriteLine(rogue.Steal());

                class Hero
                {
                    private int _gold = 5;
                }

                class Rogue : Hero
                {
                    public int Steal() => _gold * 2;
                }
                """,
                "What happens?",
                ["Error CS0122, because private members aren't visible to derived classes", "It prints 10", "It prints 5", "It prints 0"],
                0,
                "Every Rogue object contains _gold, but only Hero's own code can name it. To share it, Hero would need to make it protected or offer a protected member."),
            new PredictQuestion(
                """
                var hero = new Hero();
                Console.WriteLine(hero.Stamina);

                class Hero
                {
                    protected internal int Stamina { get; set; } = 40;
                }
                """,
                "What does this print?",
                ["40", "Error CS0122, because Stamina is protected", "0", "An error, because protected internal isn't a real modifier"],
                0,
                "protected internal means derived classes or the same assembly. The top-level code is in the same assembly."),
            new PredictQuestion(
                """
                var bram = new Warrior();
                bram.Taunt(new Hero());

                class Hero
                {
                    protected int Threat { get; set; }
                }

                class Warrior : Hero
                {
                    public void Taunt(Hero target)
                    {
                        target.Threat += 10;
                        Console.WriteLine(target.Threat);
                    }
                }
                """,
                "What happens?",
                ["Error CS1540, because a Warrior can only use Threat through a Warrior", "It prints 10", "It prints 0", "Error CS0122, because Threat is private"],
                0,
                "target is a Hero, which might be any kind of hero. A derived class may only touch protected members of its own kind of object."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.4.4.e1",
                Tier = ExerciseTier.Core,
                Title = "Let the family in",
                Prompt = "`Paladin` can't use `Faith` (**CS0122**), because private members are for `Hero` alone. Change `Faith` so derived classes can use it but outside code still can't. The program should print `Faith: 15`.",
                StarterCode = """
                    var paladin = new Paladin();
                    paladin.Smite();
                    Console.WriteLine(paladin.Describe());

                    class Hero
                    {
                        private int Faith { get; set; } = 20;

                        public string Describe() => $"Faith: {Faith}";
                    }

                    class Paladin : Hero
                    {
                        public void Smite() => Faith -= 5;
                    }
                    """,
                ExpectedOutput = "Faith: 15",
                MustContain = ["protected int Faith"],
                Hint = "One word changes. Which access level means the class and its derived classes?",
                Solution = """
                    var paladin = new Paladin();
                    paladin.Smite();
                    Console.WriteLine(paladin.Describe());

                    class Hero
                    {
                        protected int Faith { get; set; } = 20;

                        public string Describe() => $"Faith: {Faith}";
                    }

                    class Paladin : Hero
                    {
                        public void Smite() => Faith -= 5;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.4.4.e2",
                Tier = ExerciseTier.Core,
                Title = "Rage is built, not set",
                Prompt = "A guardian's rage is built by danger, but line 4 just sets it. Give `Rage` a `protected set`, so outside code can read it but only the hero family can change it, then delete the cheating line. The program should print `Rage: 30`.",
                StarterCode = """
                    var guardian = new Guardian();
                    guardian.TakeHit();
                    guardian.TakeHit();
                    guardian.Rage = 100;
                    guardian.TakeHit();
                    Console.WriteLine($"Rage: {guardian.Rage}");

                    class Hero
                    {
                        public int Rage { get; set; }
                    }

                    class Guardian : Hero
                    {
                        public void TakeHit() => Rage += 10;
                    }
                    """,
                ExpectedOutput = "Rage: 30",
                MustContain = ["protected set"],
                MustNotContain = ["Rage = 100"],
                Hint = "Write protected in front of set. The compiler will then reject the cheating line with CS0272.",
                Solution = """
                    var guardian = new Guardian();
                    guardian.TakeHit();
                    guardian.TakeHit();
                    guardian.TakeHit();
                    Console.WriteLine($"Rage: {guardian.Rage}");

                    class Hero
                    {
                        public int Rage { get; protected set; }
                    }

                    class Guardian : Hero
                    {
                        public void TakeHit() => Rage += 10;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.4.4.e3",
                Tier = ExerciseTier.Core,
                Title = "Write the derived class",
                Prompt = "Write a class `Mage` that derives from `Caster`, with a public method `Cast()` that spends 20 mana. The program should print `Mana: 30` and then `Mana: 10`.",
                StarterCode = """
                    var mage = new Mage();
                    mage.Cast();
                    Console.WriteLine(mage.Status());
                    mage.Cast();
                    Console.WriteLine(mage.Status());

                    class Caster
                    {
                        protected int Mana { get; set; } = 50;

                        public string Status() => $"Mana: {Mana}";
                    }

                    // Write the Mage class here.
                    """,
                ExpectedOutput = "Mana: 30\nMana: 10",
                MustContain = ["class Mage : Caster"],
                Hint = "Start with class Mage : Caster and a pair of braces. Inside, Cast can change Mana because it's protected.",
                Solution = """
                    var mage = new Mage();
                    mage.Cast();
                    Console.WriteLine(mage.Status());
                    mage.Cast();
                    Console.WriteLine(mage.Status());

                    class Caster
                    {
                        protected int Mana { get; set; } = 50;

                        public string Status() => $"Mana: {Mana}";
                    }

                    class Mage : Caster
                    {
                        public void Cast() => Mana -= 20;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.4.4.e4",
                Tier = ExerciseTier.Core,
                Title = "Family, and only at home",
                Prompt = "Classes in other assemblies should never be able to derive from `Hero` and use `Bounty`. Tighten it from `protected` to `private protected`. The output stays `Bounties claimed: 65 gold`.",
                StarterCode = """
                    var hunter = new BountyHunter();
                    hunter.Claim(25);
                    hunter.Claim(40);
                    Console.WriteLine(hunter.Describe());

                    class Hero
                    {
                        protected int Bounty { get; set; }

                        public string Describe() => $"Bounties claimed: {Bounty} gold";
                    }

                    class BountyHunter : Hero
                    {
                        public void Claim(int reward) => Bounty += reward;
                    }
                    """,
                ExpectedOutput = "Bounties claimed: 65 gold",
                MustContain = ["private protected int Bounty"],
                Hint = "private protected means derived classes and the same assembly. BountyHunter is both, so it still compiles.",
                Solution = """
                    var hunter = new BountyHunter();
                    hunter.Claim(25);
                    hunter.Claim(40);
                    Console.WriteLine(hunter.Describe());

                    class Hero
                    {
                        private protected int Bounty { get; set; }

                        public string Describe() => $"Bounties claimed: {Bounty} gold";
                    }

                    class BountyHunter : Hero
                    {
                        public void Claim(int reward) => Bounty += reward;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.4.4.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Through the right door",
                Prompt = "The compiler says **CS1540: Cannot access protected member 'Hero.Morale' via a qualifier of type 'Hero'; the qualifier must be of type 'Bard' (or derived from it)**. A bard's song only inspires other bards. Change the parameter of `Inspire` so the program prints `Morale: 70`.",
                StarterCode = """
                    var lute = new Bard();
                    var harp = new Bard();
                    lute.Inspire(harp);
                    Console.WriteLine(harp.Mood());

                    class Hero
                    {
                        protected int Morale { get; set; } = 50;

                        public string Mood() => $"Morale: {Morale}";
                    }

                    class Bard : Hero
                    {
                        public void Inspire(Hero ally) => ally.Morale += 20;
                    }
                    """,
                ExpectedOutput = "Morale: 70",
                MustContain = ["Inspire(Bard ally)"],
                Hint = "Inside Bard, protected members can be used through a variable of type Bard, but not through one of type Hero.",
                Solution = """
                    var lute = new Bard();
                    var harp = new Bard();
                    lute.Inspire(harp);
                    Console.WriteLine(harp.Mood());

                    class Hero
                    {
                        protected int Morale { get; set; } = 50;

                        public string Mood() => $"Morale: {Morale}";
                    }

                    class Bard : Hero
                    {
                        public void Inspire(Bard ally) => ally.Morale += 20;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.4.4.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Family or neighbours",
                Prompt = "The top-level code fails with **CS0122**, because `Stamina` is protected. Code anywhere in this assembly should be able to read it, and so should classes derived from `Hero` in other assemblies, but it shouldn't be fully public. Change it to `protected internal`, so the program prints `Stamina: 40`.",
                StarterCode = """
                    var hero = new Hero();
                    Console.WriteLine($"Stamina: {hero.Stamina}");

                    class Hero
                    {
                        protected int Stamina { get; set; } = 40;
                    }
                    """,
                ExpectedOutput = "Stamina: 40",
                MustContain = ["protected internal int Stamina"],
                Hint = "protected internal means derived classes or the same assembly, and the top-level code is in the same assembly.",
                Solution = """
                    var hero = new Hero();
                    Console.WriteLine($"Stamina: {hero.Stamina}");

                    class Hero
                    {
                        protected internal int Stamina { get; set; } = 40;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.4.4.e7",
                Tier = ExerciseTier.Stretch,
                Title = "One voice for every enemy",
                Prompt = "Every enemy should announce its attacks the same way. Add a protected method `Announce(string name, string verb, int damage)` to `Enemy` that returns text like `The wolf bites for 8 damage.` The program should print `The wolf bites for 8 damage.` and `The bandit slashes for 11 damage.`",
                StarterCode = """
                    var wolf = new Wolf();
                    var bandit = new Bandit();
                    Console.WriteLine(wolf.Attack());
                    Console.WriteLine(bandit.Attack());

                    class Enemy
                    {
                        // Add the protected Announce method here.
                    }

                    class Wolf : Enemy
                    {
                        public string Attack() => Announce("wolf", "bites", 8);
                    }

                    class Bandit : Enemy
                    {
                        public string Attack() => Announce("bandit", "slashes", 11);
                    }
                    """,
                ExpectedOutput = "The wolf bites for 8 damage.\nThe bandit slashes for 11 damage.",
                MustContain = ["protected string Announce(string name, string verb, int damage)"],
                Hint = "An expression-bodied method with string interpolation does it in one line: => $\"The {name} {verb} for {damage} damage.\";",
                Solution = """
                    var wolf = new Wolf();
                    var bandit = new Bandit();
                    Console.WriteLine(wolf.Attack());
                    Console.WriteLine(bandit.Attack());

                    class Enemy
                    {
                        protected string Announce(string name, string verb, int damage) => $"The {name} {verb} for {damage} damage.";
                    }

                    class Wolf : Enemy
                    {
                        public string Attack() => Announce("wolf", "bites", 8);
                    }

                    class Bandit : Enemy
                    {
                        public string Attack() => Announce("bandit", "slashes", 11);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.4.4.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The cleric mends",
                Prompt = """
                    A cleric's `Mend` restores a quarter of the hero's maximum health, but never more than the maximum. Make the program print `Ilsa: 50/120`, `Ilsa: 80/120`, `Ilsa: 110/120` and `Ilsa: 120/120`.

                    - Change `Hero` so that derived classes can set `Health` (outside code still only reads it) and can read `MaxHealth`. Don't make `MaxHealth` public.
                    - Write `class Cleric : Hero` with a public `Mend()` method.
                    """,
                StarterCode = """
                    var cleric = new Cleric { Name = "Ilsa" };
                    cleric.TakeDamage(70);
                    Console.WriteLine(cleric.Status());
                    for (int i = 0; i < 3; i++)
                    {
                        cleric.Mend();
                        Console.WriteLine(cleric.Status());
                    }

                    class Hero
                    {
                        public required string Name { get; init; }
                        public int Health { get; private set; } = 120;
                        private int MaxHealth { get; } = 120;

                        public void TakeDamage(int amount) => Health = Math.Max(0, Health - amount);

                        public string Status() => $"{Name}: {Health}/{MaxHealth}";
                    }

                    // Write the Cleric class here.
                    """,
                ExpectedOutput = "Ilsa: 50/120\nIlsa: 80/120\nIlsa: 110/120\nIlsa: 120/120",
                MustContain = ["protected set", "protected int MaxHealth", "class Cleric : Hero"],
                MustNotContain = ["public int MaxHealth"],
                Hint = "Two access changes in Hero: the setter of Health and the MaxHealth property. Then Mend sets Health to the smaller of MaxHealth and Health + MaxHealth / 4.",
                Solution = """
                    var cleric = new Cleric { Name = "Ilsa" };
                    cleric.TakeDamage(70);
                    Console.WriteLine(cleric.Status());
                    for (int i = 0; i < 3; i++)
                    {
                        cleric.Mend();
                        Console.WriteLine(cleric.Status());
                    }

                    class Hero
                    {
                        public required string Name { get; init; }
                        public int Health { get; protected set; } = 120;
                        protected int MaxHealth { get; } = 120;

                        public void TakeDamage(int amount) => Health = Math.Max(0, Health - amount);

                        public string Status() => $"{Name}: {Health}/{MaxHealth}";
                    }

                    class Cleric : Hero
                    {
                        public void Mend() => Health = Math.Min(MaxHealth, Health + MaxHealth / 4);
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.4.4.d1",
                Prompt = "This should print `Focus: 50`. The compiler says **CS0122: 'Hero.Focus' is inaccessible due to its protection level**. Protected members are for the hero family, not the top-level code. Use what the family offers instead.",
                BrokenCode = """
                    var ranger = new Ranger();
                    ranger.Focus -= 10;
                    Console.WriteLine(ranger.Describe());

                    class Hero
                    {
                        protected int Focus { get; set; } = 60;

                        public string Describe() => $"Focus: {Focus}";
                    }

                    class Ranger : Hero
                    {
                        public void Shoot() => Focus -= 10;
                    }
                    """,
                ExpectedOutput = "Focus: 50",
                Hint = "Ranger has a public method that spends 10 focus from inside the family.",
                Solution = """
                    var ranger = new Ranger();
                    ranger.Shoot();
                    Console.WriteLine(ranger.Describe());

                    class Hero
                    {
                        protected int Focus { get; set; } = 60;

                        public string Describe() => $"Focus: {Focus}";
                    }

                    class Ranger : Hero
                    {
                        public void Shoot() => Focus -= 10;
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.4.4.d2",
                Prompt = "The compiler says **CS0122: 'Hero._arrows' is inaccessible due to its protection level**. `Archer` derives from `Hero`, but private is private. `Hero` already offers a protected way to use arrows: call it so the program prints `Arrows: 7`.",
                BrokenCode = """
                    var archer = new Archer();
                    archer.Volley();
                    Console.WriteLine(archer.Quiver());

                    class Hero
                    {
                        private int _arrows = 10;

                        protected void UseArrows(int count) => _arrows = Math.Max(0, _arrows - count);

                        public string Quiver() => $"Arrows: {_arrows}";
                    }

                    class Archer : Hero
                    {
                        public void Volley() => _arrows -= 3;
                    }
                    """,
                ExpectedOutput = "Arrows: 7",
                Hint = "Don't widen the field. The base class shares a protected method instead, so it can keep its rule that arrows never go below 0.",
                Solution = """
                    var archer = new Archer();
                    archer.Volley();
                    Console.WriteLine(archer.Quiver());

                    class Hero
                    {
                        private int _arrows = 10;

                        protected void UseArrows(int count) => _arrows = Math.Max(0, _arrows - count);

                        public string Quiver() => $"Arrows: {_arrows}";
                    }

                    class Archer : Hero
                    {
                        public void Volley() => UseArrows(3);
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Who can use a protected member?",
                null,
                ["The class itself and classes derived from it", "Any code in the same assembly", "Only the class itself", "Any code at all"],
                0,
                "protected opens a member to the class's family, and nobody else."),
            new QuizQuestion(
                "Can a derived class use its base class's private field?",
                null,
                ["No. Private means that class only, even for derived classes", "Yes, derived classes inherit access to everything", "Only if the field is static", "Only inside a constructor"],
                0,
                "The field is part of every derived object, but only the base class's own code can name it."),
            new QuizQuestion(
                "Which of these is the narrowest?",
                null,
                ["private protected", "protected internal", "protected", "internal"],
                0,
                "private protected needs both conditions: a derived class and the same assembly."),
            new QuizQuestion(
                "What does protected internal allow?",
                null,
                ["Derived classes anywhere, plus any code in the same assembly", "Only derived classes in the same assembly", "Only the class itself", "Nothing, because it's an error"],
                0,
                "It's an or: either condition is enough. That makes it wider than protected or internal alone."),
            new QuizQuestion(
                "Inside Warrior, why can't you change a protected member through a variable of type Hero (CS1540)?",
                null,
                ["That Hero could be a different kind of hero, whose details aren't Warrior's business", "Protected members can never be changed", "Warrior must use the base keyword instead", "Variables of type Hero can't hold objects"],
                0,
                "A derived class may only touch protected members of its own kind of object, or protected would protect nothing."),
        ],
        RecapCards =
        [
            new RecapCard("2.4.4.c1", "What does protected mean?", "Visible to the class and to classes derived from it, hidden from everything else."),
            new RecapCard("2.4.4.c2", "protected internal vs private protected", "protected internal: derived classes or the same assembly (wider). private protected: derived classes and the same assembly (narrower)."),
            new RecapCard("2.4.4.c3", "The usual pattern for a stat that derived classes change", "public int Health { get; protected set; }: everyone can read it, only the class family can change it."),
            new RecapCard("2.4.4.c4", "What does CS1540 mean?", "A derived class used a protected member through a variable of the base type. Use this, or a variable of the derived type."),
        ],
    };

    private static LessonContent InformationHiding() => new()
    {
        LessonId = "2.4.5",
        Concept = """
            **Information hiding** is the idea behind everything in this unit. A class should hide the decisions that are likely to change, such as how it stores its data and how it works things out, behind a public surface that stays the same. Then you can change the inside whenever you like, and nothing outside notices.

            The idea comes from a famous 1972 paper by David Parnas. Encapsulation is the *tool*: private fields, properties and methods. Information hiding is the *goal*: choosing what to hide.

            **An everyday picture.** At an inn you order the stew. You see the menu and the bowl. You don't see the recipe, the pantry, or which farm the onions came from. The cook can change all of that tomorrow, and your order still works exactly the same way.

            **Hide the representation.** A wallet might store gold and silver in two fields, or everything as silver in one. Callers shouldn't be able to tell:

            ```
            public void Add(int gold, int silver) => _silver += gold * 100 + silver;

            public string Describe() => $"{_silver / 100} gold, {_silver % 100} silver";
            ```

            **Protect invariants.** An **invariant** is a rule about an object's data that's always true: health is between 0 and the maximum, gold is never negative, a quest is never finished before it's started. If only the class's own code can change its data, the class enforces each rule in one place. With public fields, every line in the program would have to remember every rule.

            **Don't hand out your insides.** Arrays are reference types (lesson 1.15.5). A method that returns its private array hands the caller the very same array, and the caller can change it behind the class's back. Hand out a copy instead:

            ```
            public string[] Items() => (string[])_items.Clone();
            ```

            `Clone()` returns an `object`, so the `(string[])` cast turns it back into an array. Copy on the way in too, when you store an array someone gave you: they still hold it, and could change it later. Better still, offer focused members like `Count` and `Has(item)`, so callers never need the array at all.

            **Tell, don't ask.** Code that pulls data out of an object, works something out, and pushes the answer back in is doing the object's job:

            ```
            // Asking: the caller does the hero's job.
            hero.Health = Math.Min(hero.MaxHealth, hero.Health + 30);

            // Telling: the hero does its own job.
            hero.Drink(30);
            ```

            Tell the object what you want, and let it use its own data. Lesson 2.17.7 comes back to this.

            **Signs that information is leaking:**

            - Every field has a public getter and setter, and all the logic lives outside the class.
            - Callers repeat the same calculation with the class's data.
            - Callers must call methods in a special order, or the object breaks.
            - A small change inside the class forces changes all over the program.

            There are no error codes for a leaky class: the compiler can't tell. This lesson is about judgement, and the exercises train it.
            """,
        UnderTheHood = """
            Information hiding pays off most when your code is used by other assemblies, because of how they're compiled.

            When a project compiles against your library, its assembly records every one of your members it uses, by name and signature: "call `Wallet.Add(int, int)`", "call the getter of `Hero.Health`". Your private members never appear in those records, because nobody outside could use them. So you can rename a private field, split it in two or delete a private method, ship a new version, and code compiled against the old version keeps working without even being recompiled.

            Change a public member's name or signature, though, and code compiled against the old version fails when it runs, with a `MissingMethodException` or `MissingFieldException`. That's a **breaking change**.

            This is also why .NET style says never to make a field public. Reading a field and calling a property's getter are different IL instructions. If you start with a public field and later turn it into a property to add a rule, every assembly that used the field has to be recompiled. Start with a property, and you can add rules inside it whenever you like.

            **What Clone really copies.** `Clone()` on an array makes a new array holding the same elements. For numbers, that's a fully independent copy. For strings, both arrays share the same string objects, but strings can't be changed, so it behaves like a full copy too. For an array of your own objects, both arrays point to the same objects: a **shallow copy**. Change a hero through one array and you'll see the change through the other. Lesson 2.4.6 comes back to this.
            """,
        Examples =
        [
            new WorkedExample(
                "Same outside, different inside",
                """
                var wallet = new Wallet();
                wallet.Add(gold: 2, silver: 75);
                wallet.Add(gold: 0, silver: 50);
                Console.WriteLine(wallet.Describe());

                class Wallet
                {
                    private int _silver; // Everything is kept as silver: 100 silver to the gold.

                    public void Add(int gold, int silver) => _silver += gold * 100 + silver;

                    public string Describe() => $"{_silver / 100} gold, {_silver % 100} silver";
                }
                """,
                """
                This prints `3 gold, 25 silver`.

                - The first call adds 275 silver, the second 50, so `_silver` holds 325.
                - `Describe` splits it back up: 325 / 100 is 3 gold, and 325 % 100 leaves 25 silver (lesson 1.10.1).

                The caller talks about gold and silver. The wallet stores one number. Neither needs to know about the other's view, so you could switch the inside to two fields, or to copper, and the top-level code would never change.
                """),
            new WorkedExample(
                "Copy on the way in and on the way out",
                """
                string[] found = ["Rope", "Torch", "Bread"];
                var bag = new Bag(found);
                found[0] = "Rock";

                string[] view = bag.Items();
                view[1] = "Dragon egg";

                Console.WriteLine(string.Join(", ", bag.Items()));

                class Bag(string[] items)
                {
                    private string[] _items = (string[])items.Clone();

                    public string[] Items() => (string[])_items.Clone();
                }
                """,
                """
                This prints `Rope, Torch, Bread`. The bag's contents survive two attempts to change them.

                1. The bag copies `items` when it's created. Changing `found` afterwards only changes the caller's own array.
                2. `Items()` hands out a copy. Changing `view` only changes that copy.

                Delete either `Clone()` and run it again. Without the first, you'll see `Rock`. Without the second, `Dragon egg`.
                """),
            new WorkedExample(
                "Tell the hero, don't do its job",
                """
                var hero = new Hero(100);
                hero.TakeDamage(45);
                hero.Drink(30);
                hero.Drink(30);
                Console.WriteLine(hero.Describe());

                class Hero(int maxHealth)
                {
                    private int _health = maxHealth;

                    public int MaxHealth { get; } = maxHealth;

                    public void TakeDamage(int amount) => _health = Math.Max(0, _health - amount);

                    public void Drink(int healing) => _health = Math.Min(MaxHealth, _health + healing);

                    public string Describe() => $"Health {_health}/{MaxHealth}";
                }
                """,
                """
                This prints `Health 100/100`.

                The hit takes health to 55. The first potion brings it to 85. The second would take it to 115, but `Drink` caps it at the maximum.

                The top-level code never sees `_health` or does any maths. It says what happened, a hit or a potion, and the hero applies its own rules. The invariant "health is between 0 and the maximum" lives in two short methods and nowhere else.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var party = new Party(["Ayla", "Bram"]);
                string[] names = party.Members();
                names[1] = "Ghost";
                Console.WriteLine(party.Members()[1]);

                class Party(string[] members)
                {
                    private string[] _members = members;

                    public string[] Members() => _members;
                }
                """,
                "What does this print?",
                ["Ghost", "Bram", "Error CS0122, because _members is private", "An error, because methods can't return arrays"],
                0,
                "Members() returns the party's own array, not a copy. names and _members are the same array, so changing one changes the other."),
            new PredictQuestion(
                """
                var party = new Party(["Ayla", "Bram"]);
                string[] names = party.Members();
                names[1] = "Ghost";
                Console.WriteLine(party.Members()[1]);

                class Party(string[] members)
                {
                    private string[] _members = members;

                    public string[] Members() => (string[])_members.Clone();
                }
                """,
                "What does this print now?",
                ["Bram", "Ghost", "Error CS0122, because _members is private", "Nothing, because Clone empties the array"],
                0,
                "Each call to Members() hands out a fresh copy, so changing names can't reach the party's own array."),
            new PredictQuestion(
                """
                var wallet = new Wallet();
                wallet.Add(150);
                Console.WriteLine(wallet.Gold);
                Console.WriteLine(wallet.Silver);

                class Wallet
                {
                    private int _silver;

                    public void Add(int silver) => _silver += silver;

                    public int Gold => _silver / 100;

                    public int Silver => _silver % 100;
                }
                """,
                "What does this print?",
                ["1, then 50", "150, then 0", "1.5, then 50", "0, then 150"],
                0,
                "The wallet stores 150 silver, but shows it as 1 gold (integer division) and 50 silver (the remainder)."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.4.5.e1",
                Tier = ExerciseTier.Core,
                Title = "Guard the rule",
                Prompt = "Health should never drop below 0, but a public field can't stop anyone. Replace the field with the property `public int Health { get; private set; } = 100;`, add a method `TakeDamage(int amount)` that never lets health go below 0, and call `hero.TakeDamage(130)` instead of changing the field. The program should print `Health: 0`.",
                StarterCode = """
                    var hero = new Hero();
                    hero.Health -= 130;
                    Console.WriteLine($"Health: {hero.Health}");

                    class Hero
                    {
                        public int Health = 100;
                    }
                    """,
                ExpectedOutput = "Health: 0",
                MustContain = ["private set", "hero.TakeDamage(130)"],
                MustNotContain = ["public int Health ="],
                Hint = "Math.Max(0, Health - amount) is never below 0.",
                Solution = """
                    var hero = new Hero();
                    hero.TakeDamage(130);
                    Console.WriteLine($"Health: {hero.Health}");

                    class Hero
                    {
                        public int Health { get; private set; } = 100;

                        public void TakeDamage(int amount) => Health = Math.Max(0, Health - amount);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.4.5.e2",
                Tier = ExerciseTier.Core,
                Title = "Stop the leak",
                Prompt = "Changing `view` also changes the bag, because `Items()` hands out the bag's own array. Make `Items()` return a copy, so the program prints `Rope, Torch`.",
                StarterCode = """
                    var bag = new Bag();
                    string[] view = bag.Items();
                    view[0] = "Dragon egg";
                    Console.WriteLine(string.Join(", ", bag.Items()));

                    class Bag
                    {
                        private string[] _items = ["Rope", "Torch"];

                        public string[] Items() => _items;
                    }
                    """,
                ExpectedOutput = "Rope, Torch",
                MustContain = ["Clone()"],
                Hint = "(string[])_items.Clone() makes a new array with the same items.",
                Solution = """
                    var bag = new Bag();
                    string[] view = bag.Items();
                    view[0] = "Dragon egg";
                    Console.WriteLine(string.Join(", ", bag.Items()));

                    class Bag
                    {
                        private string[] _items = ["Rope", "Torch"];

                        public string[] Items() => (string[])_items.Clone();
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.4.5.e3",
                Tier = ExerciseTier.Core,
                Title = "Change the inside",
                Prompt = "Rewrite the inside of `Wallet` so it keeps everything in one field, `private int _silver`, with 100 silver to the gold. Delete `_gold`. Keep the public methods exactly as they are, so the program still prints `2 gold, 25 silver`.",
                StarterCode = """
                    var wallet = new Wallet();
                    wallet.Add(1, 80);
                    wallet.Add(0, 45);
                    Console.WriteLine(wallet.Describe());

                    class Wallet
                    {
                        private int _gold;
                        private int _silver;

                        public void Add(int gold, int silver)
                        {
                            _gold += gold;
                            _silver += silver;
                            if (_silver >= 100)
                            {
                                _gold += _silver / 100;
                                _silver %= 100;
                            }
                        }

                        public string Describe() => $"{_gold} gold, {_silver} silver";
                    }
                    """,
                ExpectedOutput = "2 gold, 25 silver",
                MustContain = ["private int _silver"],
                MustNotContain = ["_gold"],
                Hint = "Add can turn its gold into silver (gold * 100) and add it all to _silver. Describe divides by 100 for the gold and uses % 100 for the silver.",
                Solution = """
                    var wallet = new Wallet();
                    wallet.Add(1, 80);
                    wallet.Add(0, 45);
                    Console.WriteLine(wallet.Describe());

                    class Wallet
                    {
                        private int _silver;

                        public void Add(int gold, int silver) => _silver += gold * 100 + silver;

                        public string Describe() => $"{_silver / 100} gold, {_silver % 100} silver";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.4.5.e4",
                Tier = ExerciseTier.Core,
                Title = "Tell, don't ask",
                Prompt = "The top-level code is doing the hero's job. Give `Hero` a method `public string Cast(int cost)` that spends the mana and returns `Fireball!`, or returns `Not enough mana.` without spending anything. Make `Mana`'s setter private, and make the loop body `Console.WriteLine(hero.Cast(20));`. The output stays the same.",
                StarterCode = """
                    var hero = new Hero();
                    for (int i = 0; i < 3; i++)
                    {
                        if (hero.Mana >= 20)
                        {
                            hero.Mana -= 20;
                            Console.WriteLine("Fireball!");
                        }
                        else
                        {
                            Console.WriteLine("Not enough mana.");
                        }
                    }
                    Console.WriteLine($"Mana: {hero.Mana}");

                    class Hero
                    {
                        public int Mana { get; set; } = 50;
                    }
                    """,
                ExpectedOutput = "Fireball!\nFireball!\nNot enough mana.\nMana: 10",
                MustContain = ["private set", "hero.Cast(20)"],
                Hint = "Move the if into Cast, using cost instead of 20. Return early with the failure message when there isn't enough mana.",
                Solution = """
                    var hero = new Hero();
                    for (int i = 0; i < 3; i++)
                    {
                        Console.WriteLine(hero.Cast(20));
                    }
                    Console.WriteLine($"Mana: {hero.Mana}");

                    class Hero
                    {
                        public int Mana { get; private set; } = 50;

                        public string Cast(int cost)
                        {
                            if (Mana < cost)
                            {
                                return "Not enough mana.";
                            }

                            Mana -= cost;
                            return "Fireball!";
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.4.5.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Copy on the way in",
                Prompt = "The bag keeps the very array it was given, so when the caller changes `loot`, the bag changes too. Copy the array when the bag is created, so the program prints `Wolf pelt, Fang`.",
                StarterCode = """
                    string[] loot = ["Wolf pelt", "Fang"];
                    var bag = new Bag(loot);
                    loot[1] = "Nothing";
                    Console.WriteLine(bag.Describe());

                    class Bag(string[] items)
                    {
                        private string[] _items = items;

                        public string Describe() => string.Join(", ", _items);
                    }
                    """,
                ExpectedOutput = "Wolf pelt, Fang",
                MustContain = ["Clone()"],
                Hint = "The field's initializer is the place to copy: clone items before storing it.",
                Solution = """
                    string[] loot = ["Wolf pelt", "Fang"];
                    var bag = new Bag(loot);
                    loot[1] = "Nothing";
                    Console.WriteLine(bag.Describe());

                    class Bag(string[] items)
                    {
                        private string[] _items = (string[])items.Clone();

                        public string Describe() => string.Join(", ", _items);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.4.5.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Answer the question, keep the array",
                Prompt = "Callers only ever want to know how many items the bag holds and whether one is there, yet the bag hands out its whole array. Replace the public field with a private `_items` array, a property `Count` and a method `Has(string item)`, and use them in the top-level code. The program should still print `3`, `True` and `False`.",
                StarterCode = """
                    var bag = new Bag(["Rope", "Torch", "Bread"]);
                    Console.WriteLine(bag.Items.Length);
                    Console.WriteLine(Array.IndexOf(bag.Items, "Torch") >= 0);
                    Console.WriteLine(Array.IndexOf(bag.Items, "Lantern") >= 0);

                    class Bag(string[] items)
                    {
                        public string[] Items = items;
                    }
                    """,
                ExpectedOutput = "3\nTrue\nFalse",
                MustContain = ["private string[] _items", "bag.Count", "bag.Has(\"Torch\")"],
                MustNotContain = ["bag.Items"],
                Hint = "Count can return _items.Length, and Has can use Array.IndexOf on _items. Copy the array when you store it, too.",
                Solution = """
                    var bag = new Bag(["Rope", "Torch", "Bread"]);
                    Console.WriteLine(bag.Count);
                    Console.WriteLine(bag.Has("Torch"));
                    Console.WriteLine(bag.Has("Lantern"));

                    class Bag(string[] items)
                    {
                        private string[] _items = (string[])items.Clone();

                        public int Count => _items.Length;

                        public bool Has(string item) => Array.IndexOf(_items, item) >= 0;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.4.5.e7",
                Tier = ExerciseTier.Stretch,
                Title = "One rule, one place",
                Prompt = "`Heal` lets health climb above 100, because only `TakeDamage` remembers a rule. Put the rule in one place: add `private void SetHealth(int value)` that stores `Math.Clamp(value, 0, 100)`, and call it from both methods. The program should print `70`, `100` and `0`.",
                StarterCode = """
                    var hero = new Hero();
                    hero.TakeDamage(30);
                    Console.WriteLine(hero.Health);
                    hero.Heal(50);
                    Console.WriteLine(hero.Health);
                    hero.TakeDamage(150);
                    Console.WriteLine(hero.Health);

                    class Hero
                    {
                        public int Health { get; private set; } = 100;

                        public void TakeDamage(int amount)
                        {
                            Health -= amount;
                            if (Health < 0)
                            {
                                Health = 0;
                            }
                        }

                        public void Heal(int amount)
                        {
                            Health += amount;
                        }
                    }
                    """,
                ExpectedOutput = "70\n100\n0",
                MustContain = ["private void SetHealth(int value)", "Math.Clamp("],
                Hint = "Math.Clamp(value, 0, 100) returns value, pulled back inside 0 to 100. Each public method then becomes one line: SetHealth(Health - amount) or SetHealth(Health + amount).",
                Solution = """
                    var hero = new Hero();
                    hero.TakeDamage(30);
                    Console.WriteLine(hero.Health);
                    hero.Heal(50);
                    Console.WriteLine(hero.Health);
                    hero.TakeDamage(150);
                    Console.WriteLine(hero.Health);

                    class Hero
                    {
                        public int Health { get; private set; } = 100;

                        public void TakeDamage(int amount) => SetHealth(Health - amount);

                        public void Heal(int amount) => SetHealth(Health + amount);

                        private void SetHealth(int value) => Health = Math.Clamp(value, 0, 100);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.4.5.e8",
                Tier = ExerciseTier.Challenge,
                Title = "A quest log that keeps its own books",
                Prompt = """
                    This is how the quest log should be used, but the class is just a bag of public data: callers would have to write into its array and update its count themselves, and nothing would stop a fourth quest crashing the program. Rewrite the class.

                    - Keep the array, with room for 3 quests, in a private field `_quests`.
                    - `Count` can be read by anyone and changed only by the class.
                    - `public bool TryAdd(string quest)` adds a quest and returns `true`, or returns `false` when the log is full.
                    - `Describe()` returns the quests so far, joined with `; `.

                    The program should print `True` three times, then `False`, then `3 quests: Clear the cellar; Find the lost ring; Deliver the letter`.
                    """,
                StarterCode = """
                    var log = new QuestLog();
                    Console.WriteLine(log.TryAdd("Clear the cellar"));
                    Console.WriteLine(log.TryAdd("Find the lost ring"));
                    Console.WriteLine(log.TryAdd("Deliver the letter"));
                    Console.WriteLine(log.TryAdd("Slay the bog troll"));
                    Console.WriteLine($"{log.Count} quests: {log.Describe()}");

                    class QuestLog
                    {
                        public string[] Quests = new string[3];
                        public int Count;
                    }
                    """,
                ExpectedOutput = "True\nTrue\nTrue\nFalse\n3 quests: Clear the cellar; Find the lost ring; Deliver the letter",
                MustContain = ["private string[] _quests", "public bool TryAdd(string quest)"],
                MustNotContain = ["public string[]", "public int Count;"],
                Hint = "In TryAdd, return false straight away when Count equals _quests.Length. Otherwise store the quest at index Count, add 1 to Count and return true. For Describe, string.Join(\"; \", _quests[..Count]) joins just the filled slots (lesson 1.15.2).",
                Solution = """
                    var log = new QuestLog();
                    Console.WriteLine(log.TryAdd("Clear the cellar"));
                    Console.WriteLine(log.TryAdd("Find the lost ring"));
                    Console.WriteLine(log.TryAdd("Deliver the letter"));
                    Console.WriteLine(log.TryAdd("Slay the bog troll"));
                    Console.WriteLine($"{log.Count} quests: {log.Describe()}");

                    class QuestLog
                    {
                        private string[] _quests = new string[3];

                        public int Count { get; private set; }

                        public bool TryAdd(string quest)
                        {
                            if (Count == _quests.Length)
                            {
                                return false;
                            }

                            _quests[Count] = quest;
                            Count++;
                            return true;
                        }

                        public string Describe() => string.Join("; ", _quests[..Count]);
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.4.5.d1",
                Prompt = "The program changes its own copy of the names, yet the party's roster changes too. It should print `Ayla, Bram, Cael`.",
                BrokenCode = """
                    var party = new Party(["Ayla", "Bram", "Cael"]);
                    string[] names = party.Roster();
                    names[2] = "Stranger";
                    Console.WriteLine(string.Join(", ", party.Roster()));

                    class Party(string[] members)
                    {
                        private string[] _members = (string[])members.Clone();

                        public string[] Roster() => _members;
                    }
                    """,
                ExpectedOutput = "Ayla, Bram, Cael",
                Hint = "The party copies the array on the way in, but what does Roster hand out?",
                Solution = """
                    var party = new Party(["Ayla", "Bram", "Cael"]);
                    string[] names = party.Roster();
                    names[2] = "Stranger";
                    Console.WriteLine(string.Join(", ", party.Roster()));

                    class Party(string[] members)
                    {
                        private string[] _members = (string[])members.Clone();

                        public string[] Roster() => (string[])_members.Clone();
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.4.5.d2",
                Prompt = "A wand holds at most 3 charges, yet this one ends up with 4, because line 4 stuffs 5 charges into it. Make `Charges` impossible to set from outside, and recharge the wand with its own method instead. The program should print `Charges: 2`.",
                BrokenCode = """
                    var wand = new Wand();
                    wand.Zap();
                    wand.Zap();
                    wand.Charges = 5;
                    wand.Zap();
                    Console.WriteLine($"Charges: {wand.Charges}");

                    class Wand
                    {
                        public int Charges { get; set; } = 3;

                        public void Zap()
                        {
                            if (Charges > 0)
                            {
                                Charges--;
                            }
                        }

                        public void Recharge() => Charges = 3;
                    }
                    """,
                ExpectedOutput = "Charges: 2",
                Hint = "Give Charges a private setter, then replace line 4 with a call to Recharge.",
                Solution = """
                    var wand = new Wand();
                    wand.Zap();
                    wand.Zap();
                    wand.Recharge();
                    wand.Zap();
                    Console.WriteLine($"Charges: {wand.Charges}");

                    class Wand
                    {
                        public int Charges { get; private set; } = 3;

                        public void Zap()
                        {
                            if (Charges > 0)
                            {
                                Charges--;
                            }
                        }

                        public void Recharge() => Charges = 3;
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is information hiding?",
                null,
                ["Keeping the decisions likely to change behind a public surface that stays the same", "Encrypting a class's data", "Making every member private, even the ones callers need", "Hiding code from the compiler"],
                0,
                "The surface stays put while the inside is free to change. Access modifiers are the tool that makes it possible."),
            new QuizQuestion(
                "What is an invariant?",
                null,
                ["A rule about an object's data that's always true, like health never going below 0", "A variable that can never change", "A method with no parameters", "A class with no fields"],
                0,
                "Private data and public methods let a class guarantee its invariants in one place."),
            new QuizQuestion(
                "A method returns its class's private array directly. What's the risk?",
                null,
                ["Callers get the same array and can change the object's data behind its back", "The array is copied every time, which is slow", "It won't compile", "The array becomes read-only"],
                0,
                "Arrays are reference types. Hand out a copy, or offer methods like Count and Has instead."),
            new QuizQuestion(
                "Why can you rename a private field without breaking any other class?",
                null,
                ["No code outside the class can use it, so nothing else mentions it", "The compiler renames it everywhere automatically", "Private fields aren't compiled", "You can't; renaming it always breaks other code"],
                0,
                "Only the class's own code can name a private member, so the change stays inside the class."),
            new QuizQuestion(
                "Which line follows \"tell, don't ask\"?",
                null,
                ["hero.Drink(30);", "hero.Health = hero.Health + 30;", "if (hero.Health < 100) hero.Health += 30;", "hero.Health = Math.Min(hero.MaxHealth, hero.Health + 30);"],
                0,
                "The others pull the hero's data out and do its job for it. Drink lets the hero apply its own rules."),
        ],
        RecapCards =
        [
            new RecapCard("2.4.5.c1", "Information hiding in one sentence", "Hide the decisions likely to change, such as how data is stored, behind a public surface that stays the same."),
            new RecapCard("2.4.5.c2", "What is an invariant?", "A rule an object always keeps true, like 0 ≤ health ≤ max. Private data and public methods let the class enforce it in one place."),
            new RecapCard("2.4.5.c3", "How do you stop callers changing your private array?", "Hand out a copy, such as (string[])_items.Clone(), copy arrays you're given, or offer members like Count and Has instead."),
            new RecapCard("2.4.5.c4", "What does tell, don't ask mean?", "Ask an object to do the job, like hero.Drink(30), instead of pulling its data out and doing the job yourself."),
        ],
    };

    private static LessonContent Immutability() => new()
    {
        LessonId = "2.4.6",
        Concept = """
            An **immutable** object can't change after it's created. A **mutable** one can. You've used immutable objects since unit 1.9: every `string` is immutable. `name.ToUpper()` doesn't change `name`; it gives you a brand new string.

            **Why bother?** Because an object that can't change is easy to trust:

            - **Safe to share.** Hand it to any code you like. Nobody can change it behind your back, so you never need defensive copies.
            - **Checked once.** If the constructor makes sure the values are valid, they stay valid forever. No method can break an invariant later.
            - **Easy to reason about.** Read `sword.Damage` on line 10 and again on line 50, and it's the same number.
            - **Safe across threads.** Several threads can read it at the same time without locks (unit 8.6).

            **An everyday picture.** A printed map versus a chalkboard. The chalkboard is handy for things that change by the hour, like tonight's specials. The map is printed once, and you can hand it to anyone, because nobody can rub out a road. When the roads change, the mapmaker prints a new edition, and the old one is still a true picture of how things were.

            **The tools:**

            - A **readonly field** can only be assigned where it's declared or while the object is being built, in a constructor (or an `init` accessor of the same class): `private readonly int _maxHealth;`. Anywhere else is error **CS0191**.
            - A **get-only property**, `public string Name { get; }`, can only be set by its initializer or in a constructor. Anywhere else is **CS0200**.
            - An **init-only property**, `public string Name { get; init; }`, can also be set in an object initializer, but never afterwards (**CS8852**). You met these in lesson 2.2.4.
            - A **const** is a value fixed when the program is compiled, like `const int MaxLevel = 60;`. Unit 2.5 compares const with static readonly.

            **Changing an immutable object means making a new one.** Instead of a setter, offer a method that returns a copy with one thing changed:

            ```
            public Stats WithMight(int might) => new(might, Vigour);
            ```

            That's exactly how string methods work. Records (unit 2.9) will write these copies for you, with `with` expressions.

            **Shallow and deep.** `readonly` freezes the field, not the object it points to. A `readonly` array field always points at the same array, but the array's elements can still change. An object is only immutable all the way down if everything it holds is immutable too (numbers, strings, other immutable objects), or is private and never changed.

            **Primary constructor parameters aren't readonly.** In `class Hero(string name)`, any method of the class can assign a new value to `name`. For a value that must never change, copy it into a get-only property: `public string Name { get; } = name;`.

            **Choose per type.** A hero's health changes every round, so live game state is mutable. But an item's template, a quest's definition, a set of base stats or an entry in the combat log describe facts, and facts make excellent immutable objects.

            **The errors to know:**

            - **CS0191**: a readonly field was assigned after the object was built.
            - **CS0200**: a get-only property was assigned outside a constructor.
            - **CS8852**: an init-only property was assigned after the object was created.
            """,
        UnderTheHood = """
            A `readonly` field is marked `initonly` in the metadata. The C# compiler refuses to write to it anywhere except its initializer, the constructors and the class's own `init` accessors, which is where CS0191 comes from.

            A get-only auto-property, `{ get; }`, compiles to a private `readonly` backing field and a getter, with no setter method at all. That's why a constructor can still assign it: inside a constructor, the compiler writes straight to the backing field.

            An `init` accessor *is* a setter, with a marker attached. The compiler gives the setter method a special modifier, based on a type called `IsExternalInit`, which says "only call me while the object is being initialised". C# only lets object initializers, `with` expressions, and the type's own constructors and init accessors call it. Older compilers that don't understand the marker refuse to call the method at all, so they can't break the rule by accident.

            None of this is security. Reflection (unit 13.5) can still change a readonly field on an object. Immutability is a promise your code makes and the compiler checks, not a lock against someone determined to break it.

            **What does making new objects cost?** Each `WithMight` call allocates a small new object. The .NET garbage collector is built for exactly this: most objects die young, and cleaning up short-lived objects is very cheap (unit 13.2). For game data like item templates, which are created once and read thousands of times, immutability costs nothing at all.
            """,
        Examples =
        [
            new WorkedExample(
                "An item that can't change",
                """
                var staff = new Weapon("Ashwood staff", 15, 1.8);
                Console.WriteLine(staff.Describe());

                class Weapon(string name, int level, double rarity)
                {
                    private const double SlotWeight = 1.6;

                    public string Name { get; } = name;
                    public int Level { get; } = level;
                    public int Budget { get; } = (int)(level * rarity * SlotWeight);

                    public string Describe() => $"{Name} (level {Level}): {Budget} stat points";
                }
                """,
                """
                This prints `Ashwood staff (level 15): 43 stat points`.

                Emberfall gives every item a budget of stat points: level × rarity multiplier × slot weight. A rare item's multiplier is 1.8, and a weapon's slot weight is 1.6, so this staff gets 15 × 1.8 × 1.6 = 43.2, and the cast to `int` keeps 43.

                - `Name`, `Level` and `Budget` are get-only. They're set once, from the constructor's parameters, and never again.
                - The budget is worked out once, when the weapon is made. Because nothing can change the level afterwards, it can never go out of date.

                Try adding `staff.Level = 16;` to the top-level code. That's CS0200.
                """),
            new WorkedExample(
                "Changing means making a new one",
                """
                var start = new Stats(might: 12, vigour: 9);
                var trained = start.WithMight(start.Might + 2);
                Console.WriteLine($"Before: {start.Describe()}");
                Console.WriteLine($"After: {trained.Describe()}");

                class Stats(int might, int vigour)
                {
                    public int Might { get; } = might;
                    public int Vigour { get; } = vigour;

                    public Stats WithMight(int newMight) => new(newMight, Vigour);

                    public string Describe() => $"Might {Might}, Vigour {Vigour}";
                }
                """,
                """
                This prints `Before: Might 12, Vigour 9` and `After: Might 14, Vigour 9`.

                `WithMight` doesn't change anything. It builds a new `Stats` with the new might and the old vigour. `start` is untouched, so code that still holds it keeps seeing the stats it was given.

                This is the same pattern as `ToUpper` on a string. With two properties it's short; with ten it gets tedious, which is exactly the job records do for you in unit 2.9.
                """),
            new WorkedExample(
                "readonly freezes the field, not the array",
                """
                var rack = new WeaponRack();
                rack.Hang("Torch");
                Console.WriteLine(rack.Describe());

                class WeaponRack
                {
                    private readonly string[] _hooks = ["empty", "empty"];

                    public void Hang(string item)
                    {
                        _hooks[0] = item;
                    }

                    public string Describe() => string.Join(", ", _hooks);
                }
                """,
                """
                This prints `Torch, empty`.

                `_hooks` is readonly, yet `Hang` changes it. How? `readonly` stops the *field* pointing at a different array: `_hooks = ["Rope"];` inside `Hang` would be CS0191. It doesn't stop changes *inside* the array it already points to.

                So a readonly array field is not immutable. To make the rack truly unchangeable, you'd also have to make sure no method changes the array's elements, and never hand the array out (lesson 2.4.5).
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var potion = new Potion { Name = "Tonic", Healing = 25 };
                potion.Healing = 50;
                Console.WriteLine(potion.Healing);

                class Potion
                {
                    public required string Name { get; init; }
                    public int Healing { get; init; }
                }
                """,
                "What happens?",
                ["Error CS8852, because Healing can only be set while the object is being created", "It prints 50", "It prints 25", "Error CS0200, because Healing has no setter"],
                0,
                "init allows the object initializer on line 1, and nothing after it."),
            new PredictQuestion(
                """
                string title = "the wanderer";
                title.ToUpper();
                Console.WriteLine(title);
                """,
                "What does this print?",
                ["the wanderer", "THE WANDERER", "The wanderer", "Error CS0201"],
                0,
                "Strings are immutable. ToUpper returns a new string, and line 2 throws it away. title still holds the original."),
            new PredictQuestion(
                """
                var rack = new Rack();
                rack.Swap();
                Console.WriteLine(rack.First);

                class Rack
                {
                    private readonly string[] _weapons = ["Axe", "Bow"];

                    public string First => _weapons[0];

                    public void Swap() => (_weapons[0], _weapons[1]) = (_weapons[1], _weapons[0]);
                }
                """,
                "What does this print?",
                ["Bow", "Axe", "Error CS0191, because _weapons is readonly", "Error CS0200"],
                0,
                "The field still points at the same array, so readonly is satisfied. Only the array's elements were swapped."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.4.6.e1",
                Tier = ExerciseTier.Core,
                Title = "A name that stays put",
                Prompt = "A hero's name shouldn't change once they've been created. Make `Name` a get-only property, then delete the line the compiler rejects (CS0200). The program should print `Hero: Ayla`.",
                StarterCode = """
                    var hero = new Hero("Ayla");
                    hero.Name = "Nobody";
                    Console.WriteLine($"Hero: {hero.Name}");

                    class Hero(string name)
                    {
                        public string Name { get; set; } = name;
                    }
                    """,
                ExpectedOutput = "Hero: Ayla",
                MustContain = ["{ get; }"],
                MustNotContain = ["set;"],
                Hint = "A get-only property has get; and nothing else between its braces.",
                Solution = """
                    var hero = new Hero("Ayla");
                    Console.WriteLine($"Hero: {hero.Name}");

                    class Hero(string name)
                    {
                        public string Name { get; } = name;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.4.6.e2",
                Tier = ExerciseTier.Core,
                Title = "Freeze the maximum",
                Prompt = "Resting should restore health to the maximum, but this program prints `Health 30/30`: `Rest` changes the wrong field. Make `_maxHealth` readonly. The compiler will then point at the bad line (CS0191). Fix it so the program prints `Health 80/80`.",
                StarterCode = """
                    var hero = new Hero(80);
                    hero.TakeDamage(50);
                    hero.Rest();
                    Console.WriteLine(hero.Describe());

                    class Hero(int maxHealth)
                    {
                        private int _maxHealth = maxHealth;
                        private int _health = maxHealth;

                        public void TakeDamage(int amount) => _health = Math.Max(0, _health - amount);

                        public void Rest() => _maxHealth = _health;

                        public string Describe() => $"Health {_health}/{_maxHealth}";
                    }
                    """,
                ExpectedOutput = "Health 80/80",
                MustContain = ["private readonly int _maxHealth"],
                Hint = "Rest copies in the wrong direction. Health should take the maximum's value, not the other way round.",
                Solution = """
                    var hero = new Hero(80);
                    hero.TakeDamage(50);
                    hero.Rest();
                    Console.WriteLine(hero.Describe());

                    class Hero(int maxHealth)
                    {
                        private readonly int _maxHealth = maxHealth;
                        private int _health = maxHealth;

                        public void TakeDamage(int amount) => _health = Math.Max(0, _health - amount);

                        public void Rest() => _health = _maxHealth;

                        public string Describe() => $"Health {_health}/{_maxHealth}";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.4.6.e3",
                Tier = ExerciseTier.Core,
                Title = "Written once, read forever",
                Prompt = "A quest's definition shouldn't change once it's written. Change every `set` to `init`, so the properties can only be set in the object initializer, then delete the line the compiler now rejects (CS8852). The program should print `Z01-Q003: Wolves at the mill (40 gold)`.",
                StarterCode = """
                    var quest = new Quest { Id = "Z01-Q003", Title = "Wolves at the mill", Reward = 40 };
                    quest.Reward = 4000;
                    Console.WriteLine($"{quest.Id}: {quest.Title} ({quest.Reward} gold)");

                    class Quest
                    {
                        public required string Id { get; set; }
                        public required string Title { get; set; }
                        public int Reward { get; set; }
                    }
                    """,
                ExpectedOutput = "Z01-Q003: Wolves at the mill (40 gold)",
                MustContain = ["init;"],
                MustNotContain = ["set;", "4000"],
                Hint = "There are three set accessors to change. The line with 4000 is the one that has to go.",
                Solution = """
                    var quest = new Quest { Id = "Z01-Q003", Title = "Wolves at the mill", Reward = 40 };
                    Console.WriteLine($"{quest.Id}: {quest.Title} ({quest.Reward} gold)");

                    class Quest
                    {
                        public required string Id { get; init; }
                        public required string Title { get; init; }
                        public int Reward { get; init; }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.4.6.e4",
                Tier = ExerciseTier.Core,
                Title = "A new set of stats",
                Prompt = "Add a method `public Stats WithVigour(int newVigour)` that returns a new `Stats` with the same might and the new vigour. The program should print `Before: Might 12, Vigour 9` and `After: Might 12, Vigour 11`.",
                StarterCode = """
                    var before = new Stats(might: 12, vigour: 9);
                    var after = before.WithVigour(11);
                    Console.WriteLine($"Before: Might {before.Might}, Vigour {before.Vigour}");
                    Console.WriteLine($"After: Might {after.Might}, Vigour {after.Vigour}");

                    class Stats(int might, int vigour)
                    {
                        public int Might { get; } = might;
                        public int Vigour { get; } = vigour;

                        // Add WithVigour here.
                    }
                    """,
                ExpectedOutput = "Before: Might 12, Vigour 9\nAfter: Might 12, Vigour 11",
                MustContain = ["public Stats WithVigour(int newVigour)"],
                Hint = "Return new(Might, newVigour). The target type is Stats, so new() needs no type name.",
                Solution = """
                    var before = new Stats(might: 12, vigour: 9);
                    var after = before.WithVigour(11);
                    Console.WriteLine($"Before: Might {before.Might}, Vigour {before.Vigour}");
                    Console.WriteLine($"After: Might {after.Might}, Vigour {after.Vigour}");

                    class Stats(int might, int vigour)
                    {
                        public int Might { get; } = might;
                        public int Vigour { get; } = vigour;

                        public Stats WithVigour(int newVigour) => new(Might, newVigour);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.4.6.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Parameters can change",
                Prompt = "Primary constructor parameters aren't readonly, so `Rename` can quietly change the hero's name. Make the name unchangeable: store it in a get-only property `Name`, use the property in `Title`, and delete `Rename` and the line that calls it. The program should print `Ayla the Bold`.",
                StarterCode = """
                    var hero = new Hero("Ayla");
                    hero.Rename("Nobody");
                    Console.WriteLine(hero.Title());

                    class Hero(string name)
                    {
                        public void Rename(string newName) => name = newName;

                        public string Title() => $"{name} the Bold";
                    }
                    """,
                ExpectedOutput = "Ayla the Bold",
                MustContain = ["public string Name { get; }"],
                MustNotContain = ["Rename"],
                Hint = "public string Name { get; } = name; copies the parameter into a property that nothing can change.",
                Solution = """
                    var hero = new Hero("Ayla");
                    Console.WriteLine(hero.Title());

                    class Hero(string name)
                    {
                        public string Name { get; } = name;

                        public string Title() => $"{Name} the Bold";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.4.6.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Readonly isn't enough",
                Prompt = "`Loadout` is meant to be immutable, and its field is readonly, yet the caller still swaps the shield for a frying pan. `readonly` protects the field, not the array. Make `Slots` hand out a copy, so the program prints `Sword, Shield`.",
                StarterCode = """
                    var loadout = new Loadout(["Sword", "Shield"]);
                    string[] slots = loadout.Slots;
                    slots[1] = "Frying pan";
                    Console.WriteLine(string.Join(", ", loadout.Slots));

                    class Loadout(string[] slots)
                    {
                        private readonly string[] _slots = (string[])slots.Clone();

                        public string[] Slots => _slots;
                    }
                    """,
                ExpectedOutput = "Sword, Shield",
                MustContain = ["_slots.Clone()"],
                Hint = "The loadout already copies on the way in. Copy on the way out too.",
                Solution = """
                    var loadout = new Loadout(["Sword", "Shield"]);
                    string[] slots = loadout.Slots;
                    slots[1] = "Frying pan";
                    Console.WriteLine(string.Join(", ", loadout.Slots));

                    class Loadout(string[] slots)
                    {
                        private readonly string[] _slots = (string[])slots.Clone();

                        public string[] Slots => (string[])_slots.Clone();
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.4.6.e7",
                Tier = ExerciseTier.Stretch,
                Title = "A rule fixed at compile time",
                Prompt = "The level cap is a rule of the game, fixed forever, yet it's stored in an ordinary field that any method could change. Replace the field with `private const int MaxLevel = 20;` and use it in `LevelUp`. The output stays `Level 20`.",
                StarterCode = """
                    var hero = new Hero();
                    for (int i = 0; i < 25; i++)
                    {
                        hero.LevelUp();
                    }
                    Console.WriteLine($"Level {hero.Level}");

                    class Hero
                    {
                        private int _maxLevel = 20;

                        public int Level { get; private set; } = 1;

                        public void LevelUp()
                        {
                            if (Level < _maxLevel)
                            {
                                Level++;
                            }
                        }
                    }
                    """,
                ExpectedOutput = "Level 20",
                MustContain = ["private const int MaxLevel = 20;", "Level < MaxLevel"],
                Hint = "Constants are PascalCase, like other names that aren't private fields. Rename the use in LevelUp too.",
                Solution = """
                    var hero = new Hero();
                    for (int i = 0; i < 25; i++)
                    {
                        hero.LevelUp();
                    }
                    Console.WriteLine($"Level {hero.Level}");

                    class Hero
                    {
                        private const int MaxLevel = 20;

                        public int Level { get; private set; } = 1;

                        public void LevelUp()
                        {
                            if (Level < MaxLevel)
                            {
                                Level++;
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.4.6.e8",
                Tier = ExerciseTier.Challenge,
                Title = "An immutable ring",
                Prompt = """
                    Write an immutable `Item` class so the program prints `Ember ring, level 10: 10 points`, `Ember ring, level 20: 21 points` and `Ember ring, level 60: 64 points`.

                    - A primary constructor takes `string name`, `int level` and `double rarity` (the rarity multiplier, such as 1.8 for rare).
                    - Get-only properties `Name`, `Level` and `Rarity`. Keep the level between 1 and 60 with `Math.Clamp`.
                    - A computed property `Budget`: `(int)(Level * Rarity * 0.6)`, because rings use the jewellery slot weight, 0.6.
                    - `WithLevel(int newLevel)` returns a new item with the same name and rarity.
                    - `Describe()` returns text like `Ember ring, level 10: 10 points`.
                    """,
                StarterCode = """
                    var ring = new Item("Ember ring", 10, 1.8);
                    var better = ring.WithLevel(20);
                    Console.WriteLine(ring.Describe());
                    Console.WriteLine(better.Describe());
                    Console.WriteLine(ring.WithLevel(99).Describe());

                    // Write the Item class here.
                    """,
                ExpectedOutput = "Ember ring, level 10: 10 points\nEmber ring, level 20: 21 points\nEmber ring, level 60: 64 points",
                MustContain = ["{ get; }", "Math.Clamp(", "public Item WithLevel(int newLevel)"],
                MustNotContain = ["set;"],
                Hint = "public int Level { get; } = Math.Clamp(level, 1, 60); clamps once, at creation. WithLevel can pass the new level to new(...), and the constructor clamps it again.",
                Solution = """
                    var ring = new Item("Ember ring", 10, 1.8);
                    var better = ring.WithLevel(20);
                    Console.WriteLine(ring.Describe());
                    Console.WriteLine(better.Describe());
                    Console.WriteLine(ring.WithLevel(99).Describe());

                    class Item(string name, int level, double rarity)
                    {
                        public string Name { get; } = name;
                        public int Level { get; } = Math.Clamp(level, 1, 60);
                        public double Rarity { get; } = rarity;

                        public int Budget => (int)(Level * Rarity * 0.6);

                        public Item WithLevel(int newLevel) => new(Name, newLevel, Rarity);

                        public string Describe() => $"{Name}, level {Level}: {Budget} points";
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.4.6.d1",
                Prompt = "The compiler says **CS0191: A readonly field cannot be assigned to (except in a constructor or init-only setter of the type in which the field is defined or a variable initializer)**. The base damage is meant to stay fixed; upgrades belong somewhere else. Fix `Upgrade` so the program prints `Damage: 15`.",
                BrokenCode = """
                    var forge = new Forge();
                    forge.Upgrade();
                    Console.WriteLine(forge.Describe());

                    class Forge
                    {
                        private readonly int _baseDamage = 12;
                        private int _bonus;

                        public void Upgrade() => _baseDamage += 3;

                        public string Describe() => $"Damage: {_baseDamage + _bonus}";
                    }
                    """,
                ExpectedOutput = "Damage: 15",
                Hint = "There's a field that exists for exactly this purpose, and it isn't readonly.",
                Solution = """
                    var forge = new Forge();
                    forge.Upgrade();
                    Console.WriteLine(forge.Describe());

                    class Forge
                    {
                        private readonly int _baseDamage = 12;
                        private int _bonus;

                        public void Upgrade() => _bonus += 3;

                        public string Describe() => $"Damage: {_baseDamage + _bonus}";
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.4.6.d2",
                Prompt = "The compiler says **CS0200: Property or indexer 'Rune.Power' cannot be assigned to -- it is read only**. Runes are immutable, so charging one should make a new, stronger rune and leave the old one alone. The program should print `Kindle: 4` and `Kindle: 8`.",
                BrokenCode = """
                    var rune = new Rune("Kindle", 4);
                    var charged = rune.Charge();
                    Console.WriteLine($"{rune.Name}: {rune.Power}");
                    Console.WriteLine($"{charged.Name}: {charged.Power}");

                    class Rune(string name, int power)
                    {
                        public string Name { get; } = name;
                        public int Power { get; } = power;

                        public Rune Charge()
                        {
                            Power *= 2;
                            return this;
                        }
                    }
                    """,
                ExpectedOutput = "Kindle: 4\nKindle: 8",
                Hint = "Instead of changing Power and returning this, return a new Rune with the same name and twice the power.",
                Solution = """
                    var rune = new Rune("Kindle", 4);
                    var charged = rune.Charge();
                    Console.WriteLine($"{rune.Name}: {rune.Power}");
                    Console.WriteLine($"{charged.Name}: {charged.Power}");

                    class Rune(string name, int power)
                    {
                        public string Name { get; } = name;
                        public int Power { get; } = power;

                        public Rune Charge() => new(Name, Power * 2);
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Where can a readonly field be assigned?",
                null,
                ["Where it's declared, or in a constructor", "Anywhere inside its class", "Only in methods whose names start with Set", "Nowhere, so it always keeps its default value"],
                0,
                "After construction, a readonly field never changes. Assigning it anywhere else is CS0191."),
            new QuizQuestion(
                "What's the difference between `{ get; }` and `{ get; init; }`?",
                null,
                ["init also lets an object initializer set the property", "There's no difference", "{ get; } can be set from anywhere", "init lets the property change at any time"],
                0,
                "Both are fixed once the object exists. init adds one more place to set it: the object initializer."),
            new QuizQuestion(
                "A readonly field holds an array. Can the array's elements be changed?",
                null,
                ["Yes. readonly stops the field pointing at a different array, not changes inside it", "No, readonly freezes everything it holds", "Only the first element", "Only from outside the class"],
                0,
                "readonly is shallow. To protect the elements, keep the array private, never change it, and hand out copies."),
            new QuizQuestion(
                "How do you change an immutable object?",
                null,
                ["You don't: you make a new object with the new value, like WithLevel(20)", "Use its setter", "Cast it to object first", "Call Clone on it"],
                0,
                "Methods like WithLevel and string's ToUpper return a new object and leave the original alone."),
            new QuizQuestion(
                "Which is the best candidate for an immutable class in an RPG?",
                null,
                ["An item template with a fixed name, level and stats", "The hero's current health during a fight", "The turn counter", "The contents of the player's bag"],
                0,
                "Templates describe facts that never change. Live game state changes constantly, so it stays mutable."),
        ],
        RecapCards =
        [
            new RecapCard("2.4.6.c1", "What does immutable mean?", "Once created, the object never changes. To change something, you make a new object."),
            new RecapCard("2.4.6.c2", "Three ways to make data unchangeable after construction", "readonly fields, get-only properties { get; }, and init-only properties { get; init; }."),
            new RecapCard("2.4.6.c3", "CS0191, CS0200 and CS8852", "CS0191: a readonly field assigned after the object was built. CS0200: a get-only property assigned outside a constructor. CS8852: an init-only property set after creation."),
            new RecapCard("2.4.6.c4", "Is a readonly array field immutable?", "No. The field always points at the same array, but its elements can still change. Keep it private and hand out copies."),
        ],
    };

    private static LessonContent DesigningAPublicSurface() => new()
    {
        LessonId = "2.4.7",
        Concept = """
            A class's **public surface** is everything code outside it can see: its public constructors, properties and methods. People also call it the class's **API**. The surface is a promise. Callers build on it, so changing it later breaks them. Everything private is yours to change at any time.

            So designing a class is mostly deciding what goes on the surface. The answer: as little as possible, shaped the way callers think.

            **An everyday picture.** A good shop counter has a few clear things on it: a price list, a bell, a place to pay. A bad one has the till drawer open, the stock book out and a sign saying "please update the stock book after taking items". The first is easy to use and hard to misuse. The second relies on every customer getting it right.

            **The principles:**

            1. **Start private, widen on purpose.** Every public member is a promise you'll have to keep.
            2. **Name members for what callers want.** `TakeDamage(int amount)`, `Drink(int healing)` and `TrySpend(int gold)` read like the game. `SetHealth(int value)` makes every caller do the maths, and any of them can get it wrong.
            3. **Make half-built objects impossible.** Ask for everything an object needs in its constructor, or with `required` members (lesson 2.2.7), so nobody can create a quest without a title.
            4. **Keep each rule in one place.** All code that changes a piece of data should go through members that keep its invariants.
            5. **Separate commands from queries.** A **command** does something and changes state: `Advance()`, `TakeDamage(12)`. A **query** answers a question and changes nothing: `Turn`, `IsDefeated`. Reading a property should never change anything. Properties are for cheap answers; methods are for actions and work.
            6. **Use the Try pattern for things that can fail.** `bool TrySpend(int amount)` does the job if it can and says whether it did, just like `int.TryParse` (lesson 1.11.5). Exceptions, the other way to report failure, come in unit 4.1.
            7. **Return results instead of printing them.** A method that returns text lets the caller decide whether to print it, show it on a page or check it in a test. A method that prints decides for everyone.
            8. **Don't expose your insides.** No public fields, and no handing out your arrays. Offer copies or focused members instead.
            9. **Be consistent.** Use the same word for the same idea everywhere. If one class has `Add` and `Remove`, don't call them `Put` and `TakeOut` in the next.

            **A quick test.** Write the code that *uses* the class first, the way you wish it worked. If the calls read like plain English and can't be used in the wrong order, the surface is good. Then make the class match.

            There are no special errors for poor design, but CS0122 at a call site is a useful prompt. Before you widen a member to make the error go away, ask whether the class is missing a better method.
            """,
        UnderTheHood = """
            Other assemblies only ever see your public surface, plus your protected members if they derive from your classes. Everything they compile records which of those members they use (lesson 2.4.5), so changes to the surface fall into three kinds:

            - **Adding** a public member is safe. Old callers don't use it, so nothing breaks.
            - **Removing or renaming** one breaks callers. Their source code no longer compiles, and code already compiled against the old version fails at run time with a `MissingMethodException`.
            - **Adding an optional parameter** to an existing method is a trap. Source code still compiles, because the compiler fills in the default. But the method's signature has changed, and code compiled against the old version fails at run time. The default value is copied into each *caller's* compiled code, not looked up at run time.

            Library authors use tools that compare the public surfaces of two versions and flag breaking changes before a release (unit 10.8). Microsoft also publishes the **Framework Design Guidelines**, the rules .NET's own libraries follow. Several of this lesson's principles come from there: properties should be cheap and shouldn't change anything, method names are verbs, and Try methods return a bool.

            The surface also decides how easy a class is to test (unit 4.4). Tests that only use the public surface keep passing when you rework the inside, which is exactly what you want them to do.
            """,
        Examples =
        [
            new WorkedExample(
                "The Try pattern",
                """
                var purse = new Purse(30);
                Console.WriteLine(purse.TrySpend(12) ? "Bought a lantern." : "Not enough gold.");
                Console.WriteLine(purse.TrySpend(25) ? "Bought a cloak." : "Not enough gold.");
                Console.WriteLine($"Gold left: {purse.Gold}");

                class Purse(int gold)
                {
                    public int Gold { get; private set; } = Math.Max(0, gold);

                    public void Earn(int amount)
                    {
                        if (amount > 0)
                        {
                            Gold += amount;
                        }
                    }

                    public bool TrySpend(int amount)
                    {
                        if (amount < 1 || amount > Gold)
                        {
                            return false;
                        }

                        Gold -= amount;
                        return true;
                    }
                }
                """,
                """
                This prints `Bought a lantern.`, `Not enough gold.` and `Gold left: 18`.

                The whole surface is four members: the constructor, `Gold`, `Earn` and `TrySpend`. Each one reads naturally, and none of them can leave the purse in a bad state:

                - The constructor refuses to start below 0.
                - `Earn` ignores amounts below 1.
                - `TrySpend` either does the whole job or nothing, and tells the caller which.

                Notice that `TrySpend` doesn't print anything. The caller chose the messages. Another caller could show them on a page, or ignore them.
                """),
            new WorkedExample(
                "A quest that can't go wrong",
                """
                var quest = new Quest("Z01-Q003", "Wolves at the mill");
                Console.WriteLine(quest.Complete());
                Console.WriteLine(quest.Start());
                Console.WriteLine(quest.Complete());
                Console.WriteLine(quest.Describe());

                class Quest(string id, string title)
                {
                    public string Id { get; } = id;
                    public string Title { get; } = title;
                    public QuestStatus Status { get; private set; } = QuestStatus.Available;

                    public bool Start()
                    {
                        if (Status != QuestStatus.Available)
                        {
                            return false;
                        }

                        Status = QuestStatus.Active;
                        return true;
                    }

                    public bool Complete()
                    {
                        if (Status != QuestStatus.Active)
                        {
                            return false;
                        }

                        Status = QuestStatus.Done;
                        return true;
                    }

                    public string Describe() => $"{Id} {Title}: {Status}";
                }

                enum QuestStatus
                {
                    Available,
                    Active,
                    Done,
                }
                """,
                """
                This prints `False`, `True`, `True` and `Z01-Q003 Wolves at the mill: Done`.

                - The constructor needs an id and a title, so a quest can't exist without them. Both are get-only.
                - `Status` is public to read but private to change. The only ways to change it are `Start` and `Complete`.
                - Completing a quest that hasn't started is refused, so the first line prints `False`.

                Compare this with a public `Status { get; set; }`. Every caller would have to know the order of the states, and one careless line could finish a quest nobody started. Here, the rules live in two short methods.
                """),
            new WorkedExample(
                "Queries answer, commands act",
                """
                var torch = new Torch(3);
                while (torch.IsLit)
                {
                    Console.WriteLine($"The torch burns. Turns left: {torch.TurnsLeft}");
                    torch.Burn();
                }
                Console.WriteLine("Darkness.");

                class Torch(int turns)
                {
                    public int TurnsLeft { get; private set; } = turns;

                    public bool IsLit => TurnsLeft > 0;

                    public void Burn()
                    {
                        if (TurnsLeft > 0)
                        {
                            TurnsLeft--;
                        }
                    }
                }
                """,
                """
                This prints three lines counting down from `Turns left: 3` to `Turns left: 1`, then `Darkness.`

                - `IsLit` and `TurnsLeft` are **queries**. You can read them as often as you like; they never change the torch.
                - `Burn` is a **command**. It's the only member that changes anything, and its name is a verb.

                Because the queries are safe to read, the loop can check `IsLit` and print `TurnsLeft` without worrying about side effects.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var quest = new Quest();
                Console.WriteLine(quest.Start());
                Console.WriteLine(quest.Start());

                class Quest
                {
                    public bool IsActive { get; private set; }

                    public bool Start()
                    {
                        if (IsActive)
                        {
                            return false;
                        }

                        IsActive = true;
                        return true;
                    }
                }
                """,
                "What does this print?",
                ["True, then False", "True, then True", "False, then True", "False, then False"],
                0,
                "The first call starts the quest. The second finds it already active, so it refuses and changes nothing."),
            new PredictQuestion(
                """
                var purse = new Purse(30);
                Console.WriteLine(purse.TrySpend(40));
                Console.WriteLine(purse.Gold);

                class Purse(int gold)
                {
                    public int Gold { get; private set; } = gold;

                    public bool TrySpend(int amount)
                    {
                        if (amount > Gold)
                        {
                            return false;
                        }

                        Gold -= amount;
                        return true;
                    }
                }
                """,
                "What does this print?",
                ["False, then 30", "False, then -10", "True, then -10", "An error, because Gold has a private setter"],
                0,
                "A Try method checks before it acts. When it can't do the job, it returns false and leaves everything as it was."),
            new PredictQuestion(
                """
                class Torch
                {
                    private int _turns = 3;

                    public bool IsLit => _turns > 0;

                    public void Burn() => _turns = Math.Max(0, _turns - 1);

                    private void Gutter() => _turns = 0;

                    public void Douse() => Gutter();
                }
                """,
                "Which members make up this class's public surface?",
                ["IsLit, Burn and Douse", "All five members", "IsLit, Burn, Gutter and Douse", "Only Burn and Douse"],
                0,
                "Only public members are on the surface. _turns and Gutter are private details the class can change whenever it likes."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.4.7.e1",
                Tier = ExerciseTier.Core,
                Title = "Name it for the caller",
                Prompt = "`SetHealth` makes every caller do the maths. Replace it with `public void TakeDamage(int amount)` and `public void Heal(int amount)`, which keep health between 0 and 100, give `Health` a private setter, and use the new methods. The program should print `Health: 75`.",
                StarterCode = """
                    var hero = new Hero();
                    hero.SetHealth(hero.Health - 40);
                    hero.SetHealth(hero.Health + 15);
                    Console.WriteLine($"Health: {hero.Health}");

                    class Hero
                    {
                        public int Health { get; set; } = 100;

                        public void SetHealth(int value) => Health = Math.Clamp(value, 0, 100);
                    }
                    """,
                ExpectedOutput = "Health: 75",
                MustContain = ["public void TakeDamage(int amount)", "public void Heal(int amount)", "private set"],
                MustNotContain = ["SetHealth"],
                Hint = "Each new method is one line using Math.Clamp, with Health - amount or Health + amount inside.",
                Solution = """
                    var hero = new Hero();
                    hero.TakeDamage(40);
                    hero.Heal(15);
                    Console.WriteLine($"Health: {hero.Health}");

                    class Hero
                    {
                        public int Health { get; private set; } = 100;

                        public void TakeDamage(int amount) => Health = Math.Clamp(Health - amount, 0, 100);

                        public void Heal(int amount) => Health = Math.Clamp(Health + amount, 0, 100);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.4.7.e2",
                Tier = ExerciseTier.Core,
                Title = "Try it",
                Prompt = "Add `public bool TryUseCharge()` to `Wand`. When there's a charge left, it uses one and returns `true`; otherwise it returns `false` and changes nothing. The program should print `Zap!`, `Zap!`, `Fizzle.` and `Charges: 0`.",
                StarterCode = """
                    var wand = new Wand(2);
                    for (int i = 0; i < 3; i++)
                    {
                        Console.WriteLine(wand.TryUseCharge() ? "Zap!" : "Fizzle.");
                    }
                    Console.WriteLine($"Charges: {wand.Charges}");

                    class Wand(int charges)
                    {
                        public int Charges { get; private set; } = charges;

                        // Add TryUseCharge here.
                    }
                    """,
                ExpectedOutput = "Zap!\nZap!\nFizzle.\nCharges: 0",
                MustContain = ["public bool TryUseCharge()"],
                Hint = "Check first: if Charges is 0, return false. Otherwise subtract one and return true.",
                Solution = """
                    var wand = new Wand(2);
                    for (int i = 0; i < 3; i++)
                    {
                        Console.WriteLine(wand.TryUseCharge() ? "Zap!" : "Fizzle.");
                    }
                    Console.WriteLine($"Charges: {wand.Charges}");

                    class Wand(int charges)
                    {
                        public int Charges { get; private set; } = charges;

                        public bool TryUseCharge()
                        {
                            if (Charges == 0)
                            {
                                return false;
                            }

                            Charges--;
                            return true;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.4.7.e3",
                Tier = ExerciseTier.Core,
                Title = "Shrink the surface",
                Prompt = "Only `Attack` is meant for callers. `CritMultiplier` is how the sword works today, and it may change. Take it off the public surface by making it private. The output stays the same.",
                StarterCode = """
                    var sword = new Sword(14);
                    Console.WriteLine(sword.Attack(1));
                    Console.WriteLine(sword.Attack(2));
                    Console.WriteLine(sword.Attack(3));

                    class Sword(int damage)
                    {
                        public string Attack(int round) => $"Round {round}: {damage * CritMultiplier(round)} damage";

                        public int CritMultiplier(int round) => round % 3 == 0 ? 2 : 1;
                    }
                    """,
                ExpectedOutput = "Round 1: 14 damage\nRound 2: 14 damage\nRound 3: 28 damage",
                MustContain = ["private int CritMultiplier("],
                Hint = "One word changes. Attack is inside the class, so it can still call a private method.",
                Solution = """
                    var sword = new Sword(14);
                    Console.WriteLine(sword.Attack(1));
                    Console.WriteLine(sword.Attack(2));
                    Console.WriteLine(sword.Attack(3));

                    class Sword(int damage)
                    {
                        public string Attack(int round) => $"Round {round}: {damage * CritMultiplier(round)} damage";

                        private int CritMultiplier(int round) => round % 3 == 0 ? 2 : 1;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.4.7.e4",
                Tier = ExerciseTier.Core,
                Title = "Ask the foe",
                Prompt = "Add a query, `public bool IsDefeated`, that's true when the foe's health is 0. The loop uses it. The program should print `The bog troll has 18 health.`, then 6, then 0, and finally `The bog troll falls.`",
                StarterCode = """
                    var foe = new Foe("bog troll", 30);
                    while (!foe.IsDefeated)
                    {
                        foe.TakeDamage(12);
                        Console.WriteLine($"The {foe.Name} has {foe.Health} health.");
                    }
                    Console.WriteLine($"The {foe.Name} falls.");

                    class Foe(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; private set; } = health;

                        public void TakeDamage(int amount) => Health = Math.Max(0, Health - amount);

                        // Add IsDefeated here.
                    }
                    """,
                ExpectedOutput = "The bog troll has 18 health.\nThe bog troll has 6 health.\nThe bog troll has 0 health.\nThe bog troll falls.",
                MustContain = ["public bool IsDefeated"],
                Hint = "A computed property answers without changing anything: public bool IsDefeated => Health == 0;",
                Solution = """
                    var foe = new Foe("bog troll", 30);
                    while (!foe.IsDefeated)
                    {
                        foe.TakeDamage(12);
                        Console.WriteLine($"The {foe.Name} has {foe.Health} health.");
                    }
                    Console.WriteLine($"The {foe.Name} falls.");

                    class Foe(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; private set; } = health;

                        public bool IsDefeated => Health == 0;

                        public void TakeDamage(int amount) => Health = Math.Max(0, Health - amount);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.4.7.e5",
                Tier = ExerciseTier.Stretch,
                Title = "No half-built companions",
                Prompt = "Someone created Bram and forgot his role, so the description trails off. Make that impossible: give `Companion` a primary constructor taking `name` and `role`, make both properties get-only, and create Bram with `new Companion(\"Bram\", \"shield\")`. The program should print `Bram, the party's shield`.",
                StarterCode = """
                    var bram = new Companion();
                    bram.Name = "Bram";
                    Console.WriteLine(bram.Describe());

                    class Companion
                    {
                        public string Name { get; set; } = "";
                        public string Role { get; set; } = "";

                        public string Describe() => $"{Name}, the party's {Role}";
                    }
                    """,
                ExpectedOutput = "Bram, the party's shield",
                MustContain = ["new Companion(\"Bram\", \"shield\")"],
                MustNotContain = ["set;"],
                Hint = "class Companion(string name, string role), then public string Name { get; } = name; and the same for Role.",
                Solution = """
                    var bram = new Companion("Bram", "shield");
                    Console.WriteLine(bram.Describe());

                    class Companion(string name, string role)
                    {
                        public string Name { get; } = name;
                        public string Role { get; } = role;

                        public string Describe() => $"{Name}, the party's {Role}";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.4.7.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Looking shouldn't move the clock",
                Prompt = "Reading `Next` moves the clock on, so just checking the turn changes it, and the last line says turn 3. Split it into a command and a query: a `public void Advance()` method that moves to the next turn, and a `Turn` property that only reports it. Call `Advance()` before each of the first two lines, so the program prints `Turn 1`, `Turn 2` and `It is turn 2`.",
                StarterCode = """
                    var clock = new TurnClock();
                    Console.WriteLine($"Turn {clock.Next}");
                    Console.WriteLine($"Turn {clock.Next}");
                    Console.WriteLine($"It is turn {clock.Next}");

                    class TurnClock
                    {
                        private int _turn;

                        public int Next => ++_turn;
                    }
                    """,
                ExpectedOutput = "Turn 1\nTurn 2\nIt is turn 2",
                MustContain = ["public void Advance()", "clock.Turn"],
                MustNotContain = ["Next"],
                Hint = "public int Turn { get; private set; } can replace the field. Advance adds 1 to it.",
                Solution = """
                    var clock = new TurnClock();
                    clock.Advance();
                    Console.WriteLine($"Turn {clock.Turn}");
                    clock.Advance();
                    Console.WriteLine($"Turn {clock.Turn}");
                    Console.WriteLine($"It is turn {clock.Turn}");

                    class TurnClock
                    {
                        public int Turn { get; private set; }

                        public void Advance() => Turn++;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.4.7.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Return it, don't print it",
                Prompt = "`Describe` prints its text itself, so the caller can't put `Ally: ` in front of it, and the program doesn't compile. Change `Describe` to return the text as a `string`, so the program prints `Ally: Ayla (ranger)`.",
                StarterCode = """
                    var ally = new Companion("Ayla", "ranger");
                    Console.WriteLine($"Ally: {ally.Describe()}");

                    class Companion(string name, string role)
                    {
                        public void Describe()
                        {
                            Console.WriteLine($"{name} ({role})");
                        }
                    }
                    """,
                ExpectedOutput = "Ally: Ayla (ranger)",
                MustContain = ["public string Describe()"],
                MustNotContain = ["public void Describe"],
                Hint = "A void method gives nothing back to put inside the caller's braces. Return the interpolated string instead of printing it.",
                Solution = """
                    var ally = new Companion("Ayla", "ranger");
                    Console.WriteLine($"Ally: {ally.Describe()}");

                    class Companion(string name, string role)
                    {
                        public string Describe() => $"{name} ({role})";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.4.7.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The merchant's purse",
                Prompt = """
                    Merchants in Emberfall have a daily purse: they can only buy so much from you each day. Write `Merchant` so the program prints:

                    ```
                    Bought the wolf pelt for 3 gold.
                    Bought the bear pelt for 12 gold.
                    I can't afford the tusk.
                    Purse: 5 gold
                    Purse: 20 gold
                    ```

                    - A primary constructor takes `int purse`, the daily amount. Keep it in a `readonly` field.
                    - `Purse` is the gold left today. Anyone can read it; only the merchant changes it.
                    - `public string Buy(string item, int price)` pays for the item when the purse can cover it, and returns the line to print either way.
                    - `public void NewDay()` refills the purse to the daily amount.
                    """,
                StarterCode = """
                    var merchant = new Merchant(purse: 20);
                    Console.WriteLine(merchant.Buy("wolf pelt", 3));
                    Console.WriteLine(merchant.Buy("bear pelt", 12));
                    Console.WriteLine(merchant.Buy("tusk", 9));
                    Console.WriteLine($"Purse: {merchant.Purse} gold");
                    merchant.NewDay();
                    Console.WriteLine($"Purse: {merchant.Purse} gold");

                    class Merchant(int purse)
                    {
                        // Write the daily purse field, Purse, Buy and NewDay here.
                    }
                    """,
                ExpectedOutput = "Bought the wolf pelt for 3 gold.\nBought the bear pelt for 12 gold.\nI can't afford the tusk.\nPurse: 5 gold\nPurse: 20 gold",
                MustContain = ["readonly", "private set", "public string Buy(string item, int price)", "public void NewDay()"],
                Hint = "Two members start from the constructor's purse: private readonly int _dailyPurse = purse; and public int Purse { get; private set; } = purse;. In Buy, return the refusal early when the price is more than Purse.",
                Solution = """
                    var merchant = new Merchant(purse: 20);
                    Console.WriteLine(merchant.Buy("wolf pelt", 3));
                    Console.WriteLine(merchant.Buy("bear pelt", 12));
                    Console.WriteLine(merchant.Buy("tusk", 9));
                    Console.WriteLine($"Purse: {merchant.Purse} gold");
                    merchant.NewDay();
                    Console.WriteLine($"Purse: {merchant.Purse} gold");

                    class Merchant(int purse)
                    {
                        private readonly int _dailyPurse = purse;

                        public int Purse { get; private set; } = purse;

                        public string Buy(string item, int price)
                        {
                            if (price > Purse)
                            {
                                return $"I can't afford the {item}.";
                            }

                            Purse -= price;
                            return $"Bought the {item} for {price} gold.";
                        }

                        public void NewDay() => Purse = _dailyPurse;
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.4.7.d1",
                Prompt = "Looking at the torch shouldn't burn it, but reading `TurnsLeft` changes the torch. The second line should still say 4: the program should print `Turns left: 4` and `Still 4 turns left`.",
                BrokenCode = """
                    var torch = new Torch();
                    torch.Burn();
                    Console.WriteLine($"Turns left: {torch.TurnsLeft}");
                    Console.WriteLine($"Still {torch.TurnsLeft} turns left");

                    class Torch
                    {
                        private int _turns = 5;

                        public int TurnsLeft => _turns--;

                        public void Burn() => _turns--;
                    }
                    """,
                ExpectedOutput = "Turns left: 4\nStill 4 turns left",
                Hint = "A query should only answer. Which property has a side effect hiding in it?",
                Solution = """
                    var torch = new Torch();
                    torch.Burn();
                    Console.WriteLine($"Turns left: {torch.TurnsLeft}");
                    Console.WriteLine($"Still {torch.TurnsLeft} turns left");

                    class Torch
                    {
                        private int _turns = 5;

                        public int TurnsLeft => _turns;

                        public void Burn() => _turns--;
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.4.7.d2",
                Prompt = "A Try method should either do the whole job or nothing. This one spends the gold first and checks afterwards, so a failed purchase still empties the purse. The program should print `True`, `False` and `Gold: 10`.",
                BrokenCode = """
                    var purse = new Purse(30);
                    Console.WriteLine(purse.TrySpend(20));
                    Console.WriteLine(purse.TrySpend(15));
                    Console.WriteLine($"Gold: {purse.Gold}");

                    class Purse(int gold)
                    {
                        public int Gold { get; private set; } = gold;

                        public bool TrySpend(int amount)
                        {
                            Gold -= amount;
                            return Gold >= 0;
                        }
                    }
                    """,
                ExpectedOutput = "True\nFalse\nGold: 10",
                Hint = "Check whether the purse can cover the amount before touching Gold, and return false early if it can't.",
                Solution = """
                    var purse = new Purse(30);
                    Console.WriteLine(purse.TrySpend(20));
                    Console.WriteLine(purse.TrySpend(15));
                    Console.WriteLine($"Gold: {purse.Gold}");

                    class Purse(int gold)
                    {
                        public int Gold { get; private set; } = gold;

                        public bool TrySpend(int amount)
                        {
                            if (amount > Gold)
                            {
                                return false;
                            }

                            Gold -= amount;
                            return true;
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a class's public surface?",
                null,
                ["Everything code outside the class can see and use", "Its private fields", "The first method in the file", "Only its constructor"],
                0,
                "The surface is a promise to callers. Everything behind it is free to change."),
            new QuizQuestion(
                "Which method fits a good public surface for a hero?",
                null,
                ["TakeDamage(int amount)", "SetHealthField(int value)", "DoStuff()", "health_minus(int x)"],
                0,
                "It's named for what the caller wants, in the game's own words, and the hero can apply its own rules."),
            new QuizQuestion(
                "Why should TrySpend return a bool rather than print a message?",
                null,
                ["The caller decides what to do with the result, and it can be checked in a test", "bool values print faster", "Methods aren't allowed to print", "The compiler requires it"],
                0,
                "Returning results keeps the class useful everywhere: in a console, on a page or in a test."),
            new QuizQuestion(
                "Which of these should be a property rather than a method?",
                null,
                ["A cheap answer that changes nothing, like IsDefeated", "Something that moves the turn on", "Something that spends gold", "Something that saves the game"],
                0,
                "Properties are queries: reading one should never change anything. Actions belong in methods with verb names."),
            new QuizQuestion(
                "You remove a public method from a library that other projects use. What happens to them?",
                null,
                ["Their code breaks, because the public surface is a promise", "Nothing at all", "Their code runs faster", "The compiler puts the method back for them"],
                0,
                "Their source stops compiling, and already-compiled code fails at run time. Adding members is safe; removing them isn't."),
        ],
        RecapCards =
        [
            new RecapCard("2.4.7.c1", "Why start private and widen on purpose?", "Every public member is a promise to callers. Private members can change freely; public ones can't."),
            new RecapCard("2.4.7.c2", "What is the Try pattern?", "A method like bool TrySpend(int amount) that does the job if it can and returns whether it did, like int.TryParse."),
            new RecapCard("2.4.7.c3", "Commands vs queries", "Commands change state and are named with verbs (Advance, TakeDamage). Queries answer without changing anything (Turn, IsDefeated)."),
            new RecapCard("2.4.7.c4", "How do you make half-built objects impossible?", "Ask for everything an object needs in its constructor or with required members, and don't offer setters that could undo it."),
        ],
    };
}
