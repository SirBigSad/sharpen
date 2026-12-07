namespace Sharpen.Core.Learning.Content;

/// <summary>
/// Unit 2.6, Static members: static fields shared by every object, counting objects and handing out IDs, const and
/// static readonly, static constructors, and singletons with their costs, for someone who has just met references and
/// null in unit 2.5. Lesson 2.1.7 already made methods static; this unit does the same for data. Objects are passed to
/// methods but not yet kept in other objects' fields, which unit 2.7 teaches.
/// </summary>
internal static class Unit_2_6
{
    public static IReadOnlyList<LessonContent> Lessons { get; } =
    [
        StaticFields(),
        CountingObjects(),
        ConstAndStaticReadonly(),
        StaticConstructors(),
        Singletons(),
        ProjectTheRuleBook(),
    ];

    private static LessonContent StaticFields() => new()
    {
        LessonId = "2.6.1",
        Concept = """
            Every field you've written so far belongs to an object. Each wolf has its own name and its own health, and hurting one wolf leaves the others alone. That's almost always what you want. But some values belong to the whole class, not to any one object. When one wolf in a pack spots you, the whole pack knows. When the player picks Heroic difficulty, every monster hits harder, not just one.

            A **static field** is a field marked static. It belongs to the class, not to any object, so there's only one of it, and every object of the class shares it. Lesson 2.1.7 made methods static and said fields could be static too. This is how.

            Think of a camp. Each traveller carries their own water flask, but the camp has one cooking pot. When anyone drops a turnip in the pot, everyone's supper has a turnip in it. The flasks are instance fields; the pot is a static field.

            **A pack with one alarm:**

            ```
            var grey = new Wolf("Grey");
            var ash = new Wolf("Ash");
            grey.Describe();
            ash.Describe();

            ash.SpotIntruder();
            grey.Describe();
            ash.Describe();

            class Wolf
            {
                private static bool _packAlerted = false;
                private readonly string _name;

                public Wolf(string name)
                {
                    _name = name;
                }

                public void SpotIntruder()
                {
                    _packAlerted = true;
                    Console.WriteLine($"{_name} howls!");
                }

                public void Describe()
                {
                    string mood = _packAlerted ? "hunting you" : "asleep";
                    Console.WriteLine($"{_name} is {mood}.");
                }
            }
            ```

            ```text
            Grey is asleep.
            Ash is asleep.
            Ash howls!
            Grey is hunting you.
            Ash is hunting you.
            ```

            **Piece by piece:**

            - `private static bool _packAlerted = false;` is the static field. `static` goes after the access modifier and before the type, just as it does on a method. It's private, like every field since unit 2.2, and named the same way.
            - `_name` has no static, so it's an instance field: Grey and Ash each have their own.
            - Only Ash spots you. SpotIntruder sets `_packAlerted` to true, and because there's only one `_packAlerted`, Grey's Describe sees the change too. Grey never howled, but he's hunting you.

            **Inside the class, use it by name.** Instance methods, static methods and constructors can all use a static field by its name alone. There's only one, so there's never a question of whose it is.

            **Static methods can use it too.** A static method has no object, so it can't use `_name`: that's CS0120, from lesson 2.1.7. But a static field isn't inside any object, so a static method can use it freely. Add this to Wolf:

            ```
            public static void CalmThePack()
            {
                _packAlerted = false;
                Console.WriteLine("The pack settles down.");
            }
            ```

            Code outside the class calls it through the class's name, `Wolf.CalmThePack();`, as with any static method. It even works before the first wolf is made, because the one `_packAlerted` belongs to the class, and the class is always there.

            **The rules:**

            1. Write `static` after the access modifier: `private static int _campOil = 12;`.
            2. There's one for the whole class, shared by every object, and it's there before the first object is made.
            3. Inside the class, any method can use it by name alone, static methods included.
            4. Keep it private, as with any field, and let other code reach it through the class's methods.
            5. Only make a field static when it really belongs to the class. Something each object needs its own of, like health, must not be static.

            **Common mistakes:**

            - Making a field static by mistake. If `_health` were static, every wolf would share one health bar: hit one and they all bleed. The code is legal, so there's no error; the output is the only clue.
            - Calling a static member through an object: `ash.CalmThePack()` is **CS0176**, as in lesson 2.1.7. Use the class's name: `Wolf.CalmThePack()`.
            - Using an instance field in a static method: **CS0120**. A static method can use static fields, and the objects you hand it as parameters, but it has no object of its own.
            """,
        UnderTheHood = """
            When new makes a wolf, it sets aside room for that wolf's own fields, such as `_name`. Static fields aren't part of that room. The runtime keeps a separate place for each class's static fields, set up once, when the class is first used. Make no wolves or a thousand: there's exactly one `_packAlerted`.

            That's why a static field needs no object. In the IL (lesson 1.18.1), reading an instance field takes two steps: first the object, then the field inside it. Reading a static field takes one: the field itself.

            A static field lasts as long as the program runs. An object's fields go when the object is no longer needed, but a class stays for the whole run. In Sharpen, every tap of Run starts your program afresh, so every static field starts again from its starting value.

            A field's starting value can use a static field, even when the field being set is an instance field: `private int _health = _startingHealth;` compiles when `_startingHealth` is static, because there's always exactly one to read. When `_startingHealth` is an instance field, it's CS0236, as lesson 2.2.4 showed.

            This course starts every private field's name with an underscore, static or not. You'll also meet `s_` for private static fields, as in `s_packAlerted`: it's the style of Microsoft's own .NET code, and it lets a reader see at a glance which fields are shared.
            """,
        Examples =
        [
            new WorkedExample(
                "A pack with one alarm",
                """
                var grey = new Wolf("Grey");
                var ash = new Wolf("Ash");
                grey.Describe();
                ash.Describe();

                ash.SpotIntruder();
                grey.Describe();
                ash.Describe();

                class Wolf
                {
                    private static bool _packAlerted = false;
                    private readonly string _name;

                    public Wolf(string name)
                    {
                        _name = name;
                    }

                    public void SpotIntruder()
                    {
                        _packAlerted = true;
                        Console.WriteLine($"{_name} howls!");
                    }

                    public void Describe()
                    {
                        string mood = _packAlerted ? "hunting you" : "asleep";
                        Console.WriteLine($"{_name} is {mood}.");
                    }
                }
                """,
                """
                This prints `Grey is asleep.` and `Ash is asleep.`, then `Ash howls!`, then `Grey is hunting you.` and `Ash is hunting you.`

                Each wolf has its own `_name`, set by the constructor. There's one `_packAlerted` for the whole class. It starts false, so both wolves describe themselves as asleep. Ash's SpotIntruder sets it to true, and from then on every wolf's Describe reads true, Grey's included.

                **Try this:** take `static` off `_packAlerted` and run it again. Now each wolf has an alarm of its own, and Grey sleeps on.
                """),
            new WorkedExample(
                "A setting every monster reads",
                """
                Monster.SetDifficulty(150);
                Console.WriteLine("Difficulty: Heroic");
                var wolf = new Monster("wolf", 8);
                var bear = new Monster("bear", 14);
                wolf.Attack();
                bear.Attack();

                Monster.SetDifficulty(50);
                Console.WriteLine("Difficulty: Story");
                wolf.Attack();
                bear.Attack();

                class Monster
                {
                    private static int _damagePercent = 100;
                    private readonly string _name;
                    private readonly int _damage;

                    public Monster(string name, int damage)
                    {
                        _name = name;
                        _damage = damage;
                    }

                    public static void SetDifficulty(int damagePercent)
                    {
                        _damagePercent = damagePercent;
                    }

                    public void Attack()
                    {
                        int damage = _damage * _damagePercent / 100;
                        Console.WriteLine($"The {_name} hits you for {damage}.");
                    }
                }
                """,
                """
                This prints:

                ```text
                Difficulty: Heroic
                The wolf hits you for 12.
                The bear hits you for 21.
                Difficulty: Story
                The wolf hits you for 4.
                The bear hits you for 7.
                ```

                Emberfall's difficulty is maths: every monster's damage is scaled by one percentage. That percentage belongs to the game, not to any one monster, so it's a static field. SetDifficulty is a static method that changes it, called through the class's name.

                The first line runs before any monster exists, and it works, because the static field belongs to the class. On Heroic the wolf's 8 becomes 8 × 150 / 100 = 12; on Story it becomes 8 × 50 / 100 = 4.

                **Try this:** add a third monster after the switch to Story. It hits at Story strength from its very first attack, because it reads the same field.
                """),
            new WorkedExample(
                "The camp's oil",
                """
                var ayla = new Lantern("Ayla");
                var bram = new Lantern("Bram");
                ayla.Light();
                bram.Light();
                ayla.Light();
                bram.Light();
                Console.WriteLine($"Oil left in the camp: {Lantern.OilLeft()}");

                class Lantern
                {
                    private static int _campOil = 7;
                    private readonly string _owner;

                    public Lantern(string owner)
                    {
                        _owner = owner;
                    }

                    public static int OilLeft() => _campOil;

                    public void Light()
                    {
                        if (_campOil < 3)
                        {
                            Console.WriteLine($"{_owner}'s lantern stays dark. There isn't enough oil.");
                            return;
                        }

                        _campOil -= 3;
                        Console.WriteLine($"{_owner} lights a lantern.");
                    }
                }
                """,
                """
                This prints:

                ```text
                Ayla lights a lantern.
                Bram lights a lantern.
                Ayla's lantern stays dark. There isn't enough oil.
                Bram's lantern stays dark. There isn't enough oil.
                Oil left in the camp: 1
                ```

                Each lantern has its own owner, but they all burn oil from the camp's one supply. Ayla takes 7 down to 4, Bram takes it to 1, and after that neither can light up. The guard clause (lesson 1.12.5) refuses before the oil can go below zero.

                OilLeft is a static method that hands back the static field, so the last line can ask the class how much is left, with no lantern needed.

                **Try this:** start the camp with 12 oil. All four lights work, and 0 is left.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var first = new Lantern();
                var second = new Lantern();
                first.Light();
                second.Light();
                second.Light();
                Console.WriteLine(Lantern.OilLeft());

                class Lantern
                {
                    private static int _campOil = 10;

                    public void Light()
                    {
                        _campOil -= 2;
                    }

                    public static int OilLeft() => _campOil;
                }
                """,
                "What does this print?",
                ["4", "8", "6", "10"],
                0,
                "There's one _campOil, shared by both lanterns. Three lights take 2 each, so 10 − 6 leaves 4. 8 or 6 would mean each lantern had oil of its own."),
            new PredictQuestion(
                """
                var ayla = new Hero();
                var bram = new Hero();
                ayla.TakeDamage(30);
                bram.Show();

                class Hero
                {
                    private static int _health = 100;

                    public void TakeDamage(int amount)
                    {
                        _health -= amount;
                    }

                    public void Show()
                    {
                        Console.WriteLine($"Health: {_health}");
                    }
                }
                """,
                "Only Ayla is hurt. What does Bram's Show print?",
                ["Health: 70", "Health: 100", "Health: 30", "Error CS0120: _health needs an object"],
                0,
                "_health is static, so the two heroes share one health bar. Hurting Ayla hurts Bram too. It compiles, because the code is legal: health just shouldn't be static."),
            new PredictQuestion(
                """
                var grey = new Wolf();
                grey.CalmThePack();

                class Wolf
                {
                    private static bool _packAlerted = true;

                    public static void CalmThePack()
                    {
                        if (_packAlerted)
                        {
                            _packAlerted = false;
                            Console.WriteLine("The pack settles down.");
                        }
                    }
                }
                """,
                "What happens when you run this?",
                ["Error CS0176: call it through the class's name, Wolf.CalmThePack()", "It prints The pack settles down.", "It prints nothing", "Error CS0120: CalmThePack needs an object"],
                0,
                "CalmThePack is static, so it belongs to the class, and C# won't let you call it through a wolf. Wolf.CalmThePack() prints the line."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.6.1.e1",
                Tier = ExerciseTier.Core,
                Title = "The camp's oil",
                Prompt = """
                    Write a class `Lantern` with a private static field `_campOil` that starts at 12, and an instance method `Light()` that takes 3 from the camp's oil and prints how much is left. Make two lanterns, then light the first, the second, and the first again:

                    ```text
                    The lantern burns. Camp oil: 9
                    The lantern burns. Camp oil: 6
                    The lantern burns. Camp oil: 3
                    ```
                    """,
                ExpectedOutput = "The lantern burns. Camp oil: 9\nThe lantern burns. Camp oil: 6\nThe lantern burns. Camp oil: 3",
                MustContain = ["private static int _campOil", "public void Light()"],
                MustNotContain = ["Camp oil: 9", "Camp oil: 6", "Camp oil: 3"],
                Hint = "Write static between private and int. Light can change the field and print it with {_campOil}, just as it would an instance field.",
                Solution = """
                    var first = new Lantern();
                    var second = new Lantern();
                    first.Light();
                    second.Light();
                    first.Light();

                    class Lantern
                    {
                        private static int _campOil = 12;

                        public void Light()
                        {
                            _campOil -= 3;
                            Console.WriteLine($"The lantern burns. Camp oil: {_campOil}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.6.1.e2",
                Tier = ExerciseTier.Core,
                Title = "Share the alarm",
                Prompt = """
                    When one guard raises the alarm, every guard should hear it. Right now each guard has an alarm of their own, so only Hild hears hers. Make the alarm one field that every guard shares, so the program prints:

                    ```text
                    Hild: the alarm is ringing!
                    Oswin: the alarm is ringing!
                    ```
                    """,
                StarterCode = """
                    var hild = new Guard("Hild");
                    var oswin = new Guard("Oswin");
                    hild.RaiseAlarm();
                    hild.Report();
                    oswin.Report();

                    class Guard
                    {
                        private bool _alarm = false;
                        private readonly string _name;

                        public Guard(string name)
                        {
                            _name = name;
                        }

                        public void RaiseAlarm()
                        {
                            _alarm = true;
                        }

                        public void Report()
                        {
                            string news = _alarm ? "the alarm is ringing!" : "all quiet.";
                            Console.WriteLine($"{_name}: {news}");
                        }
                    }
                    """,
                ExpectedOutput = "Hild: the alarm is ringing!\nOswin: the alarm is ringing!",
                MustContain = ["private static bool _alarm"],
                Hint = "One word on the field's line makes it belong to the class instead of to each guard.",
                Solution = """
                    var hild = new Guard("Hild");
                    var oswin = new Guard("Oswin");
                    hild.RaiseAlarm();
                    hild.Report();
                    oswin.Report();

                    class Guard
                    {
                        private static bool _alarm = false;
                        private readonly string _name;

                        public Guard(string name)
                        {
                            _name = name;
                        }

                        public void RaiseAlarm()
                        {
                            _alarm = true;
                        }

                        public void Report()
                        {
                            string news = _alarm ? "the alarm is ringing!" : "all quiet.";
                            Console.WriteLine($"{_name}: {news}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.6.1.e3",
                Tier = ExerciseTier.Core,
                Title = "Heroic difficulty",
                Prompt = """
                    Write a class `Monster` with a private static field `_bonusDamage` (0), a static method `SetBonus(int bonus)` that changes it, a constructor that takes a name and a damage, and an instance method `Attack()` that prints the monster's damage plus the bonus.

                    Make a goblin (5 damage) and an ogre (12). Both attack. Then print `Heroic difficulty!`, call `Monster.SetBonus(3)`, and both attack again:

                    ```text
                    The goblin hits for 5.
                    The ogre hits for 12.
                    Heroic difficulty!
                    The goblin hits for 8.
                    The ogre hits for 15.
                    ```
                    """,
                ExpectedOutput = "The goblin hits for 5.\nThe ogre hits for 12.\nHeroic difficulty!\nThe goblin hits for 8.\nThe ogre hits for 15.",
                MustContain = ["private static int _bonusDamage", "public static void SetBonus(int bonus)", "Monster.SetBonus(3)"],
                MustNotContain = ["hits for 8", "hits for 15"],
                Hint = "Name and damage are each monster's own, so they're instance fields set by the constructor. Attack adds _bonusDamage, which every monster shares.",
                Solution = """
                    var goblin = new Monster("goblin", 5);
                    var ogre = new Monster("ogre", 12);
                    goblin.Attack();
                    ogre.Attack();

                    Console.WriteLine("Heroic difficulty!");
                    Monster.SetBonus(3);
                    goblin.Attack();
                    ogre.Attack();

                    class Monster
                    {
                        private static int _bonusDamage = 0;
                        private readonly string _name;
                        private readonly int _damage;

                        public Monster(string name, int damage)
                        {
                            _name = name;
                            _damage = damage;
                        }

                        public static void SetBonus(int bonus)
                        {
                            _bonusDamage = bonus;
                        }

                        public void Attack()
                        {
                            Console.WriteLine($"The {_name} hits for {_damage + _bonusDamage}.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.6.1.e4",
                Tier = ExerciseTier.Core,
                Title = "From memory: the guild treasury",
                Prompt = """
                    Without looking back, write a class `Member`. Each member keeps how much they've paid in an instance field, and the guild's treasury is a private static field `_treasury` that every member shares. A method `Pay(int gold)` adds to both and prints a line. Ayla pays 5, Bram pays 8, then Ayla pays 3:

                    ```text
                    Ayla pays 5 gold. Paid so far: 5. Treasury: 5
                    Bram pays 8 gold. Paid so far: 8. Treasury: 13
                    Ayla pays 3 gold. Paid so far: 8. Treasury: 16
                    ```
                    """,
                ExpectedOutput = "Ayla pays 5 gold. Paid so far: 5. Treasury: 5\nBram pays 8 gold. Paid so far: 8. Treasury: 13\nAyla pays 3 gold. Paid so far: 8. Treasury: 16",
                MustContain = ["private static int _treasury", "public void Pay(int gold)"],
                MustNotContain = ["Treasury: 13", "Treasury: 16"],
                Hint = "Two fields: one with static for the treasury, one without for what this member has paid. The name comes in through the constructor.",
                Solution = """
                    var ayla = new Member("Ayla");
                    var bram = new Member("Bram");
                    ayla.Pay(5);
                    bram.Pay(8);
                    ayla.Pay(3);

                    class Member
                    {
                        private static int _treasury = 0;
                        private readonly string _name;
                        private int _paid = 0;

                        public Member(string name)
                        {
                            _name = name;
                        }

                        public void Pay(int gold)
                        {
                            _paid += gold;
                            _treasury += gold;
                            Console.WriteLine($"{_name} pays {gold} gold. Paid so far: {_paid}. Treasury: {_treasury}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.6.1.e5",
                Tier = ExerciseTier.Stretch,
                Title = "The party's purse",
                Prompt = """
                    The party keeps its gold in one purse. Write a class `Hero` with a private static field `_partyGold` (0), and:

                    - `Loot(int gold)`, which adds to the purse and prints what the hero found;
                    - `Buy(string item, int price)`, which spends from the purse if there's enough, and otherwise says the hero can't afford it;
                    - a static method `PartyGold()` that hands back the purse's gold.

                    Ayla finds 12 gold and Bram finds 9. Bram buys a rope for 15, then Ayla tries to buy a lantern for 10. Last, print the purse through the class:

                    ```text
                    Ayla finds 12 gold.
                    Bram finds 9 gold.
                    Bram buys a rope. Party gold: 6
                    Ayla can't afford a lantern.
                    Party gold: 6
                    ```
                    """,
                ExpectedOutput = "Ayla finds 12 gold.\nBram finds 9 gold.\nBram buys a rope. Party gold: 6\nAyla can't afford a lantern.\nParty gold: 6",
                MustContain = ["private static int _partyGold", "Hero.PartyGold()"],
                MustNotContain = ["Party gold: 6"],
                Hint = "Buy checks price > _partyGold first, prints the refusal and returns. PartyGold can be one line with =>.",
                Solution = """
                    var ayla = new Hero("Ayla");
                    var bram = new Hero("Bram");
                    ayla.Loot(12);
                    bram.Loot(9);
                    bram.Buy("rope", 15);
                    ayla.Buy("lantern", 10);
                    Console.WriteLine($"Party gold: {Hero.PartyGold()}");

                    class Hero
                    {
                        private static int _partyGold = 0;
                        private readonly string _name;

                        public Hero(string name)
                        {
                            _name = name;
                        }

                        public static int PartyGold() => _partyGold;

                        public void Loot(int gold)
                        {
                            _partyGold += gold;
                            Console.WriteLine($"{_name} finds {gold} gold.");
                        }

                        public void Buy(string item, int price)
                        {
                            if (price > _partyGold)
                            {
                                Console.WriteLine($"{_name} can't afford a {item}.");
                                return;
                            }

                            _partyGold -= price;
                            Console.WriteLine($"{_name} buys a {item}. Party gold: {_partyGold}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.6.1.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Calm the pack",
                Prompt = """
                    Add a static method `CalmThePack()` to Wolf that sets the alarm back to false and prints `The pack settles down.`. Call it through the class's name after Grey's second Describe, then describe Grey once more:

                    ```text
                    Grey is asleep.
                    Ash howls!
                    Grey is hunting you.
                    The pack settles down.
                    Grey is asleep.
                    ```
                    """,
                StarterCode = """
                    var grey = new Wolf("Grey");
                    var ash = new Wolf("Ash");
                    grey.Describe();
                    ash.SpotIntruder();
                    grey.Describe();

                    class Wolf
                    {
                        private static bool _packAlerted = false;
                        private readonly string _name;

                        public Wolf(string name)
                        {
                            _name = name;
                        }

                        public void SpotIntruder()
                        {
                            _packAlerted = true;
                            Console.WriteLine($"{_name} howls!");
                        }

                        public void Describe()
                        {
                            string mood = _packAlerted ? "hunting you" : "asleep";
                            Console.WriteLine($"{_name} is {mood}.");
                        }
                    }
                    """,
                ExpectedOutput = "Grey is asleep.\nAsh howls!\nGrey is hunting you.\nThe pack settles down.\nGrey is asleep.",
                MustContain = ["public static void CalmThePack()", "Wolf.CalmThePack();"],
                Hint = "A static method can use a static field by its name. From the top of the file, call it as Wolf.CalmThePack();, not through grey or ash.",
                Solution = """
                    var grey = new Wolf("Grey");
                    var ash = new Wolf("Ash");
                    grey.Describe();
                    ash.SpotIntruder();
                    grey.Describe();
                    Wolf.CalmThePack();
                    grey.Describe();

                    class Wolf
                    {
                        private static bool _packAlerted = false;
                        private readonly string _name;

                        public Wolf(string name)
                        {
                            _name = name;
                        }

                        public static void CalmThePack()
                        {
                            _packAlerted = false;
                            Console.WriteLine("The pack settles down.");
                        }

                        public void SpotIntruder()
                        {
                            _packAlerted = true;
                            Console.WriteLine($"{_name} howls!");
                        }

                        public void Describe()
                        {
                            string mood = _packAlerted ? "hunting you" : "asleep";
                            Console.WriteLine($"{_name} is {mood}.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.6.1.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The biggest hit",
                Prompt = """
                    The arena keeps one record for every fighter: the biggest hit so far, and who landed it. Write a class `Fighter` with two private static fields, `_biggestHit` (0) and `_recordHolder` (`"nobody"`), an instance method `Hit(int damage)` that prints the hit and updates the record when it's beaten, and a static method `Record()` that hands back the record as text.

                    Ayla hits for 14, Bram for 19, then Ayla for 17. Then print the record:

                    ```text
                    Ayla hits for 14.
                    Bram hits for 19.
                    Ayla hits for 17.
                    Biggest hit: 19, by Bram
                    ```
                    """,
                ExpectedOutput = "Ayla hits for 14.\nBram hits for 19.\nAyla hits for 17.\nBiggest hit: 19, by Bram",
                MustContain = ["private static int _biggestHit", "private static string _recordHolder", "Fighter.Record()"],
                MustNotContain = ["19, by Bram"],
                Hint = "In Hit, if damage > _biggestHit, set _biggestHit to the damage and _recordHolder to this fighter's name. Record can use both static fields in a $ string.",
                Solution = """
                    var ayla = new Fighter("Ayla");
                    var bram = new Fighter("Bram");
                    ayla.Hit(14);
                    bram.Hit(19);
                    ayla.Hit(17);
                    Console.WriteLine(Fighter.Record());

                    class Fighter
                    {
                        private static int _biggestHit = 0;
                        private static string _recordHolder = "nobody";
                        private readonly string _name;

                        public Fighter(string name)
                        {
                            _name = name;
                        }

                        public static string Record() => $"Biggest hit: {_biggestHit}, by {_recordHolder}";

                        public void Hit(int damage)
                        {
                            Console.WriteLine($"{_name} hits for {damage}.");
                            if (damage > _biggestHit)
                            {
                                _biggestHit = damage;
                                _recordHolder = _name;
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.6.1.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The sleeping pack",
                Prompt = """
                    Two wolves, Grey and Ash, are asleep, and each has 20 health. Write a class `Wolf` with a private static field `_packAwake` (false), each wolf's own name and health, and:

                    - `TakeHit(int damage)`: while the pack is asleep, the hit is a sneak attack that does double damage and wakes the whole pack; after that, hits do normal damage. Health never goes below 0, and a wolf on 0 falls.
                    - `Describe()`, which prints the wolf's health.

                    The player gets three attacks of 8 damage. Each turn, ask `Attack which wolf? grey or ash` and hit the wolf they name. For any other word, print `There's no wolf by that name.` At the end, describe both wolves.

                    If the player types `ash`, `grey` and `ash`:

                    ```text
                    Attack which wolf? grey or ash
                    You catch Ash asleep: 16 damage! The pack wakes.
                    Attack which wolf? grey or ash
                    Grey takes 8 damage.
                    Attack which wolf? grey or ash
                    Ash takes 8 damage.
                    Ash falls.
                    Grey: 12 health
                    Ash: 0 health
                    ```
                    """,
                Input = ["ash", "grey", "ash"],
                ExpectedOutput = "Attack which wolf? grey or ash\nYou catch Ash asleep: 16 damage! The pack wakes.\nAttack which wolf? grey or ash\nGrey takes 8 damage.\nAttack which wolf? grey or ash\nAsh takes 8 damage.\nAsh falls.\nGrey: 12 health\nAsh: 0 health",
                MustContain = ["private static bool _packAwake"],
                MustNotContain = ["16 damage"],
                Hint = "In TakeHit, if the pack is asleep, double the damage and wake it; either way, print the right line, then take the damage off with Math.Max(_health - damage, 0). A for loop gives three turns.",
                Solution = """
                    var grey = new Wolf("Grey");
                    var ash = new Wolf("Ash");

                    for (int turn = 0; turn < 3; turn++)
                    {
                        Console.WriteLine("Attack which wolf? grey or ash");
                        string target = (Console.ReadLine() ?? "").Trim().ToLower();
                        if (target == "grey")
                        {
                            grey.TakeHit(8);
                        }
                        else if (target == "ash")
                        {
                            ash.TakeHit(8);
                        }
                        else
                        {
                            Console.WriteLine("There's no wolf by that name.");
                        }
                    }

                    grey.Describe();
                    ash.Describe();

                    class Wolf
                    {
                        private static bool _packAwake = false;
                        private readonly string _name;
                        private int _health = 20;

                        public Wolf(string name)
                        {
                            _name = name;
                        }

                        public void TakeHit(int damage)
                        {
                            if (_packAwake)
                            {
                                Console.WriteLine($"{_name} takes {damage} damage.");
                            }
                            else
                            {
                                damage *= 2;
                                _packAwake = true;
                                Console.WriteLine($"You catch {_name} asleep: {damage} damage! The pack wakes.");
                            }

                            _health = Math.Max(_health - damage, 0);
                            if (_health == 0)
                            {
                                Console.WriteLine($"{_name} falls.");
                            }
                        }

                        public void Describe()
                        {
                            Console.WriteLine($"{_name}: {_health} health");
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.6.1.d1",
                Prompt = """
                    Only Ayla is hit, but Bram's health drops too. There's no error: the program runs, and prints the wrong thing. Fix it so each hero has health of their own, and it prints:

                    ```text
                    Ayla: 70 health
                    Bram: 100 health
                    ```
                    """,
                BrokenCode = """
                    var ayla = new Hero("Ayla");
                    var bram = new Hero("Bram");
                    ayla.TakeDamage(30);
                    ayla.Show();
                    bram.Show();

                    class Hero
                    {
                        private static int _health = 100;
                        private readonly string _name;

                        public Hero(string name)
                        {
                            _name = name;
                        }

                        public void TakeDamage(int amount)
                        {
                            _health -= amount;
                        }

                        public void Show()
                        {
                            Console.WriteLine($"{_name}: {_health} health");
                        }
                    }
                    """,
                ExpectedOutput = "Ayla: 70 health\nBram: 100 health",
                Hint = "How many _health fields are there? There should be one for each hero.",
                Solution = """
                    var ayla = new Hero("Ayla");
                    var bram = new Hero("Bram");
                    ayla.TakeDamage(30);
                    ayla.Show();
                    bram.Show();

                    class Hero
                    {
                        private int _health = 100;
                        private readonly string _name;

                        public Hero(string name)
                        {
                            _name = name;
                        }

                        public void TakeDamage(int amount)
                        {
                            _health -= amount;
                        }

                        public void Show()
                        {
                            Console.WriteLine($"{_name}: {_health} health");
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.6.1.d2",
                Prompt = """
                    This program won't run. Sharpen reports **CS0176**, Member 'Wolf.CalmThePack()' cannot be accessed with an instance reference; qualify it with a type name instead. Fix it so it prints:

                    ```text
                    Grey howls!
                    The pack settles down.
                    Grey is asleep.
                    ```
                    """,
                BrokenCode = """
                    var grey = new Wolf("Grey");
                    grey.SpotIntruder();
                    grey.CalmThePack();
                    grey.Describe();

                    class Wolf
                    {
                        private static bool _packAlerted = false;
                        private readonly string _name;

                        public Wolf(string name)
                        {
                            _name = name;
                        }

                        public static void CalmThePack()
                        {
                            _packAlerted = false;
                            Console.WriteLine("The pack settles down.");
                        }

                        public void SpotIntruder()
                        {
                            _packAlerted = true;
                            Console.WriteLine($"{_name} howls!");
                        }

                        public void Describe()
                        {
                            string mood = _packAlerted ? "hunting you" : "asleep";
                            Console.WriteLine($"{_name} is {mood}.");
                        }
                    }
                    """,
                ExpectedOutput = "Grey howls!\nThe pack settles down.\nGrey is asleep.",
                Hint = "CalmThePack belongs to the class, not to Grey. Which name goes before the dot?",
                Solution = """
                    var grey = new Wolf("Grey");
                    grey.SpotIntruder();
                    Wolf.CalmThePack();
                    grey.Describe();

                    class Wolf
                    {
                        private static bool _packAlerted = false;
                        private readonly string _name;

                        public Wolf(string name)
                        {
                            _name = name;
                        }

                        public static void CalmThePack()
                        {
                            _packAlerted = false;
                            Console.WriteLine("The pack settles down.");
                        }

                        public void SpotIntruder()
                        {
                            _packAlerted = true;
                            Console.WriteLine($"{_name} howls!");
                        }

                        public void Describe()
                        {
                            string mood = _packAlerted ? "hunting you" : "asleep";
                            Console.WriteLine($"{_name} is {mood}.");
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a static field?",
                null,
                ["A field that belongs to the class, so every object shares the one value", "A field whose value can never change", "A field that each object gets its own copy of", "A field that only static classes can have"],
                0,
                "A static field is marked static and belongs to the class. However many objects there are, there's one of it, and they all see the same value. A field that never changes is readonly or const, which is a different idea."),
            new QuizQuestion(
                "A class has a static field and 5 objects have been made. How many copies of the field are there?",
                null,
                ["One", "Five", "Six: one for the class and one for each object", "None until a static method runs"],
                0,
                "There's exactly one, for the class, whether it has no objects, five or a thousand."),
            new QuizQuestion(
                "Which of these should be a static field in a Monster class?",
                null,
                ["The difficulty percentage every monster's damage is scaled by", "Each monster's health", "Each monster's name", "Each monster's damage"],
                0,
                "The difficulty belongs to the whole game, so it's shared. Health, name and damage are different for each monster, so they're instance fields."),
            new QuizQuestion(
                "Can a static method use a static field?",
                "public static void CalmThePack()\n{\n    _packAlerted = false;\n}",
                ["Yes: a static field needs no object, so any method in the class can use it by name", "No: CS0120, because static methods can't use fields", "Only if the field is public", "Only through an object, as in grey._packAlerted"],
                0,
                "A static method can't use instance fields, because it has no object. A static field isn't in any object, so it's fine."),
            new QuizQuestion(
                "What goes wrong if a Hero class has private static int _health = 100;?",
                null,
                ["Every hero shares one health, so hurting one hurts them all, and there's no error to warn you", "It won't compile: CS0120", "Each hero's health is set to 100 again on every hit", "Nothing: static only changes how fast it runs"],
                0,
                "The code is legal, so the compiler can't help. Health belongs to each hero, so it must be an instance field."),
        ],
        RecapCards =
        [
            new RecapCard("2.6.1.c1", "What is a static field?", "A field marked static. It belongs to the class, so there's only one, shared by every object."),
            new RecapCard("2.6.1.c2", "How many copies of a static field are there?", "Exactly one for the class, however many objects you make, even none."),
            new RecapCard("2.6.1.c3", "Which methods can use a static field by its name alone?", "Every method and constructor in its class, static or instance."),
            new RecapCard("2.6.1.c4", "What happens if a field like health is made static by mistake?", "Every object shares it: hurt one hero and they all lose health. It compiles, so only the output shows the bug."),
        ],
    };

    private static LessonContent CountingObjects() => new()
    {
        LessonId = "2.6.2",
        Concept = """
            How many goblins has the player faced? How many heroes has the guild signed up? Which number should the next quest get, so that no two quests ever share an ID? Each of these is a question about the whole class, so the answer lives in a static field. And the place to change it is the constructor (unit 2.4): every new runs one, so no object slips past uncounted.

            Think of the ticket roll at a fair. Each visitor tears off the next ticket, and the roll remembers where it's up to. Each ticket belongs to its visitor; the roll is shared by everyone.

            **Counting every goblin:**

            ```
            var grub = new Goblin("Grub");
            var snag = new Goblin("Snag");
            var nix = new Goblin("Nix");
            Console.WriteLine($"{grub.Name}, {snag.Name} and {nix.Name} leap out.");
            Console.WriteLine($"Goblins so far: {Goblin.Count}");

            class Goblin
            {
                public static int Count { get; private set; } = 0;

                public string Name { get; }

                public Goblin(string name)
                {
                    Name = name;
                    Count++;
                }
            }
            ```

            ```text
            Grub, Snag and Nix leap out.
            Goblins so far: 3
            ```

            **Piece by piece:**

            - `public static int Count { get; private set; } = 0;` is a static property: a property with static in front, so there's one for the whole class. It's the private set of lesson 2.3.4, so any code can read `Goblin.Count`, but only Goblin's own code can change it. C# keeps its value in a hidden static field.
            - The constructor runs once for every new, so `Count++` runs once for every goblin. After three goblins, Count is 3.
            - Name has no static: each goblin has its own.

            **Handing out IDs.** The same idea gives every object a number no other object has. Keep the next free number in a private static field. In the constructor, the new object takes that number as its own ID, and the shared number moves on by one:

            ```
            var cellar = new Quest("Clear the cellar");
            var ring = new Quest("Find the lost ring");
            Console.WriteLine($"{cellar.Id}: {cellar.Title}");
            Console.WriteLine($"{ring.Id}: {ring.Title}");

            class Quest
            {
                private static int _nextNumber = 1;

                public string Id { get; }
                public string Title { get; }

                public Quest(string title)
                {
                    Id = $"Q{_nextNumber:D3}";
                    Title = title;
                    _nextNumber++;
                }
            }
            ```

            ```text
            Q001: Clear the cellar
            Q002: Find the lost ring
            ```

            Two kinds of member work together here. `_nextNumber` is the class's one roll of tickets. Id is each quest's own ticket, a get-only property, so once it's set it can never change. `:D3` pads the number to three digits, as in lesson 1.11.9.

            **The rules:**

            1. Keep the count in a static member, so there's one for the class.
            2. Change it in the constructor, so every object is counted exactly once.
            3. Let other code read it but not change it: `public static int Count { get; private set; }`.
            4. For IDs, copy the shared next number into the object's own get-only property, then move the shared number on.

            **Common mistakes:**

            - Forgetting static. With `public int Count { get; private set; }`, every goblin has a count of its own, and each one has only counted itself: they all say 1. It compiles, so the output is the only clue.
            - Counting twice. When one constructor chains to another with `: this(...)` (lesson 2.4.4), both bodies run. If both say `Count++`, every object made through the chain counts as two. Count in the constructor the others chain to, and nowhere else.
            - Counting outside the constructor, in a method the code at the top must remember to call. Forget it once and the count is wrong. Nobody can make an object without running its constructor.
            - A public set. `public static int Count { get; set; }` lets any line of the program set the count to anything, so it stops meaning anything. Keep the set private. Setting it from outside the class is then **CS0272**, The property or indexer 'Goblin.Count' cannot be used in this context because the set accessor is inaccessible.
            """,
        UnderTheHood = """
            A static auto-property works like the auto-properties of lesson 2.3.3: C# writes its backing field for you. The only difference is that the backing field is static, so there's one for the class. `Count++` reads Count, adds 1, and sets it back through the private set.

            When new runs, the object's field starting values are set first, then its constructors run. With a chain, the constructor named in `: this(...)` runs first, then the body of the one you called. An object initializer's braces (lesson 2.4.5) run last of all. So `Count++` in the constructor counts every object, however it's made.

            A count, or a next number, lasts only as long as the program runs. Run it again and every goblin count starts from 0, and quest numbers from 1. A game that saves (Part 4 shows how) must save its next numbers too. Otherwise, after loading, it would hand out IDs that are already taken, and Emberfall's rule is that an ID is never used twice.

            There's no opposite of new for you to call. .NET frees an object's memory some time after nothing refers to it any more (unit 2.11 shows how), at a moment you don't choose. So to count only the goblins still standing, give the class a method, such as Defeat(), that takes one off the count.
            """,
        Examples =
        [
            new WorkedExample(
                "Counting goblins",
                """
                var grub = new Goblin("Grub");
                var snag = new Goblin("Snag");
                var nix = new Goblin("Nix");
                Console.WriteLine($"{grub.Name}, {snag.Name} and {nix.Name} leap out.");
                Console.WriteLine($"Goblins so far: {Goblin.Count}");

                class Goblin
                {
                    public static int Count { get; private set; } = 0;

                    public string Name { get; }

                    public Goblin(string name)
                    {
                        Name = name;
                        Count++;
                    }
                }
                """,
                """
                This prints `Grub, Snag and Nix leap out.` and then `Goblins so far: 3`.

                Count is a static property that starts at 0. Each `new Goblin(...)` runs the constructor, which sets that goblin's own Name and adds 1 to the class's one Count. The last line reads it through the class's name, `Goblin.Count`.

                **Try this:** print `Goblin.Count` at the very top, before any goblin is made. It's 0: the count exists before the first goblin does.
                """),
            new WorkedExample(
                "Every quest gets its own ID",
                """
                var cellar = new Quest("Clear the cellar");
                var ring = new Quest("Find the lost ring");
                var beacon = new Quest("Light the beacon");
                Console.WriteLine($"{cellar.Id}: {cellar.Title}");
                Console.WriteLine($"{ring.Id}: {ring.Title}");
                Console.WriteLine($"{beacon.Id}: {beacon.Title}");

                class Quest
                {
                    private static int _nextNumber = 1;

                    public string Id { get; }
                    public string Title { get; }

                    public Quest(string title)
                    {
                        Id = $"Q{_nextNumber:D3}";
                        Title = title;
                        _nextNumber++;
                    }
                }
                """,
                """
                This prints `Q001: Clear the cellar`, `Q002: Find the lost ring` and `Q003: Light the beacon`.

                The first quest's constructor finds `_nextNumber` at 1, so its Id is Q001, and then moves `_nextNumber` on to 2. The second finds 2, and so on. Each Id is a get-only property, so it's fixed for good, even though `_nextNumber` keeps going up.

                `_nextNumber` is private: nothing outside Quest can wind the numbers back and hand out Q001 twice.

                **Try this:** start `_nextNumber` at 12. The quests become Q012, Q013 and Q014.
                """),
            new WorkedExample(
                "Spawned, and still standing",
                """
                var grub = new Goblin("Grub");
                var snag = new Goblin("Snag");
                var nix = new Goblin("Nix");
                snag.Defeat();
                snag.Defeat();
                nix.Defeat();
                Console.WriteLine($"{grub.Name} turns and runs.");
                Console.WriteLine($"Spawned: {Goblin.Spawned}, still standing: {Goblin.Standing}");

                class Goblin
                {
                    public static int Spawned { get; private set; } = 0;
                    public static int Standing { get; private set; } = 0;

                    public string Name { get; }
                    public bool IsDefeated { get; private set; } = false;

                    public Goblin(string name)
                    {
                        Name = name;
                        Spawned++;
                        Standing++;
                    }

                    public void Defeat()
                    {
                        if (IsDefeated)
                        {
                            Console.WriteLine($"{Name} is already down.");
                            return;
                        }

                        IsDefeated = true;
                        Standing--;
                        Console.WriteLine($"{Name} falls.");
                    }
                }
                """,
                """
                This prints:

                ```text
                Snag falls.
                Snag is already down.
                Nix falls.
                Grub turns and runs.
                Spawned: 3, still standing: 1
                ```

                Two static counts, changed in two places. Spawned only goes up, in the constructor. Standing goes up in the constructor and down in Defeat.

                Defeat uses each goblin's own IsDefeated to keep the count honest: defeating Snag a second time is refused before it can take one off Standing again. Without that guard clause, the count would say 0 while Grub was still on his feet.

                **Try this:** remove the if and its block, and run it. Standing ends at 0, which is wrong.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var first = new Bat();
                var second = new Bat();
                var third = new Bat();
                Console.WriteLine(third.Count);

                class Bat
                {
                    public int Count { get; private set; } = 0;

                    public Bat()
                    {
                        Count++;
                    }
                }
                """,
                "What does this print?",
                ["1", "3", "0", "Error CS0120"],
                0,
                "Count has no static, so each bat has a count of its own, and each constructor only adds 1 to its own bat's. The third bat's count is 1. With static, it would be shared, and Bat.Count would be 3."),
            new PredictQuestion(
                """
                var bones = new Skeleton();
                var rattles = new Skeleton("Rattles");
                Console.WriteLine(Skeleton.Count);

                class Skeleton
                {
                    public static int Count { get; private set; } = 0;

                    public string Name { get; }

                    public Skeleton() : this("Bones")
                    {
                        Count++;
                    }

                    public Skeleton(string name)
                    {
                        Name = name;
                        Count++;
                    }
                }
                """,
                "What does this print?",
                ["3", "2", "4", "1"],
                0,
                "new Skeleton() chains to Skeleton(string), so both bodies run, and bones is counted twice. rattles runs only Skeleton(string), once. That's 3 for two skeletons: the count belongs in one constructor only."),
            new PredictQuestion(
                """
                var x = new Ticket();
                var y = new Ticket();
                var z = new Ticket();
                Console.WriteLine($"{x.Number} {y.Number} {z.Number}");

                class Ticket
                {
                    private static int _next = 100;

                    public int Number { get; }

                    public Ticket()
                    {
                        Number = _next;
                        _next++;
                    }
                }
                """,
                "What does this print?",
                ["100 101 102", "101 102 103", "102 102 102", "100 100 100"],
                0,
                "Each ticket copies the shared number into its own Number, then the shared number moves on. x gets 100, y 101 and z 102, and each keeps its own."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.6.2.e1",
                Tier = ExerciseTier.Core,
                Title = "Count the bats",
                Prompt = """
                    Write a class `Bat` with a static property `Count` that any code can read but only Bat can change, starting at 0. Its constructor takes a name, prints a line about the bat, and counts it. Make Flit, Squeak and Dusk, then print the count through the class's name:

                    ```text
                    Flit flutters out of the dark.
                    Squeak flutters out of the dark.
                    Dusk flutters out of the dark.
                    Bats in the cave: 3
                    ```
                    """,
                ExpectedOutput = "Flit flutters out of the dark.\nSqueak flutters out of the dark.\nDusk flutters out of the dark.\nBats in the cave: 3",
                MustContain = ["public static int Count { get; private set; }", "Bat.Count"],
                MustNotContain = ["Bats in the cave: 3"],
                Hint = "Copy the shape of the goblin example: the static property, and Count++ in the constructor. The constructor prints with the name it's given.",
                Solution = """
                    var flit = new Bat("Flit");
                    var squeak = new Bat("Squeak");
                    var dusk = new Bat("Dusk");
                    Console.WriteLine($"Bats in the cave: {Bat.Count}");

                    class Bat
                    {
                        public static int Count { get; private set; } = 0;

                        public Bat(string name)
                        {
                            Count++;
                            Console.WriteLine($"{name} flutters out of the dark.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.6.2.e2",
                Tier = ExerciseTier.Core,
                Title = "Every goblin says 1",
                Prompt = """
                    This count is wrong: each goblin has a Count of its own, so it only ever counts itself. Make Count one count for the whole class, and read it through the class's name instead of through nix. It should print:

                    ```text
                    Grub, Snag and Nix leap out.
                    Goblins so far: 3
                    ```
                    """,
                StarterCode = """
                    var grub = new Goblin("Grub");
                    var snag = new Goblin("Snag");
                    var nix = new Goblin("Nix");
                    Console.WriteLine($"{grub.Name}, {snag.Name} and {nix.Name} leap out.");
                    Console.WriteLine($"Goblins so far: {nix.Count}");

                    class Goblin
                    {
                        public int Count { get; private set; } = 0;

                        public string Name { get; }

                        public Goblin(string name)
                        {
                            Name = name;
                            Count++;
                        }
                    }
                    """,
                ExpectedOutput = "Grub, Snag and Nix leap out.\nGoblins so far: 3",
                MustContain = ["public static int Count", "Goblin.Count"],
                Hint = "Add static to the property. Then nix.Count is CS0176, because a static member is reached through the class's name.",
                Solution = """
                    var grub = new Goblin("Grub");
                    var snag = new Goblin("Snag");
                    var nix = new Goblin("Nix");
                    Console.WriteLine($"{grub.Name}, {snag.Name} and {nix.Name} leap out.");
                    Console.WriteLine($"Goblins so far: {Goblin.Count}");

                    class Goblin
                    {
                        public static int Count { get; private set; } = 0;

                        public string Name { get; }

                        public Goblin(string name)
                        {
                            Name = name;
                            Count++;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.6.2.e3",
                Tier = ExerciseTier.Core,
                Title = "Quest IDs",
                Prompt = """
                    Write a class `Quest` with a private static field `_nextNumber` that starts at 1, and get-only properties `Id` and `Title`. The constructor takes the title, gives the quest the next ID, written like `Q001`, and moves the number on. Make three quests and print them:

                    ```text
                    Q001: Clear the cellar
                    Q002: Find the lost ring
                    Q003: Light the beacon
                    ```
                    """,
                ExpectedOutput = "Q001: Clear the cellar\nQ002: Find the lost ring\nQ003: Light the beacon",
                MustContain = ["private static int _nextNumber", ":D3}"],
                MustNotContain = ["Q001", "Q002", "Q003"],
                Hint = "In the constructor: Id = $\"Q{_nextNumber:D3}\";, then the title, then _nextNumber++;.",
                Solution = """
                    var cellar = new Quest("Clear the cellar");
                    var ring = new Quest("Find the lost ring");
                    var beacon = new Quest("Light the beacon");
                    Console.WriteLine($"{cellar.Id}: {cellar.Title}");
                    Console.WriteLine($"{ring.Id}: {ring.Title}");
                    Console.WriteLine($"{beacon.Id}: {beacon.Title}");

                    class Quest
                    {
                        private static int _nextNumber = 1;

                        public string Id { get; }
                        public string Title { get; }

                        public Quest(string title)
                        {
                            Id = $"Q{_nextNumber:D3}";
                            Title = title;
                            _nextNumber++;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.6.2.e4",
                Tier = ExerciseTier.Core,
                Title = "From memory: the recruits",
                Prompt = """
                    Without looking back, write a class `Recruit` with a static `Count` that only Recruit can change. Its constructor counts the new recruit and welcomes them with their number. Sign up Wren, Cole and Ayla, then print the count through the class:

                    ```text
                    Welcome, Wren. You are recruit 1.
                    Welcome, Cole. You are recruit 2.
                    Welcome, Ayla. You are recruit 3.
                    Recruits signed up: 3
                    ```
                    """,
                ExpectedOutput = "Welcome, Wren. You are recruit 1.\nWelcome, Cole. You are recruit 2.\nWelcome, Ayla. You are recruit 3.\nRecruits signed up: 3",
                MustContain = ["static int Count { get; private set; }", "Recruit.Count"],
                MustNotContain = ["recruit 1", "signed up: 3"],
                Hint = "Count first, then welcome: after Count++, Count is this recruit's number.",
                Solution = """
                    var wren = new Recruit("Wren");
                    var cole = new Recruit("Cole");
                    var ayla = new Recruit("Ayla");
                    Console.WriteLine($"Recruits signed up: {Recruit.Count}");

                    class Recruit
                    {
                        public static int Count { get; private set; } = 0;

                        public Recruit(string name)
                        {
                            Count++;
                            Console.WriteLine($"Welcome, {name}. You are recruit {Count}.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.6.2.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Each class counts its own",
                Prompt = """
                    Write two classes, `Wolf` and `Bear`. Each has a get-only `Name`, set by its constructor, and a static `Count` of its own that its constructor adds to. Make three wolves, Grey, Ash and Fang, and one bear, Bruin:

                    ```text
                    Grey, Ash and Fang circle you. Bruin watches from the trees.
                    Wolves: 3, bears: 1
                    ```

                    A static member belongs to the class it's declared in, so Wolf.Count and Bear.Count are two different counts.
                    """,
                ExpectedOutput = "Grey, Ash and Fang circle you. Bruin watches from the trees.\nWolves: 3, bears: 1",
                MustContain = ["Wolf.Count", "Bear.Count"],
                MustNotContain = ["Wolves: 3", "bears: 1"],
                Hint = "Both classes have the same shape: a static Count with a private set, a Name, and a constructor that sets the name and adds 1.",
                Solution = """
                    var grey = new Wolf("Grey");
                    var ash = new Wolf("Ash");
                    var fang = new Wolf("Fang");
                    var bruin = new Bear("Bruin");
                    Console.WriteLine($"{grey.Name}, {ash.Name} and {fang.Name} circle you. {bruin.Name} watches from the trees.");
                    Console.WriteLine($"Wolves: {Wolf.Count}, bears: {Bear.Count}");

                    class Wolf
                    {
                        public static int Count { get; private set; } = 0;

                        public string Name { get; }

                        public Wolf(string name)
                        {
                            Name = name;
                            Count++;
                        }
                    }

                    class Bear
                    {
                        public static int Count { get; private set; } = 0;

                        public string Name { get; }

                        public Bear(string name)
                        {
                            Name = name;
                            Count++;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.6.2.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Rats in the cellar",
                Prompt = """
                    Write a class `Rat` with two static counts, `Spawned` and `Left`, that only Rat can change, a get-only `Name`, and a method `Squash()`. The constructor adds 1 to both counts. Squash takes 1 off Left, but only the first time: squashing a rat that's already squashed prints `{name} is already flat.` instead.

                    Make Nibbles, Twitch and Scab. Squash Twitch, Twitch again, then Scab. Then:

                    ```text
                    Twitch is squashed.
                    Twitch is already flat.
                    Scab is squashed.
                    Nibbles escapes into the wall.
                    Rats spawned: 3. Rats left: 1
                    ```
                    """,
                ExpectedOutput = "Twitch is squashed.\nTwitch is already flat.\nScab is squashed.\nNibbles escapes into the wall.\nRats spawned: 3. Rats left: 1",
                MustContain = ["public static int Left { get; private set; }", "Rat.Spawned", "Rat.Left"],
                MustNotContain = ["Rats left: 1"],
                Hint = "Each rat needs its own bool, such as IsSquashed, so Squash can refuse a second time before it takes anything off Left.",
                Solution = """
                    var nibbles = new Rat("Nibbles");
                    var twitch = new Rat("Twitch");
                    var scab = new Rat("Scab");
                    twitch.Squash();
                    twitch.Squash();
                    scab.Squash();
                    Console.WriteLine($"{nibbles.Name} escapes into the wall.");
                    Console.WriteLine($"Rats spawned: {Rat.Spawned}. Rats left: {Rat.Left}");

                    class Rat
                    {
                        public static int Spawned { get; private set; } = 0;
                        public static int Left { get; private set; } = 0;

                        public string Name { get; }
                        public bool IsSquashed { get; private set; } = false;

                        public Rat(string name)
                        {
                            Name = name;
                            Spawned++;
                            Left++;
                        }

                        public void Squash()
                        {
                            if (IsSquashed)
                            {
                                Console.WriteLine($"{Name} is already flat.");
                                return;
                            }

                            IsSquashed = true;
                            Left--;
                            Console.WriteLine($"{Name} is squashed.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.6.2.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Count in the constructor",
                Prompt = """
                    This program counts its heroes at the top, after each new, and it has already forgotten one. Anyone can change Made, too. Move the counting into the constructor, make Made a static property that only Hero can change, and delete the lines at the top that add to it. It should print:

                    ```text
                    Ayla, Bram and Cole set out.
                    Heroes made: 3
                    ```
                    """,
                StarterCode = """
                    var ayla = new Hero("Ayla");
                    Hero.Made++;
                    var bram = new Hero("Bram");
                    Hero.Made++;
                    var cole = new Hero("Cole");
                    Console.WriteLine($"{ayla.Name}, {bram.Name} and {cole.Name} set out.");
                    Console.WriteLine($"Heroes made: {Hero.Made}");

                    class Hero
                    {
                        public static int Made = 0;

                        public string Name { get; }

                        public Hero(string name)
                        {
                            Name = name;
                        }
                    }
                    """,
                ExpectedOutput = "Ayla, Bram and Cole set out.\nHeroes made: 3",
                MustContain = ["public static int Made { get; private set; }"],
                MustNotContain = ["Hero.Made++"],
                Hint = "Made++ belongs in the constructor, which every new runs. Then turn the field into a property: public static int Made { get; private set; } = 0;.",
                Solution = """
                    var ayla = new Hero("Ayla");
                    var bram = new Hero("Bram");
                    var cole = new Hero("Cole");
                    Console.WriteLine($"{ayla.Name}, {bram.Name} and {cole.Name} set out.");
                    Console.WriteLine($"Heroes made: {Hero.Made}");

                    class Hero
                    {
                        public static int Made { get; private set; } = 0;

                        public string Name { get; }

                        public Hero(string name)
                        {
                            Name = name;
                            Made++;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.6.2.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The guild register",
                Prompt = """
                    Write the guild's register. Ask `Name? (done to finish)` again and again. For each name, sign up a `Recruit`, who gets the next guild number, written like `R001`, and print it. A blank name gets `A recruit needs a name.` and no recruit is made. When the player types `done`, print how many signed up.

                    `Recruit` has a static `Count` that only it can change, and get-only `Id` and `Name`. Its constructor counts the recruit, and makes its Id from the count.

                    If the player types `Wren`, a blank line, `Cole` and `done`:

                    ```text
                    Name? (done to finish)
                    Wren is recruit R001.
                    Name? (done to finish)
                    A recruit needs a name.
                    Name? (done to finish)
                    Cole is recruit R002.
                    Name? (done to finish)
                    Recruits signed up: 2
                    ```
                    """,
                Input = ["Wren", "", "Cole", "done"],
                ExpectedOutput = "Name? (done to finish)\nWren is recruit R001.\nName? (done to finish)\nA recruit needs a name.\nName? (done to finish)\nCole is recruit R002.\nName? (done to finish)\nRecruits signed up: 2",
                MustContain = ["static int Count { get; private set; }", "Recruit.Count"],
                MustNotContain = ["R001", "R002", "signed up: 2"],
                Hint = "A while (true) loop: read and trim the name, break on done, continue after the message for a blank one, otherwise make the recruit and print its Id. Read with ?? \"done\" so the loop ends when the input does.",
                Solution = """
                    while (true)
                    {
                        Console.WriteLine("Name? (done to finish)");
                        string name = (Console.ReadLine() ?? "done").Trim();
                        if (name == "done")
                        {
                            break;
                        }

                        if (name == "")
                        {
                            Console.WriteLine("A recruit needs a name.");
                            continue;
                        }

                        var recruit = new Recruit(name);
                        Console.WriteLine($"{recruit.Name} is recruit {recruit.Id}.");
                    }

                    Console.WriteLine($"Recruits signed up: {Recruit.Count}");

                    class Recruit
                    {
                        public static int Count { get; private set; } = 0;

                        public string Id { get; }
                        public string Name { get; }

                        public Recruit(string name)
                        {
                            Count++;
                            Id = $"R{Count:D3}";
                            Name = name;
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.6.2.d1",
                Prompt = """
                    Two skeletons rise, but the count says 3. Bones is made with the constructor that chains, and both constructors count him. Fix it so each skeleton is counted once, and it prints:

                    ```text
                    Bones and Rattles rise.
                    Skeletons: 2
                    ```
                    """,
                BrokenCode = """
                    var bones = new Skeleton();
                    var rattles = new Skeleton("Rattles");
                    Console.WriteLine($"{bones.Name} and {rattles.Name} rise.");
                    Console.WriteLine($"Skeletons: {Skeleton.Count}");

                    class Skeleton
                    {
                        public static int Count { get; private set; } = 0;

                        public string Name { get; }

                        public Skeleton() : this("Bones")
                        {
                            Count++;
                        }

                        public Skeleton(string name)
                        {
                            Name = name;
                            Count++;
                        }
                    }
                    """,
                ExpectedOutput = "Bones and Rattles rise.\nSkeletons: 2",
                Hint = "Every skeleton passes through Skeleton(string name), whichever constructor made it. Keep the Count++ there.",
                Solution = """
                    var bones = new Skeleton();
                    var rattles = new Skeleton("Rattles");
                    Console.WriteLine($"{bones.Name} and {rattles.Name} rise.");
                    Console.WriteLine($"Skeletons: {Skeleton.Count}");

                    class Skeleton
                    {
                        public static int Count { get; private set; } = 0;

                        public string Name { get; }

                        public Skeleton() : this("Bones")
                        {
                        }

                        public Skeleton(string name)
                        {
                            Name = name;
                            Count++;
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.6.2.d2",
                Prompt = """
                    This program won't run. Sharpen reports **CS0272**, The property or indexer 'Goblin.Count' cannot be used in this context because the set accessor is inaccessible. The constructor already counts every goblin, so the top of the program doesn't need to. Fix it so it prints:

                    ```text
                    Grub leaps out.
                    Snag leaps out.
                    Goblins so far: 2
                    ```
                    """,
                BrokenCode = """
                    var grub = new Goblin("Grub");
                    Goblin.Count++;
                    var snag = new Goblin("Snag");
                    Goblin.Count++;
                    Console.WriteLine($"Goblins so far: {Goblin.Count}");

                    class Goblin
                    {
                        public static int Count { get; private set; } = 0;

                        public Goblin(string name)
                        {
                            Count++;
                            Console.WriteLine($"{name} leaps out.");
                        }
                    }
                    """,
                ExpectedOutput = "Grub leaps out.\nSnag leaps out.\nGoblins so far: 2",
                Hint = "Count's set is private, so only Goblin's own code can change it, and its constructor already does. Which lines are counting a second time?",
                Solution = """
                    var grub = new Goblin("Grub");
                    var snag = new Goblin("Snag");
                    Console.WriteLine($"Goblins so far: {Goblin.Count}");

                    class Goblin
                    {
                        public static int Count { get; private set; } = 0;

                        public Goblin(string name)
                        {
                            Count++;
                            Console.WriteLine($"{name} leaps out.");
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Where should a class count the objects it makes?",
                null,
                ["In its constructor, which runs once for every new", "In a method the code at the top calls after each new", "In the code at the top, with a counter variable", "In each property's set"],
                0,
                "Nobody can make an object without running its constructor, so a count kept there can't miss one or be forgotten."),
            new QuizQuestion(
                "Why write the count as public static int Count { get; private set; }?",
                null,
                ["So any code can read the count, but only the class can change it", "So each object has its own count", "So the count can't change at all", "So the count starts at 1"],
                0,
                "static makes one count for the class. The private set keeps it honest: only the class's own code, its constructor, can change it."),
            new QuizQuestion(
                "One constructor chains to another with : this(...). Which should do Count++?",
                null,
                ["Only the one the others chain to", "Both of them", "Only the one that chains", "Neither: chained constructors can't count"],
                0,
                "Both bodies run when you go through the chain, so counting in both counts that object twice. Every object passes through the one at the end of the chain."),
            new QuizQuestion(
                "How does each quest get an ID no other quest has?",
                "Id = $\"Q{_nextNumber:D3}\";\n_nextNumber++;",
                ["Its constructor copies the shared next number into its own Id, then moves the shared number on", "Each quest has its own _nextNumber, which starts at 1", "C# gives every object a unique Id property", "The code at the top passes each quest its number"],
                0,
                "_nextNumber is static, shared by every quest. Id is each quest's own, fixed when it's made."),
            new QuizQuestion(
                "Wolf and Bear each declare public static int Count. How many counts are there?",
                null,
                ["Two: each class has its own static members", "One, shared by both classes", "One for every object", "None: two classes can't use the same name"],
                0,
                "A static member belongs to the class that declares it. Wolf.Count and Bear.Count are separate."),
        ],
        RecapCards =
        [
            new RecapCard("2.6.2.c1", "How do you count every object a class makes?", "A static property, public static int Count { get; private set; }, with Count++ in the constructor."),
            new RecapCard("2.6.2.c2", "How do you give each object its own ID?", "Keep the next number in a private static field. The constructor copies it into the object's get-only Id, then adds 1 to the field."),
            new RecapCard("2.6.2.c3", "Why must only one of two chained constructors count?", "Going through the chain runs both bodies, so counting in both counts that object twice."),
            new RecapCard("2.6.2.c4", "What happens to a static count when the program is run again?", "It starts again from its starting value. A game that saves must save its next numbers too."),
        ],
    };

    private static LessonContent ConstAndStaticReadonly() => new()
    {
        LessonId = "2.6.3",
        Concept = """
            Every game has values that never change while it runs: the level cap of 60, 1 gold for a night at the inn, 165 XP to reach level 2. Lesson 1.10.9 named values like these with const, among the statements at the top. Now they can live in the class they belong to, so every part of the program reads the same rule from the same place. C# gives you two ways to do it, and this lesson is about choosing between them.

            **const in a class.** A constant can be a member of a class, written as in lesson 1.10.9 with an access modifier in front: `public const int MaxLevel = 60;`. A const member is always static, without the word: it belongs to the class, so you use it through the class's name, `Rules.MaxLevel`.

            **static readonly.** A const must be a value C# knows before the program runs. A **static readonly** field is a static field marked readonly, like the readonly fields of lesson 2.2.4. It gets its value once, when the class is first used, and nothing can change it after that. Its value can be anything: a TimeSpan, an array, the answer from a method.

            Think of a milestone and an inn sign. The distance carved into a milestone was decided when the stone was cut, long before anyone walked past: that's a const. The year painted over an inn's door went up on the day it opened. Nobody could paint it in advance, but once it's up, it stays: that's static readonly.

            **Both, in a class of rules:**

            ```
            Console.WriteLine($"The level cap is {Rules.MaxLevel}.");
            Console.WriteLine($"A night at the inn: {Rules.InnNightGold} gold, {Rules.InnRest.TotalHours} hours");

            static class Rules
            {
                public const int MaxLevel = 60;
                public const int InnNightGold = 1;
                public static readonly TimeSpan InnRest = TimeSpan.FromHours(8);
            }
            ```

            ```text
            The level cap is 60.
            A night at the inn: 1 gold, 8 hours
            ```

            **Piece by piece:**

            - `public const int MaxLevel = 60;` is a const member. It's static already, so the top of the file reads it as `Rules.MaxLevel`.
            - `public static readonly TimeSpan InnRest = TimeSpan.FromHours(8);` can't be a const, for two reasons: a TimeSpan isn't one of the types a const can be, and `TimeSpan.FromHours(8)` is a method call, which only gives its answer while the program runs. So it's static readonly: set once, then fixed.
            - Rules is a static class (lesson 1.13.1), because it only holds rules and nobody needs a Rules object. An ordinary class can have consts and static readonly fields too.
            - Public consts and static readonly fields are named in PascalCase, like MaxLevel.

            **How to choose:**

            - const for a number, bool, char, string or enum value written in the code, that is part of the rules for good: the level cap, minutes in an hour.
            - static readonly for anything else that is set once and never changes: other types, such as TimeSpan, arrays and your own classes, and values worked out as the program runs.

            Only a const can go where C# needs to know a value before the program runs, such as an optional parameter's default (lesson 1.7.10): `int hours = FullRestHours` works when FullRestHours is a const.

            **readonly guards the field, not what's in it.** As lesson 2.2.4 showed, a readonly array field always refers to the same array, but the array's elements can still be changed by any code that can reach it. So keep a static readonly table private, and give other code a method that reads it:

            ```
            static class Levels
            {
                private static readonly int[] _xpToReach = [0, 0, 165, 181, 199, 218];

                public static int XpToReach(int level) => _xpToReach[level];
            }
            ```

            **The rules:**

            1. A simple value written in the code that never changes: `public const int MaxLevel = 60;`. It's already static.
            2. Anything else that's set once and never changes: `static readonly`, given its value where it's declared.
            3. Use both through the class's name: `Rules.MaxLevel`, `Rules.InnRest`.
            4. Keep static readonly arrays private, and share what's in them through methods.

            **Common mistakes:**

            - `public static const int MaxLevel = 60;`: **CS0504**, The constant 'Rules.MaxLevel' cannot be marked static. A const is static already.
            - A const of a type that can't be constant: `public const TimeSpan InnRest = ...;` is **CS0283**, The type 'TimeSpan' cannot be declared const. Make it static readonly.
            - A const made from a method's answer: `public const int Cap = Math.Max(50, 60);` is **CS0133**, as in lesson 1.10.9.
            - Changing a static readonly field in a method: **CS0198**, A static readonly field cannot be assigned to (except in a static constructor or a variable initializer). If it really changes, it isn't readonly. (Static constructors are next lesson's subject.)
            - A static readonly field as an optional parameter's default: **CS1736**, Default parameter value for 'hours' must be a compile-time constant. Make it a const.
            """,
        UnderTheHood = """
            Lesson 1.10.9 said a constant isn't a box: wherever its name is used, the compiler writes in the value itself. That's still true in a class. `Rules.MaxLevel - 58` turns into `60 - 58`, and the compiler works that out too, so the program just has a 2 in it. No field exists while the program runs, which is why a const must be known in advance, and why it's static without saying so: there's nothing for an object to have a copy of.

            A static readonly field is a real static field, like those in lesson 2.6.1, kept once for the class. It gets its value when the class is first used, and the compiler refuses any line that would change it later. In the IL, it's marked initonly, like the readonly fields of lesson 2.2.4.

            The difference matters most between programs. A library is ready-made code that many programs use, like .NET's own. When your program is built, the library's public consts are copied into it. If the library's next version changes a const, your program keeps the old value until it's built again, and nothing warns you. A static readonly field is read from the library while the program runs, so it's always up to date. That's why library writers keep public consts for values that are true for ever, such as Math.PI, and use static readonly for anything that might change. In one program like yours, everything is built together, so this can't go wrong.

            Speed is no reason to choose. Reading a static readonly number costs a tiny moment that a const doesn't, far too little to notice. Choose by meaning.
            """,
        Examples =
        [
            new WorkedExample(
                "Rules in one place",
                """
                Console.WriteLine($"The level cap is {Rules.MaxLevel}.");
                Console.WriteLine($"Levels to go from 58: {Rules.MaxLevel - 58}");
                Console.WriteLine($"A night at the inn: {Rules.InnNightGold} gold, {Rules.InnRest.TotalHours} hours");

                static class Rules
                {
                    public const int MaxLevel = 60;
                    public const int InnNightGold = 1;
                    public static readonly TimeSpan InnRest = TimeSpan.FromHours(8);
                }
                """,
                """
                This prints `The level cap is 60.`, `Levels to go from 58: 2` and `A night at the inn: 1 gold, 8 hours`.

                MaxLevel and InnNightGold are consts: whole numbers written in the code, true for the whole game. InnRest is a TimeSpan (lesson 1.17.3), made by a method, so it's static readonly. All three are used through the class's name, and none of them can be changed.

                **Try this:** add the line `Rules.MaxLevel = 70;` at the top. It's CS0131, as in lesson 1.10.9: a const can't be assigned.
                """),
            new WorkedExample(
                "A table that can't be a const",
                """
                for (int level = 2; level <= 5; level++)
                {
                    Console.WriteLine($"Level {level} needs {Levels.XpToReach(level)} XP.");
                }

                static class Levels
                {
                    private static readonly int[] _xpToReach = [0, 0, 165, 181, 199, 218];

                    public static int XpToReach(int level) => _xpToReach[level];
                }
                """,
                """
                This prints:

                ```text
                Level 2 needs 165 XP.
                Level 3 needs 181 XP.
                Level 4 needs 199 XP.
                Level 5 needs 218 XP.
                ```

                An array can't be a const, so the table is static readonly: one table for the class, made once. Each level's number sits at that level's index, so the first two are 0: nobody needs XP to reach level 0 or level 1.

                The table is private. Other code can only read it through XpToReach, so nothing outside Levels can change an element by mistake.

                **Try this:** add 239 to the end of the table for level 6, and run the loop up to 6.
                """),
            new WorkedExample(
                "Constants in a class with objects",
                """
                var ayla = new Hero("Ayla");
                Console.WriteLine($"{ayla.Name} sets out with {ayla.Gold} gold.");
                ayla.Rest();
                ayla.Rest(4);
                Console.WriteLine($"Every hero starts with {Hero.StartingGold} gold.");

                class Hero
                {
                    public const int StartingGold = 10;
                    public const int FullRestHours = 8;

                    public string Name { get; }
                    public int Gold { get; private set; } = StartingGold;

                    public Hero(string name)
                    {
                        Name = name;
                    }

                    public void Rest(int hours = FullRestHours)
                    {
                        Console.WriteLine($"{Name} rests for {hours} hours.");
                    }
                }
                """,
                """
                This prints:

                ```text
                Ayla sets out with 10 gold.
                Ayla rests for 8 hours.
                Ayla rests for 4 hours.
                Every hero starts with 10 gold.
                ```

                Inside Hero, the consts are used by their names alone: as Gold's starting value, and as Rest's default. Outside, the last line uses `Hero.StartingGold`. Rest's default has to be a const, because C# needs to know it before the program runs.

                **Try this:** change FullRestHours to `public static readonly int FullRestHours = 8;`. Rest's line is now CS1736.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Console.WriteLine(Rules.MaxLevel);

                static class Rules
                {
                    public static const int MaxLevel = 60;
                }
                """,
                "What happens when you run this?",
                ["Error CS0504: a const can't be marked static, because it's static already", "It prints 60", "Error CS0283: int can't be a const", "It prints 0"],
                0,
                "Every const belongs to the class, so static is already part of what const means. Delete static and it prints 60."),
            new PredictQuestion(
                """
                Shop.Prices[0] = 99;
                Console.WriteLine(Shop.Prices[0]);

                static class Shop
                {
                    public static readonly int[] Prices = [5, 12, 30];
                }
                """,
                "What happens when you run this?",
                ["It prints 99", "It prints 5", "Error CS0198: the field is readonly", "Error CS0131"],
                0,
                "readonly stops Prices being given a different array, but this changes an element of the same array, which readonly allows. That's why tables like this should be private."),
            new PredictQuestion(
                """
                Rules.RaiseCap();
                Console.WriteLine(Rules.MaxLevel);

                static class Rules
                {
                    public static readonly int MaxLevel = 60;

                    public static void RaiseCap()
                    {
                        MaxLevel = 70;
                    }
                }
                """,
                "What happens when you run this?",
                ["Error CS0198: a static readonly field can't be assigned in a method", "It prints 70", "It prints 60", "Error CS0504"],
                0,
                "A static readonly field gets its value once, where it's declared, and after that nothing can assign to it. The compiler refuses the line in RaiseCap."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.6.3.e1",
                Tier = ExerciseTier.Core,
                Title = "The level cap",
                Prompt = """
                    Write a static class `Rules` with a public const `MaxLevel` of 60. Keep the hero's level in a variable at the top, 57, and use the const to print how many levels are left:

                    ```text
                    Ayla is level 57.
                    Levels to the cap: 3
                    ```
                    """,
                ExpectedOutput = "Ayla is level 57.\nLevels to the cap: 3",
                MustContain = ["public const int MaxLevel = 60;", "Rules.MaxLevel"],
                MustNotContain = ["cap: 3"],
                Hint = "The const goes inside the class: public const int MaxLevel = 60;. At the top, work out Rules.MaxLevel - level inside the braces of a $ string.",
                Solution = """
                    int level = 57;
                    Console.WriteLine($"Ayla is level {level}.");
                    Console.WriteLine($"Levels to the cap: {Rules.MaxLevel - level}");

                    static class Rules
                    {
                        public const int MaxLevel = 60;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.6.3.e2",
                Tier = ExerciseTier.Core,
                Title = "Not a const",
                Prompt = """
                    This program won't run. Sharpen reports **CS0283**, The type 'TimeSpan' cannot be declared const. Keep NightRest a value that's set once and never changes, but in a way a TimeSpan can be. It should print:

                    ```text
                    A night's rest takes 8 hours.
                    ```
                    """,
                StarterCode = """
                    Console.WriteLine($"A night's rest takes {Inn.NightRest.TotalHours} hours.");

                    static class Inn
                    {
                        public const TimeSpan NightRest = TimeSpan.FromHours(8);
                    }
                    """,
                ExpectedOutput = "A night's rest takes 8 hours.",
                MustContain = ["public static readonly TimeSpan NightRest"],
                Hint = "A const can only be a simple value written in the code. Swap const for the two words that mean \"one for the class, set once\".",
                Solution = """
                    Console.WriteLine($"A night's rest takes {Inn.NightRest.TotalHours} hours.");

                    static class Inn
                    {
                        public static readonly TimeSpan NightRest = TimeSpan.FromHours(8);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.6.3.e3",
                Tier = ExerciseTier.Core,
                Title = "Name the prices",
                Prompt = """
                    The 1 and the 2 in Bill are magic numbers (lesson 1.19.4): nothing says what they mean. Give them names as public consts in Inn, `NightGold` (1) and `MealGold` (2), and use them in Bill. Then print the price list above the bill, using the consts:

                    ```text
                    A night: 1 gold. A meal: 2 gold.
                    Bill: 11 gold
                    ```
                    """,
                StarterCode = """
                    int nights = 3;
                    int meals = 4;
                    Console.WriteLine($"Bill: {Inn.Bill(nights, meals)} gold");

                    static class Inn
                    {
                        public static int Bill(int nights, int meals) => nights * 1 + meals * 2;
                    }
                    """,
                ExpectedOutput = "A night: 1 gold. A meal: 2 gold.\nBill: 11 gold",
                MustContain = ["public const int NightGold = 1;", "public const int MealGold = 2;", "Inn.NightGold", "Inn.MealGold"],
                MustNotContain = ["* 1", "* 2"],
                Hint = "Inside Inn, Bill can use the consts by name: nights * NightGold. At the top, they're Inn.NightGold and Inn.MealGold.",
                Solution = """
                    int nights = 3;
                    int meals = 4;
                    Console.WriteLine($"A night: {Inn.NightGold} gold. A meal: {Inn.MealGold} gold.");
                    Console.WriteLine($"Bill: {Inn.Bill(nights, meals)} gold");

                    static class Inn
                    {
                        public const int NightGold = 1;
                        public const int MealGold = 2;

                        public static int Bill(int nights, int meals) => nights * NightGold + meals * MealGold;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.6.3.e4",
                Tier = ExerciseTier.Core,
                Title = "From memory: const or static readonly",
                Prompt = """
                    Without looking back, write a static class `Rules` with:

                    - a public const `MaxLevel` of 60;
                    - a static method `MaxHealth(int level, int vigour)` that hands back 50 + level × 14 + vigour × 10;
                    - a public static readonly int `HealthAtCap`, set to `MaxHealth(MaxLevel, 10)`. It can't be a const, because it's a method's answer.

                    Print:

                    ```text
                    Level cap: 60
                    Health at the cap with Vigour 10: 990
                    ```
                    """,
                ExpectedOutput = "Level cap: 60\nHealth at the cap with Vigour 10: 990",
                MustContain = ["public const int MaxLevel = 60;", "public static readonly int HealthAtCap", "MaxHealth(MaxLevel, 10)"],
                MustNotContain = ["990"],
                Hint = "A static readonly field's starting value can call a static method of the same class: public static readonly int HealthAtCap = MaxHealth(MaxLevel, 10);.",
                Solution = """
                    Console.WriteLine($"Level cap: {Rules.MaxLevel}");
                    Console.WriteLine($"Health at the cap with Vigour 10: {Rules.HealthAtCap}");

                    static class Rules
                    {
                        public const int MaxLevel = 60;
                        public static readonly int HealthAtCap = MaxHealth(MaxLevel, 10);

                        public static int MaxHealth(int level, int vigour) => 50 + level * 14 + vigour * 10;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.6.3.e5",
                Tier = ExerciseTier.Stretch,
                Title = "A price list nobody can change",
                Prompt = """
                    Write a static class `Shop` with two private static readonly arrays, `_items` (`rope`, `torch`, `lantern`) and `_prices` (3, 1 and 12), and a static method `PriceOf(string item)` that hands back the item's price, or 0 if the shop doesn't sell it. Look up a rope, a lantern and some bread:

                    ```text
                    rope: 3 gold
                    lantern: 12 gold
                    bread: not sold here
                    ```
                    """,
                ExpectedOutput = "rope: 3 gold\nlantern: 12 gold\nbread: not sold here",
                MustContain = ["private static readonly string[] _items", "private static readonly int[] _prices", "Shop.PriceOf("],
                MustNotContain = ["3 gold", "12 gold"],
                Hint = "Array.IndexOf(_items, item) finds the item's index, or -1 if it isn't there. The same index finds its price in _prices.",
                Solution = """
                    string[] wanted = ["rope", "lantern", "bread"];
                    foreach (string item in wanted)
                    {
                        int price = Shop.PriceOf(item);
                        Console.WriteLine(price > 0 ? $"{item}: {price} gold" : $"{item}: not sold here");
                    }

                    static class Shop
                    {
                        private static readonly string[] _items = ["rope", "torch", "lantern"];
                        private static readonly int[] _prices = [3, 1, 12];

                        public static int PriceOf(string item)
                        {
                            int index = Array.IndexOf(_items, item);
                            return index < 0 ? 0 : _prices[index];
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.6.3.e6",
                Tier = ExerciseTier.Stretch,
                Title = "The cap in the class",
                Prompt = """
                    Write a class `Hero` with a public const `MaxLevel` of 60, a get-only `Name`, and a `Level` that only Hero can change. The constructor takes a name and a level, and clamps the level from 1 to MaxLevel with Math.Clamp. `LevelUp()` adds a level, unless the hero is already at the cap.

                    Make Ayla at level 59 and level her up twice. Then make Bram at level 75:

                    ```text
                    Ayla reaches level 60!
                    Ayla is already at level 60, the cap.
                    Bram starts at level 60.
                    ```
                    """,
                ExpectedOutput = "Ayla reaches level 60!\nAyla is already at level 60, the cap.\nBram starts at level 60.",
                MustContain = ["public const int MaxLevel = 60;", "Math.Clamp(level, 1, MaxLevel)"],
                MustNotContain = ["level 60"],
                Hint = "Inside Hero, MaxLevel needs no class name in front. LevelUp checks Level == MaxLevel first, and returns after saying so.",
                Solution = """
                    var ayla = new Hero("Ayla", 59);
                    ayla.LevelUp();
                    ayla.LevelUp();
                    var bram = new Hero("Bram", 75);
                    Console.WriteLine($"{bram.Name} starts at level {bram.Level}.");

                    class Hero
                    {
                        public const int MaxLevel = 60;

                        public string Name { get; }
                        public int Level { get; private set; }

                        public Hero(string name, int level)
                        {
                            Name = name;
                            Level = Math.Clamp(level, 1, MaxLevel);
                        }

                        public void LevelUp()
                        {
                            if (Level == MaxLevel)
                            {
                                Console.WriteLine($"{Name} is already at level {MaxLevel}, the cap.");
                                return;
                            }

                            Level++;
                            Console.WriteLine($"{Name} reaches level {Level}!");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.6.3.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The seasons",
                Prompt = """
                    Emberfall's year has four seasons of 30 days: spring, summer, autumn and winter, then spring again. Write a static class `Calendar` with a public const `DaysPerSeason` (30), a private static readonly array `_seasons`, and a static method `SeasonOn(int day)`, where day 1 is the first day of spring. Print the season for days 1, 31, 95 and 130:

                    ```text
                    Day 1: spring
                    Day 31: summer
                    Day 95: winter
                    Day 130: spring
                    ```
                    """,
                ExpectedOutput = "Day 1: spring\nDay 31: summer\nDay 95: winter\nDay 130: spring",
                MustContain = ["public const int DaysPerSeason = 30;", "private static readonly string[] _seasons", "Calendar.SeasonOn("],
                MustNotContain = ["Day 95", "Day 130"],
                Hint = "Days 1 to 30 are season 0. (day - 1) / DaysPerSeason gives the season's number from the start, and % 4 starts again after winter.",
                Solution = """
                    int[] days = [1, 31, 95, 130];
                    foreach (int day in days)
                    {
                        Console.WriteLine($"Day {day}: {Calendar.SeasonOn(day)}");
                    }

                    static class Calendar
                    {
                        public const int DaysPerSeason = 30;
                        private static readonly string[] _seasons = ["spring", "summer", "autumn", "winter"];

                        public static string SeasonOn(int day) => _seasons[(day - 1) / DaysPerSeason % _seasons.Length];
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.6.3.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The Sleeping Fox",
                Prompt = """
                    Write a static class `Inn` with public consts `Name` (`THE SLEEPING FOX`), `NightGold` (1) and `MealGold` (2), a public static readonly TimeSpan `NightRest` of 8 hours, and a static method `Bill(int nights, int meals)`.

                    The hero has 10 gold. Show the inn's name and prices, then ask `Nights?` and `Meals?`. If the bill is more than the hero has, say so and ask again. When it's affordable, pay it and say how long the hero rests in all, then print the gold left.

                    If the player types `5`, `4`, `3` and `2`:

                    ```text
                    == THE SLEEPING FOX ==
                    A night: 1 gold. A meal: 2 gold. You have 10 gold.
                    Nights?
                    Meals?
                    That's 13 gold, and you only have 10.
                    Nights?
                    Meals?
                    Your bill: 7 gold. You rest for 24 hours in all.
                    Gold left: 3
                    ```
                    """,
                Input = ["5", "4", "3", "2"],
                ExpectedOutput = "== THE SLEEPING FOX ==\nA night: 1 gold. A meal: 2 gold. You have 10 gold.\nNights?\nMeals?\nThat's 13 gold, and you only have 10.\nNights?\nMeals?\nYour bill: 7 gold. You rest for 24 hours in all.\nGold left: 3",
                MustContain = ["public const int NightGold = 1;", "public const int MealGold = 2;", "public static readonly TimeSpan NightRest", "Inn.Bill("],
                MustNotContain = ["13 gold", "24 hours"],
                Hint = "A while (true) loop: read both numbers, work out the bill, continue if it's too much, otherwise pay and break. The hours are Inn.NightRest.TotalHours * nights.",
                Solution = """
                    int gold = 10;
                    Console.WriteLine($"== {Inn.Name} ==");
                    Console.WriteLine($"A night: {Inn.NightGold} gold. A meal: {Inn.MealGold} gold. You have {gold} gold.");

                    while (true)
                    {
                        Console.WriteLine("Nights?");
                        int nights = int.Parse(Console.ReadLine() ?? "0");
                        Console.WriteLine("Meals?");
                        int meals = int.Parse(Console.ReadLine() ?? "0");

                        int bill = Inn.Bill(nights, meals);
                        if (bill > gold)
                        {
                            Console.WriteLine($"That's {bill} gold, and you only have {gold}.");
                            continue;
                        }

                        gold -= bill;
                        Console.WriteLine($"Your bill: {bill} gold. You rest for {Inn.NightRest.TotalHours * nights} hours in all.");
                        break;
                    }

                    Console.WriteLine($"Gold left: {gold}");

                    static class Inn
                    {
                        public const string Name = "THE SLEEPING FOX";
                        public const int NightGold = 1;
                        public const int MealGold = 2;
                        public static readonly TimeSpan NightRest = TimeSpan.FromHours(8);

                        public static int Bill(int nights, int meals) => nights * NightGold + meals * MealGold;
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.6.3.d1",
                Prompt = """
                    This program won't run. Sharpen reports **CS1736**, Default parameter value for 'hours' must be a compile-time constant. Fix it so it prints:

                    ```text
                    Ayla rests for 8 hours.
                    Bram rests for 3 hours.
                    ```
                    """,
                BrokenCode = """
                    Inn.Rest("Ayla");
                    Inn.Rest("Bram", 3);

                    static class Inn
                    {
                        public static readonly int FullRestHours = 8;

                        public static void Rest(string guest, int hours = FullRestHours)
                        {
                            Console.WriteLine($"{guest} rests for {hours} hours.");
                        }
                    }
                    """,
                ExpectedOutput = "Ayla rests for 8 hours.\nBram rests for 3 hours.",
                Hint = "An optional parameter's default must be known before the program runs. Which kind of named value is?",
                Solution = """
                    Inn.Rest("Ayla");
                    Inn.Rest("Bram", 3);

                    static class Inn
                    {
                        public const int FullRestHours = 8;

                        public static void Rest(string guest, int hours = FullRestHours)
                        {
                            Console.WriteLine($"{guest} rests for {hours} hours.");
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.6.3.d2",
                Prompt = """
                    This program won't run. Sharpen reports **CS0198**, A static readonly field cannot be assigned to (except in a static constructor or a variable initializer). The next quest number goes up with every quest, so it was never a value that's set once. Fix it so it prints:

                    ```text
                    Q001: Clear the cellar
                    Q002: Find the lost ring
                    ```
                    """,
                BrokenCode = """
                    var cellar = new Quest("Clear the cellar");
                    var ring = new Quest("Find the lost ring");
                    Console.WriteLine($"{cellar.Id}: {cellar.Title}");
                    Console.WriteLine($"{ring.Id}: {ring.Title}");

                    class Quest
                    {
                        private static readonly int _nextNumber = 1;

                        public string Id { get; }
                        public string Title { get; }

                        public Quest(string title)
                        {
                            Id = $"Q{_nextNumber:D3}";
                            Title = title;
                            _nextNumber++;
                        }
                    }
                    """,
                ExpectedOutput = "Q001: Clear the cellar\nQ002: Find the lost ring",
                Hint = "readonly means nothing can change the field after it's set, but _nextNumber++ changes it every time. Does it belong?",
                Solution = """
                    var cellar = new Quest("Clear the cellar");
                    var ring = new Quest("Find the lost ring");
                    Console.WriteLine($"{cellar.Id}: {cellar.Title}");
                    Console.WriteLine($"{ring.Id}: {ring.Title}");

                    class Quest
                    {
                        private static int _nextNumber = 1;

                        public string Id { get; }
                        public string Title { get; }

                        public Quest(string title)
                        {
                            Id = $"Q{_nextNumber:D3}";
                            Title = title;
                            _nextNumber++;
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "When is a const's value fixed?",
                null,
                ["Before the program runs: the compiler writes the value in wherever the name is used", "When the class is first used", "When the first object is made", "The first time the const is read"],
                0,
                "A const is part of the code itself. That's why it must be a simple value written in the code, and why it's static without saying so."),
            new QuizQuestion(
                "Which of these values can't be a const?",
                null,
                ["TimeSpan.FromHours(8)", "60", "\"Emberfall\"", "true"],
                0,
                "A TimeSpan isn't a type a const can be, and FromHours is a method, whose answer only exists while the program runs. Make it static readonly."),
            new QuizQuestion(
                "What does this line give?",
                "public static const int MaxLevel = 60;",
                ["Error CS0504: a const is static already", "A const that belongs to the class", "A const each object has its own copy of", "A static readonly field"],
                0,
                "Every const belongs to the class, so writing static as well is an error. Write public const int MaxLevel = 60;."),
            new QuizQuestion(
                "Which can be an optional parameter's default, as in int hours = FullRestHours?",
                null,
                ["A const", "A static readonly field", "Either one", "Neither: defaults must be numbers written in the code"],
                0,
                "C# needs to know a default before the program runs, and only a const is known then. A static readonly field there is CS1736."),
            new QuizQuestion(
                "A class has public static readonly int[] Prices = [5, 12, 30];. What can other code still do?",
                null,
                ["Change the array's elements, as in Shop.Prices[0] = 99;", "Nothing at all", "Give Prices a different array", "Add a fourth price"],
                0,
                "readonly fixes which array the field refers to, not what's inside it. Keep tables like this private, and offer a method that reads them."),
        ],
        RecapCards =
        [
            new RecapCard("2.6.3.c1", "const or static readonly: how do you choose?", "const for a simple value written in the code that never changes. static readonly for other types, and for values worked out as the program runs."),
            new RecapCard("2.6.3.c2", "Is a const member static?", "Yes, always. Use it through the class's name, as in Rules.MaxLevel. Writing static const is CS0504."),
            new RecapCard("2.6.3.c3", "What does static readonly stop, and what doesn't it stop?", "It stops the field being assigned once it's set (CS0198). It doesn't stop changes to the elements of an array it refers to."),
            new RecapCard("2.6.3.c4", "Why must an optional parameter's default be a const?", "C# needs to know the default before the program runs. A static readonly field there is CS1736."),
        ],
    };

    private static LessonContent StaticConstructors() => new()
    {
        LessonId = "2.6.4",
        Concept = """
            Some static fields need more than one line to set up. Emberfall's XP table has a number for every level up to 60, each about 10% more than the one before. Typing them all out means 59 numbers and 59 chances of a typo, and a typo would put a wall in the game. A loop could work them out, but a field's starting value is a single expression, with no room for a loop.

            A **static constructor** is a constructor marked static. It runs once, by itself, just before the class is first used, and its job is to set up the class's static fields. An ordinary constructor gets each object ready; the static constructor gets the class ready.

            Think of an inn at dawn. Before the first guest comes down, someone lights the fire in the common room. It happens once, not once per guest, and no guest has to ask for it. Each guest still gets their own breakfast.

            **A table built by a loop:**

            ```
            Console.WriteLine($"Level 2 needs {XpTable.ToReach(2)} XP.");
            Console.WriteLine($"Level 5 needs {XpTable.ToReach(5)} XP.");
            Console.WriteLine($"Level 10 needs {XpTable.ToReach(10)} XP.");

            static class XpTable
            {
                private static readonly int[] _toReach = new int[11];

                static XpTable()
                {
                    _toReach[2] = 165;
                    for (int level = 3; level <= 10; level++)
                    {
                        _toReach[level] = _toReach[level - 1] * 110 / 100;
                    }
                }

                public static int ToReach(int level) => _toReach[level];
            }
            ```

            ```text
            Level 2 needs 165 XP.
            Level 5 needs 218 XP.
            Level 10 needs 347 XP.
            ```

            **Piece by piece:**

            - `static XpTable()` is the static constructor: static, the class's name, and empty brackets. No access modifier, no parameters, and no return type.
            - `_toReach` starts as an array of 11 zeros, one for each level from 0 to 10, from its starting value.
            - The body fills it in. Level 2 needs 165, and each level after needs the one before × 110 / 100: 10% more, rounded down by integer division.
            - Nobody calls it. The first line's `XpTable.ToReach(2)` is the class's first use, so C# runs the static constructor just before it. The other two lines use the table it already built.

            **When it runs.** Just before the class is first used: the first object made, or the first static member used, whichever comes first. It runs once per run of the program, never again. If the class is never used, it never runs. A program that prints from its static constructor shows the timing:

            ```
            Console.WriteLine("The game starts.");
            var grey = new Wolf("Grey");
            var ash = new Wolf("Ash");
            Console.WriteLine($"Wolves: {Wolf.Count}");

            class Wolf
            {
                public static int Count { get; private set; } = 0;

                static Wolf()
                {
                    Console.WriteLine("The wolves' den is dug.");
                }

                public Wolf(string name)
                {
                    Count++;
                    Console.WriteLine($"{name} prowls out.");
                }
            }
            ```

            ```text
            The game starts.
            The wolves' den is dug.
            Grey prowls out.
            Ash prowls out.
            Wolves: 2
            ```

            The den is dug after the first line, because nothing used Wolf before then, and only once, though two wolves are made. A class can have a static constructor and ordinary ones side by side.

            **The rules:**

            1. Write `static`, the class's name and `()`, with a body. Nothing else.
            2. C# runs it for you, once, just before the class is first used.
            3. The static fields' starting values are set first, in the order they're written, and then its body runs.
            4. It can set static readonly fields, the one place besides their starting values where that's allowed.
            5. It can use static members only: there's no object yet.
            6. Use a starting value when one expression does the job, and a static constructor when the set-up needs statements, such as a loop.

            **Common mistakes:**

            - An access modifier: `public static XpTable()` is **CS0515**, 'XpTable.XpTable()': access modifiers are not allowed on static constructors. Nobody calls it, so nobody needs permission.
            - Parameters: `static XpTable(int levels)` is **CS0132**, 'XpTable.XpTable(int)': a static constructor must be parameterless. Nobody calls it, so nobody could pass an argument.
            - Using an instance field in it: **CS0120**. It runs for the class, before any object exists.
            - Expecting it to run for every object. It runs once; set-up for each object belongs in an ordinary constructor.
            """,
        UnderTheHood = """
            The compiler puts the static fields' starting values and the static constructor's body together into one hidden method, which the IL calls .cctor, short for class constructor. The starting values go first, in the order they're written. So a static starting value that uses a static field declared further down sees that field before it's set, still holding its default value, 0.

            The runtime calls .cctor at most once per run of the program. If two parts of a program reach the class at the same moment, which the programs of Part 9 can do, one runs the set-up and the other waits for it to finish, so it's never done twice.

            With a static constructor, the timing is exact: just before the first use. Without one, C# only promises that static starting values are set some time before a static field is first used, and the runtime is allowed to do it earlier. That never matters for the values themselves. It does matter if setting them prints something, which is why every class in this lesson that prints during set-up has a static constructor.

            If a static constructor stops with an exception, .NET remembers. Every later use of the class in that run fails with a TypeInitializationException, which carries the original exception inside it. A class whose set-up failed can't be used at all. So keep static constructors short and safe: work things out, but don't read files or ask the player anything.
            """,
        Examples =
        [
            new WorkedExample(
                "Once for the class, once per object",
                """
                Console.WriteLine("The game starts.");
                var grey = new Wolf("Grey");
                var ash = new Wolf("Ash");
                Console.WriteLine($"Wolves: {Wolf.Count}");

                class Wolf
                {
                    public static int Count { get; private set; } = 0;

                    static Wolf()
                    {
                        Console.WriteLine("The wolves' den is dug.");
                    }

                    public Wolf(string name)
                    {
                        Count++;
                        Console.WriteLine($"{name} prowls out.");
                    }
                }
                """,
                """
                This prints `The game starts.`, `The wolves' den is dug.`, `Grey prowls out.`, `Ash prowls out.` and `Wolves: 2`.

                The first line runs before anything touches Wolf. Then `new Wolf("Grey")` is the class's first use, so the static constructor runs, and then Grey's own constructor. Ash's new runs only Ash's constructor: the class is already set up.

                **Try this:** delete the two lines that make wolves. The static constructor still runs, just before `Wolf.Count` is read, and the count is 0.
                """),
            new WorkedExample(
                "A table built by a loop",
                """
                for (int level = 2; level <= 10; level++)
                {
                    Console.WriteLine($"Level {level}: {XpTable.ToReach(level)} XP");
                }

                static class XpTable
                {
                    private static readonly int[] _toReach = new int[11];

                    static XpTable()
                    {
                        _toReach[2] = 165;
                        for (int level = 3; level <= 10; level++)
                        {
                            _toReach[level] = _toReach[level - 1] * 110 / 100;
                        }
                    }

                    public static int ToReach(int level) => _toReach[level];
                }
                """,
                """
                This prints the XP to reach each level from 2 to 10: 165, 181, 199, 218, 239, 262, 288, 316 and 347.

                The static constructor runs once, just before the loop's first call to ToReach, and fills the whole table. The other eight calls only read it. Each number is the last × 110 / 100: 165 × 110 is 18150, and dividing by 100 in whole numbers gives 181.

                **Try this:** change 110 to 108, for 8% a level. One number changes, and the whole table follows.
                """),
            new WorkedExample(
                "Setting a static readonly field",
                """
                Console.WriteLine("You open the bestiary.");
                Console.WriteLine(Bestiary.Summary);
                Console.WriteLine(Bestiary.Summary);

                static class Bestiary
                {
                    private static readonly string[] _families = ["beasts", "undead", "goblins", "spirits"];
                    public static readonly string Summary;

                    static Bestiary()
                    {
                        Console.WriteLine("(The bestiary's index is written.)");
                        Summary = $"{_families.Length} families: {string.Join(", ", _families)}";
                    }
                }
                """,
                """
                This prints:

                ```text
                You open the bestiary.
                (The bestiary's index is written.)
                4 families: beasts, undead, goblins, spirits
                4 families: beasts, undead, goblins, spirits
                ```

                Summary is static readonly with no starting value, so the static constructor gives it one. That's allowed: CS0198 said a static readonly field can be set "in a static constructor or a variable initializer", and nowhere else. `_families` already has its value when the body runs, because starting values come first.

                **Try this:** add a static method that sets Summary to something else. It's CS0198: only the static constructor may.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Console.WriteLine("You climb the hill.");
                Console.WriteLine(Shrine.Blessing());
                Console.WriteLine(Shrine.Blessing());

                static class Shrine
                {
                    static Shrine()
                    {
                        Console.WriteLine("The candles are lit.");
                    }

                    public static string Blessing() => "You feel blessed.";
                }
                """,
                "What does this print?",
                ["You climb the hill., The candles are lit., then You feel blessed. twice", "The candles are lit. first, then the other three lines", "The candles are lit. before each You feel blessed.", "You climb the hill. and You feel blessed. twice, and never The candles are lit."],
                0,
                "The static constructor runs once, just before Shrine is first used: the first call to Blessing, after the first line has printed. The second call doesn't run it again."),
            new PredictQuestion(
                """
                Console.WriteLine("You walk past the crypt.");

                static class Crypt
                {
                    static Crypt()
                    {
                        Console.WriteLine("The dead stir.");
                    }

                    public static void Enter()
                    {
                        Console.WriteLine("You go in.");
                    }
                }
                """,
                "What does this print?",
                ["Only You walk past the crypt.", "The dead stir. and then You walk past the crypt.", "You walk past the crypt. and then The dead stir.", "All three lines"],
                0,
                "Nothing uses Crypt, so its static constructor never runs. It runs before a class's first use, and this class has none."),
            new PredictQuestion(
                """
                Console.WriteLine(Rules.Total);

                static class Rules
                {
                    public static readonly int Total = Base * 2;
                    public static readonly int Base = 10;
                }
                """,
                "What does this print?",
                ["0", "20", "10", "An error: Base is used before it's declared"],
                0,
                "Static starting values are set in the order they're written. When Total is worked out, Base hasn't been set yet and still holds its default value, 0, so Total is 0 × 2. Swap the two lines and it prints 20."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.6.4.e1",
                Tier = ExerciseTier.Core,
                Title = "The shrine",
                Prompt = """
                    Write a static class `Shrine` with a static constructor that prints `The candles are lit.`, and a static method `Pray()` that prints `You feel calmer.`. At the top, print `You enter the shrine.`, then pray twice:

                    ```text
                    You enter the shrine.
                    The candles are lit.
                    You feel calmer.
                    You feel calmer.
                    ```
                    """,
                ExpectedOutput = "You enter the shrine.\nThe candles are lit.\nYou feel calmer.\nYou feel calmer.",
                MustContain = ["static Shrine()", "Shrine.Pray();"],
                MustNotContain = ["public static Shrine()"],
                Hint = "The static constructor is static Shrine() with a body: no public, no void. The candles line goes inside it, and C# runs it before the first Pray.",
                Solution = """
                    Console.WriteLine("You enter the shrine.");
                    Shrine.Pray();
                    Shrine.Pray();

                    static class Shrine
                    {
                        static Shrine()
                        {
                            Console.WriteLine("The candles are lit.");
                        }

                        public static void Pray()
                        {
                            Console.WriteLine("You feel calmer.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.6.4.e2",
                Tier = ExerciseTier.Core,
                Title = "No permission needed",
                Prompt = """
                    This program won't run. Sharpen reports **CS0515**, 'Bestiary.Bestiary()': access modifiers are not allowed on static constructors. Fix it so it prints:

                    ```text
                    (The bestiary's index is written.)
                    4 families: beasts, undead, goblins, spirits
                    ```
                    """,
                StarterCode = """
                    Console.WriteLine(Bestiary.Summary);

                    static class Bestiary
                    {
                        private static readonly string[] _families = ["beasts", "undead", "goblins", "spirits"];
                        public static readonly string Summary;

                        public static Bestiary()
                        {
                            Console.WriteLine("(The bestiary's index is written.)");
                            Summary = $"{_families.Length} families: {string.Join(", ", _families)}";
                        }
                    }
                    """,
                ExpectedOutput = "(The bestiary's index is written.)\n4 families: beasts, undead, goblins, spirits",
                MustContain = ["static Bestiary()"],
                MustNotContain = ["public static Bestiary()"],
                Hint = "Nobody ever calls a static constructor, so it takes no access modifier. Delete one word.",
                Solution = """
                    Console.WriteLine(Bestiary.Summary);

                    static class Bestiary
                    {
                        private static readonly string[] _families = ["beasts", "undead", "goblins", "spirits"];
                        public static readonly string Summary;

                        static Bestiary()
                        {
                            Console.WriteLine("(The bestiary's index is written.)");
                            Summary = $"{_families.Length} families: {string.Join(", ", _families)}";
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.6.4.e3",
                Tier = ExerciseTier.Core,
                Title = "The XP table",
                Prompt = """
                    Write a static class `XpTable` with a private static readonly array `_toReach` of 7 ints, a static constructor that fills it, and a static method `ToReach(int level)`. Level 2 needs 165 XP, and each level after needs the one before × 110 / 100. Print levels 2 to 6:

                    ```text
                    Level 2: 165 XP
                    Level 3: 181 XP
                    Level 4: 199 XP
                    Level 5: 218 XP
                    Level 6: 239 XP
                    ```
                    """,
                ExpectedOutput = "Level 2: 165 XP\nLevel 3: 181 XP\nLevel 4: 199 XP\nLevel 5: 218 XP\nLevel 6: 239 XP",
                MustContain = ["static XpTable()", "XpTable.ToReach("],
                MustNotContain = ["181", "199", "218", "239"],
                Hint = "new int[7] gives indexes 0 to 6, one for each level. In the static constructor, set _toReach[2] to 165, then a for loop from 3 to 6 works out each from the one before.",
                Solution = """
                    for (int level = 2; level <= 6; level++)
                    {
                        Console.WriteLine($"Level {level}: {XpTable.ToReach(level)} XP");
                    }

                    static class XpTable
                    {
                        private static readonly int[] _toReach = new int[7];

                        static XpTable()
                        {
                            _toReach[2] = 165;
                            for (int level = 3; level <= 6; level++)
                            {
                                _toReach[level] = _toReach[level - 1] * 110 / 100;
                            }
                        }

                        public static int ToReach(int level) => _toReach[level];
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.6.4.e4",
                Tier = ExerciseTier.Core,
                Title = "From memory: the graveyard",
                Prompt = """
                    Without looking back, write a class `Ghost` with a static `Count` that only Ghost can change, a static constructor that prints `The graveyard grows cold.`, and an ordinary constructor that counts the ghost and prints `A ghost rises.`. Print `Midnight strikes.`, make two ghosts, then print the count:

                    ```text
                    Midnight strikes.
                    The graveyard grows cold.
                    A ghost rises.
                    A ghost rises.
                    Ghosts: 2
                    ```
                    """,
                ExpectedOutput = "Midnight strikes.\nThe graveyard grows cold.\nA ghost rises.\nA ghost rises.\nGhosts: 2",
                MustContain = ["static Ghost()", "public Ghost()", "Ghost.Count"],
                MustNotContain = ["Ghosts: 2"],
                Hint = "Two constructors: static Ghost() runs once, before the first ghost; public Ghost() runs for each one.",
                Solution = """
                    Console.WriteLine("Midnight strikes.");
                    var first = new Ghost();
                    var second = new Ghost();
                    Console.WriteLine($"Ghosts: {Ghost.Count}");

                    class Ghost
                    {
                        public static int Count { get; private set; } = 0;

                        static Ghost()
                        {
                            Console.WriteLine("The graveyard grows cold.");
                        }

                        public Ghost()
                        {
                            Count++;
                            Console.WriteLine("A ghost rises.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.6.4.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Names from parts",
                Prompt = """
                    Emberfall makes place names from parts. Write a static class `PlaceNames` with three private static readonly arrays: `_prefixes` (`Ash`, `Iron`, `Frost`), `_suffixes` (`vale`, `hold`, `mere`), and `_names`, with room for every prefix with every suffix. A static constructor fills `_names` with nested loops, in order: Ashvale, Ashhold, Ashmere, Ironvale and so on. Add a static property `Count` for how many names there are, and a static method `Get(int number)`.

                    Print the count and names 0, 4 and 8:

                    ```text
                    9 names
                    Ashvale
                    Ironhold
                    Frostmere
                    ```
                    """,
                ExpectedOutput = "9 names\nAshvale\nIronhold\nFrostmere",
                MustContain = ["static PlaceNames()", "PlaceNames.Get("],
                MustNotContain = ["Ashvale", "Ironhold", "Frostmere"],
                Hint = "_names can be new string[_prefixes.Length * _suffixes.Length], because those two are set first. In the static constructor, keep a counter for the next free index, and put prefix + suffix there inside both foreach loops.",
                Solution = """
                    Console.WriteLine($"{PlaceNames.Count} names");
                    Console.WriteLine(PlaceNames.Get(0));
                    Console.WriteLine(PlaceNames.Get(4));
                    Console.WriteLine(PlaceNames.Get(8));

                    static class PlaceNames
                    {
                        private static readonly string[] _prefixes = ["Ash", "Iron", "Frost"];
                        private static readonly string[] _suffixes = ["vale", "hold", "mere"];
                        private static readonly string[] _names = new string[_prefixes.Length * _suffixes.Length];

                        static PlaceNames()
                        {
                            int next = 0;
                            foreach (string prefix in _prefixes)
                            {
                                foreach (string suffix in _suffixes)
                                {
                                    _names[next] = prefix + suffix;
                                    next++;
                                }
                            }
                        }

                        public static int Count => _names.Length;

                        public static string Get(int number) => _names[number];
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.6.4.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Nobody has to remember",
                Prompt = """
                    This program won't run. Sharpen reports **CS0198**, A static readonly field cannot be assigned to (except in a static constructor or a variable initializer), inside Build. Build also has a worse problem: the code at the top has to remember to call it first. Turn Build into a static constructor, so the table is built by itself, and take the call out of the top. It should print:

                    ```text
                    Level 2: 165 XP
                    Level 3: 181 XP
                    Level 4: 199 XP
                    ```
                    """,
                StarterCode = """
                    XpTable.Build();
                    for (int level = 2; level <= 4; level++)
                    {
                        Console.WriteLine($"Level {level}: {XpTable.ToReach(level)} XP");
                    }

                    static class XpTable
                    {
                        private static readonly int[] _toReach = new int[5];

                        public static void Build()
                        {
                            _toReach = new int[5];
                            _toReach[2] = 165;
                            for (int level = 3; level <= 4; level++)
                            {
                                _toReach[level] = _toReach[level - 1] * 110 / 100;
                            }
                        }

                        public static int ToReach(int level) => _toReach[level];
                    }
                    """,
                ExpectedOutput = "Level 2: 165 XP\nLevel 3: 181 XP\nLevel 4: 199 XP",
                MustContain = ["static XpTable()"],
                MustNotContain = ["Build"],
                Hint = "Replace public static void Build() with static XpTable(). A static constructor may assign a static readonly field, so its first line can stay, or go, since the starting value already makes the array.",
                Solution = """
                    for (int level = 2; level <= 4; level++)
                    {
                        Console.WriteLine($"Level {level}: {XpTable.ToReach(level)} XP");
                    }

                    static class XpTable
                    {
                        private static readonly int[] _toReach = new int[5];

                        static XpTable()
                        {
                            _toReach[2] = 165;
                            for (int level = 3; level <= 4; level++)
                            {
                                _toReach[level] = _toReach[level - 1] * 110 / 100;
                            }
                        }

                        public static int ToReach(int level) => _toReach[level];
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.6.4.e7",
                Tier = ExerciseTier.Stretch,
                Title = "XP in all",
                Prompt = """
                    Players want to know two things: the XP for the next level, and the XP from the start. Write a static class `XpTable` with two private static readonly arrays of 6 ints, `_toReach` and `_total`, and one static constructor that fills both in the same loop. Level 2 needs 165, each level after needs the one before × 110 / 100, and the total for a level is the total for the one before plus its own. Add static methods `ToReach(int level)` and `TotalTo(int level)`, and print levels 2 to 5:

                    ```text
                    Level 2: 165 XP, 165 in all
                    Level 3: 181 XP, 346 in all
                    Level 4: 199 XP, 545 in all
                    Level 5: 218 XP, 763 in all
                    ```
                    """,
                ExpectedOutput = "Level 2: 165 XP, 165 in all\nLevel 3: 181 XP, 346 in all\nLevel 4: 199 XP, 545 in all\nLevel 5: 218 XP, 763 in all",
                MustContain = ["static XpTable()", "XpTable.TotalTo("],
                MustNotContain = ["346", "545", "763"],
                Hint = "Before the loop, set both arrays' level 2 to 165. Inside it, work out _toReach[level] first, then _total[level] = _total[level - 1] + _toReach[level].",
                Solution = """
                    for (int level = 2; level <= 5; level++)
                    {
                        Console.WriteLine($"Level {level}: {XpTable.ToReach(level)} XP, {XpTable.TotalTo(level)} in all");
                    }

                    static class XpTable
                    {
                        private static readonly int[] _toReach = new int[6];
                        private static readonly int[] _total = new int[6];

                        static XpTable()
                        {
                            _toReach[2] = 165;
                            _total[2] = 165;
                            for (int level = 3; level <= 5; level++)
                            {
                                _toReach[level] = _toReach[level - 1] * 110 / 100;
                                _total[level] = _total[level - 1] + _toReach[level];
                            }
                        }

                        public static int ToReach(int level) => _toReach[level];

                        public static int TotalTo(int level) => _total[level];
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.6.4.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The bestiary",
                Prompt = """
                    Write a static class `Bestiary` with private static readonly arrays of monster names (`wolf`, `goblin`, `troll`, `bat`) and their health (40, 30, 90, 12), a public static readonly string `Toughest`, and a static method `Describe(string name)`. The static constructor finds the monster with the most health with a loop, and sets Toughest to its name and health. Describe hands back the monster's line, or says it isn't in the bestiary.

                    Ask `Look up which monster? (blank to stop)` until the player types a blank line, describing each one. Then print the toughest.

                    If the player types `wolf`, `dragon`, `troll` and a blank line:

                    ```text
                    Look up which monster? (blank to stop)
                    wolf: 40 health
                    Look up which monster? (blank to stop)
                    dragon: not in the bestiary
                    Look up which monster? (blank to stop)
                    troll: 90 health
                    Look up which monster? (blank to stop)
                    The toughest in the book: troll, 90 health
                    ```
                    """,
                Input = ["wolf", "dragon", "troll", ""],
                ExpectedOutput = "Look up which monster? (blank to stop)\nwolf: 40 health\nLook up which monster? (blank to stop)\ndragon: not in the bestiary\nLook up which monster? (blank to stop)\ntroll: 90 health\nLook up which monster? (blank to stop)\nThe toughest in the book: troll, 90 health",
                MustContain = ["static Bestiary()", "public static readonly string Toughest"],
                MustNotContain = ["troll, 90", "40 health"],
                Hint = "In the static constructor, keep the index of the toughest so far, starting at 0, and compare each monster's health with it. Describe can use Array.IndexOf(_names, name), which gives -1 for a name that isn't there.",
                Solution = """
                    while (true)
                    {
                        Console.WriteLine("Look up which monster? (blank to stop)");
                        string name = (Console.ReadLine() ?? "").Trim().ToLower();
                        if (name == "")
                        {
                            break;
                        }

                        Console.WriteLine(Bestiary.Describe(name));
                    }

                    Console.WriteLine($"The toughest in the book: {Bestiary.Toughest}");

                    static class Bestiary
                    {
                        private static readonly string[] _names = ["wolf", "goblin", "troll", "bat"];
                        private static readonly int[] _health = [40, 30, 90, 12];
                        public static readonly string Toughest;

                        static Bestiary()
                        {
                            int toughest = 0;
                            for (int i = 1; i < _names.Length; i++)
                            {
                                if (_health[i] > _health[toughest])
                                {
                                    toughest = i;
                                }
                            }

                            Toughest = $"{_names[toughest]}, {_health[toughest]} health";
                        }

                        public static string Describe(string name)
                        {
                            int index = Array.IndexOf(_names, name);
                            return index < 0 ? $"{name}: not in the bestiary" : $"{name}: {_health[index]} health";
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.6.4.d1",
                Prompt = """
                    This program won't run. Sharpen reports **CS0132**, 'Dungeon.Dungeon(int)': a static constructor must be parameterless. Nobody calls a static constructor, so nobody could pass it the 4. Fix it so it prints:

                    ```text
                    Cell 1, Cell 2, Cell 3, Cell 4
                    ```
                    """,
                BrokenCode = """
                    Console.WriteLine(Dungeon.Describe());

                    static class Dungeon
                    {
                        private static readonly string[] _cells = new string[4];

                        static Dungeon(int cells)
                        {
                            for (int i = 0; i < cells; i++)
                            {
                                _cells[i] = $"Cell {i + 1}";
                            }
                        }

                        public static string Describe() => string.Join(", ", _cells);
                    }
                    """,
                ExpectedOutput = "Cell 1, Cell 2, Cell 3, Cell 4",
                Hint = "Take the parameter away. The array already knows how many cells there are: _cells.Length.",
                Solution = """
                    Console.WriteLine(Dungeon.Describe());

                    static class Dungeon
                    {
                        private static readonly string[] _cells = new string[4];

                        static Dungeon()
                        {
                            for (int i = 0; i < _cells.Length; i++)
                            {
                                _cells[i] = $"Cell {i + 1}";
                            }
                        }

                        public static string Describe() => string.Join(", ", _cells);
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.6.4.d2",
                Prompt = """
                    This program won't run. Sharpen reports **CS0120**, An object reference is required for the non-static field, method, or property 'Hero._health'. The static constructor runs once for the class, before any hero exists, so it has no hero's health to set. Each hero's starting health is set-up for each object. Fix it so it prints:

                    ```text
                    Ayla: 100 health
                    Bram: 100 health
                    ```
                    """,
                BrokenCode = """
                    var ayla = new Hero("Ayla");
                    var bram = new Hero("Bram");
                    ayla.Show();
                    bram.Show();

                    class Hero
                    {
                        private readonly string _name;
                        private int _health;

                        static Hero()
                        {
                            _health = 100;
                        }

                        public Hero(string name)
                        {
                            _name = name;
                        }

                        public void Show()
                        {
                            Console.WriteLine($"{_name}: {_health} health");
                        }
                    }
                    """,
                ExpectedOutput = "Ayla: 100 health\nBram: 100 health",
                Hint = "Move the line into the ordinary constructor, which runs for each hero, and delete the static constructor.",
                Solution = """
                    var ayla = new Hero("Ayla");
                    var bram = new Hero("Bram");
                    ayla.Show();
                    bram.Show();

                    class Hero
                    {
                        private readonly string _name;
                        private int _health;

                        public Hero(string name)
                        {
                            _name = name;
                            _health = 100;
                        }

                        public void Show()
                        {
                            Console.WriteLine($"{_name}: {_health} health");
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "When does a static constructor run?",
                null,
                ["Once, just before the class is first used", "Every time an object is made", "When the code at the top calls it", "As soon as the program starts, for every class"],
                0,
                "C# runs it for you, before the first object is made or the first static member is used, whichever comes first, and never again."),
            new QuizQuestion(
                "What's wrong with this line?",
                "public static XpTable()",
                ["A static constructor can't have an access modifier: CS0515", "Nothing", "It needs a return type, void", "Static constructors must be private"],
                0,
                "Nobody calls a static constructor, so nobody needs permission to. Write static XpTable() with no access modifier."),
            new QuizQuestion(
                "Which of these needs a static constructor, rather than a starting value?",
                null,
                ["An XP table worked out level by level with a loop", "A level cap of 60", "A count that starts at 0", "A TimeSpan of 8 hours"],
                0,
                "A starting value is one expression. When set-up needs statements, such as a loop, it goes in a static constructor."),
            new QuizQuestion(
                "A class has a static constructor, and nothing in the program ever uses the class. What happens?",
                null,
                ["The static constructor never runs", "It runs when the program starts", "It runs when the program ends", "The program won't compile"],
                0,
                "It runs just before the class's first use. No use, no run."),
            new QuizQuestion(
                "In what order is a class's static set-up done?",
                null,
                ["The static starting values, in the order written, then the static constructor's body", "The static constructor's body, then the starting values", "All at once, in no fixed order", "The starting values from the bottom of the class up"],
                0,
                "Starting values come first, top to bottom, so the static constructor can use them. A starting value that uses a field written further down sees its default value."),
        ],
        RecapCards =
        [
            new RecapCard("2.6.4.c1", "What is a static constructor?", "A constructor written static ClassName() { ... }. C# runs it once, just before the class is first used, to set up its static fields."),
            new RecapCard("2.6.4.c2", "What can't a static constructor have?", "An access modifier (CS0515) or parameters (CS0132). It also can't use instance members (CS0120)."),
            new RecapCard("2.6.4.c3", "When do you need a static constructor instead of a starting value?", "When the set-up needs statements, such as a loop that fills a table. One expression fits in a starting value."),
            new RecapCard("2.6.4.c4", "Where can a static readonly field be given its value?", "In its starting value or in the static constructor, and nowhere else (CS0198)."),
        ],
    };

    private static LessonContent Singletons() => new()
    {
        LessonId = "2.6.5",
        Concept = """
            Some things in a game feel as if there should only ever be one: the game's log, its settings, the world's clock. A **singleton** is a class made so that only one object of it can ever exist, and every part of the program reaches that one object through a static property, usually called Instance. It's one of the best-known ways of building a class, and one of the most argued about. This lesson shows how to build one, and why to think twice before you do.

            Think of a town's bell tower. Anyone can climb it and ring the bell, and the whole town hears. That's handy while there's one bell. It's less handy when the bell rings at midnight and nobody can tell who rang it, or when the next village wants a bell of its own.

            **A singleton log:**

            ```
            GameLog.Instance.Write("You enter the cave.");
            GameLog.Instance.Write("A bat flutters past.");
            Console.WriteLine($"Lines written: {GameLog.Instance.Lines}");

            class GameLog
            {
                public static GameLog Instance { get; } = new GameLog();

                public int Lines { get; private set; } = 0;

                private GameLog()
                {
                }

                public void Write(string text)
                {
                    Lines++;
                    Console.WriteLine($"[{Lines}] {text}");
                }
            }
            ```

            ```text
            [1] You enter the cave.
            [2] A bat flutters past.
            Lines written: 2
            ```

            **Piece by piece:** three parts make it a singleton.

            1. `private GameLog()` is a private constructor. private works on a constructor as on any member (lesson 2.2.1): only code inside GameLog can use it. Writing `new GameLog()` anywhere else is **CS0122**, 'GameLog.GameLog()' is inaccessible due to its protection level.
            2. `public static GameLog Instance { get; } = new GameLog();` is a static, get-only property holding the one log. Its starting value is set once, as the class is set up (lesson 2.6.4), and it's inside the class, so it can use the private constructor.
            3. The rest is an ordinary class: Lines and Write are instance members of the one log.

            Every `GameLog.Instance` in the program is the same object, so the line numbers carry on from wherever the last write left them.

            **Why people reach for it.** It's easy. Any method anywhere can write `GameLog.Instance.Write(...)`, with nothing passed around. And there really is only one.

            **Why to be careful.** A singleton is **global state**: data any line of the program can reach and change. A public static field is global state too. It has costs:

            - Hidden needs. A method such as `Combat.Strike("Ayla", 12)` might quietly use GameLog.Instance. Nothing in its parameters says so: you find out by reading every line of it.
            - Blame is hard. When the log goes wrong, any line in the whole game could be the one that did it.
            - "Only one" stops being true. A practice arena wants a log of its own, or the game grows a second save slot. A singleton can't become two without changing every line that says Instance.
            - It's hard to check. A test can't hand the method a fresh log, because the method never asks for one. Lesson 1.17.7 had the same problem with the clock, and solved it the same way as below: by passing it in.

            **The alternative: make one, and pass it in.** Make the one object at the start of the program, and hand it to whatever needs it, as a parameter. Here GameLog is an ordinary class with a public constructor, and no Instance:

            ```
            var log = new GameLog();
            Combat.Strike(log, "Ayla", 12);
            Combat.Strike(log, "Bram", 9);

            static class Combat
            {
                public static void Strike(GameLog log, string attacker, int damage)
                {
                    log.Write($"{attacker} hits for {damage}.");
                }
            }
            ```

            There's still only one log, because only one was made. But now Strike's parameters say what it needs, and a practice arena could hand it a different log. Unit 2.7 shows how an object can keep something it needs in a field, so it's passed in once instead of with every call.

            **When one shared object is fine.** When it holds nothing that changes, or stands for something there truly is only one of. TimeProvider.System, from lesson 1.17.7, is a single shared object, because the device has one clock. Even so, lesson 1.17.7 passed it in.

            **The rules:**

            1. A singleton has a private constructor, and a public static get-only property, Instance, holding the one object.
            2. Keep singletons for things that truly are one of a kind, with little or no state that changes.
            3. Prefer making one object and passing it to what needs it. The code then says what it uses, and can be given something else.

            **Common mistakes:**

            - Forgetting the private constructor. Then nothing stops `new GameLog()`, and there can be two logs after all.
            - Forgetting static on Instance: `GameLog.Instance` is then **CS0120**, because each log would have an Instance of its own.
            - Reaching for a singleton to avoid passing things around. That's the hidden-needs problem: pass it in.
            """,
        UnderTheHood = """
            Instance's starting value is part of the class's set-up, the .cctor of lesson 2.6.4, and the runtime runs that only once, even if two parts of a program reach the class at the same moment. So the short form is also the safe one.

            Sometimes the one object is costly to make, and you'd rather make it only if something asks for it. Unit 2.5's ??= can do that, and this is often called the lazy version:

            ```
            private static GameLog? _instance;

            public static GameLog Instance
            {
                get
                {
                    _instance ??= new GameLog();
                    return _instance;
                }
            }
            ```

            The first use makes the log; every use after that gets the same one. That's fine for a program doing one thing at a time. But if two parts of a program ask at the same moment, which the programs of Part 9 can do, both can find null and make a log each. The short form doesn't have that problem, so reach for it first.

            A singleton lives for the whole run: a static property holds it, so it's never freed, and nor is anything it refers to.

            You'll meet singletons often in Unity code, where a GameManager with a static Instance is a common sight. The same costs come with them there.

            Tests share it, too. A test runner (Part 4) runs many tests in one program, so a singleton changed by one test is still changed when the next one starts. The tests then pass or fail depending on the order they happen to run in.
            """,
        Words =
        [
            new GlossaryWord("global state", "Data that any part of a program can reach and change, such as a public static field or a singleton."),
        ],
        Examples =
        [
            new WorkedExample(
                "A singleton log",
                """
                GameLog.Instance.Write("You enter the cave.");
                GameLog.Instance.Write("A bat flutters past.");
                Console.WriteLine($"Lines written: {GameLog.Instance.Lines}");

                class GameLog
                {
                    public static GameLog Instance { get; } = new GameLog();

                    public int Lines { get; private set; } = 0;

                    private GameLog()
                    {
                    }

                    public void Write(string text)
                    {
                        Lines++;
                        Console.WriteLine($"[{Lines}] {text}");
                    }
                }
                """,
                """
                This prints `[1] You enter the cave.`, `[2] A bat flutters past.` and `Lines written: 2`.

                The top of the file never makes a log. It asks the class for its one log, `GameLog.Instance`, three times, and gets the same object each time, so Lines counts on from 1 to 2.

                The private constructor is what keeps it one of a kind. The only `new GameLog()` in the program is inside the class, in Instance's starting value.

                **Try this:** add `var second = new GameLog();` at the top, and read the error, CS0122.
                """),
            new WorkedExample(
                "The same log everywhere",
                """
                Combat.Strike("Ayla", 12);
                Shop.Buy("rope", 3);
                Combat.Strike("Bram", 9);
                Console.WriteLine($"The log has {GameLog.Instance.Lines} lines.");

                static class Combat
                {
                    public static void Strike(string attacker, int damage)
                    {
                        GameLog.Instance.Write($"{attacker} hits for {damage}.");
                    }
                }

                static class Shop
                {
                    public static void Buy(string item, int price)
                    {
                        GameLog.Instance.Write($"You buy a {item} for {price} gold.");
                    }
                }

                class GameLog
                {
                    public static GameLog Instance { get; } = new GameLog();

                    public int Lines { get; private set; } = 0;

                    private GameLog()
                    {
                    }

                    public void Write(string text)
                    {
                        Lines++;
                        Console.WriteLine($"[{Lines}] {text}");
                    }
                }
                """,
                """
                This prints:

                ```text
                [1] Ayla hits for 12.
                [2] You buy a rope for 3 gold.
                [3] Bram hits for 9.
                The log has 3 lines.
                ```

                Combat and Shop both write to `GameLog.Instance`, so the numbers run on from one to the other. That's the convenience.

                Now read the top of the file as if you didn't know the rest. `Combat.Strike("Ayla", 12)` says nothing about a log. To find out that it writes to one, you have to read Strike's body. In a big game, that's the hidden-needs problem.

                **Try this:** imagine the practice arena needs a log of its own for Bram's strike. There's no way to give it one without changing Strike.
                """),
            new WorkedExample(
                "Make one, and pass it in",
                """
                var log = new GameLog();
                Combat.Strike(log, "Ayla", 12);
                Shop.Buy(log, "rope", 3);

                var practiceLog = new GameLog();
                Combat.Strike(practiceLog, "Bram", 9);

                Console.WriteLine($"The game's log has {log.Lines} lines. The practice log has {practiceLog.Lines}.");

                static class Combat
                {
                    public static void Strike(GameLog log, string attacker, int damage)
                    {
                        log.Write($"{attacker} hits for {damage}.");
                    }
                }

                static class Shop
                {
                    public static void Buy(GameLog log, string item, int price)
                    {
                        log.Write($"You buy a {item} for {price} gold.");
                    }
                }

                class GameLog
                {
                    public int Lines { get; private set; } = 0;

                    public void Write(string text)
                    {
                        Lines++;
                        Console.WriteLine($"[{Lines}] {text}");
                    }
                }
                """,
                """
                This prints:

                ```text
                [1] Ayla hits for 12.
                [2] You buy a rope for 3 gold.
                [1] Bram hits for 9.
                The game's log has 2 lines. The practice log has 1.
                ```

                GameLog is an ordinary class now: no Instance, and no constructor written at all, so C# gives it a public one. The top of the program makes the game's log and passes it to Strike and Buy, whose first parameter says they need one.

                The practice arena was easy: make a second log and pass that instead. Nothing in Combat changed.

                **Try this:** pass log instead of practiceLog to Bram's strike. His line becomes [3], in the game's log.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var log = new GameLog();
                log.Write("Hello");

                class GameLog
                {
                    public static GameLog Instance { get; } = new GameLog();

                    private GameLog()
                    {
                    }

                    public void Write(string text)
                    {
                        Console.WriteLine(text);
                    }
                }
                """,
                "What happens when you run this?",
                ["Error CS0122: the constructor is private, so only GameLog's own code can use new GameLog()", "It prints Hello", "It prints Hello twice, once for each log", "Error CS0120: Write needs Instance"],
                0,
                "The private constructor is what makes it a singleton. Code outside the class must use GameLog.Instance instead."),
            new PredictQuestion(
                """
                GameLog.Instance.Write("Dawn");
                var log = GameLog.Instance;
                log.Write("Dusk");
                Console.WriteLine(GameLog.Instance.Lines);

                class GameLog
                {
                    public static GameLog Instance { get; } = new GameLog();

                    public int Lines { get; private set; } = 0;

                    private GameLog()
                    {
                    }

                    public void Write(string text)
                    {
                        Lines++;
                    }
                }
                """,
                "What's the last line printed?",
                ["2", "1", "0", "Error CS0122"],
                0,
                "log and GameLog.Instance refer to the same object, as in unit 2.5. Both writes go to the one log, so Lines is 2. No new GameLog() was written outside the class, so there's no error."),
            new PredictQuestion(
                """
                GameLog.Instance.Write("Dawn");
                GameLog.Instance.Write("Dusk");

                class GameLog
                {
                    public static GameLog Instance { get; } = new GameLog();

                    private GameLog()
                    {
                        Console.WriteLine("The log opens.");
                    }

                    public void Write(string text)
                    {
                        Console.WriteLine(text);
                    }
                }
                """,
                "How many times is The log opens. printed?",
                ["Once, before Dawn", "Twice, once before each line", "Never, because the constructor is private", "Once, after Dusk"],
                0,
                "Instance's starting value makes the one log, once, before Instance is first read. Every use after that gets the same object, so the constructor never runs again."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.6.5.e1",
                Tier = ExerciseTier.Core,
                Title = "Your first singleton",
                Prompt = """
                    Write a singleton class `Settings`: a private constructor, a public static get-only property `Instance` holding the one object, and a property `TextSpeed` that anyone can read and set, starting at 3. At the top, print the text speed, set it to 5 through Instance, and print it again:

                    ```text
                    Text speed: 3
                    Text speed: 5
                    ```
                    """,
                ExpectedOutput = "Text speed: 3\nText speed: 5",
                MustContain = ["private Settings()", "public static Settings Instance { get; }", "Settings.Instance.TextSpeed"],
                MustNotContain = ["Text speed: 3", "Text speed: 5"],
                Hint = "Copy the shape of GameLog: public static Settings Instance { get; } = new Settings();, an empty private constructor, and public int TextSpeed { get; set; } = 3;.",
                Solution = """
                    Console.WriteLine($"Text speed: {Settings.Instance.TextSpeed}");
                    Settings.Instance.TextSpeed = 5;
                    Console.WriteLine($"Text speed: {Settings.Instance.TextSpeed}");

                    class Settings
                    {
                        public static Settings Instance { get; } = new Settings();

                        public int TextSpeed { get; set; } = 3;

                        private Settings()
                        {
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.6.5.e2",
                Tier = ExerciseTier.Core,
                Title = "Use the one there is",
                Prompt = """
                    This program won't run. Sharpen reports **CS0122**, 'GameLog.GameLog()' is inaccessible due to its protection level. GameLog is a singleton, so don't make a log: use the one there is. It should print:

                    ```text
                    [1] You wake in a cold cell.
                    [2] The door is locked.
                    ```
                    """,
                StarterCode = """
                    var log = new GameLog();
                    log.Write("You wake in a cold cell.");
                    log.Write("The door is locked.");

                    class GameLog
                    {
                        public static GameLog Instance { get; } = new GameLog();

                        public int Lines { get; private set; } = 0;

                        private GameLog()
                        {
                        }

                        public void Write(string text)
                        {
                            Lines++;
                            Console.WriteLine($"[{Lines}] {text}");
                        }
                    }
                    """,
                ExpectedOutput = "[1] You wake in a cold cell.\n[2] The door is locked.",
                MustContain = ["GameLog.Instance"],
                MustNotContain = ["var log = new GameLog();"],
                Hint = "The one log is GameLog.Instance. Either write through it on each line, or put it in the variable instead of new GameLog().",
                Solution = """
                    GameLog.Instance.Write("You wake in a cold cell.");
                    GameLog.Instance.Write("The door is locked.");

                    class GameLog
                    {
                        public static GameLog Instance { get; } = new GameLog();

                        public int Lines { get; private set; } = 0;

                        private GameLog()
                        {
                        }

                        public void Write(string text)
                        {
                            Lines++;
                            Console.WriteLine($"[{Lines}] {text}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.6.5.e3",
                Tier = ExerciseTier.Core,
                Title = "The world clock",
                Prompt = """
                    The world has one clock. Write a singleton `WorldClock` with an `Hour` that only it can change, starting at 6, and a method `Advance(int hours)` that moves the clock on, round from 23 to 0, and prints the time. Print the time, then advance by 5, 8 and 7 hours:

                    ```text
                    It's 6:00.
                    5 hours pass. It's 11:00.
                    8 hours pass. It's 19:00.
                    7 hours pass. It's 2:00.
                    ```
                    """,
                ExpectedOutput = "It's 6:00.\n5 hours pass. It's 11:00.\n8 hours pass. It's 19:00.\n7 hours pass. It's 2:00.",
                MustContain = ["private WorldClock()", "WorldClock.Instance.Advance("],
                MustNotContain = ["It's 11:00", "It's 19:00", "It's 2:00"],
                Hint = "(Hour + hours) % 24 keeps the hour from 0 to 23. The first line reads WorldClock.Instance.Hour.",
                Solution = """
                    Console.WriteLine($"It's {WorldClock.Instance.Hour}:00.");
                    WorldClock.Instance.Advance(5);
                    WorldClock.Instance.Advance(8);
                    WorldClock.Instance.Advance(7);

                    class WorldClock
                    {
                        public static WorldClock Instance { get; } = new WorldClock();

                        public int Hour { get; private set; } = 6;

                        private WorldClock()
                        {
                        }

                        public void Advance(int hours)
                        {
                            Hour = (Hour + hours) % 24;
                            Console.WriteLine($"{hours} hours pass. It's {Hour}:00.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.6.5.e4",
                Tier = ExerciseTier.Core,
                Title = "From memory: the journal",
                Prompt = """
                    Without looking back, write a singleton `Journal` with a private constructor, a static `Instance`, a `Count` of entries that only it can change, and a method `Add(string entry)` that counts the entry and prints it. Add three entries through Instance, then print the count:

                    ```text
                    Journal: Met the ferryman.
                    Journal: Found a rusted key.
                    Journal: The bridge is out.
                    Entries: 3
                    ```
                    """,
                ExpectedOutput = "Journal: Met the ferryman.\nJournal: Found a rusted key.\nJournal: The bridge is out.\nEntries: 3",
                MustContain = ["private Journal()", "public static Journal Instance { get; }", "Journal.Instance.Add("],
                MustNotContain = ["Entries: 3"],
                Hint = "Three parts: the private constructor, the static Instance with = new Journal(), and the ordinary members. Add is Count++ and a WriteLine.",
                Solution = """
                    Journal.Instance.Add("Met the ferryman.");
                    Journal.Instance.Add("Found a rusted key.");
                    Journal.Instance.Add("The bridge is out.");
                    Console.WriteLine($"Entries: {Journal.Instance.Count}");

                    class Journal
                    {
                        public static Journal Instance { get; } = new Journal();

                        public int Count { get; private set; } = 0;

                        private Journal()
                        {
                        }

                        public void Add(string entry)
                        {
                            Count++;
                            Console.WriteLine($"Journal: {entry}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.6.5.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Pass it in",
                Prompt = """
                    Strike and Buy both write to the log, but nothing in their parameters says so. Turn GameLog into an ordinary class: delete Instance and the private constructor. Make one log at the top with `var log = new GameLog();`, and pass it to Strike and Buy as a first parameter, `GameLog log`. Then print how many lines it holds:

                    ```text
                    [1] Ayla hits for 12.
                    [2] You buy a rope for 3 gold.
                    Lines in the log: 2
                    ```
                    """,
                StarterCode = """
                    Combat.Strike("Ayla", 12);
                    Shop.Buy("rope", 3);

                    static class Combat
                    {
                        public static void Strike(string attacker, int damage)
                        {
                            GameLog.Instance.Write($"{attacker} hits for {damage}.");
                        }
                    }

                    static class Shop
                    {
                        public static void Buy(string item, int price)
                        {
                            GameLog.Instance.Write($"You buy a {item} for {price} gold.");
                        }
                    }

                    class GameLog
                    {
                        public static GameLog Instance { get; } = new GameLog();

                        public int Lines { get; private set; } = 0;

                        private GameLog()
                        {
                        }

                        public void Write(string text)
                        {
                            Lines++;
                            Console.WriteLine($"[{Lines}] {text}");
                        }
                    }
                    """,
                ExpectedOutput = "[1] Ayla hits for 12.\n[2] You buy a rope for 3 gold.\nLines in the log: 2",
                MustContain = ["GameLog log", "var log = new GameLog();"],
                MustNotContain = ["Instance"],
                Hint = "With no constructor written, C# gives GameLog a public one. Inside Strike and Buy, write to the parameter: log.Write(...).",
                Solution = """
                    var log = new GameLog();
                    Combat.Strike(log, "Ayla", 12);
                    Shop.Buy(log, "rope", 3);
                    Console.WriteLine($"Lines in the log: {log.Lines}");

                    static class Combat
                    {
                        public static void Strike(GameLog log, string attacker, int damage)
                        {
                            log.Write($"{attacker} hits for {damage}.");
                        }
                    }

                    static class Shop
                    {
                        public static void Buy(GameLog log, string item, int price)
                        {
                            log.Write($"You buy a {item} for {price} gold.");
                        }
                    }

                    class GameLog
                    {
                        public int Lines { get; private set; } = 0;

                        public void Write(string text)
                        {
                            Lines++;
                            Console.WriteLine($"[{Lines}] {text}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.6.5.e6",
                Tier = ExerciseTier.Stretch,
                Title = "A practice arena",
                Prompt = """
                    Write an ordinary class `GameLog`, with `Lines` that only it can change and a `Write` method that numbers each line, and a static class `Arena` with a method `Fight(GameLog log, string hero, string foe, int damage)` that writes two lines to the log it's given. Make two logs, one for the game and one for practice. Ayla fights a wolf for real, and Bram fights a straw dummy for practice:

                    ```text
                    [1] Ayla faces a wolf.
                    [2] Ayla hits for 14.
                    [1] Bram faces a straw dummy.
                    [2] Bram hits for 9.
                    Game log: 2 lines. Practice log: 2 lines.
                    ```
                    """,
                ExpectedOutput = "[1] Ayla faces a wolf.\n[2] Ayla hits for 14.\n[1] Bram faces a straw dummy.\n[2] Bram hits for 9.\nGame log: 2 lines. Practice log: 2 lines.",
                MustContain = ["GameLog log", "Arena.Fight("],
                MustNotContain = ["Instance", "2 lines"],
                Hint = "Each log is its own object with its own Lines, so each counts from 1. Fight writes to whichever log it's handed.",
                Solution = """
                    var gameLog = new GameLog();
                    var practiceLog = new GameLog();
                    Arena.Fight(gameLog, "Ayla", "wolf", 14);
                    Arena.Fight(practiceLog, "Bram", "straw dummy", 9);
                    Console.WriteLine($"Game log: {gameLog.Lines} lines. Practice log: {practiceLog.Lines} lines.");

                    static class Arena
                    {
                        public static void Fight(GameLog log, string hero, string foe, int damage)
                        {
                            log.Write($"{hero} faces a {foe}.");
                            log.Write($"{hero} hits for {damage}.");
                        }
                    }

                    class GameLog
                    {
                        public int Lines { get; private set; } = 0;

                        public void Write(string text)
                        {
                            Lines++;
                            Console.WriteLine($"[{Lines}] {text}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.6.5.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The lazy map",
                Prompt = """
                    The world map is big, so make it only when something first asks for it. Write a singleton `WorldMap` the lazy way, as in Under the hood: a private static field `_instance` of type `WorldMap?`, and an `Instance` property whose get uses `??=` to make the map the first time. Its private constructor prints `The map is unrolled.`, and it has a get-only `Here` of `"Ashvale"`.

                    Print `You set off.`, then where you are, twice:

                    ```text
                    You set off.
                    The map is unrolled.
                    You are in Ashvale.
                    You are in Ashvale.
                    ```
                    """,
                ExpectedOutput = "You set off.\nThe map is unrolled.\nYou are in Ashvale.\nYou are in Ashvale.",
                MustContain = ["private static WorldMap? _instance", "??=", "private WorldMap()"],
                MustNotContain = ["You are in Ashvale"],
                Hint = "Inside the get: _instance ??= new WorldMap(); then return _instance;. The map is made on the first read of Instance, after You set off. has printed.",
                Solution = """
                    Console.WriteLine("You set off.");
                    Console.WriteLine($"You are in {WorldMap.Instance.Here}.");
                    Console.WriteLine($"You are in {WorldMap.Instance.Here}.");

                    class WorldMap
                    {
                        private static WorldMap? _instance;

                        public string Here { get; } = "Ashvale";

                        private WorldMap()
                        {
                            Console.WriteLine("The map is unrolled.");
                        }

                        public static WorldMap Instance
                        {
                            get
                            {
                                _instance ??= new WorldMap();
                                return _instance;
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.6.5.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The settings menu",
                Prompt = """
                    A game has one set of settings, so a singleton is a fair choice here: there's one, and it holds very little. Write a singleton `Settings` with:

                    - public consts `Slowest` (1) and `Fastest` (5);
                    - `TextSpeed` (3) and `ShowHints` (true), which only Settings can change;
                    - `Faster()` and `Slower()`, which move the text speed by 1 but never past Slowest or Fastest;
                    - `ToggleHints()`, which turns hints on or off;
                    - `Describe()`, which hands back a line like the ones below.

                    Print the settings, then ask `Command? (faster, slower, hints or done)` until the player types `done`. After each command, print the settings again. For any other word, print `Unknown command.` before them. At the end, print `Back to the game.`.

                    If the player types `faster`, `faster`, `faster`, `hints`, `slower` and `done`:

                    ```text
                    Text speed 3, hints on
                    Command? (faster, slower, hints or done)
                    Text speed 4, hints on
                    Command? (faster, slower, hints or done)
                    Text speed 5, hints on
                    Command? (faster, slower, hints or done)
                    Text speed 5, hints on
                    Command? (faster, slower, hints or done)
                    Text speed 5, hints off
                    Command? (faster, slower, hints or done)
                    Text speed 4, hints off
                    Command? (faster, slower, hints or done)
                    Back to the game.
                    ```
                    """,
                Input = ["faster", "faster", "faster", "hints", "slower", "done"],
                ExpectedOutput = "Text speed 3, hints on\nCommand? (faster, slower, hints or done)\nText speed 4, hints on\nCommand? (faster, slower, hints or done)\nText speed 5, hints on\nCommand? (faster, slower, hints or done)\nText speed 5, hints on\nCommand? (faster, slower, hints or done)\nText speed 5, hints off\nCommand? (faster, slower, hints or done)\nText speed 4, hints off\nCommand? (faster, slower, hints or done)\nBack to the game.",
                MustContain = ["private Settings()", "public static Settings Instance { get; }"],
                MustNotContain = ["Text speed 4", "Text speed 5"],
                Hint = "Faster can be TextSpeed = Math.Min(TextSpeed + 1, Fastest);. A switch statement on the command calls the right method, with a default for unknown words.",
                Solution = """
                    Console.WriteLine(Settings.Instance.Describe());
                    while (true)
                    {
                        Console.WriteLine("Command? (faster, slower, hints or done)");
                        string command = (Console.ReadLine() ?? "done").Trim().ToLower();
                        if (command == "done")
                        {
                            break;
                        }

                        switch (command)
                        {
                            case "faster":
                                Settings.Instance.Faster();
                                break;
                            case "slower":
                                Settings.Instance.Slower();
                                break;
                            case "hints":
                                Settings.Instance.ToggleHints();
                                break;
                            default:
                                Console.WriteLine("Unknown command.");
                                break;
                        }

                        Console.WriteLine(Settings.Instance.Describe());
                    }

                    Console.WriteLine("Back to the game.");

                    class Settings
                    {
                        public const int Slowest = 1;
                        public const int Fastest = 5;

                        public static Settings Instance { get; } = new Settings();

                        public int TextSpeed { get; private set; } = 3;
                        public bool ShowHints { get; private set; } = true;

                        private Settings()
                        {
                        }

                        public void Faster()
                        {
                            TextSpeed = Math.Min(TextSpeed + 1, Fastest);
                        }

                        public void Slower()
                        {
                            TextSpeed = Math.Max(TextSpeed - 1, Slowest);
                        }

                        public void ToggleHints()
                        {
                            ShowHints = !ShowHints;
                        }

                        public string Describe() => $"Text speed {TextSpeed}, hints {(ShowHints ? "on" : "off")}";
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.6.5.d1",
                Prompt = """
                    This log is meant to be a singleton, but the market made a log of its own, so its line numbers start again from 1. Give GameLog a private constructor, so a second log can't be made, and have the market write to the one log. It should print:

                    ```text
                    [1] You enter the market.
                    [2] You buy a rope.
                    [3] You leave the market.
                    ```
                    """,
                BrokenCode = """
                    GameLog.Instance.Write("You enter the market.");
                    var marketLog = new GameLog();
                    marketLog.Write("You buy a rope.");
                    GameLog.Instance.Write("You leave the market.");

                    class GameLog
                    {
                        public static GameLog Instance { get; } = new GameLog();

                        public int Lines { get; private set; } = 0;

                        public void Write(string text)
                        {
                            Lines++;
                            Console.WriteLine($"[{Lines}] {text}");
                        }
                    }
                    """,
                ExpectedOutput = "[1] You enter the market.\n[2] You buy a rope.\n[3] You leave the market.",
                Hint = "Without a constructor written, C# gives the class a public one, so anyone can make a log. Write an empty private one, then fix the line the compiler complains about.",
                Solution = """
                    GameLog.Instance.Write("You enter the market.");
                    GameLog.Instance.Write("You buy a rope.");
                    GameLog.Instance.Write("You leave the market.");

                    class GameLog
                    {
                        public static GameLog Instance { get; } = new GameLog();

                        public int Lines { get; private set; } = 0;

                        private GameLog()
                        {
                        }

                        public void Write(string text)
                        {
                            Lines++;
                            Console.WriteLine($"[{Lines}] {text}");
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.6.5.d2",
                Prompt = """
                    This program won't run. Sharpen reports **CS0120**, An object reference is required for the non-static field, method, or property 'GameLog.Instance'. Instance should belong to the class, not to each log. Fix it so it prints:

                    ```text
                    [1] You enter the cave.
                    [2] A bat flutters past.
                    ```
                    """,
                BrokenCode = """
                    GameLog.Instance.Write("You enter the cave.");
                    GameLog.Instance.Write("A bat flutters past.");

                    class GameLog
                    {
                        public GameLog Instance { get; } = new GameLog();

                        public int Lines { get; private set; } = 0;

                        private GameLog()
                        {
                        }

                        public void Write(string text)
                        {
                            Lines++;
                            Console.WriteLine($"[{Lines}] {text}");
                        }
                    }
                    """,
                ExpectedOutput = "[1] You enter the cave.\n[2] A bat flutters past.",
                Hint = "One word is missing from Instance's line. Without it, every log would have an Instance of its own.",
                Solution = """
                    GameLog.Instance.Write("You enter the cave.");
                    GameLog.Instance.Write("A bat flutters past.");

                    class GameLog
                    {
                        public static GameLog Instance { get; } = new GameLog();

                        public int Lines { get; private set; } = 0;

                        private GameLog()
                        {
                        }

                        public void Write(string text)
                        {
                            Lines++;
                            Console.WriteLine($"[{Lines}] {text}");
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a singleton?",
                null,
                ["A class made so only one object of it can exist, reached through a static property such as Instance", "A class with only one method", "A static class", "An object that can only be used once"],
                0,
                "A singleton has a private constructor, so nothing else can make one, and a static Instance holding the one object it makes itself."),
            new QuizQuestion(
                "What stops other code making a second GameLog?",
                null,
                ["The private constructor: new GameLog() outside the class is CS0122", "The static Instance property", "The class's name", "Nothing: anyone can make another"],
                0,
                "Instance gives everyone the one log, but it's the private constructor that stops anyone making another."),
            new QuizQuestion(
                "Combat.Strike(\"Ayla\", 12) writes to GameLog.Instance inside its body. What's the problem?",
                null,
                ["Its parameters don't say it needs a log, so you can't see it, or give it a different one, without reading its body", "It won't compile", "It makes a new log every time", "Static methods can't use singletons"],
                0,
                "That's the hidden-needs problem with global state. Passing the log in as a parameter makes the need plain, and lets a test or a practice arena pass a different log."),
            new QuizQuestion(
                "What's the usual alternative to a singleton?",
                null,
                ["Make one object at the start of the program, and pass it to whatever needs it", "Make a new object in every method that needs one", "Make every member of the class public", "Use a static class instead, with public static fields"],
                0,
                "There's still only one, because only one was made, but the code that uses it says so, and it can be given a different one."),
            new QuizQuestion(
                "When is a single shared object reasonable?",
                null,
                ["When there's truly one of the thing and it holds little or nothing that changes, like the device's clock", "Whenever passing an object around feels like too much typing", "When the class has a lot of state", "Never"],
                0,
                "TimeProvider.System is one shared object because the device has one clock, and it holds nothing of your game's. Your game's changing data is better passed in."),
        ],
        RecapCards =
        [
            new RecapCard("2.6.5.c1", "What is a singleton?", "A class made so only one object of it can exist. Code reaches the one object through a static property, usually called Instance."),
            new RecapCard("2.6.5.c2", "What are a singleton's parts?", "A private constructor, and a public static get-only property holding the one object: public static GameLog Instance { get; } = new GameLog();."),
            new RecapCard("2.6.5.c3", "What does global state cost?", "Hidden needs, hard-to-find blame, no way to have two, and code that's hard to check with a test."),
            new RecapCard("2.6.5.c4", "What's the usual alternative to a singleton?", "Make one object at the start, and pass it to what needs it as a parameter."),
        ],
    };

    private static LessonContent ProjectTheRuleBook() => new()
    {
        LessonId = "2.6.6",
        Concept = """
            **What you'll build:** Emberfall's rule book, the one place that holds the numbers every other part of the game follows. The level cap, the price of a night at the inn, the health formula, and the XP needed for every level from 2 to 60, worked out once as the game starts. Then heroes that follow the rules: each gets a number from the book, gains XP, levels up and rests at the inn, while the player hands out the XP.

            It uses the whole unit, and no new C#: consts, a static readonly table filled by a static constructor, static methods for the formulas, and a static count that numbers every hero. And, as lesson 2.6.5 advised, no singleton.

            **A sample run.** If the player types `200`, `400`, `lots`, `rest` and `done`, it prints:

            ```text
            == EMBERFALL: THE RULE BOOK ==
            Level cap: 60. A night at the inn: 1 gold.
            XP to reach level 2: 165. To reach level 60: 40199.

            H001 Ayla, level 1: 0/165 XP, 104/104 health, 10 gold
            XP to award? (a number, rest or done)
            Ayla gains 200 XP and reaches level 2!
            H001 Ayla, level 2: 35/181 XP, 104/118 health, 10 gold
            XP to award? (a number, rest or done)
            Ayla gains 400 XP and reaches level 4!
            H001 Ayla, level 4: 55/218 XP, 104/146 health, 10 gold
            XP to award? (a number, rest or done)
            Type a number of XP, rest or done.
            XP to award? (a number, rest or done)
            Ayla rests at the inn for 1 gold.
            H001 Ayla, level 4: 55/218 XP, 146/146 health, 9 gold
            XP to award? (a number, rest or done)
            A companion joins: H002 Bram, level 1: 0/165 XP, 124/124 health, 10 gold
            Heroes in the book: 2
            ```

            **The rules the book holds:**

            - The level cap is 60. Heroes start with 10 gold, and a night at the inn costs 1 gold.
            - Health is 50 + level × 14 + Vigour × 10, the rule from lesson 2.1.7.
            - Reaching level 2 takes 165 XP. Each level after takes the one before × 110 / 100, which is 10% more, rounded down.
            - XP left over after a level carries on towards the next. A new level raises a hero's max health, but their health only fills up again at the inn.
            - Every hero gets the next number in the book: H001, H002 and so on.

            **The plan:**

            1. The rule book's numbers, as consts.
            2. The health formula, as a static method.
            3. The XP table, built by a static constructor.
            4. Heroes, numbered by a static count.
            5. Gaining XP and levelling up, as far as the cap.
            6. A night at the inn.
            7. The player hands out XP.
            8. Resting from the menu, and a companion.

            Steps 2 to 6 test the rule book and the heroes with a few calls written at the top of the program, each chosen to try something on purpose. Step 7 swaps them for the player. Each step starts from your code for the step before.
            """,
        UnderTheHood = """
            **Make each thing static on purpose.** The rule book holds rules, and nothing in it changes while the game runs, so nobody needs a RuleBook object: it's a static class. Its simple fixed numbers are consts. Its XP table is an array, so it's static readonly, and filling it takes a loop, so a static constructor does that, once, before the first rule is read. Its formulas only need their parameters, so they're static methods. In Hero, the count of heroes made is the one shared thing that changes, and only Hero's constructor can change it. Everything else belongs to each hero.

            **No singleton.** A singleton is for one object that many parts of a program share. The rule book is shared, but it isn't an object at all, and it has nothing that changes, so a static class is the honest choice. The heroes are ordinary objects, made at the top and used from there.

            **A name for every number.** Hero never says 60, 165 or 14. It asks the rule book. When an expansion raises the cap to 70, one line changes, and the XP table grows to match, because it's built from MaxLevel.

            **Test before the player arrives.** Work each number out by hand first. Ayla, at level 4 with Vigour 4, should have 50 + 56 + 40 = 146 max health. 400 XP at level 2, with 35 already, is 435: 181 takes her to level 3 with 254 left, and 199 takes her to level 4 with 55. If the program disagrees with your sum, one of you is wrong, and finding out which is how bugs get caught. Steps 5 and 6 also try the awkward cases on purpose: two levels from one award, the cap, and a bill too big for the purse.
            """,
        Examples =
        [
            new WorkedExample(
                "Rules, and objects that follow them",
                """
                var bramble = new Mount("Bramble", 3);
                var crag = new Mount("Crag", 9);
                Console.WriteLine(bramble.Describe());
                Console.WriteLine(crag.Describe());
                Console.WriteLine($"Stabling for 3 nights: {Stables.Cost(3)} gold");
                Console.WriteLine($"Mounts in the stables: {Mount.Count}");

                static class Stables
                {
                    public const int NightGold = 2;
                    public const int MaxSpeed = 5;

                    public static int Cost(int nights) => nights * NightGold;
                }

                class Mount
                {
                    public static int Count { get; private set; } = 0;

                    public string Id { get; }
                    public string Name { get; }
                    public int Speed { get; }

                    public Mount(string name, int speed)
                    {
                        Count++;
                        Id = $"M{Count:D2}";
                        Name = name;
                        Speed = Math.Clamp(speed, 1, Stables.MaxSpeed);
                    }

                    public string Describe() => $"{Id} {Name}, speed {Speed}/{Stables.MaxSpeed}";
                }
                """,
                """
                This prints:

                ```text
                M01 Bramble, speed 3/5
                M02 Crag, speed 5/5
                Stabling for 3 nights: 6 gold
                Mounts in the stables: 2
                ```

                The same shape as the rule book, smaller. Stables is a static class of rules: two consts and a formula. Mount is an ordinary class whose constructor numbers each mount from a static count, and keeps the stables' rule that no mount is faster than MaxSpeed, which is why Crag's 9 becomes 5.

                **Try this:** raise MaxSpeed to 10. Crag's line changes, and nothing in Mount has to.
                """),
            new WorkedExample(
                "A word or a number",
                """
                int dummyHealth = 50;
                Console.WriteLine($"The dummy has {dummyHealth} health.");
                while (true)
                {
                    Console.WriteLine("Damage? (a number, mend or done)");
                    string command = (Console.ReadLine() ?? "done").Trim().ToLower();
                    if (command == "done")
                    {
                        break;
                    }

                    if (command == "mend")
                    {
                        dummyHealth = 50;
                    }
                    else if (int.TryParse(command, out int damage) && damage > 0)
                    {
                        dummyHealth = Math.Max(dummyHealth - damage, 0);
                    }
                    else
                    {
                        Console.WriteLine("Type a number, mend or done.");
                        continue;
                    }

                    Console.WriteLine($"The dummy has {dummyHealth} health.");
                }
                """,
                """
                If you type `12`, `oops`, `mend` and `done`, it prints:

                ```text
                The dummy has 50 health.
                Damage? (a number, mend or done)
                The dummy has 38 health.
                Damage? (a number, mend or done)
                Type a number, mend or done.
                Damage? (a number, mend or done)
                The dummy has 50 health.
                Damage? (a number, mend or done)
                ```

                Each answer is checked in turn: done ends the loop, mend is a word the program knows, and anything else must be a whole number above 0, which int.TryParse (lesson 1.4.8) checks. For anything else, continue skips the last line and asks again.

                Reading with `?? "done"` means that when there's nothing more to read, the loop ends instead of asking for ever.

                **Try this:** type `-5`. TryParse reads it, but `damage > 0` refuses it, so the dummy can't be healed by negative damage.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int level = 4;
                int vigour = 4;
                Console.WriteLine(50 + level * 14 + vigour * 10);
                """,
                "What does this print?",
                ["146", "132", "1080", "104"],
                0,
                "Multiplying comes before adding: 4 × 14 is 56 and 4 × 10 is 40, so 50 + 56 + 40 is 146. 104 is the same hero at level 1."),
            new PredictQuestion(
                """
                int[] toReach = [0, 0, 165, 181, 199, 218];
                int level = 2;
                int xp = 35 + 400;
                while (xp >= toReach[level + 1])
                {
                    xp -= toReach[level + 1];
                    level++;
                }
                Console.WriteLine($"Level {level}, {xp} XP");
                """,
                "What does this print?",
                ["Level 4, 55 XP", "Level 3, 254 XP", "Level 2, 435 XP", "Level 5, 0 XP"],
                0,
                "435 covers level 3's 181, leaving 254. That covers level 4's 199, leaving 55, which isn't enough for level 5's 218, so the loop stops."),
            new PredictQuestion(
                """
                int made = 7;
                Console.WriteLine($"H{made:D3}");
                """,
                "What does this print?",
                ["H007", "H7", "H700", "H{7:D3}"],
                0,
                "D3 pads a whole number with zeros to three digits, so 7 becomes 007."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.6.6.e1",
                Tier = ExerciseTier.Core,
                Title = "Step 1: the rule book's numbers",
                Prompt = """
                    Without looking back, write a program that starts with the comment `// Emberfall: the rule book`. Write a static class `RuleBook` with three public consts: `MaxLevel` (60), `StartingGold` (10) and `InnNightGold` (1). Print the book's title, and a line made from the consts:

                    ```text
                    == EMBERFALL: THE RULE BOOK ==
                    Level cap: 60. A night at the inn: 1 gold.
                    ```
                    """,
                ExpectedOutput = "== EMBERFALL: THE RULE BOOK ==\nLevel cap: 60. A night at the inn: 1 gold.",
                MustContain = ["// Emberfall: the rule book", "static class RuleBook", "public const int MaxLevel = 60;", "public const int StartingGold = 10;", "public const int InnNightGold = 1;"],
                MustNotContain = ["cap: 60", "inn: 1 gold"],
                Hint = "Three lines of the shape public const int MaxLevel = 60; inside the class. At the top, read them as RuleBook.MaxLevel and RuleBook.InnNightGold.",
                Solution = """
                    // Emberfall: the rule book
                    Console.WriteLine("== EMBERFALL: THE RULE BOOK ==");
                    Console.WriteLine($"Level cap: {RuleBook.MaxLevel}. A night at the inn: {RuleBook.InnNightGold} gold.");

                    static class RuleBook
                    {
                        public const int MaxLevel = 60;
                        public const int StartingGold = 10;
                        public const int InnNightGold = 1;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.6.6.e2",
                Tier = ExerciseTier.Core,
                Title = "Step 2: the health formula",
                Prompt = """
                    Give the health formula's numbers names too. Add public consts `BaseHealth` (50), `HealthPerLevel` (14) and `HealthPerVigour` (10) to RuleBook, and a static method `MaxHealth(int level, int vigour)` that uses them. Test it under the first two lines, for level 1 with Vigour 4, and for the level cap with Vigour 10:

                    ```text
                    == EMBERFALL: THE RULE BOOK ==
                    Level cap: 60. A night at the inn: 1 gold.
                    Health at level 1 with Vigour 4: 104
                    Health at level 60 with Vigour 10: 990
                    ```
                    """,
                StarterCode = """
                    // Emberfall: the rule book
                    Console.WriteLine("== EMBERFALL: THE RULE BOOK ==");
                    Console.WriteLine($"Level cap: {RuleBook.MaxLevel}. A night at the inn: {RuleBook.InnNightGold} gold.");

                    static class RuleBook
                    {
                        public const int MaxLevel = 60;
                        public const int StartingGold = 10;
                        public const int InnNightGold = 1;
                    }
                    """,
                ExpectedOutput = "== EMBERFALL: THE RULE BOOK ==\nLevel cap: 60. A night at the inn: 1 gold.\nHealth at level 1 with Vigour 4: 104\nHealth at level 60 with Vigour 10: 990",
                MustContain = ["public const int BaseHealth = 50;", "public const int HealthPerLevel = 14;", "public const int HealthPerVigour = 10;", "public static int MaxHealth(int level, int vigour)"],
                MustNotContain = ["104", "990", "* 14", "* 10"],
                Hint = "MaxHealth can be one line with =>: BaseHealth + level * HealthPerLevel + vigour * HealthPerVigour. The second test can pass RuleBook.MaxLevel as the level.",
                Solution = """
                    // Emberfall: the rule book
                    Console.WriteLine("== EMBERFALL: THE RULE BOOK ==");
                    Console.WriteLine($"Level cap: {RuleBook.MaxLevel}. A night at the inn: {RuleBook.InnNightGold} gold.");
                    Console.WriteLine($"Health at level 1 with Vigour 4: {RuleBook.MaxHealth(1, 4)}");
                    Console.WriteLine($"Health at level {RuleBook.MaxLevel} with Vigour 10: {RuleBook.MaxHealth(RuleBook.MaxLevel, 10)}");

                    static class RuleBook
                    {
                        public const int MaxLevel = 60;
                        public const int StartingGold = 10;
                        public const int InnNightGold = 1;
                        public const int BaseHealth = 50;
                        public const int HealthPerLevel = 14;
                        public const int HealthPerVigour = 10;

                        public static int MaxHealth(int level, int vigour) => BaseHealth + level * HealthPerLevel + vigour * HealthPerVigour;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.6.6.e3",
                Tier = ExerciseTier.Core,
                Title = "Step 3: the XP table",
                Prompt = """
                    Add public consts `FirstLevelXp` (165) and `XpGrowthPercent` (110), and a private static readonly array `_xpToReach` with room for every level up to MaxLevel. A static constructor fills it: level 2 needs FirstLevelXp, and each level after needs the one before × XpGrowthPercent / 100. Add a static method `XpToReach(int level)`.

                    Replace the two health tests with one line about the table:

                    ```text
                    == EMBERFALL: THE RULE BOOK ==
                    Level cap: 60. A night at the inn: 1 gold.
                    XP to reach level 2: 165. To reach level 60: 40199.
                    ```
                    """,
                StarterCode = """
                    // Emberfall: the rule book
                    Console.WriteLine("== EMBERFALL: THE RULE BOOK ==");
                    Console.WriteLine($"Level cap: {RuleBook.MaxLevel}. A night at the inn: {RuleBook.InnNightGold} gold.");
                    Console.WriteLine($"Health at level 1 with Vigour 4: {RuleBook.MaxHealth(1, 4)}");
                    Console.WriteLine($"Health at level {RuleBook.MaxLevel} with Vigour 10: {RuleBook.MaxHealth(RuleBook.MaxLevel, 10)}");

                    static class RuleBook
                    {
                        public const int MaxLevel = 60;
                        public const int StartingGold = 10;
                        public const int InnNightGold = 1;
                        public const int BaseHealth = 50;
                        public const int HealthPerLevel = 14;
                        public const int HealthPerVigour = 10;

                        public static int MaxHealth(int level, int vigour) => BaseHealth + level * HealthPerLevel + vigour * HealthPerVigour;
                    }
                    """,
                ExpectedOutput = "== EMBERFALL: THE RULE BOOK ==\nLevel cap: 60. A night at the inn: 1 gold.\nXP to reach level 2: 165. To reach level 60: 40199.",
                MustContain = ["public const int FirstLevelXp = 165;", "public const int XpGrowthPercent = 110;", "private static readonly int[] _xpToReach", "static RuleBook()"],
                MustNotContain = ["40199"],
                Hint = "new int[MaxLevel + 1] has indexes 0 to 60, one for each level. The static constructor sets index 2, then a for loop runs from 3 to MaxLevel.",
                Solution = """
                    // Emberfall: the rule book
                    Console.WriteLine("== EMBERFALL: THE RULE BOOK ==");
                    Console.WriteLine($"Level cap: {RuleBook.MaxLevel}. A night at the inn: {RuleBook.InnNightGold} gold.");
                    Console.WriteLine($"XP to reach level 2: {RuleBook.XpToReach(2)}. To reach level {RuleBook.MaxLevel}: {RuleBook.XpToReach(RuleBook.MaxLevel)}.");

                    static class RuleBook
                    {
                        public const int MaxLevel = 60;
                        public const int StartingGold = 10;
                        public const int InnNightGold = 1;
                        public const int BaseHealth = 50;
                        public const int HealthPerLevel = 14;
                        public const int HealthPerVigour = 10;
                        public const int FirstLevelXp = 165;
                        public const int XpGrowthPercent = 110;

                        private static readonly int[] _xpToReach = new int[MaxLevel + 1];

                        static RuleBook()
                        {
                            _xpToReach[2] = FirstLevelXp;
                            for (int level = 3; level <= MaxLevel; level++)
                            {
                                _xpToReach[level] = _xpToReach[level - 1] * XpGrowthPercent / 100;
                            }
                        }

                        public static int XpToReach(int level) => _xpToReach[level];

                        public static int MaxHealth(int level, int vigour) => BaseHealth + level * HealthPerLevel + vigour * HealthPerVigour;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.6.6.e4",
                Tier = ExerciseTier.Core,
                Title = "Step 4: heroes, numbered",
                Prompt = """
                    Add a class `Hero` with:

                    - a static `Made` that only Hero can change, starting at 0;
                    - get-only `Id`, `Name` and `Vigour`;
                    - `Level` (1), `Xp` (0), `Health` and `Gold` (RuleBook.StartingGold), which only Hero can change;
                    - a computed `MaxHealth`, from the rule book's formula;
                    - a constructor `Hero(string name, int vigour)` that counts the hero, makes its Id from the count, like `H001`, and starts its health at its max;
                    - `Describe()`, which hands back a line like the ones below, with the XP needed for the next level.

                    Under the rule book's lines, print an empty line, then make Ayla (Vigour 4) and Bram (Vigour 6) and describe them:

                    ```text
                    == EMBERFALL: THE RULE BOOK ==
                    Level cap: 60. A night at the inn: 1 gold.
                    XP to reach level 2: 165. To reach level 60: 40199.

                    H001 Ayla, level 1: 0/165 XP, 104/104 health, 10 gold
                    H002 Bram, level 1: 0/165 XP, 124/124 health, 10 gold
                    Heroes in the book: 2
                    ```
                    """,
                StarterCode = """
                    // Emberfall: the rule book
                    Console.WriteLine("== EMBERFALL: THE RULE BOOK ==");
                    Console.WriteLine($"Level cap: {RuleBook.MaxLevel}. A night at the inn: {RuleBook.InnNightGold} gold.");
                    Console.WriteLine($"XP to reach level 2: {RuleBook.XpToReach(2)}. To reach level {RuleBook.MaxLevel}: {RuleBook.XpToReach(RuleBook.MaxLevel)}.");

                    static class RuleBook
                    {
                        public const int MaxLevel = 60;
                        public const int StartingGold = 10;
                        public const int InnNightGold = 1;
                        public const int BaseHealth = 50;
                        public const int HealthPerLevel = 14;
                        public const int HealthPerVigour = 10;
                        public const int FirstLevelXp = 165;
                        public const int XpGrowthPercent = 110;

                        private static readonly int[] _xpToReach = new int[MaxLevel + 1];

                        static RuleBook()
                        {
                            _xpToReach[2] = FirstLevelXp;
                            for (int level = 3; level <= MaxLevel; level++)
                            {
                                _xpToReach[level] = _xpToReach[level - 1] * XpGrowthPercent / 100;
                            }
                        }

                        public static int XpToReach(int level) => _xpToReach[level];

                        public static int MaxHealth(int level, int vigour) => BaseHealth + level * HealthPerLevel + vigour * HealthPerVigour;
                    }
                    """,
                ExpectedOutput = "== EMBERFALL: THE RULE BOOK ==\nLevel cap: 60. A night at the inn: 1 gold.\nXP to reach level 2: 165. To reach level 60: 40199.\n\nH001 Ayla, level 1: 0/165 XP, 104/104 health, 10 gold\nH002 Bram, level 1: 0/165 XP, 124/124 health, 10 gold\nHeroes in the book: 2",
                MustContain = ["public static int Made { get; private set; }", "RuleBook.StartingGold", "RuleBook.MaxHealth(Level, Vigour)", ":D3}"],
                MustNotContain = ["H001", "H002", "104/104"],
                Hint = "The constructor does Made++ first, then Id = $\"H{Made:D3}\";. MaxHealth is computed with =>, so it always follows the hero's Level and Vigour.",
                Solution = """
                    // Emberfall: the rule book
                    Console.WriteLine("== EMBERFALL: THE RULE BOOK ==");
                    Console.WriteLine($"Level cap: {RuleBook.MaxLevel}. A night at the inn: {RuleBook.InnNightGold} gold.");
                    Console.WriteLine($"XP to reach level 2: {RuleBook.XpToReach(2)}. To reach level {RuleBook.MaxLevel}: {RuleBook.XpToReach(RuleBook.MaxLevel)}.");
                    Console.WriteLine();

                    var ayla = new Hero("Ayla", 4);
                    var bram = new Hero("Bram", 6);
                    Console.WriteLine(ayla.Describe());
                    Console.WriteLine(bram.Describe());
                    Console.WriteLine($"Heroes in the book: {Hero.Made}");

                    static class RuleBook
                    {
                        public const int MaxLevel = 60;
                        public const int StartingGold = 10;
                        public const int InnNightGold = 1;
                        public const int BaseHealth = 50;
                        public const int HealthPerLevel = 14;
                        public const int HealthPerVigour = 10;
                        public const int FirstLevelXp = 165;
                        public const int XpGrowthPercent = 110;

                        private static readonly int[] _xpToReach = new int[MaxLevel + 1];

                        static RuleBook()
                        {
                            _xpToReach[2] = FirstLevelXp;
                            for (int level = 3; level <= MaxLevel; level++)
                            {
                                _xpToReach[level] = _xpToReach[level - 1] * XpGrowthPercent / 100;
                            }
                        }

                        public static int XpToReach(int level) => _xpToReach[level];

                        public static int MaxHealth(int level, int vigour) => BaseHealth + level * HealthPerLevel + vigour * HealthPerVigour;
                    }

                    class Hero
                    {
                        public static int Made { get; private set; } = 0;

                        public string Id { get; }
                        public string Name { get; }
                        public int Vigour { get; }
                        public int Level { get; private set; } = 1;
                        public int Xp { get; private set; } = 0;
                        public int Health { get; private set; }
                        public int Gold { get; private set; } = RuleBook.StartingGold;
                        public int MaxHealth => RuleBook.MaxHealth(Level, Vigour);

                        public Hero(string name, int vigour)
                        {
                            Made++;
                            Id = $"H{Made:D3}";
                            Name = name;
                            Vigour = vigour;
                            Health = MaxHealth;
                        }

                        public string Describe() => $"{Id} {Name}, level {Level}: {Xp}/{RuleBook.XpToReach(Level + 1)} XP, {Health}/{MaxHealth} health, {Gold} gold";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.6.6.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Step 5: gaining XP",
                Prompt = """
                    Add `GainXp(int amount)` to Hero. It adds the XP, then, while the hero isn't at the cap and has enough for the next level, takes that level's XP off and goes up a level. A hero who reaches the cap keeps no XP. It prints one line: whether the hero reached a new level, or just gained the XP. A hero already at the cap gains nothing, and says so.

                    Change Describe so a hero at the cap shows `max level` instead of their XP. Then, under the last test, try the awkward cases: Ayla gains 200, 400 and 50; Bram gains 500_000, then 10:

                    ```text
                    == EMBERFALL: THE RULE BOOK ==
                    Level cap: 60. A night at the inn: 1 gold.
                    XP to reach level 2: 165. To reach level 60: 40199.

                    H001 Ayla, level 1: 0/165 XP, 104/104 health, 10 gold
                    H002 Bram, level 1: 0/165 XP, 124/124 health, 10 gold
                    Heroes in the book: 2
                    Ayla gains 200 XP and reaches level 2!
                    Ayla gains 400 XP and reaches level 4!
                    Ayla gains 50 XP.
                    H001 Ayla, level 4: 105/218 XP, 104/146 health, 10 gold
                    Bram gains 500000 XP and reaches level 60!
                    Bram is already at the level cap.
                    H002 Bram, level 60: max level, 124/950 health, 10 gold
                    ```
                    """,
                StarterCode = """
                    // Emberfall: the rule book
                    Console.WriteLine("== EMBERFALL: THE RULE BOOK ==");
                    Console.WriteLine($"Level cap: {RuleBook.MaxLevel}. A night at the inn: {RuleBook.InnNightGold} gold.");
                    Console.WriteLine($"XP to reach level 2: {RuleBook.XpToReach(2)}. To reach level {RuleBook.MaxLevel}: {RuleBook.XpToReach(RuleBook.MaxLevel)}.");
                    Console.WriteLine();

                    var ayla = new Hero("Ayla", 4);
                    var bram = new Hero("Bram", 6);
                    Console.WriteLine(ayla.Describe());
                    Console.WriteLine(bram.Describe());
                    Console.WriteLine($"Heroes in the book: {Hero.Made}");

                    static class RuleBook
                    {
                        public const int MaxLevel = 60;
                        public const int StartingGold = 10;
                        public const int InnNightGold = 1;
                        public const int BaseHealth = 50;
                        public const int HealthPerLevel = 14;
                        public const int HealthPerVigour = 10;
                        public const int FirstLevelXp = 165;
                        public const int XpGrowthPercent = 110;

                        private static readonly int[] _xpToReach = new int[MaxLevel + 1];

                        static RuleBook()
                        {
                            _xpToReach[2] = FirstLevelXp;
                            for (int level = 3; level <= MaxLevel; level++)
                            {
                                _xpToReach[level] = _xpToReach[level - 1] * XpGrowthPercent / 100;
                            }
                        }

                        public static int XpToReach(int level) => _xpToReach[level];

                        public static int MaxHealth(int level, int vigour) => BaseHealth + level * HealthPerLevel + vigour * HealthPerVigour;
                    }

                    class Hero
                    {
                        public static int Made { get; private set; } = 0;

                        public string Id { get; }
                        public string Name { get; }
                        public int Vigour { get; }
                        public int Level { get; private set; } = 1;
                        public int Xp { get; private set; } = 0;
                        public int Health { get; private set; }
                        public int Gold { get; private set; } = RuleBook.StartingGold;
                        public int MaxHealth => RuleBook.MaxHealth(Level, Vigour);

                        public Hero(string name, int vigour)
                        {
                            Made++;
                            Id = $"H{Made:D3}";
                            Name = name;
                            Vigour = vigour;
                            Health = MaxHealth;
                        }

                        public string Describe() => $"{Id} {Name}, level {Level}: {Xp}/{RuleBook.XpToReach(Level + 1)} XP, {Health}/{MaxHealth} health, {Gold} gold";
                    }
                    """,
                ExpectedOutput = "== EMBERFALL: THE RULE BOOK ==\nLevel cap: 60. A night at the inn: 1 gold.\nXP to reach level 2: 165. To reach level 60: 40199.\n\nH001 Ayla, level 1: 0/165 XP, 104/104 health, 10 gold\nH002 Bram, level 1: 0/165 XP, 124/124 health, 10 gold\nHeroes in the book: 2\nAyla gains 200 XP and reaches level 2!\nAyla gains 400 XP and reaches level 4!\nAyla gains 50 XP.\nH001 Ayla, level 4: 105/218 XP, 104/146 health, 10 gold\nBram gains 500000 XP and reaches level 60!\nBram is already at the level cap.\nH002 Bram, level 60: max level, 124/950 health, 10 gold",
                MustContain = ["public void GainXp(int amount)", "RuleBook.XpToReach(Level + 1)", "\"max level\""],
                MustNotContain = ["reaches level 4", "105/218"],
                Hint = "Keep the starting level in a variable, so after the while loop you can tell whether it changed. The loop's condition checks both Level < RuleBook.MaxLevel and Xp >= RuleBook.XpToReach(Level + 1).",
                Solution = """
                    // Emberfall: the rule book
                    Console.WriteLine("== EMBERFALL: THE RULE BOOK ==");
                    Console.WriteLine($"Level cap: {RuleBook.MaxLevel}. A night at the inn: {RuleBook.InnNightGold} gold.");
                    Console.WriteLine($"XP to reach level 2: {RuleBook.XpToReach(2)}. To reach level {RuleBook.MaxLevel}: {RuleBook.XpToReach(RuleBook.MaxLevel)}.");
                    Console.WriteLine();

                    var ayla = new Hero("Ayla", 4);
                    var bram = new Hero("Bram", 6);
                    Console.WriteLine(ayla.Describe());
                    Console.WriteLine(bram.Describe());
                    Console.WriteLine($"Heroes in the book: {Hero.Made}");

                    ayla.GainXp(200);
                    ayla.GainXp(400);
                    ayla.GainXp(50);
                    Console.WriteLine(ayla.Describe());
                    bram.GainXp(500_000);
                    bram.GainXp(10);
                    Console.WriteLine(bram.Describe());

                    static class RuleBook
                    {
                        public const int MaxLevel = 60;
                        public const int StartingGold = 10;
                        public const int InnNightGold = 1;
                        public const int BaseHealth = 50;
                        public const int HealthPerLevel = 14;
                        public const int HealthPerVigour = 10;
                        public const int FirstLevelXp = 165;
                        public const int XpGrowthPercent = 110;

                        private static readonly int[] _xpToReach = new int[MaxLevel + 1];

                        static RuleBook()
                        {
                            _xpToReach[2] = FirstLevelXp;
                            for (int level = 3; level <= MaxLevel; level++)
                            {
                                _xpToReach[level] = _xpToReach[level - 1] * XpGrowthPercent / 100;
                            }
                        }

                        public static int XpToReach(int level) => _xpToReach[level];

                        public static int MaxHealth(int level, int vigour) => BaseHealth + level * HealthPerLevel + vigour * HealthPerVigour;
                    }

                    class Hero
                    {
                        public static int Made { get; private set; } = 0;

                        public string Id { get; }
                        public string Name { get; }
                        public int Vigour { get; }
                        public int Level { get; private set; } = 1;
                        public int Xp { get; private set; } = 0;
                        public int Health { get; private set; }
                        public int Gold { get; private set; } = RuleBook.StartingGold;
                        public int MaxHealth => RuleBook.MaxHealth(Level, Vigour);

                        public Hero(string name, int vigour)
                        {
                            Made++;
                            Id = $"H{Made:D3}";
                            Name = name;
                            Vigour = vigour;
                            Health = MaxHealth;
                        }

                        public void GainXp(int amount)
                        {
                            if (Level == RuleBook.MaxLevel)
                            {
                                Console.WriteLine($"{Name} is already at the level cap.");
                                return;
                            }

                            int startLevel = Level;
                            Xp += amount;
                            while (Level < RuleBook.MaxLevel && Xp >= RuleBook.XpToReach(Level + 1))
                            {
                                Xp -= RuleBook.XpToReach(Level + 1);
                                Level++;
                            }

                            if (Level == RuleBook.MaxLevel)
                            {
                                Xp = 0;
                            }

                            Console.WriteLine(Level > startLevel ? $"{Name} gains {amount} XP and reaches level {Level}!" : $"{Name} gains {amount} XP.");
                        }

                        public string Describe()
                        {
                            string xp = Level == RuleBook.MaxLevel ? "max level" : $"{Xp}/{RuleBook.XpToReach(Level + 1)} XP";
                            return $"{Id} {Name}, level {Level}: {xp}, {Health}/{MaxHealth} health, {Gold} gold";
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.6.6.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Step 6: a night at the inn",
                Prompt = """
                    Add `Rest(int nights = 1)` to Hero. It costs nights × the inn's price. If the hero can't pay, it says so and changes nothing. Otherwise the hero pays, their health fills up to their max, and it says what they paid.

                    Under the last test, Ayla rests for a night, and Bram tries 11 nights, then 3:

                    ```text
                    == EMBERFALL: THE RULE BOOK ==
                    Level cap: 60. A night at the inn: 1 gold.
                    XP to reach level 2: 165. To reach level 60: 40199.

                    H001 Ayla, level 1: 0/165 XP, 104/104 health, 10 gold
                    H002 Bram, level 1: 0/165 XP, 124/124 health, 10 gold
                    Heroes in the book: 2
                    Ayla gains 200 XP and reaches level 2!
                    Ayla gains 400 XP and reaches level 4!
                    Ayla gains 50 XP.
                    H001 Ayla, level 4: 105/218 XP, 104/146 health, 10 gold
                    Bram gains 500000 XP and reaches level 60!
                    Bram is already at the level cap.
                    H002 Bram, level 60: max level, 124/950 health, 10 gold
                    Ayla rests at the inn for 1 gold.
                    H001 Ayla, level 4: 105/218 XP, 146/146 health, 9 gold
                    Bram can't afford 11 gold for the inn.
                    Bram rests at the inn for 3 gold.
                    H002 Bram, level 60: max level, 950/950 health, 7 gold
                    ```
                    """,
                StarterCode = """
                    // Emberfall: the rule book
                    Console.WriteLine("== EMBERFALL: THE RULE BOOK ==");
                    Console.WriteLine($"Level cap: {RuleBook.MaxLevel}. A night at the inn: {RuleBook.InnNightGold} gold.");
                    Console.WriteLine($"XP to reach level 2: {RuleBook.XpToReach(2)}. To reach level {RuleBook.MaxLevel}: {RuleBook.XpToReach(RuleBook.MaxLevel)}.");
                    Console.WriteLine();

                    var ayla = new Hero("Ayla", 4);
                    var bram = new Hero("Bram", 6);
                    Console.WriteLine(ayla.Describe());
                    Console.WriteLine(bram.Describe());
                    Console.WriteLine($"Heroes in the book: {Hero.Made}");

                    ayla.GainXp(200);
                    ayla.GainXp(400);
                    ayla.GainXp(50);
                    Console.WriteLine(ayla.Describe());
                    bram.GainXp(500_000);
                    bram.GainXp(10);
                    Console.WriteLine(bram.Describe());

                    static class RuleBook
                    {
                        public const int MaxLevel = 60;
                        public const int StartingGold = 10;
                        public const int InnNightGold = 1;
                        public const int BaseHealth = 50;
                        public const int HealthPerLevel = 14;
                        public const int HealthPerVigour = 10;
                        public const int FirstLevelXp = 165;
                        public const int XpGrowthPercent = 110;

                        private static readonly int[] _xpToReach = new int[MaxLevel + 1];

                        static RuleBook()
                        {
                            _xpToReach[2] = FirstLevelXp;
                            for (int level = 3; level <= MaxLevel; level++)
                            {
                                _xpToReach[level] = _xpToReach[level - 1] * XpGrowthPercent / 100;
                            }
                        }

                        public static int XpToReach(int level) => _xpToReach[level];

                        public static int MaxHealth(int level, int vigour) => BaseHealth + level * HealthPerLevel + vigour * HealthPerVigour;
                    }

                    class Hero
                    {
                        public static int Made { get; private set; } = 0;

                        public string Id { get; }
                        public string Name { get; }
                        public int Vigour { get; }
                        public int Level { get; private set; } = 1;
                        public int Xp { get; private set; } = 0;
                        public int Health { get; private set; }
                        public int Gold { get; private set; } = RuleBook.StartingGold;
                        public int MaxHealth => RuleBook.MaxHealth(Level, Vigour);

                        public Hero(string name, int vigour)
                        {
                            Made++;
                            Id = $"H{Made:D3}";
                            Name = name;
                            Vigour = vigour;
                            Health = MaxHealth;
                        }

                        public void GainXp(int amount)
                        {
                            if (Level == RuleBook.MaxLevel)
                            {
                                Console.WriteLine($"{Name} is already at the level cap.");
                                return;
                            }

                            int startLevel = Level;
                            Xp += amount;
                            while (Level < RuleBook.MaxLevel && Xp >= RuleBook.XpToReach(Level + 1))
                            {
                                Xp -= RuleBook.XpToReach(Level + 1);
                                Level++;
                            }

                            if (Level == RuleBook.MaxLevel)
                            {
                                Xp = 0;
                            }

                            Console.WriteLine(Level > startLevel ? $"{Name} gains {amount} XP and reaches level {Level}!" : $"{Name} gains {amount} XP.");
                        }

                        public string Describe()
                        {
                            string xp = Level == RuleBook.MaxLevel ? "max level" : $"{Xp}/{RuleBook.XpToReach(Level + 1)} XP";
                            return $"{Id} {Name}, level {Level}: {xp}, {Health}/{MaxHealth} health, {Gold} gold";
                        }
                    }
                    """,
                ExpectedOutput = "== EMBERFALL: THE RULE BOOK ==\nLevel cap: 60. A night at the inn: 1 gold.\nXP to reach level 2: 165. To reach level 60: 40199.\n\nH001 Ayla, level 1: 0/165 XP, 104/104 health, 10 gold\nH002 Bram, level 1: 0/165 XP, 124/124 health, 10 gold\nHeroes in the book: 2\nAyla gains 200 XP and reaches level 2!\nAyla gains 400 XP and reaches level 4!\nAyla gains 50 XP.\nH001 Ayla, level 4: 105/218 XP, 104/146 health, 10 gold\nBram gains 500000 XP and reaches level 60!\nBram is already at the level cap.\nH002 Bram, level 60: max level, 124/950 health, 10 gold\nAyla rests at the inn for 1 gold.\nH001 Ayla, level 4: 105/218 XP, 146/146 health, 9 gold\nBram can't afford 11 gold for the inn.\nBram rests at the inn for 3 gold.\nH002 Bram, level 60: max level, 950/950 health, 7 gold",
                MustContain = ["public void Rest(int nights = 1)", "RuleBook.InnNightGold"],
                MustNotContain = ["146/146", "for 1 gold"],
                Hint = "Work out the cost first, in a local variable. The guard clause comes next: if the cost is more than Gold, say so and return.",
                Solution = """
                    // Emberfall: the rule book
                    Console.WriteLine("== EMBERFALL: THE RULE BOOK ==");
                    Console.WriteLine($"Level cap: {RuleBook.MaxLevel}. A night at the inn: {RuleBook.InnNightGold} gold.");
                    Console.WriteLine($"XP to reach level 2: {RuleBook.XpToReach(2)}. To reach level {RuleBook.MaxLevel}: {RuleBook.XpToReach(RuleBook.MaxLevel)}.");
                    Console.WriteLine();

                    var ayla = new Hero("Ayla", 4);
                    var bram = new Hero("Bram", 6);
                    Console.WriteLine(ayla.Describe());
                    Console.WriteLine(bram.Describe());
                    Console.WriteLine($"Heroes in the book: {Hero.Made}");

                    ayla.GainXp(200);
                    ayla.GainXp(400);
                    ayla.GainXp(50);
                    Console.WriteLine(ayla.Describe());
                    bram.GainXp(500_000);
                    bram.GainXp(10);
                    Console.WriteLine(bram.Describe());

                    ayla.Rest();
                    Console.WriteLine(ayla.Describe());
                    bram.Rest(11);
                    bram.Rest(3);
                    Console.WriteLine(bram.Describe());

                    static class RuleBook
                    {
                        public const int MaxLevel = 60;
                        public const int StartingGold = 10;
                        public const int InnNightGold = 1;
                        public const int BaseHealth = 50;
                        public const int HealthPerLevel = 14;
                        public const int HealthPerVigour = 10;
                        public const int FirstLevelXp = 165;
                        public const int XpGrowthPercent = 110;

                        private static readonly int[] _xpToReach = new int[MaxLevel + 1];

                        static RuleBook()
                        {
                            _xpToReach[2] = FirstLevelXp;
                            for (int level = 3; level <= MaxLevel; level++)
                            {
                                _xpToReach[level] = _xpToReach[level - 1] * XpGrowthPercent / 100;
                            }
                        }

                        public static int XpToReach(int level) => _xpToReach[level];

                        public static int MaxHealth(int level, int vigour) => BaseHealth + level * HealthPerLevel + vigour * HealthPerVigour;
                    }

                    class Hero
                    {
                        public static int Made { get; private set; } = 0;

                        public string Id { get; }
                        public string Name { get; }
                        public int Vigour { get; }
                        public int Level { get; private set; } = 1;
                        public int Xp { get; private set; } = 0;
                        public int Health { get; private set; }
                        public int Gold { get; private set; } = RuleBook.StartingGold;
                        public int MaxHealth => RuleBook.MaxHealth(Level, Vigour);

                        public Hero(string name, int vigour)
                        {
                            Made++;
                            Id = $"H{Made:D3}";
                            Name = name;
                            Vigour = vigour;
                            Health = MaxHealth;
                        }

                        public void GainXp(int amount)
                        {
                            if (Level == RuleBook.MaxLevel)
                            {
                                Console.WriteLine($"{Name} is already at the level cap.");
                                return;
                            }

                            int startLevel = Level;
                            Xp += amount;
                            while (Level < RuleBook.MaxLevel && Xp >= RuleBook.XpToReach(Level + 1))
                            {
                                Xp -= RuleBook.XpToReach(Level + 1);
                                Level++;
                            }

                            if (Level == RuleBook.MaxLevel)
                            {
                                Xp = 0;
                            }

                            Console.WriteLine(Level > startLevel ? $"{Name} gains {amount} XP and reaches level {Level}!" : $"{Name} gains {amount} XP.");
                        }

                        public void Rest(int nights = 1)
                        {
                            int cost = nights * RuleBook.InnNightGold;
                            if (cost > Gold)
                            {
                                Console.WriteLine($"{Name} can't afford {cost} gold for the inn.");
                                return;
                            }

                            Gold -= cost;
                            Health = MaxHealth;
                            Console.WriteLine($"{Name} rests at the inn for {cost} gold.");
                        }

                        public string Describe()
                        {
                            string xp = Level == RuleBook.MaxLevel ? "max level" : $"{Xp}/{RuleBook.XpToReach(Level + 1)} XP";
                            return $"{Id} {Name}, level {Level}: {xp}, {Health}/{MaxHealth} health, {Gold} gold";
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.6.6.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Step 7: the player hands out XP",
                Prompt = """
                    The rule book and the heroes have passed their tests, so swap the tests for the player. After the rule book's lines and the empty line, make Ayla and describe her. Then ask `XP to award? (a number or done)` until the player types `done`. A whole number above 0 is XP for Ayla, followed by her line. Anything else gets `Type a number of XP, or done.`, and the question again.

                    If the player types `200`, `400`, `lots` and `done`:

                    ```text
                    == EMBERFALL: THE RULE BOOK ==
                    Level cap: 60. A night at the inn: 1 gold.
                    XP to reach level 2: 165. To reach level 60: 40199.

                    H001 Ayla, level 1: 0/165 XP, 104/104 health, 10 gold
                    XP to award? (a number or done)
                    Ayla gains 200 XP and reaches level 2!
                    H001 Ayla, level 2: 35/181 XP, 104/118 health, 10 gold
                    XP to award? (a number or done)
                    Ayla gains 400 XP and reaches level 4!
                    H001 Ayla, level 4: 55/218 XP, 104/146 health, 10 gold
                    XP to award? (a number or done)
                    Type a number of XP, or done.
                    XP to award? (a number or done)
                    ```
                    """,
                StarterCode = """
                    // Emberfall: the rule book
                    Console.WriteLine("== EMBERFALL: THE RULE BOOK ==");
                    Console.WriteLine($"Level cap: {RuleBook.MaxLevel}. A night at the inn: {RuleBook.InnNightGold} gold.");
                    Console.WriteLine($"XP to reach level 2: {RuleBook.XpToReach(2)}. To reach level {RuleBook.MaxLevel}: {RuleBook.XpToReach(RuleBook.MaxLevel)}.");
                    Console.WriteLine();

                    var ayla = new Hero("Ayla", 4);
                    var bram = new Hero("Bram", 6);
                    Console.WriteLine(ayla.Describe());
                    Console.WriteLine(bram.Describe());
                    Console.WriteLine($"Heroes in the book: {Hero.Made}");

                    ayla.GainXp(200);
                    ayla.GainXp(400);
                    ayla.GainXp(50);
                    Console.WriteLine(ayla.Describe());
                    bram.GainXp(500_000);
                    bram.GainXp(10);
                    Console.WriteLine(bram.Describe());

                    ayla.Rest();
                    Console.WriteLine(ayla.Describe());
                    bram.Rest(11);
                    bram.Rest(3);
                    Console.WriteLine(bram.Describe());

                    static class RuleBook
                    {
                        public const int MaxLevel = 60;
                        public const int StartingGold = 10;
                        public const int InnNightGold = 1;
                        public const int BaseHealth = 50;
                        public const int HealthPerLevel = 14;
                        public const int HealthPerVigour = 10;
                        public const int FirstLevelXp = 165;
                        public const int XpGrowthPercent = 110;

                        private static readonly int[] _xpToReach = new int[MaxLevel + 1];

                        static RuleBook()
                        {
                            _xpToReach[2] = FirstLevelXp;
                            for (int level = 3; level <= MaxLevel; level++)
                            {
                                _xpToReach[level] = _xpToReach[level - 1] * XpGrowthPercent / 100;
                            }
                        }

                        public static int XpToReach(int level) => _xpToReach[level];

                        public static int MaxHealth(int level, int vigour) => BaseHealth + level * HealthPerLevel + vigour * HealthPerVigour;
                    }

                    class Hero
                    {
                        public static int Made { get; private set; } = 0;

                        public string Id { get; }
                        public string Name { get; }
                        public int Vigour { get; }
                        public int Level { get; private set; } = 1;
                        public int Xp { get; private set; } = 0;
                        public int Health { get; private set; }
                        public int Gold { get; private set; } = RuleBook.StartingGold;
                        public int MaxHealth => RuleBook.MaxHealth(Level, Vigour);

                        public Hero(string name, int vigour)
                        {
                            Made++;
                            Id = $"H{Made:D3}";
                            Name = name;
                            Vigour = vigour;
                            Health = MaxHealth;
                        }

                        public void GainXp(int amount)
                        {
                            if (Level == RuleBook.MaxLevel)
                            {
                                Console.WriteLine($"{Name} is already at the level cap.");
                                return;
                            }

                            int startLevel = Level;
                            Xp += amount;
                            while (Level < RuleBook.MaxLevel && Xp >= RuleBook.XpToReach(Level + 1))
                            {
                                Xp -= RuleBook.XpToReach(Level + 1);
                                Level++;
                            }

                            if (Level == RuleBook.MaxLevel)
                            {
                                Xp = 0;
                            }

                            Console.WriteLine(Level > startLevel ? $"{Name} gains {amount} XP and reaches level {Level}!" : $"{Name} gains {amount} XP.");
                        }

                        public void Rest(int nights = 1)
                        {
                            int cost = nights * RuleBook.InnNightGold;
                            if (cost > Gold)
                            {
                                Console.WriteLine($"{Name} can't afford {cost} gold for the inn.");
                                return;
                            }

                            Gold -= cost;
                            Health = MaxHealth;
                            Console.WriteLine($"{Name} rests at the inn for {cost} gold.");
                        }

                        public string Describe()
                        {
                            string xp = Level == RuleBook.MaxLevel ? "max level" : $"{Xp}/{RuleBook.XpToReach(Level + 1)} XP";
                            return $"{Id} {Name}, level {Level}: {xp}, {Health}/{MaxHealth} health, {Gold} gold";
                        }
                    }
                    """,
                Input = ["200", "400", "lots", "done"],
                ExpectedOutput = "== EMBERFALL: THE RULE BOOK ==\nLevel cap: 60. A night at the inn: 1 gold.\nXP to reach level 2: 165. To reach level 60: 40199.\n\nH001 Ayla, level 1: 0/165 XP, 104/104 health, 10 gold\nXP to award? (a number or done)\nAyla gains 200 XP and reaches level 2!\nH001 Ayla, level 2: 35/181 XP, 104/118 health, 10 gold\nXP to award? (a number or done)\nAyla gains 400 XP and reaches level 4!\nH001 Ayla, level 4: 55/218 XP, 104/146 health, 10 gold\nXP to award? (a number or done)\nType a number of XP, or done.\nXP to award? (a number or done)",
                MustContain = ["int.TryParse(", "ayla.GainXp("],
                MustNotContain = ["35/181"],
                Hint = "The second example has the shape: a while (true) loop, break on done, int.TryParse with xp > 0, and continue after the message for anything else.",
                Solution = """
                    // Emberfall: the rule book
                    Console.WriteLine("== EMBERFALL: THE RULE BOOK ==");
                    Console.WriteLine($"Level cap: {RuleBook.MaxLevel}. A night at the inn: {RuleBook.InnNightGold} gold.");
                    Console.WriteLine($"XP to reach level 2: {RuleBook.XpToReach(2)}. To reach level {RuleBook.MaxLevel}: {RuleBook.XpToReach(RuleBook.MaxLevel)}.");
                    Console.WriteLine();

                    var ayla = new Hero("Ayla", 4);
                    Console.WriteLine(ayla.Describe());

                    while (true)
                    {
                        Console.WriteLine("XP to award? (a number or done)");
                        string command = (Console.ReadLine() ?? "done").Trim().ToLower();
                        if (command == "done")
                        {
                            break;
                        }

                        if (int.TryParse(command, out int xp) && xp > 0)
                        {
                            ayla.GainXp(xp);
                        }
                        else
                        {
                            Console.WriteLine("Type a number of XP, or done.");
                            continue;
                        }

                        Console.WriteLine(ayla.Describe());
                    }

                    static class RuleBook
                    {
                        public const int MaxLevel = 60;
                        public const int StartingGold = 10;
                        public const int InnNightGold = 1;
                        public const int BaseHealth = 50;
                        public const int HealthPerLevel = 14;
                        public const int HealthPerVigour = 10;
                        public const int FirstLevelXp = 165;
                        public const int XpGrowthPercent = 110;

                        private static readonly int[] _xpToReach = new int[MaxLevel + 1];

                        static RuleBook()
                        {
                            _xpToReach[2] = FirstLevelXp;
                            for (int level = 3; level <= MaxLevel; level++)
                            {
                                _xpToReach[level] = _xpToReach[level - 1] * XpGrowthPercent / 100;
                            }
                        }

                        public static int XpToReach(int level) => _xpToReach[level];

                        public static int MaxHealth(int level, int vigour) => BaseHealth + level * HealthPerLevel + vigour * HealthPerVigour;
                    }

                    class Hero
                    {
                        public static int Made { get; private set; } = 0;

                        public string Id { get; }
                        public string Name { get; }
                        public int Vigour { get; }
                        public int Level { get; private set; } = 1;
                        public int Xp { get; private set; } = 0;
                        public int Health { get; private set; }
                        public int Gold { get; private set; } = RuleBook.StartingGold;
                        public int MaxHealth => RuleBook.MaxHealth(Level, Vigour);

                        public Hero(string name, int vigour)
                        {
                            Made++;
                            Id = $"H{Made:D3}";
                            Name = name;
                            Vigour = vigour;
                            Health = MaxHealth;
                        }

                        public void GainXp(int amount)
                        {
                            if (Level == RuleBook.MaxLevel)
                            {
                                Console.WriteLine($"{Name} is already at the level cap.");
                                return;
                            }

                            int startLevel = Level;
                            Xp += amount;
                            while (Level < RuleBook.MaxLevel && Xp >= RuleBook.XpToReach(Level + 1))
                            {
                                Xp -= RuleBook.XpToReach(Level + 1);
                                Level++;
                            }

                            if (Level == RuleBook.MaxLevel)
                            {
                                Xp = 0;
                            }

                            Console.WriteLine(Level > startLevel ? $"{Name} gains {amount} XP and reaches level {Level}!" : $"{Name} gains {amount} XP.");
                        }

                        public void Rest(int nights = 1)
                        {
                            int cost = nights * RuleBook.InnNightGold;
                            if (cost > Gold)
                            {
                                Console.WriteLine($"{Name} can't afford {cost} gold for the inn.");
                                return;
                            }

                            Gold -= cost;
                            Health = MaxHealth;
                            Console.WriteLine($"{Name} rests at the inn for {cost} gold.");
                        }

                        public string Describe()
                        {
                            string xp = Level == RuleBook.MaxLevel ? "max level" : $"{Xp}/{RuleBook.XpToReach(Level + 1)} XP";
                            return $"{Id} {Name}, level {Level}: {xp}, {Health}/{MaxHealth} health, {Gold} gold";
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.6.6.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Step 8: the finished rule book",
                Prompt = """
                    Finish it. The question becomes `XP to award? (a number, rest or done)`, and the word `rest` sends Ayla to the inn for a night, followed by her line. The message for anything else becomes `Type a number of XP, rest or done.`. When the player is done, Bram, Vigour 6, joins as a companion, and the book says how many heroes it holds.

                    If the player types `200`, `400`, `lots`, `rest` and `done`:

                    ```text
                    == EMBERFALL: THE RULE BOOK ==
                    Level cap: 60. A night at the inn: 1 gold.
                    XP to reach level 2: 165. To reach level 60: 40199.

                    H001 Ayla, level 1: 0/165 XP, 104/104 health, 10 gold
                    XP to award? (a number, rest or done)
                    Ayla gains 200 XP and reaches level 2!
                    H001 Ayla, level 2: 35/181 XP, 104/118 health, 10 gold
                    XP to award? (a number, rest or done)
                    Ayla gains 400 XP and reaches level 4!
                    H001 Ayla, level 4: 55/218 XP, 104/146 health, 10 gold
                    XP to award? (a number, rest or done)
                    Type a number of XP, rest or done.
                    XP to award? (a number, rest or done)
                    Ayla rests at the inn for 1 gold.
                    H001 Ayla, level 4: 55/218 XP, 146/146 health, 9 gold
                    XP to award? (a number, rest or done)
                    A companion joins: H002 Bram, level 1: 0/165 XP, 124/124 health, 10 gold
                    Heroes in the book: 2
                    ```
                    """,
                StarterCode = """
                    // Emberfall: the rule book
                    Console.WriteLine("== EMBERFALL: THE RULE BOOK ==");
                    Console.WriteLine($"Level cap: {RuleBook.MaxLevel}. A night at the inn: {RuleBook.InnNightGold} gold.");
                    Console.WriteLine($"XP to reach level 2: {RuleBook.XpToReach(2)}. To reach level {RuleBook.MaxLevel}: {RuleBook.XpToReach(RuleBook.MaxLevel)}.");
                    Console.WriteLine();

                    var ayla = new Hero("Ayla", 4);
                    Console.WriteLine(ayla.Describe());

                    while (true)
                    {
                        Console.WriteLine("XP to award? (a number or done)");
                        string command = (Console.ReadLine() ?? "done").Trim().ToLower();
                        if (command == "done")
                        {
                            break;
                        }

                        if (int.TryParse(command, out int xp) && xp > 0)
                        {
                            ayla.GainXp(xp);
                        }
                        else
                        {
                            Console.WriteLine("Type a number of XP, or done.");
                            continue;
                        }

                        Console.WriteLine(ayla.Describe());
                    }

                    static class RuleBook
                    {
                        public const int MaxLevel = 60;
                        public const int StartingGold = 10;
                        public const int InnNightGold = 1;
                        public const int BaseHealth = 50;
                        public const int HealthPerLevel = 14;
                        public const int HealthPerVigour = 10;
                        public const int FirstLevelXp = 165;
                        public const int XpGrowthPercent = 110;

                        private static readonly int[] _xpToReach = new int[MaxLevel + 1];

                        static RuleBook()
                        {
                            _xpToReach[2] = FirstLevelXp;
                            for (int level = 3; level <= MaxLevel; level++)
                            {
                                _xpToReach[level] = _xpToReach[level - 1] * XpGrowthPercent / 100;
                            }
                        }

                        public static int XpToReach(int level) => _xpToReach[level];

                        public static int MaxHealth(int level, int vigour) => BaseHealth + level * HealthPerLevel + vigour * HealthPerVigour;
                    }

                    class Hero
                    {
                        public static int Made { get; private set; } = 0;

                        public string Id { get; }
                        public string Name { get; }
                        public int Vigour { get; }
                        public int Level { get; private set; } = 1;
                        public int Xp { get; private set; } = 0;
                        public int Health { get; private set; }
                        public int Gold { get; private set; } = RuleBook.StartingGold;
                        public int MaxHealth => RuleBook.MaxHealth(Level, Vigour);

                        public Hero(string name, int vigour)
                        {
                            Made++;
                            Id = $"H{Made:D3}";
                            Name = name;
                            Vigour = vigour;
                            Health = MaxHealth;
                        }

                        public void GainXp(int amount)
                        {
                            if (Level == RuleBook.MaxLevel)
                            {
                                Console.WriteLine($"{Name} is already at the level cap.");
                                return;
                            }

                            int startLevel = Level;
                            Xp += amount;
                            while (Level < RuleBook.MaxLevel && Xp >= RuleBook.XpToReach(Level + 1))
                            {
                                Xp -= RuleBook.XpToReach(Level + 1);
                                Level++;
                            }

                            if (Level == RuleBook.MaxLevel)
                            {
                                Xp = 0;
                            }

                            Console.WriteLine(Level > startLevel ? $"{Name} gains {amount} XP and reaches level {Level}!" : $"{Name} gains {amount} XP.");
                        }

                        public void Rest(int nights = 1)
                        {
                            int cost = nights * RuleBook.InnNightGold;
                            if (cost > Gold)
                            {
                                Console.WriteLine($"{Name} can't afford {cost} gold for the inn.");
                                return;
                            }

                            Gold -= cost;
                            Health = MaxHealth;
                            Console.WriteLine($"{Name} rests at the inn for {cost} gold.");
                        }

                        public string Describe()
                        {
                            string xp = Level == RuleBook.MaxLevel ? "max level" : $"{Xp}/{RuleBook.XpToReach(Level + 1)} XP";
                            return $"{Id} {Name}, level {Level}: {xp}, {Health}/{MaxHealth} health, {Gold} gold";
                        }
                    }
                    """,
                Input = ["200", "400", "lots", "rest", "done"],
                ExpectedOutput = "== EMBERFALL: THE RULE BOOK ==\nLevel cap: 60. A night at the inn: 1 gold.\nXP to reach level 2: 165. To reach level 60: 40199.\n\nH001 Ayla, level 1: 0/165 XP, 104/104 health, 10 gold\nXP to award? (a number, rest or done)\nAyla gains 200 XP and reaches level 2!\nH001 Ayla, level 2: 35/181 XP, 104/118 health, 10 gold\nXP to award? (a number, rest or done)\nAyla gains 400 XP and reaches level 4!\nH001 Ayla, level 4: 55/218 XP, 104/146 health, 10 gold\nXP to award? (a number, rest or done)\nType a number of XP, rest or done.\nXP to award? (a number, rest or done)\nAyla rests at the inn for 1 gold.\nH001 Ayla, level 4: 55/218 XP, 146/146 health, 9 gold\nXP to award? (a number, rest or done)\nA companion joins: H002 Bram, level 1: 0/165 XP, 124/124 health, 10 gold\nHeroes in the book: 2",
                MustContain = ["\"rest\"", "ayla.Rest()", "Hero.Made"],
                MustNotContain = ["H002"],
                Hint = "Check for rest before trying int.TryParse, with an else if chain. The companion is made after the loop, so the book numbers him H002.",
                Solution = """
                    // Emberfall: the rule book
                    Console.WriteLine("== EMBERFALL: THE RULE BOOK ==");
                    Console.WriteLine($"Level cap: {RuleBook.MaxLevel}. A night at the inn: {RuleBook.InnNightGold} gold.");
                    Console.WriteLine($"XP to reach level 2: {RuleBook.XpToReach(2)}. To reach level {RuleBook.MaxLevel}: {RuleBook.XpToReach(RuleBook.MaxLevel)}.");
                    Console.WriteLine();

                    var ayla = new Hero("Ayla", 4);
                    Console.WriteLine(ayla.Describe());

                    while (true)
                    {
                        Console.WriteLine("XP to award? (a number, rest or done)");
                        string command = (Console.ReadLine() ?? "done").Trim().ToLower();
                        if (command == "done")
                        {
                            break;
                        }

                        if (command == "rest")
                        {
                            ayla.Rest();
                        }
                        else if (int.TryParse(command, out int xp) && xp > 0)
                        {
                            ayla.GainXp(xp);
                        }
                        else
                        {
                            Console.WriteLine("Type a number of XP, rest or done.");
                            continue;
                        }

                        Console.WriteLine(ayla.Describe());
                    }

                    var bram = new Hero("Bram", 6);
                    Console.WriteLine($"A companion joins: {bram.Describe()}");
                    Console.WriteLine($"Heroes in the book: {Hero.Made}");

                    static class RuleBook
                    {
                        public const int MaxLevel = 60;
                        public const int StartingGold = 10;
                        public const int InnNightGold = 1;
                        public const int BaseHealth = 50;
                        public const int HealthPerLevel = 14;
                        public const int HealthPerVigour = 10;
                        public const int FirstLevelXp = 165;
                        public const int XpGrowthPercent = 110;

                        private static readonly int[] _xpToReach = new int[MaxLevel + 1];

                        static RuleBook()
                        {
                            _xpToReach[2] = FirstLevelXp;
                            for (int level = 3; level <= MaxLevel; level++)
                            {
                                _xpToReach[level] = _xpToReach[level - 1] * XpGrowthPercent / 100;
                            }
                        }

                        public static int XpToReach(int level) => _xpToReach[level];

                        public static int MaxHealth(int level, int vigour) => BaseHealth + level * HealthPerLevel + vigour * HealthPerVigour;
                    }

                    class Hero
                    {
                        public static int Made { get; private set; } = 0;

                        public string Id { get; }
                        public string Name { get; }
                        public int Vigour { get; }
                        public int Level { get; private set; } = 1;
                        public int Xp { get; private set; } = 0;
                        public int Health { get; private set; }
                        public int Gold { get; private set; } = RuleBook.StartingGold;
                        public int MaxHealth => RuleBook.MaxHealth(Level, Vigour);

                        public Hero(string name, int vigour)
                        {
                            Made++;
                            Id = $"H{Made:D3}";
                            Name = name;
                            Vigour = vigour;
                            Health = MaxHealth;
                        }

                        public void GainXp(int amount)
                        {
                            if (Level == RuleBook.MaxLevel)
                            {
                                Console.WriteLine($"{Name} is already at the level cap.");
                                return;
                            }

                            int startLevel = Level;
                            Xp += amount;
                            while (Level < RuleBook.MaxLevel && Xp >= RuleBook.XpToReach(Level + 1))
                            {
                                Xp -= RuleBook.XpToReach(Level + 1);
                                Level++;
                            }

                            if (Level == RuleBook.MaxLevel)
                            {
                                Xp = 0;
                            }

                            Console.WriteLine(Level > startLevel ? $"{Name} gains {amount} XP and reaches level {Level}!" : $"{Name} gains {amount} XP.");
                        }

                        public void Rest(int nights = 1)
                        {
                            int cost = nights * RuleBook.InnNightGold;
                            if (cost > Gold)
                            {
                                Console.WriteLine($"{Name} can't afford {cost} gold for the inn.");
                                return;
                            }

                            Gold -= cost;
                            Health = MaxHealth;
                            Console.WriteLine($"{Name} rests at the inn for {cost} gold.");
                        }

                        public string Describe()
                        {
                            string xp = Level == RuleBook.MaxLevel ? "max level" : $"{Xp}/{RuleBook.XpToReach(Level + 1)} XP";
                            return $"{Id} {Name}, level {Level}: {xp}, {Health}/{MaxHealth} health, {Gold} gold";
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.6.6.d1",
                Prompt = """
                    This program stops before printing anything, with a TypeInitializationException: The type initializer for 'RuleBook' threw an exception. Inside it is the real problem, an IndexOutOfRangeException: Index was outside the bounds of the array. The static constructor failed, so the class can't be used at all. Fix it so it prints:

                    ```text
                    XP to reach level 2: 165
                    XP to reach level 60: 40199
                    ```
                    """,
                BrokenCode = """
                    Console.WriteLine($"XP to reach level 2: {RuleBook.XpToReach(2)}");
                    Console.WriteLine($"XP to reach level {RuleBook.MaxLevel}: {RuleBook.XpToReach(RuleBook.MaxLevel)}");

                    static class RuleBook
                    {
                        public const int MaxLevel = 60;
                        public const int FirstLevelXp = 165;
                        public const int XpGrowthPercent = 110;

                        private static readonly int[] _xpToReach = new int[MaxLevel];

                        static RuleBook()
                        {
                            _xpToReach[2] = FirstLevelXp;
                            for (int level = 3; level <= MaxLevel; level++)
                            {
                                _xpToReach[level] = _xpToReach[level - 1] * XpGrowthPercent / 100;
                            }
                        }

                        public static int XpToReach(int level) => _xpToReach[level];
                    }
                    """,
                ExpectedOutput = "XP to reach level 2: 165\nXP to reach level 60: 40199",
                Hint = "It's an off-by-one error. An array of 60 ints has indexes 0 to 59. Which index does level 60 need?",
                Solution = """
                    Console.WriteLine($"XP to reach level 2: {RuleBook.XpToReach(2)}");
                    Console.WriteLine($"XP to reach level {RuleBook.MaxLevel}: {RuleBook.XpToReach(RuleBook.MaxLevel)}");

                    static class RuleBook
                    {
                        public const int MaxLevel = 60;
                        public const int FirstLevelXp = 165;
                        public const int XpGrowthPercent = 110;

                        private static readonly int[] _xpToReach = new int[MaxLevel + 1];

                        static RuleBook()
                        {
                            _xpToReach[2] = FirstLevelXp;
                            for (int level = 3; level <= MaxLevel; level++)
                            {
                                _xpToReach[level] = _xpToReach[level - 1] * XpGrowthPercent / 100;
                            }
                        }

                        public static int XpToReach(int level) => _xpToReach[level];
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Why is RuleBook a static class?",
                null,
                ["It only holds rules, and nothing in it changes, so nobody needs a RuleBook object", "Static classes run faster", "So that there can be several rule books", "Because it has a constructor"],
                0,
                "Consts, a fixed table and formulas all belong to the class itself. With no state that changes, there's nothing for an object to hold."),
            new QuizQuestion(
                "Why does a static constructor build the XP table, instead of 59 numbers typed in?",
                null,
                ["A loop works each level out from the rule, so there are no typos, and changing the rule or the cap changes the whole table", "Arrays can't be given values when they're declared", "A static constructor runs faster than a starting value", "So the table is built again for every hero"],
                0,
                "The table follows from two numbers, 165 and 10%. Writing the rule once, in a loop, keeps every level true to it."),
            new QuizQuestion(
                "Where does each hero get its number, such as H002?",
                null,
                ["In Hero's constructor, from a static count that only Hero can change", "From the code at the top, which passes it in", "From RuleBook, which counts the heroes", "Each hero counts itself with an instance field"],
                0,
                "The constructor runs for every hero, so none can be missed, and a private set means nothing else can change the count."),
            new QuizQuestion(
                "MaxLevel is a const, but _xpToReach is static readonly. Why the difference?",
                null,
                ["60 is a simple value written in the code; an array can't be a const", "Consts must be public and the table is private", "static readonly is faster for numbers", "There's no reason: either would compile"],
                0,
                "A const must be a simple value written in the code, such as a number or a string. An array is made as the program runs, once, as the class is first used, so it's static readonly."),
            new QuizQuestion(
                "Why is there no singleton in the rule book?",
                null,
                ["A singleton is one shared object, and the rule book has no object and nothing that changes, so a static class is enough", "Singletons can't hold consts", "Static constructors can't be used with singletons", "There would be too many heroes"],
                0,
                "A singleton would add an object, a private constructor and an Instance, all to hold values that never change. The static class says what it is."),
        ],
        RecapCards =
        [
            new RecapCard("2.6.6.c1", "How do you choose between const, static readonly and a static constructor for a rule?", "A simple value written in the code: const. Anything else set once: static readonly. If setting it up needs statements, such as a loop: a static constructor."),
            new RecapCard("2.6.6.c2", "When is a static class the right home for something?", "When it holds rules or tools that need no object and no state that changes, like a rule book or Math."),
            new RecapCard("2.6.6.c3", "Why should Hero ask RuleBook for numbers like the level cap?", "So each number is written once. Change it in the rule book, and every part of the game follows."),
        ],
    };
}
