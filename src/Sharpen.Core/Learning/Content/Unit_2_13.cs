namespace Sharpen.Core.Learning.Content;

/// <summary>Unit 2.13, Nullability: what null is, values that may be missing, and the operators, checks, attributes and designs that handle them safely.</summary>
internal static class Unit_2_13
{
    public static IReadOnlyList<LessonContent> Lessons { get; } =
    [
        WhatNullIs(),
        NullableValueTypes(),
        NullableReferenceTypes(),
        NullConditionalOperators(),
        NullCoalescingOperators(),
        NullConditionalAssignment(),
        NullForgivingOperator(),
        NullableAttributes(),
        DesigningNullSafeApis(),
    ];

    private static LessonContent WhatNullIs() => new()
    {
        LessonId = "2.13.1",
        Concept = """
            Lesson 2.1.7 showed that a reference can point at nothing, and that reaching through it crashes. This lesson looks at **null** itself: where it comes from, which uses of it crash and which don't, how to check for it, and when it's the right way to say "nothing" at all.

            Think of the equipment lines on a character sheet. "Weapon: none" is a real answer: nothing is equipped. Reading that line is fine. Copying it onto another sheet is fine. The trouble only starts when you try to swing the nothing.

            **Null means "no object".** A variable of any reference type can hold null: classes, records (but not record structs), strings, arrays and interfaces. It's what a reference holds before you put an object in it.

            **Where null comes from:**

            - A field or property of a class type with no starting value begins as null (lesson 2.1.4).
            - `new Hero[4]` makes four empty slots, and each one is null until you fill it.
            - `Console.ReadLine()` returns null when there's no more input (lesson 1.3.1).
            - `as` gives null when the object isn't the type you asked for (lesson 2.7.4).
            - Your own methods, when null is the honest answer: a `Find` that returns null for "not found".
            - And you can write `null` yourself, to mean "no target" or "nothing equipped".

            In this lesson's code, a `?` after a type, as in `Hero?`, marks a place where null is allowed, as in lesson 2.1.7. Lesson 2.13.3 explains it fully.

            **What crashes.** Anything that reaches *through* null to an object that isn't there throws a **NullReferenceException**:

            - reading a field or property: `target.Name`
            - calling a method: `title.ToUpper()`
            - asking a null string or array for its `.Length`, or indexing a null array: `slots[0]`
            - a `foreach` over a null array.

            **What doesn't.** Plenty of code handles null calmly, because it never reaches through it:

            - Joining text with `+` treats null as empty: `"Hail, " + title + "!"` gives `Hail, !`.
            - Interpolation prints nothing for null: `$"[{title}]"` gives `[]`.
            - `Console.WriteLine(title)` prints an empty line.
            - `string.IsNullOrEmpty` and `string.IsNullOrWhiteSpace` (lesson 1.9.2) are built to take null.
            - Storing null, passing it to a method, returning it and comparing it with `is null` are all fine.
            - An extension method can be called on null (lesson 2.12.1). It only crashes if its body reaches through the value.

            Those calm cases are a mixed blessing. A null title quietly prints as nothing, so the bug shows up as a gap in a sentence instead of a crash.

            **Checking.** `x is null` and `x is not null` are the modern way. You'll also see `x == null` and `x != null` in older code. Prefer `is null`: a type can declare its own `==` (lesson 2.10.4), and `x == null` runs it. A careless `==` can crash or give the wrong answer. `is null` always checks the reference itself, and no type can change what it means.

            **Value types can't be null.** An `int`, `bool`, `double`, enum or struct always holds a value, so `int level = null;` is **CS0037** (lesson 2.9.1). Their defaults are real values, such as 0 and false. Lesson 2.13.2 shows `int?`, for when "no value" is a real answer.

            **Designing with null.** Null works best when it means one clear thing: nothing is here. It goes wrong when it means "not loaded yet" in one place and "unknown" in another, and wherever a caller forgets to check. When "nothing" has a sensible stand-in, use that instead:

            - an empty string or an empty array, so text still prints and loops simply run zero times;
            - an enum member such as `Stance.None`;
            - a **null object**: a real object that stands in for nothing, such as bare fists for a hero with no weapon, so the combat code never needs a check.

            Tony Hoare, who added null references to the ALGOL W language in 1965, later called them his "billion-dollar mistake", for all the crashes that followed. C#'s nullable reference types (lesson 2.13.3) exist to make null visible before it bites.

            **Errors to know:**

            - **NullReferenceException**: Object reference not set to an instance of an object. Thrown while the program runs, at the line that reached through null.
            - **CS0037**: Cannot convert null to 'int' because it is a non-nullable value type.
            - Warning **CS8602**: Dereference of a possibly null reference. The compiler's early warning of a NullReferenceException.
            - Warning **CS8600**: Converting null literal or possible null value to non-nullable type. Something that might be null is going into a type that promises it isn't.
            """,
        UnderTheHood = """
            **Null is zero.** A reference is an address (lesson 2.1.7), and null is the address zero. New memory is cleared to zeros, which is why fields and array slots start as null without any code running. In IL, `null` is a single instruction, `ldnull`, which pushes that zero.

            **How a crash is caught.** Testing every reference before every use would slow everything down, so for most code the runtime lets the hardware do it. The operating system keeps the memory near address zero off limits. When code reads a field through null, it asks for an address just past zero, the processor refuses, and the runtime turns that fault into a NullReferenceException at the line responsible. Calls to methods are checked by the `callvirt` instruction you met in lesson 2.1.7.

            **Why some uses are safe.** `"Hail, " + title + "!"` compiles to `string.Concat("Hail, ", title, "!")`, which is written to treat null as empty text. Interpolation builds its text with helpers that skip a null value. `Console.WriteLine` with a null string writes nothing but the line break. None of them reach through the reference, so nothing faults.

            **`foreach` over an array** becomes a loop over the indexes that starts by reading the array's `Length`. On a null array, that first read is the crash, before the loop body runs at all.

            **`is null` versus `== null`.** `x is null` compiles to a plain comparison of the reference with zero. `x == null` does too, unless the type declares its own `operator ==`. Then it's a call to that method (lesson 2.10.4), with null as one of its arguments, and whatever the method does with that null is what happens.

            **Why value types can't be null.** A value type's variable holds the value itself, not an address. Every pattern of an `int`'s 32 bits is a real number, so there's no spare pattern left over to mean "nothing". That's why `int?` (lesson 2.13.2) has to add a separate flag beside the number.
            """,
        Examples =
        [
            new WorkedExample(
                "Where null comes from",
                """
                var bram = new Hero("Bram");
                Console.WriteLine($"Bram's weapon: {Describe(bram.Weapon)}");

                Hero?[] party = new Hero?[3];
                party[0] = bram;
                Console.WriteLine($"Slot 2 is empty: {party[1] is null}");

                object loot = "a rusty key";
                Hero? recruit = loot as Hero;
                Console.WriteLine($"The loot is a hero: {recruit is not null}");

                static string Describe(Weapon? weapon) => weapon is null ? "none" : weapon.Name;

                class Hero(string name)
                {
                    public string Name { get; } = name;

                    public Weapon? Weapon { get; set; }
                }

                record Weapon(string Name, int Damage);
                """,
                """
                It prints:

                ```
                Bram's weapon: none
                Slot 2 is empty: True
                The loot is a hero: False
                ```

                Three of the places null comes from, one per line:

                - `Weapon` is a property with no starting value, so Bram's begins as null. `Describe` checks before it reads `Name`.
                - `new Hero?[3]` makes three empty slots. Only the first is filled, so slot 2 (index 1) is still null.
                - The loot is a string, not a hero, so `as Hero` gives null instead of crashing.

                Try adding `bram.Weapon = new Weapon("Iron axe", 11);` straight after the first line. The output then starts `Bram's weapon: Iron axe`.
                """),
            new WorkedExample(
                "What crashes and what doesn't",
                """
                string? title = null;

                Console.WriteLine("Hail, " + title + "!");
                Console.WriteLine($"[{title}]");
                Console.WriteLine(string.IsNullOrEmpty(title));
                Console.WriteLine(title is null);
                Console.WriteLine(title);
                Console.WriteLine("End of the scroll.");
                """,
                """
                It prints:

                ```
                Hail, !
                []
                True
                True

                End of the scroll.
                ```

                Every line here uses null without reaching through it:

                - `+` treats the null title as empty text, so you get `Hail, !` with a gap where the title should be.
                - Interpolation prints nothing for it, so the brackets close straight away.
                - `string.IsNullOrEmpty` and `is null` both answer `True`.
                - `Console.WriteLine(title)` prints an empty line, which is the blank line before the last one.

                Now add `Console.WriteLine(title.Length);` at the end. The editor underlines it with warning CS8602, and running it crashes with a NullReferenceException: `.Length` needs a string, and there isn't one.
                """),
            new WorkedExample(
                "A stand-in instead of null",
                """
                var ayla = new Hero("Ayla", new Weapon("an ashwood staff", 9));
                var bram = new Hero("Bram", Weapon.Fists);

                Hero[] party = [ayla, bram];
                foreach (var hero in party)
                {
                    Console.WriteLine($"{hero.Name} strikes with {hero.Weapon.Name} for {hero.Weapon.Damage} damage.");
                }

                class Hero(string name, Weapon weapon)
                {
                    public string Name { get; } = name;

                    public Weapon Weapon { get; set; } = weapon;
                }

                record Weapon(string Name, int Damage)
                {
                    public static Weapon Fists { get; } = new("bare fists", 2);
                }
                """,
                """
                It prints:

                ```
                Ayla strikes with an ashwood staff for 9 damage.
                Bram strikes with bare fists for 2 damage.
                ```

                - Bram has no weapon, but his `Weapon` isn't null. It's `Weapon.Fists`, a real weapon that stands in for "nothing": a **null object**.
                - The loop treats both heroes the same way, with no null checks, so there's no check to forget.
                - `Weapon` is a plain `Weapon`, not `Weapon?`, which tells every reader that a hero always has one.

                Try adding a third hero, `new Hero("Isolde", Weapon.Fists)`, to the party. She punches for 2 like Bram, and the loop doesn't change at all.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                string? epithet = null;
                Console.WriteLine("Bram" + epithet + "!");
                Console.WriteLine(epithet.Length);
                """,
                "What happens when this runs?",
                ["It prints Bram! and then crashes with a NullReferenceException", "It crashes on the first WriteLine", "It prints Bram! and then 0", "It prints Bramnull! and then 4"],
                0,
                "+ treats null as empty text, so the first line is fine. .Length reaches through null to a string that isn't there. The compiler warned about it first, with CS8602."),
            new PredictQuestion(
                """
                var slots = new Weapon?[3];
                slots[1] = new Weapon("Dagger");

                int empty = 0;
                foreach (var slot in slots)
                {
                    if (slot is null)
                    {
                        empty++;
                    }
                }
                Console.WriteLine(empty);

                record Weapon(string Name);
                """,
                "What does this print?",
                ["2", "0", "3", "It crashes, because the array holds nulls"],
                0,
                "new Weapon?[3] starts with three nulls, and only one slot is filled. Looping over the slots is fine: the array itself isn't null, and the loop never reaches through an empty slot."),
            new PredictQuestion(
                """
                Pouch? found = null;
                Console.WriteLine(found is null);
                Console.WriteLine(found == null);

                class Pouch
                {
                    public int Gold { get; init; }

                    // A careless ==: it says no two pouches are ever equal.
                    public static bool operator ==(Pouch? left, Pouch? right) => false;

                    public static bool operator !=(Pouch? left, Pouch? right) => true;

                    public override bool Equals(object? obj) => false;

                    public override int GetHashCode() => Gold;
                }
                """,
                "What does this print?",
                ["True, then False", "True, then True", "False, then False", "It crashes with a NullReferenceException"],
                0,
                "is null checks the reference itself, so it's True. == null calls Pouch's own ==, which always says false, so the null check gives the wrong answer."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.13.1.e1",
                Tier = ExerciseTier.Core,
                Title = "Swing at empty air",
                Prompt = """
                    The second attack has no target, so this crashes with a **NullReferenceException** at `target.Name`. In `Attack`, check `target is null` first: print `You swing at empty air.` and return. It should print:

                    ```
                    You attack the Grey wolf.
                    You swing at empty air.
                    ```
                    """,
                StarterCode = """
                    Foe? first = new Foe("Grey wolf", 30);
                    Foe? second = null;
                    Attack(first);
                    Attack(second);

                    static void Attack(Foe? target)
                    {
                        Console.WriteLine($"You attack the {target.Name}.");
                    }

                    record Foe(string Name, int Health);
                    """,
                ExpectedOutput = "You attack the Grey wolf.\nYou swing at empty air.",
                MustContain = ["target is null"],
                Hint = "A guard clause (lesson 1.12.5): if (target is null) { print the miss; return; }. After it, the compiler knows target isn't null.",
                Solution = """
                    Foe? first = new Foe("Grey wolf", 30);
                    Foe? second = null;
                    Attack(first);
                    Attack(second);

                    static void Attack(Foe? target)
                    {
                        if (target is null)
                        {
                            Console.WriteLine("You swing at empty air.");
                            return;
                        }

                        Console.WriteLine($"You attack the {target.Name}.");
                    }

                    record Foe(string Name, int Health);
                    """,
            },
            new Exercise
            {
                Id = "2.13.1.e2",
                Tier = ExerciseTier.Core,
                Title = "The potion belt",
                Prompt = """
                    The belt has four slots, and two are still null. Print every slot, numbered from 1, with `empty` for a null one. It should print:

                    ```
                    Slot 1: Healing potion
                    Slot 2: empty
                    Slot 3: Antidote
                    Slot 4: empty
                    ```
                    """,
                StarterCode = """
                    string?[] belt = new string?[4];
                    belt[0] = "Healing potion";
                    belt[2] = "Antidote";

                    for (int i = 0; i < belt.Length; i++)
                    {
                        // Print "Slot 1: Healing potion", or "Slot 2: empty" when the slot is null.
                    }
                    """,
                ExpectedOutput = "Slot 1: Healing potion\nSlot 2: empty\nSlot 3: Antidote\nSlot 4: empty",
                Hint = "Copy the slot into a local first, string? potion = belt[i];, then check potion is null. Printing a null slot straight into a sentence just leaves a gap.",
                Solution = """
                    string?[] belt = new string?[4];
                    belt[0] = "Healing potion";
                    belt[2] = "Antidote";

                    for (int i = 0; i < belt.Length; i++)
                    {
                        string? potion = belt[i];
                        if (potion is null)
                        {
                            Console.WriteLine($"Slot {i + 1}: empty");
                        }
                        else
                        {
                            Console.WriteLine($"Slot {i + 1}: {potion}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.13.1.e3",
                Tier = ExerciseTier.Core,
                Title = "Not in your pack",
                Prompt = """
                    `Find` should return the item with the given name, or `null` when there isn't one. Right now it always returns the first item. Fix it with a `foreach`, and `return null;` after the loop. It should print:

                    ```
                    Lantern: 25 silver
                    No Dragon egg in your pack.
                    ```
                    """,
                StarterCode = """
                    Item[] pack = [new Item("Rope", 8), new Item("Lantern", 25), new Item("Whetstone", 12)];

                    Show(pack, "Lantern");
                    Show(pack, "Dragon egg");

                    static void Show(Item[] items, string name)
                    {
                        Item? item = Find(items, name);
                        if (item is null)
                        {
                            Console.WriteLine($"No {name} in your pack.");
                        }
                        else
                        {
                            Console.WriteLine($"{item.Name}: {item.Price} silver");
                        }
                    }

                    static Item? Find(Item[] items, string name)
                    {
                        // Return the item with this name, or null if there isn't one.
                        return items[0];
                    }

                    record Item(string Name, int Price);
                    """,
                ExpectedOutput = "Lantern: 25 silver\nNo Dragon egg in your pack.",
                MustContain = ["return null;"],
                Hint = "Inside the loop, return the item as soon as its Name matches. Only when the loop finishes without a match is null the honest answer.",
                Solution = """
                    Item[] pack = [new Item("Rope", 8), new Item("Lantern", 25), new Item("Whetstone", 12)];

                    Show(pack, "Lantern");
                    Show(pack, "Dragon egg");

                    static void Show(Item[] items, string name)
                    {
                        Item? item = Find(items, name);
                        if (item is null)
                        {
                            Console.WriteLine($"No {name} in your pack.");
                        }
                        else
                        {
                            Console.WriteLine($"{item.Name}: {item.Price} silver");
                        }
                    }

                    static Item? Find(Item[] items, string name)
                    {
                        foreach (var item in items)
                        {
                            if (item.Name == name)
                            {
                                return item;
                            }
                        }

                        return null;
                    }

                    record Item(string Name, int Price);
                    """,
            },
            new Exercise
            {
                Id = "2.13.1.e4",
                Tier = ExerciseTier.Core,
                Title = "A gap in the name",
                Prompt = """
                    `FullName` never crashes, but a missing title leaves a gap: interpolation prints null as nothing, so Ayla becomes `Ayla the`. Use `string.IsNullOrEmpty(title)` to return just the name when there's no title. It should print:

                    ```
                    Bram the Bold
                    Ayla
                    Isolde
                    ```
                    """,
                StarterCode = """
                    Console.WriteLine(FullName("Bram", "Bold"));
                    Console.WriteLine(FullName("Ayla", null));
                    Console.WriteLine(FullName("Isolde", ""));

                    static string FullName(string name, string? title)
                    {
                        return $"{name} the {title}";
                    }
                    """,
                ExpectedOutput = "Bram the Bold\nAyla\nIsolde",
                MustContain = ["string.IsNullOrEmpty(title)"],
                Hint = "IsNullOrEmpty is true for null and for \"\", so one check covers Ayla and Isolde.",
                Solution = """
                    Console.WriteLine(FullName("Bram", "Bold"));
                    Console.WriteLine(FullName("Ayla", null));
                    Console.WriteLine(FullName("Isolde", ""));

                    static string FullName(string name, string? title)
                    {
                        if (string.IsNullOrEmpty(title))
                        {
                            return name;
                        }

                        return $"{name} the {title}";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.13.1.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Room in the party",
                Prompt = """
                    Write `FirstEmptySlot`, which returns the index of the first null slot in the party, or `-1` when every slot is filled. `Recruit` already uses it. It should print:

                    ```
                    Ayla joins in slot 1.
                    Bram joins in slot 2.
                    Isolde joins in slot 3.
                    Tam joins in slot 4.
                    The party is full. Wren waits at the inn.
                    ```
                    """,
                StarterCode = """
                    Hero?[] party = new Hero?[4];
                    string[] names = ["Ayla", "Bram", "Isolde", "Tam", "Wren"];
                    foreach (var name in names)
                    {
                        Recruit(party, new Hero(name));
                    }

                    static void Recruit(Hero?[] party, Hero hero)
                    {
                        int slot = FirstEmptySlot(party);
                        if (slot == -1)
                        {
                            Console.WriteLine($"The party is full. {hero.Name} waits at the inn.");
                            return;
                        }

                        party[slot] = hero;
                        Console.WriteLine($"{hero.Name} joins in slot {slot + 1}.");
                    }

                    static int FirstEmptySlot(Hero?[] party)
                    {
                        return 0;
                    }

                    record Hero(string Name);
                    """,
                ExpectedOutput = "Ayla joins in slot 1.\nBram joins in slot 2.\nIsolde joins in slot 3.\nTam joins in slot 4.\nThe party is full. Wren waits at the inn.",
                MustContain = ["party[i] is null"],
                Hint = "A for loop over the indexes. Return i as soon as party[i] is null, and -1 after the loop.",
                Solution = """
                    Hero?[] party = new Hero?[4];
                    string[] names = ["Ayla", "Bram", "Isolde", "Tam", "Wren"];
                    foreach (var name in names)
                    {
                        Recruit(party, new Hero(name));
                    }

                    static void Recruit(Hero?[] party, Hero hero)
                    {
                        int slot = FirstEmptySlot(party);
                        if (slot == -1)
                        {
                            Console.WriteLine($"The party is full. {hero.Name} waits at the inn.");
                            return;
                        }

                        party[slot] = hero;
                        Console.WriteLine($"{hero.Name} joins in slot {slot + 1}.");
                    }

                    static int FirstEmptySlot(Hero?[] party)
                    {
                        for (int i = 0; i < party.Length; i++)
                        {
                            if (party[i] is null)
                            {
                                return i;
                            }
                        }

                        return -1;
                    }

                    record Hero(string Name);
                    """,
            },
            new Exercise
            {
                Id = "2.13.1.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Bare fists",
                Prompt = """
                    `Attack` needs a null check because a hero might have no weapon. Replace null with a stand-in. Give `Weapon` a static property `public static Weapon Fists { get; } = new("bare fists", 2);`, make Hero's `Weapon` a plain `Weapon` that starts as `Weapon.Fists`, and let `Attack` use it with no check at all. The output stays the same:

                    ```
                    Ayla strikes with an ashwood staff for 9 damage.
                    Bram strikes with bare fists for 2 damage.
                    ```
                    """,
                StarterCode = """
                    var ayla = new Hero("Ayla") { Weapon = new Weapon("an ashwood staff", 9) };
                    var bram = new Hero("Bram");
                    Console.WriteLine(ayla.Attack());
                    Console.WriteLine(bram.Attack());

                    class Hero(string name)
                    {
                        public string Name { get; } = name;

                        public Weapon? Weapon { get; set; }

                        public string Attack()
                        {
                            if (Weapon is null)
                            {
                                return $"{Name} strikes with bare fists for 2 damage.";
                            }

                            return $"{Name} strikes with {Weapon.Name} for {Weapon.Damage} damage.";
                        }
                    }

                    record Weapon(string Name, int Damage);
                    """,
                ExpectedOutput = "Ayla strikes with an ashwood staff for 9 damage.\nBram strikes with bare fists for 2 damage.",
                MustContain = ["public static Weapon Fists", "= Weapon.Fists"],
                MustNotContain = ["is null", "Weapon?"],
                Hint = "The property becomes public Weapon Weapon { get; set; } = Weapon.Fists;. The record needs a body, { ... }, to hold Fists.",
                Solution = """
                    var ayla = new Hero("Ayla") { Weapon = new Weapon("an ashwood staff", 9) };
                    var bram = new Hero("Bram");
                    Console.WriteLine(ayla.Attack());
                    Console.WriteLine(bram.Attack());

                    class Hero(string name)
                    {
                        public string Name { get; } = name;

                        public Weapon Weapon { get; set; } = Weapon.Fists;

                        public string Attack() => $"{Name} strikes with {Weapon.Name} for {Weapon.Damage} damage.";
                    }

                    record Weapon(string Name, int Damage)
                    {
                        public static Weapon Fists { get; } = new("bare fists", 2);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.13.1.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Called on nothing",
                Prompt = """
                    In `TextExtensions`, write `public static string OrNone(this string? text)`, returning `none` when the text is null or empty, and the text itself otherwise. An extension method can be called on null, because the call is really `TextExtensions.OrNone(title)`. It should print:

                    ```
                    Title: none
                    Guild: the Ember Guard
                    Motto: none
                    ```
                    """,
                StarterCode = """
                    string? title = null;
                    string? guild = "the Ember Guard";
                    string? motto = "";
                    Console.WriteLine($"Title: {title.OrNone()}");
                    Console.WriteLine($"Guild: {guild.OrNone()}");
                    Console.WriteLine($"Motto: {motto.OrNone()}");

                    static class TextExtensions
                    {
                    }
                    """,
                ExpectedOutput = "Title: none\nGuild: the Ember Guard\nMotto: none",
                MustContain = ["this string? text"],
                Hint = "string.IsNullOrEmpty(text) ? \"none\" : text. The ? on the parameter says null is welcome here.",
                Solution = """
                    string? title = null;
                    string? guild = "the Ember Guard";
                    string? motto = "";
                    Console.WriteLine($"Title: {title.OrNone()}");
                    Console.WriteLine($"Guild: {guild.OrNone()}");
                    Console.WriteLine($"Motto: {motto.OrNone()}");

                    static class TextExtensions
                    {
                        public static string OrNone(this string? text) => string.IsNullOrEmpty(text) ? "none" : text;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.13.1.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Pick a target",
                Prompt = """
                    A wave of foes leaves gaps where foes have fallen. Write two methods:

                    - `Show(Foe?[] foes)`: print every slot, numbered from 1, as `1. Grey wolf (30)`, or `2. -` for an empty slot.
                    - `Weakest(Foe?[] foes)`: return the foe with the least health, skipping empty slots, or `null` when every slot is empty.

                    It should print:

                    ```
                    1. Grey wolf (30)
                    2. -
                    3. Ash wolf (12)
                    4. Cave bear (70)
                    You strike the Ash wolf.
                    1. -
                    2. -
                    No foes left.
                    ```
                    """,
                StarterCode = """
                    Foe?[] wave = [new Foe("Grey wolf", 30), null, new Foe("Ash wolf", 12), new Foe("Cave bear", 70)];
                    Show(wave);
                    Report(Weakest(wave));

                    Foe?[] cleared = new Foe?[2];
                    Show(cleared);
                    Report(Weakest(cleared));

                    static void Report(Foe? target)
                    {
                        Console.WriteLine(target is null ? "No foes left." : $"You strike the {target.Name}.");
                    }

                    static void Show(Foe?[] foes)
                    {
                    }

                    static Foe? Weakest(Foe?[] foes)
                    {
                        return null;
                    }

                    record Foe(string Name, int Health);
                    """,
                ExpectedOutput = "1. Grey wolf (30)\n2. -\n3. Ash wolf (12)\n4. Cave bear (70)\nYou strike the Ash wolf.\n1. -\n2. -\nNo foes left.",
                Hint = "In Weakest, keep the best so far in a Foe? weakest = null;. Skip a null slot with continue, then take the foe when weakest is null or the foe has less health.",
                Solution = """
                    Foe?[] wave = [new Foe("Grey wolf", 30), null, new Foe("Ash wolf", 12), new Foe("Cave bear", 70)];
                    Show(wave);
                    Report(Weakest(wave));

                    Foe?[] cleared = new Foe?[2];
                    Show(cleared);
                    Report(Weakest(cleared));

                    static void Report(Foe? target)
                    {
                        Console.WriteLine(target is null ? "No foes left." : $"You strike the {target.Name}.");
                    }

                    static void Show(Foe?[] foes)
                    {
                        for (int i = 0; i < foes.Length; i++)
                        {
                            Foe? foe = foes[i];
                            Console.WriteLine(foe is null ? $"{i + 1}. -" : $"{i + 1}. {foe.Name} ({foe.Health})");
                        }
                    }

                    static Foe? Weakest(Foe?[] foes)
                    {
                        Foe? weakest = null;
                        foreach (var foe in foes)
                        {
                            if (foe is null)
                            {
                                continue;
                            }

                            if (weakest is null || foe.Health < weakest.Health)
                            {
                                weakest = foe;
                            }
                        }

                        return weakest;
                    }

                    record Foe(string Name, int Health);
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.13.1.d1",
                Prompt = "This should print `Party health: 194`. It crashes with a **NullReferenceException**: Object reference not set to an instance of an object. The editor warned about it first, with CS8602 on `hero.Health`.",
                BrokenCode = """
                    Hero?[] party = new Hero?[3];
                    party[0] = new Hero("Ayla", 54);
                    party[2] = new Hero("Bram", 140);

                    int total = 0;
                    foreach (var hero in party)
                    {
                        total += hero.Health;
                    }
                    Console.WriteLine($"Party health: {total}");

                    record Hero(string Name, int Health);
                    """,
                ExpectedOutput = "Party health: 194",
                Hint = "The middle slot was never filled. Only add a hero's health when the slot holds a hero.",
                Solution = """
                    Hero?[] party = new Hero?[3];
                    party[0] = new Hero("Ayla", 54);
                    party[2] = new Hero("Bram", 140);

                    int total = 0;
                    foreach (var hero in party)
                    {
                        if (hero is not null)
                        {
                            total += hero.Health;
                        }
                    }
                    Console.WriteLine($"Party health: {total}");

                    record Hero(string Name, int Health);
                    """,
            },
            new DebugDrill
            {
                Id = "2.13.1.d2",
                Prompt = "This should print `The cellar is empty.` and then `In the attic you find 12 gold.`. It crashes with a **NullReferenceException** inside `Pouch`'s `==`, which was never meant to be handed null. Fix the check, not the operator.",
                BrokenCode = """
                    Search("cellar");
                    Search("attic");

                    static void Search(string room)
                    {
                        Pouch? pouch = FindPouch(room);
                        if (pouch == null)
                        {
                            Console.WriteLine($"The {room} is empty.");
                        }
                        else
                        {
                            Console.WriteLine($"In the {room} you find {pouch.Gold} gold.");
                        }
                    }

                    static Pouch? FindPouch(string room) => room == "attic" ? new Pouch(12) : null;

                    class Pouch(int gold)
                    {
                        public int Gold { get; } = gold;

                        public static bool operator ==(Pouch left, Pouch right) => left.Gold == right.Gold;

                        public static bool operator !=(Pouch left, Pouch right) => !(left == right);

                        public override bool Equals(object? obj) => obj is Pouch other && Gold == other.Gold;

                        public override int GetHashCode() => Gold;
                    }
                    """,
                ExpectedOutput = "The cellar is empty.\nIn the attic you find 12 gold.",
                Hint = "pouch == null calls Pouch's own ==, which reads Gold from both sides. Which kind of check never calls a type's operator?",
                Solution = """
                    Search("cellar");
                    Search("attic");

                    static void Search(string room)
                    {
                        Pouch? pouch = FindPouch(room);
                        if (pouch is null)
                        {
                            Console.WriteLine($"The {room} is empty.");
                        }
                        else
                        {
                            Console.WriteLine($"In the {room} you find {pouch.Gold} gold.");
                        }
                    }

                    static Pouch? FindPouch(string room) => room == "attic" ? new Pouch(12) : null;

                    class Pouch(int gold)
                    {
                        public int Gold { get; } = gold;

                        public static bool operator ==(Pouch left, Pouch right) => left.Gold == right.Gold;

                        public static bool operator !=(Pouch left, Pouch right) => !(left == right);

                        public override bool Equals(object? obj) => obj is Pouch other && Gold == other.Gold;

                        public override int GetHashCode() => Gold;
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "`name` is a null `string?`. Which line crashes?",
                null,
                ["Console.WriteLine(name.Length);", "Console.WriteLine(\"Hi \" + name);", "Console.WriteLine($\"[{name}]\");", "Console.WriteLine(string.IsNullOrEmpty(name));"],
                0,
                ".Length reaches through null to a string that isn't there. Joining, interpolating and IsNullOrEmpty all handle null without reaching through it."),
            new QuizQuestion(
                "What does `new Hero?[3]` hold before you put anything in it?",
                null,
                ["Three nulls: room for three heroes, but no heroes yet", "Three heroes with default values", "Nothing: an array must be given its values when it's made", "Three empty strings"],
                0,
                "Array slots of a reference type start as null, because new memory is cleared to zeros."),
            new QuizQuestion(
                "Why is `x is null` safer than `x == null`?",
                null,
                ["A type can declare its own ==, but is null always checks the reference itself", "is null also treats an empty string as null", "== null doesn't compile for classes", "is null is checked while compiling, so it never runs"],
                0,
                "x == null calls the type's operator == if it has one, and a careless one can crash or lie. Nothing can change what is null means."),
            new QuizQuestion(
                "When does `Console.ReadLine()` return null?",
                null,
                ["When there's no more input to read", "When the player presses Enter on an empty line", "When the player types the word null", "Never: it always returns a string"],
                0,
                "An empty line gives \"\". Null means the input has run out, which is why lesson 1.3.1 wrote Console.ReadLine() ?? \"\"."),
            new QuizQuestion(
                "Why can't an `int` variable hold null?",
                null,
                ["It holds the number itself, and every pattern of its bits is a real number, so none is left over to mean nothing", "null is too big to fit in an int", "Only strings can be null", "It can, but only after a cast"],
                0,
                "Value types hold their values directly. int? (lesson 2.13.2) adds a separate flag for \"no value\"."),
            new QuizQuestion(
                "A hero with no weapon fights with a `Weapon.Fists` stand-in instead of null. What's the gain?",
                null,
                ["Code that uses the weapon never needs a null check, so it can't forget one", "Fists use less memory than null", "The compiler can't store null in a property", "It makes the hero hit harder"],
                0,
                "A null object is a real object that stands in for nothing. Everything that uses it just works."),
        ],
        RecapCards =
        [
            new RecapCard("2.13.1.c1", "What is null?", "A reference to no object. It's the starting value of every reference type: an empty array slot, or a field with no starting value."),
            new RecapCard("2.13.1.c2", "Which uses of null crash, and which don't?", "Reaching through it crashes: a member, a method, .Length, an index or a foreach. Joining, interpolating, printing, comparing and string.IsNullOrEmpty are safe."),
            new RecapCard("2.13.1.c3", "Why prefer x is null to x == null?", "is null always checks the reference itself. == null can call a type's own operator ==, which might crash or give the wrong answer."),
            new RecapCard("2.13.1.c4", "What is a null object?", "A real object that stands in for nothing, such as bare fists for a hero with no weapon, so the code that uses it needs no null checks."),
        ],
    };

    private static LessonContent NullableValueTypes() => new()
    {
        LessonId = "2.13.2",
        Concept = """
            A value type always holds a value. An `int` field starts at 0, a `bool` at false, and `int gold = null;` is error **CS0037**, as lesson 2.13.1 showed. Most of the time that's exactly what you want. But some numbers can be genuinely missing:

            - A quest with **no time limit**.
            - A **best time** for the arena trial, before you've finished one.
            - A **level requirement** that some quests simply don't have.
            - An ability **cooldown** that isn't running.

            You could pick a made-up number, such as -1 or 0, to mean "none". That's a trap: 0 can be a real answer (a cooldown of 0 rounds), and every line of code has to remember the secret rule.

            **A nullable value type** says it honestly. Put `?` after any value type, and it can hold every value of that type, plus null:

            ```
            int? timeLimit = null;
            timeLimit = 30;
            ```

            `int?` is short for **`Nullable<int>`**. It works for every value type: `bool?`, `double?`, `DateOnly?`, `TimeSpan?`, enums and your own structs.

            Think of the "best time" box on an arena card. Until you've finished a run, it's blank. A blank box and a box with 0 written in it mean very different things, and anyone reading the card can tell which is which.

            **Reading one.** Because an `int?` might be empty, C# won't let you use it as a plain `int`. You choose how to get the number out:

            - **`HasValue`** is true when there's a number, and **`Value`** reads it. Reading `Value` when there's none throws an **InvalidOperationException**, so check first.
            - A **pattern** checks and unwraps in one step: `if (timeLimit is int minutes)` runs only when there's a value, with the number in `minutes`.
            - **`GetValueOrDefault()`** gives the value, or the type's default (0 for an `int`) when there's none. `GetValueOrDefault(999)` uses your own fallback instead.
            - `is null` and `is not null` work too. So does the `??` you've used with `ReadLine`, which lesson 2.13.5 covers properly.

            For a struct such as `DateOnly?`, its members are reached through `Value`: `lastRest.Value.Year`.

            **Conversions.** An `int` goes into an `int?` without fuss, because every int fits. The other way, you have to say how: `int copy = timeLimit;` is **CS0266**. A cast, `(int)timeLimit`, compiles, but it throws the same InvalidOperationException when there's no value.

            **The conditional operator.** Lesson 1.12.1 promised this one. Since C# 9, when the two sides of `?:` have no type in common, it uses the type you're storing into, so this works:

            ```
            int? bonus = isBoss ? 150 : null;
            ```

            **Lifted operators.** Maths and comparisons are **lifted** to work on nullable values, with simple rules:

            - `+`, `-`, `*` and `/` give null if either side is null. Unknown plus 12 is still unknown.
            - `==` and `!=` treat two nulls as equal, and null as different from every number.
            - `<`, `>`, `<=` and `>=` give false whenever either side is null. So for a null `limit`, `limit < 10` and `limit >= 10` are **both** false.

            **Printing.** A null `int?` prints as nothing at all: `$"[{timeLimit}]"` gives `[]`. A field of type `int?`, and every slot of a new `int?[]` array, starts as null.

            **Errors to know:**

            - **CS0037**: Cannot convert null to 'int' because it is a non-nullable value type. Add `?` to the type.
            - **CS0266**: Cannot implicitly convert type 'int?' to 'int'. An explicit conversion exists (are you missing a cast?). Check first, then use `Value`, a pattern or `GetValueOrDefault`.
            - Warning **CS8629**: Nullable value type may be null. You read `Value` somewhere the compiler can't see a check.
            - **InvalidOperationException**: Nullable object must have a value. `Value`, or a cast, met an empty one.
            """,
        UnderTheHood = """
            **A small struct.** `Nullable<T>` is a struct in the `System` namespace with two fields: a `bool` saying whether there's a value, and the `T` itself. So an `int?` is a plain value, copied like any struct (lesson 2.9.2), with no object on the heap. It takes 8 bytes: 4 for the number, 1 for the flag, and padding to keep the number lined up in memory.

            **null is just "no value".** When you write `int? limit = null;`, there's no reference anywhere. The compiler makes a `Nullable<int>` whose flag is false. `limit == null` becomes a check of that flag, and `limit is int minutes` checks the flag, then copies out the number.

            **Checked and unchecked reads.** `Value` checks the flag and throws if it's false. `GetValueOrDefault()` doesn't check at all: it returns the stored number, which is 0 when the flag is false, because a new struct starts as all zeros. That makes it the cheapest way to read one.

            **Lifting is code the compiler writes for you.** For `a + b` with two `int?`s, it produces roughly `a.HasValue && b.HasValue ? a.GetValueOrDefault() + b.GetValueOrDefault() : null`. A comparison such as `a < b` only compares the numbers when both flags are set, and answers false otherwise.

            **Flow analysis knows the flag.** After `if (limit.HasValue)`, or inside `if (limit is int minutes)`, the compiler knows there's a value, so reading `Value` there gives no warning. Read `Value` where it can't see a check, and you get CS8629.

            **Only for value types.** `Nullable<T>` requires `T` to be a value type that isn't already nullable, so `Nullable<string>` doesn't compile and there's no `int??`. A `string` can already be null, being a reference. The `?` in `string?` means something different, which lesson 2.13.3 explains: there it's a note for the compiler, not a new type.

            **Boxing is special.** Box an `int?` (lesson 2.9.10) and you never get a boxed `int?`. An empty one becomes a null reference, and a full one boxes the plain `int` inside it. One surprise follows: `GetType()` boxes first, so for an `int?` holding 5 it reports `System.Int32`, and for an empty one it throws a NullReferenceException.
            """,
        Examples =
        [
            new WorkedExample(
                "A time limit that might not exist",
                """
                int? beaconLimit = 30;
                int? bellLimit = null;

                Describe("Light the beacon", beaconLimit);
                Describe("The drowned bell", bellLimit);

                static void Describe(string title, int? limit)
                {
                    if (limit.HasValue)
                    {
                        Console.WriteLine($"{title}: {limit.Value} minutes");
                    }
                    else
                    {
                        Console.WriteLine($"{title}: no time limit");
                    }
                }
                """,
                """
                It prints:

                ```
                Light the beacon: 30 minutes
                The drowned bell: no time limit
                ```

                - `int? bellLimit = null;` compiles. With a plain `int`, it would be CS0037.
                - `limit.HasValue` asks whether there's a number. Only when there is does the code read `limit.Value`, so it can never throw.
                - The parameter is an `int?`, so `Describe` takes a number or null, and says which it got.

                Change `bellLimit` to `0` and run it again. It prints `0 minutes`: a real limit, and a harsh one, which is nothing like having no limit at all.
                """),
            new WorkedExample(
                "Three ways to read one",
                """
                int? bestTime = null;
                Console.WriteLine($"Best time: [{bestTime}]");
                Console.WriteLine($"Best time, or 0: {bestTime.GetValueOrDefault()}");
                Console.WriteLine($"Best time, or 999: {bestTime.GetValueOrDefault(999)}");

                bestTime = 412;
                if (bestTime is int seconds)
                {
                    Console.WriteLine($"Time to beat: {seconds} seconds");
                }
                Console.WriteLine($"Best time, or 999: {bestTime.GetValueOrDefault(999)}");
                """,
                """
                It prints:

                ```
                Best time: []
                Best time, or 0: 0
                Best time, or 999: 999
                Time to beat: 412 seconds
                Best time, or 999: 412
                ```

                - Before any run, `bestTime` is null, and it prints as nothing between the brackets.
                - `GetValueOrDefault()` turns null into 0. `GetValueOrDefault(999)` turns it into a fallback of your choice, and returns the real value once there is one.
                - `bestTime is int seconds` only matches when there's a value, and hands you the number as a plain `int`.

                Move the `if` up, before `bestTime = 412;`. Nothing prints for it: the pattern doesn't match null.
                """),
            new WorkedExample(
                "Lifted maths and comparisons",
                """
                int? wolfArmour = 4;
                int? matronArmour = null;

                Console.WriteLine($"Two wolves: [{wolfArmour + wolfArmour}]");
                Console.WriteLine($"Wolf and matron: [{wolfArmour + matronArmour}]");
                Console.WriteLine($"Matron above 10: {matronArmour > 10}");
                Console.WriteLine($"Matron 10 or less: {matronArmour <= 10}");
                Console.WriteLine($"Matron not inspected: {matronArmour == null}");
                """,
                """
                Your scouts have looked over the wolves' hides, but nobody has got near the Ash Matron, so her armour is unknown: null.

                It prints:

                ```
                Two wolves: [8]
                Wolf and matron: []
                Matron above 10: False
                Matron 10 or less: False
                Matron not inspected: True
                ```

                - Adding two known values works as normal. Adding an unknown one gives an unknown answer: null, which prints as nothing.
                - Both comparisons are false. A lifted comparison only says true when both sides have values and the test holds.
                - `== null` is the question that gets an honest answer.

                Set `matronArmour` to `14` and run it again. Now her armour is known: the sum becomes `[18]`, she's above 10, and she's no longer uninspected.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int? limit = null;
                if (limit < 10)
                {
                    Console.WriteLine("Hurry!");
                }
                else if (limit >= 10)
                {
                    Console.WriteLine("Plenty of time.");
                }
                else
                {
                    Console.WriteLine("No limit.");
                }
                """,
                "What does this print?",
                ["No limit.", "Hurry!", "Plenty of time.", "Nothing: comparing null with a number is an error"],
                0,
                "A comparison with a null side is false, so both tests fail and the else runs."),
            new PredictQuestion(
                """
                int? gold = null;
                Console.WriteLine($"[{gold + 10}]");
                Console.WriteLine(gold == null);
                """,
                "What does this print?",
                ["[] then True", "[10] then True", "[0] then False", "Error: + can't be used with null"],
                0,
                "Lifted +: null plus anything is null, which prints as nothing. == null is the honest check, and it's true."),
            new PredictQuestion(
                """
                int? level = 12;
                int required = level;
                Console.WriteLine(required);
                """,
                "What happens?",
                ["Error CS0266: an int? can't become an int without saying how", "It prints 12", "It prints 0", "It throws InvalidOperationException"],
                0,
                "level holds 12 here, but its type says it might be empty, so the conversion must be explicit: Value, a pattern, a cast or GetValueOrDefault."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.13.2.e1",
                Tier = ExerciseTier.Core,
                Title = "No time limit",
                Prompt = """
                    `int bellLimit = null;` is error **CS0037**: Cannot convert null to 'int' because it is a non-nullable value type. Make `bellLimit` an `int?`, and change `Describe` to take an `int? limit`: when it `HasValue`, return the minutes as before; otherwise return `no time limit`. It should print:

                    ```
                    Light the beacon: 30 minutes
                    The drowned bell: no time limit
                    ```
                    """,
                StarterCode = """
                    int beaconLimit = 30;
                    int bellLimit = null;

                    Console.WriteLine($"Light the beacon: {Describe(beaconLimit)}");
                    Console.WriteLine($"The drowned bell: {Describe(bellLimit)}");

                    static string Describe(int limit) => $"{limit} minutes";
                    """,
                ExpectedOutput = "Light the beacon: 30 minutes\nThe drowned bell: no time limit",
                MustContain = ["int? bellLimit", "Describe(int? limit)", "HasValue"],
                Hint = "An int goes into an int? parameter by itself, so beaconLimit can stay an int. The conditional operator fits: limit.HasValue ? $\"{limit.Value} minutes\" : \"no time limit\".",
                Solution = """
                    int beaconLimit = 30;
                    int? bellLimit = null;

                    Console.WriteLine($"Light the beacon: {Describe(beaconLimit)}");
                    Console.WriteLine($"The drowned bell: {Describe(bellLimit)}");

                    static string Describe(int? limit) => limit.HasValue ? $"{limit.Value} minutes" : "no time limit";
                    """,
            },
            new Exercise
            {
                Id = "2.13.2.e2",
                Tier = ExerciseTier.Core,
                Title = "Arena record",
                Prompt = """
                    A null `int?` prints as nothing, so the first line comes out as `Arena record: ` with a gap where the number should be. Use `arenaBest.GetValueOrDefault()` in both messages, so an empty record shows as 0. It should print:

                    ```
                    Arena record: 0
                    Arena record: 1240
                    ```
                    """,
                StarterCode = """
                    int? arenaBest = null;
                    Console.WriteLine($"Arena record: {arenaBest}");

                    arenaBest = 1240;
                    Console.WriteLine($"Arena record: {arenaBest}");
                    """,
                ExpectedOutput = "Arena record: 0\nArena record: 1240",
                MustContain = ["arenaBest.GetValueOrDefault()"],
                MustNotContain = ["record: 0"],
                Hint = "GetValueOrDefault() gives the value when there is one, and the type's default, 0, when there isn't.",
                Solution = """
                    int? arenaBest = null;
                    Console.WriteLine($"Arena record: {arenaBest.GetValueOrDefault()}");

                    arenaBest = 1240;
                    Console.WriteLine($"Arena record: {arenaBest.GetValueOrDefault()}");
                    """,
            },
            new Exercise
            {
                Id = "2.13.2.e3",
                Tier = ExerciseTier.Core,
                Title = "Level requirements",
                Prompt = """
                    Some quests need a minimum level and some don't, so `minimumLevel` is an `int?`. Fill in `CanTake`: if `minimumLevel is int needed` and the hero's level is below `needed`, print `{quest}: reach level {needed} first`; otherwise print `{quest}: you can take it`. It should print:

                    ```
                    The ember road: reach level 15 first
                    Rats in the cellar: you can take it
                    The old mill: you can take it
                    ```
                    """,
                StarterCode = """
                    int heroLevel = 12;
                    CanTake("The ember road", 15, heroLevel);
                    CanTake("Rats in the cellar", null, heroLevel);
                    CanTake("The old mill", 10, heroLevel);

                    static void CanTake(string quest, int? minimumLevel, int level)
                    {
                    }
                    """,
                ExpectedOutput = "The ember road: reach level 15 first\nRats in the cellar: you can take it\nThe old mill: you can take it",
                MustContain = ["is int needed"],
                Hint = "Put both tests in one if: minimumLevel is int needed && level < needed. The pattern only matches when there's a value, so the second test always has a real number.",
                Solution = """
                    int heroLevel = 12;
                    CanTake("The ember road", 15, heroLevel);
                    CanTake("Rats in the cellar", null, heroLevel);
                    CanTake("The old mill", 10, heroLevel);

                    static void CanTake(string quest, int? minimumLevel, int level)
                    {
                        if (minimumLevel is int needed && level < needed)
                        {
                            Console.WriteLine($"{quest}: reach level {needed} first");
                        }
                        else
                        {
                            Console.WriteLine($"{quest}: you can take it");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.13.2.e4",
                Tier = ExerciseTier.Core,
                Title = "The scouts' count",
                Prompt = """
                    `int count = wolves;` is error **CS0266**: Cannot implicitly convert type 'int?' to 'int'. An explicit conversion exists (are you missing a cast?). `wolves` is null when the scouts couldn't count. Inside `if (wolves.HasValue)`, read the number with `wolves.Value`; otherwise print `The scouts couldn't get close enough to count.` instead. It should print:

                    ```
                    Scouts counted 4 wolves.
                    The scouts couldn't get close enough to count.
                    ```
                    """,
                StarterCode = """
                    Report(4);
                    Report(null);

                    static void Report(int? wolves)
                    {
                        int count = wolves;
                        Console.WriteLine($"Scouts counted {count} wolves.");
                    }
                    """,
                ExpectedOutput = "Scouts counted 4 wolves.\nThe scouts couldn't get close enough to count.",
                MustContain = ["wolves.HasValue", "wolves.Value"],
                Hint = "Value is safe once HasValue has said yes. The else branch handles null.",
                Solution = """
                    Report(4);
                    Report(null);

                    static void Report(int? wolves)
                    {
                        if (wolves.HasValue)
                        {
                            int count = wolves.Value;
                            Console.WriteLine($"Scouts counted {count} wolves.");
                        }
                        else
                        {
                            Console.WriteLine("The scouts couldn't get close enough to count.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.13.2.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Only bosses give a bonus",
                Prompt = """
                    Ordinary foes give no bonus at all, which isn't the same as a bonus of 0. Make `bonus` an `int?` with the conditional operator, `int? bonus = isBoss ? 150 : null;`, as lesson 1.12.1 promised. Then unwrap it with a pattern to print the sum, or `no bonus`. It should print:

                    ```
                    Grey wolf: 40 XP, no bonus
                    The Ash Matron: 300 XP + 150 bonus = 450 XP
                    ```
                    """,
                StarterCode = """
                    Reward("Grey wolf", 40, isBoss: false);
                    Reward("The Ash Matron", 300, isBoss: true);

                    static void Reward(string foe, int baseXp, bool isBoss)
                    {
                        int bonus = isBoss ? 150 : 0;
                        Console.WriteLine($"{foe}: {baseXp} XP, bonus {bonus}");
                    }
                    """,
                ExpectedOutput = "Grey wolf: 40 XP, no bonus\nThe Ash Matron: 300 XP + 150 bonus = 450 XP",
                MustContain = ["int? bonus = isBoss ? 150 : null;"],
                MustNotContain = ["450"],
                Hint = "150 and null have no type in common, so the conditional operator uses the type you store into: int?. Then if (bonus is int extra) gives you the number to add.",
                Solution = """
                    Reward("Grey wolf", 40, isBoss: false);
                    Reward("The Ash Matron", 300, isBoss: true);

                    static void Reward(string foe, int baseXp, bool isBoss)
                    {
                        int? bonus = isBoss ? 150 : null;
                        if (bonus is int extra)
                        {
                            Console.WriteLine($"{foe}: {baseXp} XP + {extra} bonus = {baseXp + extra} XP");
                        }
                        else
                        {
                            Console.WriteLine($"{foe}: {baseXp} XP, no bonus");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.13.2.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Days since you rested",
                Prompt = """
                    `lastRest` is a `DateOnly?`: null for a hero who has never rested at an inn. Fill in `Describe`. When `lastRest.HasValue`, work out the days since with `DayNumber` (lesson 1.17.2), reaching the date inside through `lastRest.Value`, and print the date as `d MMM`. Otherwise print that the hero has never rested. It should print:

                    ```
                    Ayla last rested on 14 Mar, 6 days ago.
                    Bram has never rested at an inn.
                    ```
                    """,
                StarterCode = """
                    DateOnly gameDay = new(2026, 3, 20);
                    Describe("Ayla", new DateOnly(2026, 3, 14), gameDay);
                    Describe("Bram", null, gameDay);

                    static void Describe(string name, DateOnly? lastRest, DateOnly today)
                    {
                    }
                    """,
                ExpectedOutput = "Ayla last rested on 14 Mar, 6 days ago.\nBram has never rested at an inn.",
                MustContain = ["lastRest.HasValue", "lastRest.Value.DayNumber"],
                Hint = "today.DayNumber - lastRest.Value.DayNumber gives the days between. In the message, {lastRest.Value:d MMM} prints 14 Mar.",
                Solution = """
                    DateOnly gameDay = new(2026, 3, 20);
                    Describe("Ayla", new DateOnly(2026, 3, 14), gameDay);
                    Describe("Bram", null, gameDay);

                    static void Describe(string name, DateOnly? lastRest, DateOnly today)
                    {
                        if (lastRest.HasValue)
                        {
                            int days = today.DayNumber - lastRest.Value.DayNumber;
                            Console.WriteLine($"{name} last rested on {lastRest.Value:d MMM}, {days} days ago.");
                        }
                        else
                        {
                            Console.WriteLine($"{name} has never rested at an inn.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.13.2.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Waiting on quotes",
                Prompt = """
                    Four merchants were asked to quote for a horse. Two haven't answered, so their quotes are null. Fill in the loop: count the missing quotes in `waiting`, and keep the lowest real quote in `cheapest`, with its merchant in `seller`. It should print:

                    ```
                    Waiting on 2 quotes.
                    Cheapest: Old Tam at 18 gold.
                    ```
                    """,
                StarterCode = """
                    string[] merchants = ["Hesk", "Mara", "Old Tam", "Wren"];
                    int?[] quotes = [24, null, 18, null];

                    int waiting = 0;
                    int? cheapest = null;
                    string seller = "";

                    for (int i = 0; i < quotes.Length; i++)
                    {
                    }

                    Console.WriteLine($"Waiting on {waiting} quotes.");
                    Console.WriteLine($"Cheapest: {seller} at {cheapest} gold.");
                    """,
                ExpectedOutput = "Waiting on 2 quotes.\nCheapest: Old Tam at 18 gold.",
                MustNotContain = ["Waiting on 2", "Old Tam at"],
                Hint = "if (quotes[i] is int price) handles a real quote, and the else counts a missing one. A quote is the new cheapest when cheapest is null or price < cheapest.",
                Solution = """
                    string[] merchants = ["Hesk", "Mara", "Old Tam", "Wren"];
                    int?[] quotes = [24, null, 18, null];

                    int waiting = 0;
                    int? cheapest = null;
                    string seller = "";

                    for (int i = 0; i < quotes.Length; i++)
                    {
                        if (quotes[i] is int price)
                        {
                            if (cheapest is null || price < cheapest)
                            {
                                cheapest = price;
                                seller = merchants[i];
                            }
                        }
                        else
                        {
                            waiting++;
                        }
                    }

                    Console.WriteLine($"Waiting on {waiting} quotes.");
                    Console.WriteLine($"Cheapest: {seller} at {cheapest} gold.");
                    """,
            },
            new Exercise
            {
                Id = "2.13.2.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Cooldowns",
                Prompt = """
                    Each ability has an `int? Cooldown`, and Strike has none at all. `readyOn[i]` holds the round when ability `i` comes off cooldown, or null when it's ready; a new `int?[]` starts all null, so everything starts ready. For rounds 1 to 6:

                    1. Set back to null every `readyOn` entry that is `<= round`.
                    2. Use the first ready ability in the array, and print it as `Round 1: Ember lance`.
                    3. If it has a cooldown, set its `readyOn` to the round plus the cooldown.

                    Then print each ability's state: `ready on round 9`, or `ready now`. It should print:

                    ```
                    Round 1: Ember lance
                    Round 2: Shield bash
                    Round 3: Strike
                    Round 4: Shield bash
                    Round 5: Ember lance
                    Round 6: Shield bash
                    Ember lance: ready on round 9
                    Shield bash: ready on round 8
                    Strike: ready now
                    ```
                    """,
                StarterCode = """
                    Ability[] abilities =
                    [
                        new Ability("Ember lance", 4),
                        new Ability("Shield bash", 2),
                        new Ability("Strike", null),
                    ];

                    int?[] readyOn = new int?[abilities.Length];

                    record Ability(string Name, int? Cooldown);
                    """,
                ExpectedOutput = "Round 1: Ember lance\nRound 2: Shield bash\nRound 3: Strike\nRound 4: Shield bash\nRound 5: Ember lance\nRound 6: Shield bash\nEmber lance: ready on round 9\nShield bash: ready on round 8\nStrike: ready now",
                MustContain = ["<= round"],
                MustNotContain = ["Round 1", "round 9"],
                Hint = "A comparison with null is false, so readyOn[i] <= round only clears abilities that are cooling down. A small static local function can return the index of the first null slot, and abilities[chosen].Cooldown is int cooldown tells you whether to set one.",
                Solution = """
                    Ability[] abilities =
                    [
                        new Ability("Ember lance", 4),
                        new Ability("Shield bash", 2),
                        new Ability("Strike", null),
                    ];

                    int?[] readyOn = new int?[abilities.Length];

                    for (int round = 1; round <= 6; round++)
                    {
                        for (int i = 0; i < abilities.Length; i++)
                        {
                            if (readyOn[i] <= round)
                            {
                                readyOn[i] = null;
                            }
                        }

                        int chosen = FirstReady(readyOn);
                        Console.WriteLine($"Round {round}: {abilities[chosen].Name}");
                        if (abilities[chosen].Cooldown is int cooldown)
                        {
                            readyOn[chosen] = round + cooldown;
                        }
                    }

                    for (int i = 0; i < abilities.Length; i++)
                    {
                        string state = readyOn[i] is int readyRound ? $"ready on round {readyRound}" : "ready now";
                        Console.WriteLine($"{abilities[i].Name}: {state}");
                    }

                    static int FirstReady(int?[] readyOn)
                    {
                        for (int i = 0; i < readyOn.Length; i++)
                        {
                            if (readyOn[i] is null)
                            {
                                return i;
                            }
                        }
                        throw new InvalidOperationException("Nothing is ready.");
                    }

                    record Ability(string Name, int? Cooldown);
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.13.2.d1",
                Prompt = "This should print `No record yet`, then `Record: 412 seconds`. It crashes with **InvalidOperationException**: Nullable object must have a value. The editor also shows warning **CS8629** on `best.Value`.",
                BrokenCode = """
                    int? arenaBest = null;
                    ShowRecord(arenaBest);
                    arenaBest = 412;
                    ShowRecord(arenaBest);

                    static void ShowRecord(int? best)
                    {
                        Console.WriteLine($"Record: {best.Value} seconds");
                    }
                    """,
                ExpectedOutput = "No record yet\nRecord: 412 seconds",
                Hint = "The first call passes null, and Value throws when there's nothing inside. Check first: a pattern such as best is int seconds does the check and the unwrap together.",
                Solution = """
                    int? arenaBest = null;
                    ShowRecord(arenaBest);
                    arenaBest = 412;
                    ShowRecord(arenaBest);

                    static void ShowRecord(int? best)
                    {
                        if (best is int seconds)
                        {
                            Console.WriteLine($"Record: {seconds} seconds");
                        }
                        else
                        {
                            Console.WriteLine("No record yet");
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.13.2.d2",
                Prompt = "Rats in the cellar has no time limit, so its line should read `Rats in the cellar: no time limit`. Instead it says `Rats in the cellar: hurry,  minutes left!`, with nothing where the number should be.",
                BrokenCode = """
                    CheckTimer("Light the beacon", 4);
                    CheckTimer("The drowned bell", 12);
                    CheckTimer("Rats in the cellar", null);

                    static void CheckTimer(string quest, int? minutesLeft)
                    {
                        if (minutesLeft >= 5)
                        {
                            Console.WriteLine($"{quest}: plenty of time");
                        }
                        else
                        {
                            Console.WriteLine($"{quest}: hurry, {minutesLeft} minutes left!");
                        }
                    }
                    """,
                ExpectedOutput = "Light the beacon: hurry, 4 minutes left!\nThe drowned bell: plenty of time\nRats in the cellar: no time limit",
                Hint = "With null, minutesLeft >= 5 is false, so null falls into the else meant for small numbers. Test for null first.",
                Solution = """
                    CheckTimer("Light the beacon", 4);
                    CheckTimer("The drowned bell", 12);
                    CheckTimer("Rats in the cellar", null);

                    static void CheckTimer(string quest, int? minutesLeft)
                    {
                        if (minutesLeft is null)
                        {
                            Console.WriteLine($"{quest}: no time limit");
                        }
                        else if (minutesLeft >= 5)
                        {
                            Console.WriteLine($"{quest}: plenty of time");
                        }
                        else
                        {
                            Console.WriteLine($"{quest}: hurry, {minutesLeft} minutes left!");
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is `int?` short for?",
                null,
                ["Nullable<int>: a struct holding an int and a flag saying whether it has one", "A reference to an int stored on the heap", "An int that starts at -1 to mean none", "An int that can never change once it's set"],
                0,
                "The ? on a value type makes a Nullable<T>. It's still a struct, copied like one, with no object on the heap."),
            new QuizQuestion(
                "`limit` is an `int?` holding null. What do `limit < 10` and `limit >= 10` give?",
                null,
                ["Both false", "true and false", "false and true", "Both throw InvalidOperationException"],
                0,
                "Lifted comparisons give false whenever a side is null. When null means something, test for it first."),
            new QuizQuestion(
                "`level` is an `int?` that might be null. Which gives an `int` without ever throwing?",
                null,
                ["level.GetValueOrDefault()", "level.Value", "(int)level", "level.HasValue"],
                0,
                "Value and a cast both throw when level is null, and HasValue is a bool. GetValueOrDefault gives 0 instead."),
            new QuizQuestion(
                "What happens when you read `.Value` on an `int?` that holds null?",
                null,
                ["It throws InvalidOperationException", "It returns 0", "It returns null", "It's a compile error"],
                0,
                "Value checks the flag and throws: Nullable object must have a value. The compiler can only warn (CS8629) where it can't see a check."),
            new QuizQuestion(
                "Why does `int? bonus = isBoss ? 150 : null;` compile?",
                null,
                ["Since C# 9, when the two sides have no common type, ?: uses the type it's stored into", "null quietly becomes 0", "The compiler makes bonus an object", "It doesn't: you have to write (int?)150"],
                0,
                "150 and null have no type in common, which was CS0173 before C# 9. Now the target type, int?, fits both sides."),
            new QuizQuestion(
                "What does this print when `score` is an `int?` holding null?",
                "Console.WriteLine($\"[{score}]\");",
                ["[]", "[null]", "[0]", "It throws NullReferenceException"],
                0,
                "A null nullable value prints as empty text, so only the brackets appear."),
        ],
        RecapCards =
        [
            new RecapCard("2.13.2.c1", "What does int? mean?", "An int that may also be null. It's short for Nullable<int>, a struct holding the number and a flag saying whether there is one."),
            new RecapCard("2.13.2.c2", "Three safe ways to read an int?", "Check HasValue before reading Value, unwrap with a pattern (if (x is int n)), or use GetValueOrDefault(fallback)."),
            new RecapCard("2.13.2.c3", "What do maths and comparisons do with a null int?", "Arithmetic gives null. <, >, <= and >= give false. == treats two nulls as equal, so == null is the honest test."),
            new RecapCard("2.13.2.c4", "Why can't you write int copy = maybe; when maybe is nullable?", "CS0266: maybe might be empty. Say how to get the number: Value after a check, a pattern, a cast, or GetValueOrDefault."),
        ],
    };

    private static LessonContent NullableReferenceTypes() => new()
    {
        LessonId = "2.13.3",
        Concept = """
            Lesson 2.1.7 gave you a glimpse: `Monster` promises "never null", and `Monster?` says "might be null". This lesson is the whole feature, called **nullable reference types**. It lets your types say which references may be missing, so the compiler can point at null bugs before the program ever runs.

            Before C# 8, any reference could be null, and nothing in the code told you which ones really might be. You found out from a NullReferenceException, often far from the line that caused it. Now the type itself tells you.

            Think of the log kept at a castle gate. Every rider must give a name, so the name column is never blank. The escort column may be blank, because many riders travel alone. A clerk who knows which columns can be blank never tries to greet an escort who isn't there.

            **Annotations.** The `?` on a reference type is an **annotation**:

            - `string name` promises a real string, never null.
            - `string? title` says the title may be null, so check before you use it with a dot.

            It works the same for every reference type: `Foe` and `Foe?`, `Quest` and `Quest?`. Unlike `int?` (lesson 2.13.2), `string?` is not a different type. At run time `string` and `string?` are both plain `System.String`. The `?` is information for the compiler, and nothing more.

            **Flow analysis.** The compiler follows each variable through your code and knows its **null-state** at every point: **not-null** or **maybe-null**. A `string?` starts out maybe-null, and a check changes that:

            ```
            string? title = TitleOf(hero);
            if (title is null)
            {
                return;
            }
            Console.WriteLine(title.ToUpperInvariant());   // no warning: title can't be null here
            ```

            Assigning a real value works too. After `title = "the Unbowed";`, the compiler knows `title` holds a string.

            **Arrays have two places for a `?`.**

            - `string?[]`: the array is always there, but any slot may be null, like a belt with empty pouches.
            - `string[]?`: the array itself may be missing, but every string in it is real.
            - `string?[]?`: both.

            **Fix warnings honestly.** Every nullable warning asks one question: can this really be null?

            - If it can't, make that true. Set it in the constructor, give it a starting value, mark it `required` (lesson 2.2.7), or check a maybe-null value before you pass it on.
            - If it can, because "absent" is a real state (no title, no companion, no quest found), say so with `?`, then check it before each use.

            Never add `?` just to make a warning go away. It hands the problem to every line that uses the value. There's also an operator, `!`, that silences a warning without fixing anything. Lesson 2.13.7 shows why it's a last resort.

            **Switching it on and off.** New .NET projects switch the feature on with `<Nullable>enable</Nullable>` in the project file, and Sharpen always has it on. Inside a file, `#nullable disable` switches it off from that line, `#nullable enable` switches it on, and `#nullable restore` goes back to the project's setting. Code in a disabled stretch is **oblivious**: the compiler doesn't know whether its references may be null, so it never warns about them. You'll meet `#nullable disable` in older code that hasn't been updated yet.

            **Warnings, not errors.** The program still compiles, and it can still crash. Many teams turn these warnings into errors with `<WarningsAsErrors>Nullable</WarningsAsErrors>` in the project file. In Sharpen they appear under your code but don't stop it running, so treat each one as a bug report.

            **Warnings to know:**

            - **CS8600**: Converting null literal or possible null value to non-nullable type. For example `string name = Console.ReadLine();`, because `ReadLine` returns `string?`.
            - **CS8602**: Dereference of a possibly null reference. A `.` on something that might be null.
            - **CS8603**: Possible null reference return. A method promises `Foe` but can return null.
            - **CS8604**: Possible null reference argument for parameter 'name' in 'void Greet(string name)'. A maybe-null value passed where the parameter promises a real one.
            - **CS8618**: Non-nullable property 'Name' must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring the property as nullable.
            - **CS8625**: Cannot convert null literal to non-nullable reference type. For example `string companion = null;`.
            """,
        UnderTheHood = """
            **Erased at run time.** The compiler records each annotation in the compiled program with hidden attributes, `NullableAttribute` and `NullableContextAttribute`, so other projects that use your code see the same promises. The runtime ignores them. A `string?` variable holds an ordinary reference, and nothing checks it while the program runs. That's why an ignored warning can still end in a NullReferenceException.

            **Null-state follows every path.** The compiler walks each path through a method. Where paths meet, such as after an `if`, a variable counts as not-null only if it's not-null on every path that leads there. Besides locals and parameters, it tracks fields and properties you read through a variable, such as `hero.Title` after you check it.

            **Optimistic on purpose.** A perfect analysis would drown you in warnings, so it makes some friendly guesses. After you check `hero.Title`, it assumes a method call in between doesn't change it. Arrays are a known gap: `new string[3]` is three nulls, yet its type is `string[]` and there's no warning. When you make an array of a reference type with `new T[n]`, declare it `T?[]` to be honest about the empty slots.

            **var.** For a reference type, `var` always declares the `?` version. `var reply = Console.ReadLine();` makes `reply` a `string?`, and the null-state says whether it holds null right now. So `var` never causes CS8600.

            **Library annotations.** The .NET libraries are annotated, which is how the compiler knows `Console.ReadLine()` returns `string?` and `string.ToUpperInvariant()` never returns null. Code compiled without the feature carries no annotations, so it's oblivious, and the compiler can't help you with it.

            **Half on.** `#nullable enable annotations` switches on just the `?` syntax, and `#nullable enable warnings` just the warnings. They exist for moving a big old project over one file at a time.
            """,
        Examples =
        [
            new WorkedExample(
                "A promise and a maybe",
                """
                var ayla = new Hero("Ayla", "Warden of the Ashwood");
                var bram = new Hero("Bram", null);
                Console.WriteLine(ayla.Banner());
                Console.WriteLine(bram.Banner());

                class Hero(string name, string? title)
                {
                    public string Name { get; } = name;

                    public string? Title { get; } = title;

                    public string Banner()
                    {
                        if (Title is null)
                        {
                            return Name.ToUpperInvariant();
                        }

                        return $"{Name.ToUpperInvariant()}, {Title.ToUpperInvariant()}";
                    }
                }
                """,
                """
                It prints:

                ```
                AYLA, WARDEN OF THE ASHWOOD
                BRAM
                ```

                - `Name` is a `string`, so `Name.ToUpperInvariant()` needs no check. Every hero has a name.
                - `Title` is a `string?`, because plenty of heroes have no title yet. That's a real state, so the `?` is honest.
                - After `if (Title is null) return ...;`, the compiler knows `Title` holds a string on the last line, so there's no warning there.

                Delete the whole `if` block. Sharpen warns CS8602 on `Title.ToUpperInvariant()`, and when you run it, Bram's banner crashes with a NullReferenceException.
                """),
            new WorkedExample(
                "Not found is a real answer",
                """
                Foe[] den = [new Foe("Grey wolf", 30), new Foe("Cave bear", 90)];

                string[] tracks = ["Cave bear", "Marsh troll"];
                foreach (string track in tracks)
                {
                    Foe? foe = FindFoe(den, track);
                    if (foe is null)
                    {
                        Console.WriteLine($"No {track} in this den.");
                    }
                    else
                    {
                        Console.WriteLine($"You find the {foe.Name}: {foe.Health} health.");
                    }
                }

                static Foe? FindFoe(Foe[] foes, string name)
                {
                    foreach (Foe foe in foes)
                    {
                        if (foe.Name == name)
                        {
                            return foe;
                        }
                    }

                    return null;
                }

                record Foe(string Name, int Health);
                """,
                """
                It prints:

                ```
                You find the Cave bear: 90 health.
                No Marsh troll in this den.
                ```

                - `Foe?` in the header tells every caller "this can come back empty". Returning null is then keeping the promise, not breaking it.
                - The caller stores the answer in a `Foe?`, and the compiler won't let it use `foe.Name` quietly until it has checked.
                - In the `else` branch, flow analysis knows `foe` isn't null.

                Take the `?` out of the header, so it says `static Foe FindFoe`. Now `return null;` earns CS8603: Possible null reference return. The header would be lying.
                """),
            new WorkedExample(
                "Empty slots and a missing array",
                """
                string?[] belt = ["Healing potion", null, "Smoke bomb"];
                for (int i = 0; i < belt.Length; i++)
                {
                    string? item = belt[i];
                    Console.WriteLine($"Pouch {i + 1}: {(item is null ? "empty" : item)}");
                }

                Console.WriteLine(Spells(null));
                Console.WriteLine(Spells(["Kindle", "Ward"]));

                static string Spells(string[]? spellbook)
                {
                    if (spellbook is null)
                    {
                        return "You carry no spellbook.";
                    }

                    return $"Spells: {string.Join(", ", spellbook)}";
                }
                """,
                """
                It prints:

                ```
                Pouch 1: Healing potion
                Pouch 2: empty
                Pouch 3: Smoke bomb
                You carry no spellbook.
                Spells: Kindle, Ward
                ```

                - `string?[]` is a belt that always exists, with pouches that may be empty. Each slot is checked before it's used.
                - `string[]?` is a spellbook you may not own at all. Once you've checked the array, every spell in it is a real string.
                - Copying `belt[i]` into a local first, then checking the local, is a good habit: you read the slot once, and the check and the use are about the same value.

                Change `belt` to `string[]`. The nulls in the list now earn warnings, because a `string` slot promises a real string.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                string name = Console.ReadLine();
                Console.WriteLine($"Welcome, {name}!");
                """,
                "Sharpen shows a warning on the first line. Which one?",
                ["CS8600: ReadLine returns string?, but name promises it's never null", "CS8602: name is used without a check", "CS0029: ReadLine returns a different type", "None: a string can hold null"],
                0,
                "ReadLine returns null when input runs out, so its return type is string?. Putting that into a string breaks the promise. Interpolating name doesn't use a dot, so there's no CS8602."),
            new PredictQuestion(
                """
                string? title = null;
                if (title is null)
                {
                    title = "the Unbowed";
                }
                Console.WriteLine(title.ToUpperInvariant());
                """,
                "Does the last line get warning CS8602?",
                ["No: on every path, title holds a string by then", "Yes: title is declared string?", "Yes: the if might not run", "It's an error, not a warning"],
                0,
                "If the if runs, title is given a string. If it doesn't, title wasn't null. Flow analysis checks both paths, so the last line is safe and prints THE UNBOWED."),
            new PredictQuestion(
                """
                string? a = "Ayla";
                string b = "Bram";
                Console.WriteLine(a.GetType() == b.GetType());
                """,
                "What does this print?",
                ["True", "False", "Error: string? is a different type", "Warning CS8602, then False"],
                0,
                "string? and string are the same type at run time, System.String. The ? is only for the compiler. And a was just given a real string, so a.GetType() earns no warning."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.13.3.e1",
                Tier = ExerciseTier.Core,
                Title = "No companion yet",
                Prompt = "This prints the right thing, but Sharpen warns **CS8625**: Cannot convert null literal to non-nullable reference type. `string` promises a real string, yet a hero really can travel without a companion. Make the type tell the truth: declare `companion` as `string?`. It should print `You travel alone.` and `Isolde walks beside you.`.",
                StarterCode = """
                    string companion = null;
                    if (companion is null)
                    {
                        Console.WriteLine("You travel alone.");
                    }

                    companion = "Isolde";
                    Console.WriteLine($"{companion} walks beside you.");
                    """,
                ExpectedOutput = "You travel alone.\nIsolde walks beside you.",
                MustContain = ["string? companion = null;"],
                Hint = "Only the declaration changes. Once Isolde joins, flow analysis knows companion holds a string.",
                Solution = """
                    string? companion = null;
                    if (companion is null)
                    {
                        Console.WriteLine("You travel alone.");
                    }

                    companion = "Isolde";
                    Console.WriteLine($"{companion} walks beside you.");
                    """,
            },
            new Exercise
            {
                Id = "2.13.3.e2",
                Tier = ExerciseTier.Core,
                Title = "Check the title",
                Prompt = """
                    Sharpen warns **CS8602**: Dereference of a possibly null reference, on `title.ToUpperInvariant()`. It's right: Bram has no title, and the program crashes with a NullReferenceException. In `PrintTitle`, check `title` first, and print `Bram has no title.` when it's null. It should print:

                    ```
                    Ayla, WARDEN OF THE ASHWOOD
                    Bram has no title.
                    ```
                    """,
                StarterCode = """
                    PrintTitle("Ayla");
                    PrintTitle("Bram");

                    static void PrintTitle(string name)
                    {
                        string? title = TitleOf(name);
                        Console.WriteLine($"{name}, {title.ToUpperInvariant()}");
                    }

                    static string? TitleOf(string name) => name switch
                    {
                        "Ayla" => "Warden of the Ashwood",
                        "Isolde" => "Oathsworn",
                        _ => null,
                    };
                    """,
                ExpectedOutput = "Ayla, WARDEN OF THE ASHWOOD\nBram has no title.",
                Hint = "if (title is null) { print the message; return; } Below that check, the compiler knows title is a real string.",
                Solution = """
                    PrintTitle("Ayla");
                    PrintTitle("Bram");

                    static void PrintTitle(string name)
                    {
                        string? title = TitleOf(name);
                        if (title is null)
                        {
                            Console.WriteLine($"{name} has no title.");
                            return;
                        }

                        Console.WriteLine($"{name}, {title.ToUpperInvariant()}");
                    }

                    static string? TitleOf(string name) => name switch
                    {
                        "Ayla" => "Warden of the Ashwood",
                        "Isolde" => "Oathsworn",
                        _ => null,
                    };
                    """,
            },
            new Exercise
            {
                Id = "2.13.3.e3",
                Tier = ExerciseTier.Core,
                Title = "A header that tells the truth",
                Prompt = "Sharpen warns **CS8603**: Possible null reference return. `NextOpen` promises a `Quest`, but when every quest is done it returns null. Change its header so it promises a `Quest?` instead. The output, `Next: Z01-Q007 The drowned bell` and `Nothing left to do.`, doesn't change.",
                StarterCode = """
                    Quest[] log =
                    [
                        new Quest("Z01-Q004", "Light the beacon", Done: true),
                        new Quest("Z01-Q007", "The drowned bell", Done: false),
                    ];
                    Quest[] finished = [new Quest("Z01-Q001", "Wake the smith", Done: true)];

                    Report(log);
                    Report(finished);

                    static void Report(Quest[] quests)
                    {
                        Quest? next = NextOpen(quests);
                        Console.WriteLine(next is null ? "Nothing left to do." : $"Next: {next.Id} {next.Title}");
                    }

                    static Quest NextOpen(Quest[] quests)
                    {
                        foreach (Quest quest in quests)
                        {
                            if (!quest.Done)
                            {
                                return quest;
                            }
                        }

                        return null;
                    }

                    record Quest(string Id, string Title, bool Done);
                    """,
                ExpectedOutput = "Next: Z01-Q007 The drowned bell\nNothing left to do.",
                MustContain = ["static Quest? NextOpen(Quest[] quests)"],
                Hint = "One character in the header. The callers already check for null, so nothing else needs to change.",
                Solution = """
                    Quest[] log =
                    [
                        new Quest("Z01-Q004", "Light the beacon", Done: true),
                        new Quest("Z01-Q007", "The drowned bell", Done: false),
                    ];
                    Quest[] finished = [new Quest("Z01-Q001", "Wake the smith", Done: true)];

                    Report(log);
                    Report(finished);

                    static void Report(Quest[] quests)
                    {
                        Quest? next = NextOpen(quests);
                        Console.WriteLine(next is null ? "Nothing left to do." : $"Next: {next.Id} {next.Title}");
                    }

                    static Quest? NextOpen(Quest[] quests)
                    {
                        foreach (Quest quest in quests)
                        {
                            if (!quest.Done)
                            {
                                return quest;
                            }
                        }

                        return null;
                    }

                    record Quest(string Id, string Title, bool Done);
                    """,
            },
            new Exercise
            {
                Id = "2.13.3.e4",
                Tier = ExerciseTier.Core,
                Title = "Empty gear slots",
                Prompt = """
                    Some gear slots are empty, so `worn` holds nulls, and the program crashes on the first one. Declare `worn` as `string?[]`, then print `nothing` for an empty slot. It should print:

                    ```
                    Head: iron cap
                    Chest: nothing
                    Legs: leather greaves
                    Feet: nothing
                    ```
                    """,
                StarterCode = """
                    string[] slots = ["Head", "Chest", "Legs", "Feet"];
                    string[] worn = ["Iron cap", null, "Leather greaves", null];

                    for (int i = 0; i < slots.Length; i++)
                    {
                        Console.WriteLine($"{slots[i]}: {worn[i].ToLowerInvariant()}");
                    }
                    """,
                ExpectedOutput = "Head: iron cap\nChest: nothing\nLegs: leather greaves\nFeet: nothing",
                MustContain = ["string?[] worn"],
                Hint = "Copy worn[i] into a string? local, check the local, then use it.",
                Solution = """
                    string[] slots = ["Head", "Chest", "Legs", "Feet"];
                    string?[] worn = ["Iron cap", null, "Leather greaves", null];

                    for (int i = 0; i < slots.Length; i++)
                    {
                        string? item = worn[i];
                        Console.WriteLine(item is null ? $"{slots[i]}: nothing" : $"{slots[i]}: {item.ToLowerInvariant()}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.13.3.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Only real names at the inn",
                Prompt = """
                    One guest gives a name, then input runs out and `ReadLine` returns null. Sharpen warns **CS8604**: Possible null reference argument for parameter 'name' in 'void Greet(string name)', and the program crashes. Keep `Greet` exactly as it is: its promise is right. Add `static void Answer(string? reply)`, which prints `Nobody answers.` for null and otherwise calls `Greet`, and call `Answer` for both replies. It should print:

                    ```
                    Welcome to the Ember Inn, Ayla!
                    Nobody answers.
                    ```
                    """,
                StarterCode = """
                    string? first = Console.ReadLine();
                    string? second = Console.ReadLine();
                    Greet(first);
                    Greet(second);

                    static void Greet(string name) => Console.WriteLine($"Welcome to the Ember Inn, {name.Trim()}!");
                    """,
                ExpectedOutput = "Welcome to the Ember Inn, Ayla!\nNobody answers.",
                Input = ["Ayla"],
                MustContain = ["static void Answer(string? reply)", "static void Greet(string name)"],
                Hint = "Answer takes the maybe-null value and checks it. After the check, reply is a real string, so passing it to Greet earns no warning.",
                Solution = """
                    string? first = Console.ReadLine();
                    string? second = Console.ReadLine();
                    Answer(first);
                    Answer(second);

                    static void Answer(string? reply)
                    {
                        if (reply is null)
                        {
                            Console.WriteLine("Nobody answers.");
                            return;
                        }

                        Greet(reply);
                    }

                    static void Greet(string name) => Console.WriteLine($"Welcome to the Ember Inn, {name.Trim()}!");
                    """,
            },
            new Exercise
            {
                Id = "2.13.3.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Switch the checks back on",
                Prompt = """
                    Someone silenced this file with `#nullable disable`, and now it crashes on the second stone with no warning at all. Delete that line. Then fix what the warnings show: `FindRune` can return null, so its header should say `string?`, and the loop should print `no rune` for a stone without one. It should print:

                    ```
                    Stone 1: ASH
                    Stone 2: no rune
                    Stone 3: EMBER
                    ```
                    """,
                StarterCode = """
                    #nullable disable

                    for (int stone = 1; stone <= 3; stone++)
                    {
                        string rune = FindRune(stone);
                        Console.WriteLine($"Stone {stone}: {rune.ToUpperInvariant()}");
                    }

                    static string FindRune(int stone) => stone switch
                    {
                        1 => "ash",
                        3 => "ember",
                        _ => null,
                    };
                    """,
                ExpectedOutput = "Stone 1: ASH\nStone 2: no rune\nStone 3: EMBER",
                MustContain = ["static string? FindRune(int stone)"],
                MustNotContain = ["#nullable disable"],
                Hint = "Fix the header first. The loop's warnings then show you that rune must be a string?, and that it must be checked before the dot.",
                Solution = """
                    for (int stone = 1; stone <= 3; stone++)
                    {
                        string? rune = FindRune(stone);
                        Console.WriteLine(rune is null ? $"Stone {stone}: no rune" : $"Stone {stone}: {rune.ToUpperInvariant()}");
                    }

                    static string? FindRune(int stone) => stone switch
                    {
                        1 => "ash",
                        3 => "ember",
                        _ => null,
                    };
                    """,
            },
            new Exercise
            {
                Id = "2.13.3.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Two places for a question mark",
                Prompt = """
                    `CountMembers` counts the heroes in a party's slots. But a scouting party may not exist at all, and any slot may be empty. Change the parameter to `string?[]? slots`, return 0 when the array is missing, and count only the slots that aren't null. It should print:

                    ```
                    Party: 2
                    Scouts: 0
                    Camp: 0
                    ```
                    """,
                StarterCode = """
                    string?[] party = ["Ayla", null, "Bram", null];
                    string?[]? scouts = null;
                    string?[] camp = new string?[3];

                    Console.WriteLine($"Party: {CountMembers(party)}");
                    Console.WriteLine($"Scouts: {CountMembers(scouts)}");
                    Console.WriteLine($"Camp: {CountMembers(camp)}");

                    static int CountMembers(string[] slots)
                    {
                        int count = 0;
                        foreach (string slot in slots)
                        {
                            count++;
                        }
                        return count;
                    }
                    """,
                ExpectedOutput = "Party: 2\nScouts: 0\nCamp: 0",
                MustContain = ["static int CountMembers(string?[]? slots)"],
                Hint = "The first ? is about each slot, the second about the array. Check the array with is null before the loop, and each slot with is not null inside it.",
                Solution = """
                    string?[] party = ["Ayla", null, "Bram", null];
                    string?[]? scouts = null;
                    string?[] camp = new string?[3];

                    Console.WriteLine($"Party: {CountMembers(party)}");
                    Console.WriteLine($"Scouts: {CountMembers(scouts)}");
                    Console.WriteLine($"Camp: {CountMembers(camp)}");

                    static int CountMembers(string?[]? slots)
                    {
                        if (slots is null)
                        {
                            return 0;
                        }

                        int count = 0;
                        foreach (string? slot in slots)
                        {
                            if (slot is not null)
                            {
                                count++;
                            }
                        }
                        return count;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.13.3.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The bounty board",
                Prompt = """
                    Finish the bounty board. Choose each type by asking: can this really be missing?

                    - `class Bounty` has `Id`, `Target` and `Reward`, which every bounty must have, so make them `required` with `init`. It also has `ClaimedBy`, the hero who took it, which is null while the bounty is open, with `set`, since it changes.
                    - `static Bounty? Find(Bounty[] bounties, string id)` returns the bounty with that ID, or null when there isn't one.
                    - `static string Describe(Bounty bounty)` returns a line such as `Z02-Q011: Cave bear, 40 gold, open`, with `claimed by Bram` in place of `open` once someone has claimed it.

                    It should print:

                    ```
                    Z02-Q011: Cave bear, 40 gold, open
                    Z02-Q014: Mire hag, 120 gold, claimed by Bram
                    Z02-Q099: no such bounty
                    Z02-Q011: Cave bear, 40 gold, claimed by Ayla
                    ```
                    """,
                StarterCode = """
                    Bounty[] board =
                    [
                        new Bounty { Id = "Z02-Q011", Target = "Cave bear", Reward = 40 },
                        new Bounty { Id = "Z02-Q014", Target = "Mire hag", Reward = 120, ClaimedBy = "Bram" },
                    ];

                    string[] ids = ["Z02-Q011", "Z02-Q014", "Z02-Q099"];
                    foreach (string id in ids)
                    {
                        Bounty? bounty = Find(board, id);
                        Console.WriteLine(bounty is null ? $"{id}: no such bounty" : Describe(bounty));
                    }

                    Bounty? cave = Find(board, "Z02-Q011");
                    if (cave is not null)
                    {
                        cave.ClaimedBy = "Ayla";
                        Console.WriteLine(Describe(cave));
                    }

                    // Write Find and Describe here.

                    class Bounty
                    {
                    }
                    """,
                ExpectedOutput = "Z02-Q011: Cave bear, 40 gold, open\nZ02-Q014: Mire hag, 120 gold, claimed by Bram\nZ02-Q099: no such bounty\nZ02-Q011: Cave bear, 40 gold, claimed by Ayla",
                MustContain = ["required string Id", "required string Target", "string? ClaimedBy", "static Bounty? Find("],
                Hint = "Find is a foreach that returns the matching bounty, with return null; after the loop. In Describe, work out the status first: ClaimedBy is null ? \"open\" : $\"claimed by {bounty.ClaimedBy}\".",
                Solution = """
                    Bounty[] board =
                    [
                        new Bounty { Id = "Z02-Q011", Target = "Cave bear", Reward = 40 },
                        new Bounty { Id = "Z02-Q014", Target = "Mire hag", Reward = 120, ClaimedBy = "Bram" },
                    ];

                    string[] ids = ["Z02-Q011", "Z02-Q014", "Z02-Q099"];
                    foreach (string id in ids)
                    {
                        Bounty? bounty = Find(board, id);
                        Console.WriteLine(bounty is null ? $"{id}: no such bounty" : Describe(bounty));
                    }

                    Bounty? cave = Find(board, "Z02-Q011");
                    if (cave is not null)
                    {
                        cave.ClaimedBy = "Ayla";
                        Console.WriteLine(Describe(cave));
                    }

                    static Bounty? Find(Bounty[] bounties, string id)
                    {
                        foreach (Bounty bounty in bounties)
                        {
                            if (bounty.Id == id)
                            {
                                return bounty;
                            }
                        }

                        return null;
                    }

                    static string Describe(Bounty bounty)
                    {
                        string status = bounty.ClaimedBy is null ? "open" : $"claimed by {bounty.ClaimedBy}";
                        return $"{bounty.Id}: {bounty.Target}, {bounty.Reward} gold, {status}";
                    }

                    class Bounty
                    {
                        public required string Id { get; init; }

                        public required string Target { get; init; }

                        public required int Reward { get; init; }

                        public string? ClaimedBy { get; set; }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.13.3.d1",
                Prompt = "This should print `Ayla draws the ashwood bow.` and `Bram fights bare-handed.`. Sharpen warns **CS8602**: Dereference of a possibly null reference, on `Weapon.ToLowerInvariant()`, and the program crashes with a NullReferenceException when it reaches Bram.",
                BrokenCode = """
                    Hero[] party = [new Hero("Ayla", "Ashwood bow"), new Hero("Bram", null)];
                    foreach (var hero in party)
                    {
                        Console.WriteLine(hero.Describe());
                    }

                    record Hero(string Name, string? Weapon)
                    {
                        public string Describe() => $"{Name} draws the {Weapon.ToLowerInvariant()}.";
                    }
                    """,
                ExpectedOutput = "Ayla draws the ashwood bow.\nBram fights bare-handed.",
                Hint = "Weapon is string? because a hero can be unarmed. Check it before using the dot, and say something different when it's null.",
                Solution = """
                    Hero[] party = [new Hero("Ayla", "Ashwood bow"), new Hero("Bram", null)];
                    foreach (var hero in party)
                    {
                        Console.WriteLine(hero.Describe());
                    }

                    record Hero(string Name, string? Weapon)
                    {
                        public string Describe() => Weapon is null
                            ? $"{Name} fights bare-handed."
                            : $"{Name} draws the {Weapon.ToLowerInvariant()}.";
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.13.3.d2",
                Prompt = "This should print `ISOLDE, stance: protect`. It crashes with a NullReferenceException in `Banner`, and Sharpen had already warned on the constructor: **CS8618**: Non-nullable property 'Name' must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring the property as nullable.",
                BrokenCode = """
                    var isolde = new Companion("Isolde", "protect");
                    Console.WriteLine(isolde.Banner());

                    class Companion
                    {
                        public Companion(string name, string stance)
                        {
                            Stance = stance;
                        }

                        public string Name { get; }

                        public string Stance { get; }

                        public string Banner() => $"{Name.ToUpperInvariant()}, stance: {Stance}";
                    }
                    """,
                ExpectedOutput = "ISOLDE, stance: protect",
                Hint = "Name promises a real string, but the constructor never sets it, so it's still null. Every companion has a name: making it string? would be the wrong fix.",
                Solution = """
                    var isolde = new Companion("Isolde", "protect");
                    Console.WriteLine(isolde.Banner());

                    class Companion
                    {
                        public Companion(string name, string stance)
                        {
                            Name = name;
                            Stance = stance;
                        }

                        public string Name { get; }

                        public string Stance { get; }

                        public string Banner() => $"{Name.ToUpperInvariant()}, stance: {Stance}";
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does the `?` in `string?` change when the program runs?",
                null,
                ["Nothing: it's information for the compiler's checks", "It wraps the string in a Nullable<string>", "It makes the runtime check for null before every use", "It turns the string into a value type"],
                0,
                "string? and string are the same type at run time. Only int? and other nullable value types are really different types."),
            new QuizQuestion(
                "Which warning means you used `.` on something that might be null?",
                null,
                ["CS8602", "CS8600", "CS8603", "CS8618"],
                0,
                "CS8602 is Dereference of a possibly null reference. CS8600 is a maybe-null value going into a non-nullable variable, CS8603 a possible null return, and CS8618 a property left null by the constructor."),
            new QuizQuestion(
                "A party roster always exists, but some of its slots may be empty. Which type fits?",
                null,
                ["string?[]", "string[]?", "string[]", "string?"],
                0,
                "The ? after string is about each element. A ? after the brackets would say the whole array may be missing."),
            new QuizQuestion(
                "Why can a program with a nullable warning still crash with a NullReferenceException?",
                null,
                ["Warnings don't stop it compiling, and nothing is checked at run time", "The checks only run after the first crash", "Sharpen switches the checks off when you press Run", "Only errors can lead to crashes"],
                0,
                "The analysis happens while compiling. If you ignore what it found, the null is still there when the program runs."),
            new QuizQuestion(
                "When should a property be `string?` rather than a `required string`?",
                null,
                ["When having no value is a real, meaningful state", "Whenever warning CS8618 appears", "Always, to be safe", "Never: the ? is bad style"],
                0,
                "A title a hero hasn't earned yet is a real state, so string? is honest. A name every hero must have should be required, so it can never be missing."),
        ],
        RecapCards =
        [
            new RecapCard("2.13.3.c1", "What's the difference between string and string?", "string promises a real string, never null. string? says it may be null. At run time they're the same type: the ? is for the compiler's checks."),
            new RecapCard("2.13.3.c2", "How do you clear a CS8602 warning properly?", "Check first, with if (x is null) return; or if (x is not null) { ... }. Flow analysis then knows x is a real value."),
            new RecapCard("2.13.3.c3", "What are the honest fixes for CS8618?", "Set the property in the constructor, give it a starting value, or mark it required. Make it ? only when having no value is a real state."),
            new RecapCard("2.13.3.c4", "string?[] or string[]?", "string?[]: the array exists, but any slot may be null. string[]?: the array itself may be null, but every string in it is real."),
        ],
    };

    private static LessonContent NullConditionalOperators() => new()
    {
        LessonId = "2.13.4",
        Concept = """
            The **null-conditional operators** `?.` and `?[]` let you reach into something that might be null without crashing. If the value on the left is null, the whole expression gives null. If it isn't, they work exactly like `.` and `[]`.

            ```
            Foe? target = FindTarget();
            string? name = target?.Name;   // null when there's no target
            ```

            They arrived in C# 6, and they replace a lot of `if` checks. You'll see them all over real code.

            Think of a messenger sent with a question for the captain. If the captain's tent is empty, the messenger comes straight back with "nobody there", rather than standing in an empty tent shouting the question. `?.` is that messenger.

            **The rules.**

            - `a?.B` is null when `a` is null, and `a.B` otherwise. `a?[i]` is null when `a` is null, and `a[i]` otherwise. It works on arrays, strings and any indexer (lesson 2.11.3).
            - **The result is nullable.** `target?.Name` is a `string?`. When the member is a value type, it's lifted (lesson 2.13.2): `target?.Health` is an `int?`, because "no target" needs a value an `int` can't hold.
            - **It short-circuits the whole chain.** In `quest?.Giver.Greet(Roll())`, if `quest` is null, nothing to its right runs, not even `Roll()`.
            - **It only guards the link before it.** In `hero?.Weapon.Name`, if `hero` isn't null but `hero.Weapon` is, `.Name` still throws a NullReferenceException. Put `?.` at every link that can be null: `hero?.Weapon?.Name`. Links that can't be null keep a plain dot: `hero?.Name.Length` is fine when `Name` is a non-nullable `string`.
            - **Method calls work too.** `quest?.Complete();` calls `Complete` only when there's a quest. As a statement, it replaces `if (quest is not null) quest.Complete();`.
            - **The left side runs once.** `Bestiary.Find("wolf")?.Name` searches once and keeps the result, unlike `Find("wolf") is null ? ... : Find("wolf").Name`, which searches twice.
            - **`?[]` only guards the array.** `party?[5]` is null when `party` is null. If `party` holds two heroes, it still throws an IndexOutOfRangeException.
            - **Not on plain value types.** An `int` can never be null, so `level?.ToString()` makes no sense and doesn't compile. On an `int?` it works, and reaches the number's own members: `bonus?.ToString("N0")`.

            **Pair it with a fallback.** `?.` hands you a null, and `??` turns that into something useful: `target?.Name ?? "nobody"`. You know `??` from `Console.ReadLine() ?? ""`, and lesson 2.13.5 covers it fully.

            **Don't sprinkle it everywhere.** When something should never be null, `?.` hides the bug: the program quietly prints blanks instead of telling you something went wrong. Check once with `is null`, deal with it, and use plain dots afterwards. Save `?.` for values where null is a normal answer: no target, an empty slot, no weapon equipped.

            **Errors to know:**

            - **CS0266**: Cannot implicitly convert type 'int?' to 'int'. An explicit conversion exists (are you missing a cast?). You stored something like `target?.Health` in an `int`.
            - **CS0023**: Operator '?' cannot be applied to operand of type 'int'. You used `?.` on something that can never be null.
            - Warning **CS8602**: Dereference of a possibly null reference. Often a link further along a chain that can be null but has a plain dot.
            """,
        UnderTheHood = """
            **A temporary and a test.** The compiler rewrites `target?.Name` into something like this:

            ```
            Foe? temp = target;
            string? name = temp is null ? null : temp.Name;
            ```

            The left side is evaluated once, into a hidden temporary, and that temporary is tested and then used. That's why a method call on the left runs only once, and why the value that's tested is exactly the value that's used.

            **The whole chain goes inside.** For `quest?.Giver.Greet(Roll())`, everything after `?.` (the member access, the call and its arguments) sits in the "not null" branch. When `quest` is null, none of it runs.

            **Lifting value types.** When the result is a value type, the compiler wraps it in a `Nullable<T>`: in the "not null" branch `target?.Health` produces an `int?` holding `temp.Health`, and in the other branch an `int?` with no value. On an `int?` on the left, the test is `HasValue`, and the member is read from the `int` inside.

            **A plain null test.** The check is a raw reference test, like `is null`, so an overloaded `==` (lesson 2.10.4) never runs.

            **Statements.** `quest?.Complete();` becomes an `if` around the call, using the temporary. A `void` call has no value to give back, so it can only be used as a statement.

            **Why events use it.** Because the left side is copied into a temporary, nothing can swap it out between the check and the call. That's why C# events (unit 3.7) are usually raised with `Changed?.Invoke(...)`.

            **Older code.** Before C# 6, people wrote `target != null ? target.Name : null`, or nested `if`s, and you'll still meet that. And until C# 14, `?.` couldn't appear on the left of `=`. Lesson 2.13.6 shows what changed.
            """,
        Examples =
        [
            new WorkedExample(
                "Asking, if anyone's there",
                """
                Foe? target = null;
                Console.WriteLine($"Target: [{target?.Name}]");
                Console.WriteLine($"Health: [{target?.Health}]");

                target = new Foe("Grey wolf", 30);
                Console.WriteLine($"Target: [{target?.Name}]");
                Console.WriteLine($"Health: [{target?.Health}]");

                record Foe(string Name, int Health);
                """,
                """
                It prints:

                ```
                Target: []
                Health: []
                Target: [Grey wolf]
                Health: [30]
                ```

                - With no target, `target?.Name` is null instead of a crash. An interpolation hole holding null writes nothing, so the brackets are empty.
                - `target?.Name` is a `string?`, and `target?.Health` is an `int?`. `Health` is an `int`, and an `int` has no way to say "there's no target".
                - Once there's a wolf, `?.` behaves exactly like `.`.

                Change `target?.Name` on line 2 to `target.Name` and run it. The compiler warns CS8602, and the program stops with a NullReferenceException.
                """),
            new WorkedExample(
                "Every link that can be null",
                """
                var ayla = new Hero("Ayla", new Weapon("Ashwood staff", 14));
                var bram = new Hero("Bram", null);

                Hero?[] party = [ayla, bram, null];
                foreach (var hero in party)
                {
                    string name = hero?.Name ?? "(empty slot)";
                    string weapon = hero?.Weapon?.Name ?? "nothing";
                    Console.WriteLine($"{name} carries {weapon}");
                }

                record Weapon(string Name, int Damage);

                record Hero(string Name, Weapon? Weapon);
                """,
                """
                It prints:

                ```
                Ayla carries Ashwood staff
                Bram carries nothing
                (empty slot) carries nothing
                ```

                - Two links can be null: the slot itself, `hero`, and the hero's weapon. Each gets its own `?.`.
                - For the empty slot, `hero?.Weapon?.Name` stops at the first `?.` and gives null. For Bram, it gets as far as his weapon, finds null there, and stops.
                - `?? "nothing"` turns the null into words. Lesson 2.13.5 covers `??` properly.

                Delete the second `?`, so it reads `hero?.Weapon.Name`. The compiler warns CS8602, and Bram crashes the program: `?.` only guards the link before it.
                """),
            new WorkedExample(
                "Indexing, and asking once",
                """
                string[]? lootTable = null;
                Console.WriteLine($"First drop: {lootTable?[0] ?? "nothing"}");

                lootTable = ["Wolf pelt", "Fang", "Sinew"];
                Console.WriteLine($"First drop: {lootTable?[0] ?? "nothing"}");
                Console.WriteLine($"Drops: {lootTable?.Length}");

                Console.WriteLine($"Spotted: {Scout()?.Name}");

                static Foe? Scout()
                {
                    Console.WriteLine("The scout climbs the ridge...");
                    return new Foe("Marsh lurker", 45);
                }

                record Foe(string Name, int Health);
                """,
                """
                It prints:

                ```
                First drop: nothing
                First drop: Wolf pelt
                Drops: 3
                The scout climbs the ridge...
                Spotted: Marsh lurker
                ```

                - `lootTable?[0]` is null while there's no table, and the first drop once there is one.
                - `lootTable?.Length` is an `int?`: 3 here, and null if the table were missing.
                - `Scout()` runs once. The compiler keeps its result in a hidden temporary, tests it, then reads `Name` from it, so the scout climbs the ridge a single time.

                Change the table to an empty one, `lootTable = [];`, and run it. `lootTable?[0]` now throws an IndexOutOfRangeException: `?[]` only guards against a missing array, not an empty one.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Hero? hero = null;
                int rolls = 0;
                hero?.TakeHit(RollDamage());
                Console.WriteLine($"Rolls: {rolls}");

                int RollDamage()
                {
                    rolls++;
                    return 12;
                }

                class Hero
                {
                    public int Health { get; private set; } = 100;

                    public void TakeHit(int damage) => Health -= damage;
                }
                """,
                "What does this print?",
                ["Rolls: 0", "Rolls: 1", "Nothing: it crashes with a NullReferenceException", "Error CS0023"],
                0,
                "hero is null, so everything after ?. is skipped, the argument included. RollDamage never runs."),
            new PredictQuestion(
                """
                var bram = new Hero("Bram", 140);
                int health = bram?.Health;
                Console.WriteLine(health);

                record Hero(string Name, int Health);
                """,
                "What happens?",
                ["Error CS0266: bram?.Health is an int?, which doesn't convert to int by itself", "It prints 140", "It prints nothing", "Error CS0023: ?. can't be used on a record"],
                0,
                "A null-conditional read of an int member gives an int?, even when the left side isn't null. Store it in an int? or add a fallback."),
            new PredictQuestion(
                """
                string[]? party = ["Ayla", "Bram"];
                Console.WriteLine(party?[2] ?? "nobody");
                """,
                "What happens?",
                ["It crashes with an IndexOutOfRangeException", "It prints nobody", "It prints an empty line", "Error CS0023"],
                0,
                "?[] only checks whether party is null. It isn't, so [2] runs as usual, and the array only has slots 0 and 1."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.13.4.e1",
                Tier = ExerciseTier.Core,
                Title = "No target, no crash",
                Prompt = "This crashes with a NullReferenceException on its first line: the `?? \"none\"` never gets its turn, because `target.Name` fails first. Use `?.` so a missing target gives null and the fallback takes over. It should print `Target: none`, then `Target: Grey wolf`.",
                StarterCode = """
                    Foe? target = null;
                    Console.WriteLine($"Target: {target.Name ?? "none"}");

                    target = new Foe("Grey wolf", 30);
                    Console.WriteLine($"Target: {target.Name}");

                    record Foe(string Name, int Health);
                    """,
                ExpectedOutput = "Target: none\nTarget: Grey wolf",
                MustContain = ["target?.Name ?? \"none\""],
                Hint = "Put ? between target and the dot. On the last line there's definitely a target, so a plain dot is right there.",
                Solution = """
                    Foe? target = null;
                    Console.WriteLine($"Target: {target?.Name ?? "none"}");

                    target = new Foe("Grey wolf", 30);
                    Console.WriteLine($"Target: {target.Name}");

                    record Foe(string Name, int Health);
                    """,
            },
            new Exercise
            {
                Id = "2.13.4.e2",
                Tier = ExerciseTier.Core,
                Title = "Riding or walking",
                Prompt = """
                    Tam has no mount, and the program crashes on him with a NullReferenceException (the compiler warns **CS8602** too). `?.` only guards the link before it. Fix the chain so it prints:

                    ```
                    Mount: Thistle
                    Mount: on foot
                    Mount: on foot
                    ```
                    """,
                StarterCode = """
                    Companion?[] camp = [new Companion("Isolde", new Mount("Thistle")), new Companion("Tam", null), null];
                    foreach (var companion in camp)
                    {
                        Console.WriteLine($"Mount: {companion?.Mount.Name ?? "on foot"}");
                    }

                    record Mount(string Name);

                    record Companion(string Name, Mount? Mount);
                    """,
                ExpectedOutput = "Mount: Thistle\nMount: on foot\nMount: on foot",
                MustContain = ["companion?.Mount?.Name"],
                Hint = "Two links can be null here: the camp slot and the companion's mount. Each one needs its own ?.",
                Solution = """
                    Companion?[] camp = [new Companion("Isolde", new Mount("Thistle")), new Companion("Tam", null), null];
                    foreach (var companion in camp)
                    {
                        Console.WriteLine($"Mount: {companion?.Mount?.Name ?? "on foot"}");
                    }

                    record Mount(string Name);

                    record Companion(string Name, Mount? Mount);
                    """,
            },
            new Exercise
            {
                Id = "2.13.4.e3",
                Tier = ExerciseTier.Core,
                Title = "Unknown isn't zero",
                Prompt = """
                    `target?.Health` is an `int?`, so storing it in an `int` is error **CS0266**: Cannot implicitly convert type 'int?' to 'int'. Make `health` an `int?`, and print `Health: unknown` when it has no value. The ash hound really has 0 health, so it must still show 0. It should print:

                    ```
                    Health: 30
                    Health: unknown
                    Health: 0
                    ```
                    """,
                StarterCode = """
                    Foe?[] sightings = [new Foe("Grey wolf", 30), null, new Foe("Ash hound", 0)];
                    foreach (var target in sightings)
                    {
                        int health = target?.Health;
                        Console.WriteLine($"Health: {health}");
                    }

                    record Foe(string Name, int Health);
                    """,
                ExpectedOutput = "Health: 30\nHealth: unknown\nHealth: 0",
                MustContain = ["int? health = target?.Health;"],
                Hint = "HasValue (lesson 2.13.2) tells null and 0 apart. A fallback such as ?? 0 would hide the difference.",
                Solution = """
                    Foe?[] sightings = [new Foe("Grey wolf", 30), null, new Foe("Ash hound", 0)];
                    foreach (var target in sightings)
                    {
                        int? health = target?.Health;
                        Console.WriteLine(health.HasValue ? $"Health: {health.Value}" : "Health: unknown");
                    }

                    record Foe(string Name, int Health);
                    """,
            },
            new Exercise
            {
                Id = "2.13.4.e4",
                Tier = ExerciseTier.Core,
                Title = "Complete what's there",
                Prompt = """
                    The journal's second slot is empty, so `quest.Complete()` crashes there. Call `Complete` only when there's a quest, using `?.` rather than an `if`. It should print:

                    ```
                    Z01-Q004 complete: Light the beacon
                    Z01-Q004: Done
                    ```
                    """,
                StarterCode = """
                    var beacon = new Quest("Z01-Q004", "Light the beacon");
                    Quest?[] journal = [beacon, null];

                    foreach (var quest in journal)
                    {
                        quest.Complete();
                    }
                    Console.WriteLine($"{beacon.Id}: {beacon.Status}");

                    class Quest(string id, string title)
                    {
                        public string Id { get; } = id;

                        public string Status { get; private set; } = "Open";

                        public void Complete()
                        {
                            Status = "Done";
                            Console.WriteLine($"{Id} complete: {title}");
                        }
                    }
                    """,
                ExpectedOutput = "Z01-Q004 complete: Light the beacon\nZ01-Q004: Done",
                MustContain = ["quest?.Complete();"],
                MustNotContain = ["if (quest"],
                Hint = "?. works on method calls too. A void method called through ?. simply doesn't run when the left side is null.",
                Solution = """
                    var beacon = new Quest("Z01-Q004", "Light the beacon");
                    Quest?[] journal = [beacon, null];

                    foreach (var quest in journal)
                    {
                        quest?.Complete();
                    }
                    Console.WriteLine($"{beacon.Id}: {beacon.Status}");

                    class Quest(string id, string title)
                    {
                        public string Id { get; } = id;

                        public string Status { get; private set; } = "Open";

                        public void Complete()
                        {
                            Status = "Done";
                            Console.WriteLine($"{Id} complete: {title}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.13.4.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Rumours at the inn",
                Prompt = """
                    Ashford has no inn, so it has no rumours at all: its array is null, and the program crashes. Fix both methods with `?.` and `?[]`, giving 0 rumours and `none` for a missing array. It should print:

                    ```
                    Millbrook: 2 rumours. First: The mill wheel turns at night.
                    Ashford: 0 rumours. First: none
                    ```
                    """,
                StarterCode = """
                    string[]? millbrook = ["The mill wheel turns at night.", "Wolves took a lamb."];
                    string[]? ashford = null;

                    Console.WriteLine($"Millbrook: {CountRumours(millbrook)} rumours. First: {FirstRumour(millbrook)}");
                    Console.WriteLine($"Ashford: {CountRumours(ashford)} rumours. First: {FirstRumour(ashford)}");

                    static int CountRumours(string[]? rumours) => rumours.Length;

                    static string FirstRumour(string[]? rumours) => rumours[0];
                    """,
                ExpectedOutput = "Millbrook: 2 rumours. First: The mill wheel turns at night.\nAshford: 0 rumours. First: none",
                MustContain = ["rumours?.Length", "rumours?[0]"],
                Hint = "rumours?.Length is an int?, and rumours?[0] is a string?. A ?? fallback turns each back into a plain int or string.",
                Solution = """
                    string[]? millbrook = ["The mill wheel turns at night.", "Wolves took a lamb."];
                    string[]? ashford = null;

                    Console.WriteLine($"Millbrook: {CountRumours(millbrook)} rumours. First: {FirstRumour(millbrook)}");
                    Console.WriteLine($"Ashford: {CountRumours(ashford)} rumours. First: {FirstRumour(ashford)}");

                    static int CountRumours(string[]? rumours) => rumours?.Length ?? 0;

                    static string FirstRumour(string[]? rumours) => rumours?[0] ?? "none";
                    """,
            },
            new Exercise
            {
                Id = "2.13.4.e6",
                Tier = ExerciseTier.Stretch,
                Title = "One search, not two",
                Prompt = """
                    Each line searches the bestiary twice when it finds something: once to test for null and once to read the name. Rewrite both lines with `?.` and a `?? "unknown"` fallback, so each line searches once. It should print:

                    ```
                    Found: Grey wolf
                    Found: unknown
                    Searches: 2
                    ```
                    """,
                StarterCode = """
                    string first = Bestiary.Find("wolf") is null ? "unknown" : Bestiary.Find("wolf").Name;
                    string second = Bestiary.Find("dragon") is null ? "unknown" : Bestiary.Find("dragon").Name;
                    Console.WriteLine($"Found: {first}");
                    Console.WriteLine($"Found: {second}");
                    Console.WriteLine($"Searches: {Bestiary.Searches}");

                    record Foe(string Name, int Level);

                    static class Bestiary
                    {
                        private static readonly Foe[] Foes = [new Foe("Grey wolf", 3), new Foe("Marsh lurker", 7)];

                        public static int Searches { get; private set; }

                        public static Foe? Find(string word)
                        {
                            Searches++;
                            foreach (var foe in Foes)
                            {
                                if (foe.Name.Contains(word, StringComparison.OrdinalIgnoreCase))
                                {
                                    return foe;
                                }
                            }
                            return null;
                        }
                    }
                    """,
                ExpectedOutput = "Found: Grey wolf\nFound: unknown\nSearches: 2",
                MustContain = ["Bestiary.Find(\"wolf\")?.Name"],
                MustNotContain = ["is null ?"],
                Hint = "The left side of ?. is evaluated once and kept, so Bestiary.Find(\"wolf\")?.Name searches a single time.",
                Solution = """
                    string first = Bestiary.Find("wolf")?.Name ?? "unknown";
                    string second = Bestiary.Find("dragon")?.Name ?? "unknown";
                    Console.WriteLine($"Found: {first}");
                    Console.WriteLine($"Found: {second}");
                    Console.WriteLine($"Searches: {Bestiary.Searches}");

                    record Foe(string Name, int Level);

                    static class Bestiary
                    {
                        private static readonly Foe[] Foes = [new Foe("Grey wolf", 3), new Foe("Marsh lurker", 7)];

                        public static int Searches { get; private set; }

                        public static Foe? Find(string word)
                        {
                            Searches++;
                            foreach (var foe in Foes)
                            {
                                if (foe.Name.Contains(word, StringComparison.OrdinalIgnoreCase))
                                {
                                    return foe;
                                }
                            }
                            return null;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.13.4.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Check once",
                Prompt = """
                    `StatusLine` uses `?.` three times, and for a missing hero it prints a line of blanks instead of saying what's wrong. A hero should always be loaded, so `?.` is hiding a problem. Rewrite it to check once: if `hero` is null, return `No hero loaded.`; otherwise use plain dots. It should print:

                    ```
                    Ayla: level 4, 150 health
                    No hero loaded.
                    ```
                    """,
                StarterCode = """
                    Console.WriteLine(StatusLine(new Hero("Ayla", 4, 150)));
                    Console.WriteLine(StatusLine(null));

                    static string StatusLine(Hero? hero) => $"{hero?.Name}: level {hero?.Level}, {hero?.Health} health";

                    record Hero(string Name, int Level, int Health);
                    """,
                ExpectedOutput = "Ayla: level 4, 150 health\nNo hero loaded.",
                MustContain = ["if (hero is null)"],
                MustNotContain = ["hero?."],
                Hint = "A guard clause (lesson 1.12.5) first. After it, the compiler knows hero isn't null, so plain dots are safe and warning-free.",
                Solution = """
                    Console.WriteLine(StatusLine(new Hero("Ayla", 4, 150)));
                    Console.WriteLine(StatusLine(null));

                    static string StatusLine(Hero? hero)
                    {
                        if (hero is null)
                        {
                            return "No hero loaded.";
                        }

                        return $"{hero.Name}: level {hero.Level}, {hero.Health} health";
                    }

                    record Hero(string Name, int Level, int Health);
                    """,
            },
            new Exercise
            {
                Id = "2.13.4.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The party screen",
                Prompt = """
                    The party array itself can be null (no party formed yet), any slot can be empty, and a hero may have no weapon. Write two methods:

                    - `SlotLine(Hero?[]? party, int slot)`: take the hero with `party?[slot]`. If there's none, return `Slot 1: empty` (slots are numbered from 1). Otherwise return `Slot 1: Ayla with Ashwood staff (14 damage)`, or `Slot 2: Bram with bare hands` when the hero has no weapon.
                    - `TotalDamage(Hero?[]? party)`: add up every weapon's damage, counting empty slots and bare hands as 0. Loop up to `party?.Length ?? 0`, and read each damage with `party?[slot]?.Weapon?.Damage`.

                    It should print:

                    ```
                    Slot 1: Ayla with Ashwood staff (14 damage)
                    Slot 2: Bram with bare hands
                    Slot 3: empty
                    Slot 4: Isolde with Hunting bow (11 damage)
                    Party damage: 25
                    Slot 1: empty
                    No party damage: 0
                    ```
                    """,
                StarterCode = """
                    Hero?[] party =
                    [
                        new Hero("Ayla", new Weapon("Ashwood staff", 14)),
                        new Hero("Bram", null),
                        null,
                        new Hero("Isolde", new Weapon("Hunting bow", 11)),
                    ];
                    Hero?[]? noParty = null;

                    for (int slot = 0; slot < party.Length; slot++)
                    {
                        Console.WriteLine(SlotLine(party, slot));
                    }
                    Console.WriteLine($"Party damage: {TotalDamage(party)}");
                    Console.WriteLine(SlotLine(noParty, 0));
                    Console.WriteLine($"No party damage: {TotalDamage(noParty)}");

                    static string SlotLine(Hero?[]? party, int slot)
                    {
                        // Take the hero with party?[slot], then build the line.
                    }

                    static int TotalDamage(Hero?[]? party)
                    {
                        // Add up every weapon's damage, treating anything missing as 0.
                    }

                    record Weapon(string Name, int Damage);

                    record Hero(string Name, Weapon? Weapon);
                    """,
                ExpectedOutput = "Slot 1: Ayla with Ashwood staff (14 damage)\nSlot 2: Bram with bare hands\nSlot 3: empty\nSlot 4: Isolde with Hunting bow (11 damage)\nParty damage: 25\nSlot 1: empty\nNo party damage: 0",
                MustContain = ["party?[slot]", "party?.Length ?? 0", "?.Weapon?.Damage"],
                MustNotContain = ["25"],
                Hint = "In SlotLine, check the hero once with is null and use plain dots after that. In TotalDamage, party?[slot]?.Weapon?.Damage is an int?, so finish it with ?? 0 before adding.",
                Solution = """
                    Hero?[] party =
                    [
                        new Hero("Ayla", new Weapon("Ashwood staff", 14)),
                        new Hero("Bram", null),
                        null,
                        new Hero("Isolde", new Weapon("Hunting bow", 11)),
                    ];
                    Hero?[]? noParty = null;

                    for (int slot = 0; slot < party.Length; slot++)
                    {
                        Console.WriteLine(SlotLine(party, slot));
                    }
                    Console.WriteLine($"Party damage: {TotalDamage(party)}");
                    Console.WriteLine(SlotLine(noParty, 0));
                    Console.WriteLine($"No party damage: {TotalDamage(noParty)}");

                    static string SlotLine(Hero?[]? party, int slot)
                    {
                        Hero? hero = party?[slot];
                        if (hero is null)
                        {
                            return $"Slot {slot + 1}: empty";
                        }

                        string gear = hero.Weapon is null ? "bare hands" : $"{hero.Weapon.Name} ({hero.Weapon.Damage} damage)";
                        return $"Slot {slot + 1}: {hero.Name} with {gear}";
                    }

                    static int TotalDamage(Hero?[]? party)
                    {
                        int total = 0;
                        int count = party?.Length ?? 0;
                        for (int slot = 0; slot < count; slot++)
                        {
                            total += party?[slot]?.Weapon?.Damage ?? 0;
                        }
                        return total;
                    }

                    record Weapon(string Name, int Damage);

                    record Hero(string Name, Weapon? Weapon);
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.13.4.d1",
                Prompt = "This should print `Ayla travels with Isolde` and `Bram travels with no one`. It crashes with a NullReferenceException on Bram, and the compiler warns **CS8602**: Dereference of a possibly null reference.",
                BrokenCode = """
                    Hero[] heroes = [new Hero("Ayla", new Companion("Isolde")), new Hero("Bram", null)];
                    foreach (var hero in heroes)
                    {
                        Console.WriteLine($"{hero.Name} travels with {hero.Companion.Name ?? "no one"}");
                    }

                    record Companion(string Name);

                    record Hero(string Name, Companion? Companion);
                    """,
                ExpectedOutput = "Ayla travels with Isolde\nBram travels with no one",
                Hint = "The ?? never gets its turn: hero.Companion.Name fails first. Which link in the chain can be null?",
                Solution = """
                    Hero[] heroes = [new Hero("Ayla", new Companion("Isolde")), new Hero("Bram", null)];
                    foreach (var hero in heroes)
                    {
                        Console.WriteLine($"{hero.Name} travels with {hero.Companion?.Name ?? "no one"}");
                    }

                    record Companion(string Name);

                    record Hero(string Name, Companion? Companion);
                    """,
            },
            new DebugDrill
            {
                Id = "2.13.4.d2",
                Prompt = "The party screen always shows three slots, so this should print `Slot 1: Ayla`, `Slot 2: Bram` and `Slot 3: empty`. It crashes with an IndexOutOfRangeException on the third slot, even though it uses `?[]`.",
                BrokenCode = """
                    string[] party = ["Ayla", "Bram"];
                    for (int slot = 0; slot < 3; slot++)
                    {
                        Console.WriteLine($"Slot {slot + 1}: {party?[slot] ?? "empty"}");
                    }
                    """,
                ExpectedOutput = "Slot 1: Ayla\nSlot 2: Bram\nSlot 3: empty",
                Hint = "?[] only asks whether party is null, and it isn't. What should really decide whether a slot is empty?",
                Solution = """
                    string[] party = ["Ayla", "Bram"];
                    for (int slot = 0; slot < 3; slot++)
                    {
                        string name = slot < party.Length ? party[slot] : "empty";
                        Console.WriteLine($"Slot {slot + 1}: {name}");
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does `target?.Name` give when `target` is null?",
                null,
                ["null", "An empty string", "It throws a NullReferenceException", "The text \"null\""],
                0,
                "?. stops at a null and gives null. Printed in an interpolation hole, null shows as nothing."),
            new QuizQuestion(
                "`hero` isn't null, but `hero.Weapon` is. What does `hero?.Weapon.Name` do?",
                null,
                ["Throws a NullReferenceException", "Gives null", "Gives an empty string", "It doesn't compile"],
                0,
                "The ?. only guards hero. The plain dot before Name has nothing protecting it. Write hero?.Weapon?.Name."),
            new QuizQuestion(
                "`Foe` has an `int Health` property. What type is `foe?.Health`?",
                null,
                ["int?", "int", "Foe?", "string?"],
                0,
                "An int can't hold \"there's no foe\", so the result is lifted to int?. Storing it in an int is CS0266."),
            new QuizQuestion(
                "When `quest` is null, does `Roll()` run in `quest?.Complete(Roll())`?",
                null,
                ["No: everything after ?. is skipped, arguments included", "Yes: arguments always run first", "Only when Roll returns an int", "It's a compile error"],
                0,
                "The whole rest of the chain sits behind the null test, so the argument is never worked out."),
            new QuizQuestion(
                "What does `party?[5]` protect you from?",
                null,
                ["party itself being null", "5 being past the end of the array", "The hero in slot 5 being null", "All three"],
                0,
                "?[] only checks the array. An index past the end still throws IndexOutOfRangeException, and a null element is simply handed back."),
            new QuizQuestion(
                "Why is `level?.ToString()` an error when `level` is an `int`?",
                null,
                ["An int can never be null, so there's nothing for ?. to check: CS0023", "ToString can't be called on numbers", "?. only works with properties, not methods", "It isn't an error"],
                0,
                "?. needs something that can be null: a reference type or a nullable value type such as int?."),
        ],
        RecapCards =
        [
            new RecapCard("2.13.4.c1", "What does a?.B do?", "Gives null when a is null, and a.B otherwise. The result is nullable, so an int member gives an int?."),
            new RecapCard("2.13.4.c2", "Why write hero?.Weapon?.Name rather than hero?.Weapon.Name?", "?. only guards the link before it. If Weapon can be null, it needs its own ?. or .Name throws."),
            new RecapCard("2.13.4.c3", "What does party?[0] guard against?", "Only party being null. An index past the end still throws an IndexOutOfRangeException."),
            new RecapCard("2.13.4.c4", "When is ?. the wrong tool?", "When the value should never be null. Check once with is null and return early, so a bug can't hide behind quiet nulls."),
        ],
    };

    private static LessonContent NullCoalescingOperators() => new()
    {
        LessonId = "2.13.5",
        Concept = """
            The **null-coalescing operator** `??` takes a value that might be null and gives you a fallback when it is:

            ```
            string shown = title ?? "the Wanderer";
            ```

            Read it as "`title`, or if that's null, `the Wanderer`". You've used it since lesson 1.3.1, in `Console.ReadLine() ?? ""`. This lesson covers the whole family: `??` itself, chains of fallbacks, `?? throw`, and the assignment `??=`.

            Think of asking the way in a village. You ask the innkeeper first. If she's out, you ask the blacksmith. If he's out too, you read the signpost. You only walk to the forge when the inn is empty, and the signpost never lets you down.

            **How `??` works.**

            - `a ?? b` is `a` when `a` isn't null, and `b` otherwise.
            - `b` is only worked out when it's needed. `title ?? BuildTitle()` never calls `BuildTitle` while `title` has a value.
            - The left side must be something that can be null: a reference type, or a nullable value type such as `int?` (lesson 2.13.2).
            - The result drops the `?` when it can. `int? ?? int` is an `int`, and `string? ?? string` is a plain `string`, so the warnings of lesson 2.13.3 go away: `int bonus = rune.Bonus ?? 0;`.
            - **Chains** try each value in turn: `nickname ?? name ?? "traveller"` gives the first one that isn't null.
            - It pairs with `?.` from lesson 2.13.4: `hero.Weapon?.Name ?? "bare fists"`. `?.` turns a missing weapon into null, and `??` turns null into something worth showing.

            **`?? throw`.** The right side can be a **throw expression**, for values that must never be missing:

            ```
            Id = id ?? throw new ArgumentNullException(nameof(id));
            ```

            If `id` is null, the program stops right there with a clear message, instead of failing later somewhere confusing. This is called **failing fast**, and it's the same idea as rejecting a bad value in a setter (lesson 2.2.8).

            **`??=`, the null-coalescing assignment.** `x ??= y` sets `x` to `y`, but only when `x` is null. When `x` already has a value, nothing happens, and `y` isn't even worked out:

            ```
            private string? _summary;

            public string Summary => _summary ??= BuildSummary();
            ```

            The first read builds the summary and keeps it. Every read after that finds `_summary` already set. This is **lazy initialisation**: doing the work the first time it's needed, and only once. `??=` works on `int?` too: `firstKillRound ??= round;` keeps the first round and ignores the rest.

            **Two traps.**

            - **Precedence.** `??` binds more loosely than arithmetic and comparisons, so `bonus ?? 0 + basePower` means `bonus ?? (0 + basePower)`. Whenever there's a bonus, the base power vanishes. Write `(bonus ?? 0) + basePower`. (`??` does bind more tightly than `?:` and `=`.)
            - **Only null counts.** `??` doesn't care about empty text or zero. `"" ?? "Stranger"` is `""`. For names a player types, `string.IsNullOrWhiteSpace` (lesson 1.9.2) is the right test.

            **The long way round.** `title ?? "the Wanderer"` does the same job as `title is not null ? title : "the Wanderer"`, but reads `title` only once. For an `int?`, `bonus ?? 0` matches `bonus.GetValueOrDefault(0)`. Professionals reach for `??`, because it says "or else" in two characters and works for every kind of nullable value.

            **Errors to know:**

            - **CS0019**: Operator '??' cannot be applied to operands of type 'int' and 'int'. The left side is a plain `int`, which can never be null, so there's nothing to fall back from. `??=` on a plain `int` is refused for the same reason.
            - **CS0201**: Only assignment, call, increment, decrement, await, and new object expressions can be used as a statement. `Title ?? "the Wanderer";` on its own line works out a value and throws it away. You meant `Title ??= "the Wanderer";`.
            - **CS0266**: Cannot implicitly convert type 'int?' to 'int'. An explicit conversion exists (are you missing a cast?). An `int?` can't go into an `int` until you say what null should become: add `?? 0`, or another fallback.
            """,
        UnderTheHood = """
            **One read, one test.** For `a ?? b`, the compiler evaluates `a` once and keeps the result in a hidden temporary variable. If it isn't null, that's the answer. Only otherwise does it evaluate `b`. So `LoadSave() ?? NewSave()` calls `LoadSave` once, where the long form `LoadSave() is not null ? LoadSave() : NewSave()` would call it twice whenever it finds a save.

            **Nullable value types** use the struct's own members (lesson 2.13.2). `bonus ?? 0` becomes, roughly, `bonus.HasValue ? bonus.GetValueOrDefault() : 0`. It calls `GetValueOrDefault()` rather than `Value` because `HasValue` has just been checked, so there's no need to check again.

            **`??=` reads its target once.** `x ??= y` behaves like `x ?? (x = y)`, except that whatever `x` stands for is worked out only once. In `slots[NextSlot()] ??= "empty"`, `NextSlot` runs once, even though the slot is read and may be written. The whole expression has a value, too: what `x` holds afterwards. That's why `public string Summary => _summary ??= BuildSummary();` can return it directly.

            **Throw expressions** arrived in C# 7. Normally `throw` is a statement on its own line. As an expression, it's allowed in a few places: on the right of `??`, in either branch of `?:`, as the body of an expression-bodied member, and in a switch expression arm, where you've already used it. It never produces a value, so it fits whatever type the other side needs.

            **Flow analysis keeps up.** After `string name = typed ?? "Stranger";`, the compiler knows `name` isn't null. After `_summary ??= BuildSummary();`, it knows `_summary` isn't null either, because `BuildSummary` returns a plain `string`. These operators fix nullable warnings honestly: they give the compiler a real value, not just a promise.

            **History.** `??` arrived in C# 2, together with nullable value types. `??=` came in C# 8, the same version that brought nullable reference types.
            """,
        Examples =
        [
            new WorkedExample(
                "Fallbacks for every gap",
                """
                string? title = null;
                string? epithet = "the Ember-Eyed";
                Console.WriteLine($"Ayla {title ?? "the Wanderer"}");
                Console.WriteLine($"Ayla {epithet ?? "the Wanderer"}");

                int? bestRound = null;
                int shown = bestRound ?? 0;
                Console.WriteLine($"Best round: {shown}");

                string? nickname = null;
                string? givenName = null;
                Console.WriteLine($"Evening, {nickname ?? givenName ?? "traveller"}.");
                """,
                """
                It prints:

                ```
                Ayla the Wanderer
                Ayla the Ember-Eyed
                Best round: 0
                Evening, traveller.
                ```

                - `title` is null, so the first line uses the fallback. `epithet` has a value, so its fallback is never used.
                - `bestRound ?? 0` is an `int`, not an `int?`, so it goes straight into `int shown`. Without `?? 0`, that line is CS0266.
                - The chain tries `nickname`, then `givenName`, and only then settles on `"traveller"`.

                Set `givenName` to `"Corin"` and run it again. The greeting becomes `Evening, Corin.`, because the chain stops at the first value that isn't null.
                """),
            new WorkedExample(
                "Work it out once with ??=",
                """
                var ayla = new Hero("Ayla", 12);
                Console.WriteLine(ayla.Title);
                Console.WriteLine(ayla.Title);

                class Hero(string name, int level)
                {
                    private string? _title;

                    public string Title => _title ??= BuildTitle();

                    private string BuildTitle()
                    {
                        Console.WriteLine("(The bards argue over a title...)");
                        return level >= 10 ? $"{name} the Seasoned" : $"{name} the Green";
                    }
                }
                """,
                """
                It prints:

                ```
                (The bards argue over a title...)
                Ayla the Seasoned
                Ayla the Seasoned
                ```

                - `_title` starts as null. The first read of `Title` finds it null, so `??=` calls `BuildTitle`, stores the answer and returns it.
                - The second read finds `_title` already set. `??=` does nothing, and `BuildTitle` isn't called: the bards only argue once.
                - The field is `string?`, because it really is missing at first. `Title` is a plain `string`, because after `??=` there's always a value.

                Change `??=` to `??` and run it again. The title still prints, but the bards argue on both reads, because `??` never stores anything.
                """),
            new WorkedExample(
                "?. with ??, and ?? throw",
                """
                var isolde = new Companion("Isolde", new Weapon("Ash spear"));
                var corin = new Companion("Corin", null);

                Console.WriteLine(isolde.Describe());
                Console.WriteLine(corin.Describe());

                record Weapon(string Name);

                class Companion
                {
                    public Companion(string? name, Weapon? weapon)
                    {
                        Name = name ?? throw new ArgumentNullException(nameof(name));
                        Wielded = weapon;
                    }

                    public string Name { get; }

                    public Weapon? Wielded { get; }

                    public string Describe() => $"{Name} fights with {Wielded?.Name ?? "bare fists"}.";
                }
                """,
                """
                It prints:

                ```
                Isolde fights with Ash spear.
                Corin fights with bare fists.
                ```

                - The constructor takes `string? name`, because companions will one day be loaded from a save file, where a name could be missing. `?? throw` stops a nameless companion at the door, so `Name` can promise a real `string`.
                - `Wielded?.Name` is null when Corin has no weapon (lesson 2.13.4), and `?? "bare fists"` turns that null into words.
                - Both operators read left to right, so the line says what it means: the weapon's name, or else bare fists.

                Add `var ghost = new Companion(null, null);` before the first `WriteLine`. The program stops at once with an `ArgumentNullException`: Value cannot be null. (Parameter 'name').
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int? runeBonus = 5;
                int basePower = 10;
                Console.WriteLine(runeBonus ?? 0 + basePower);
                """,
                "What does this print?",
                ["5", "15", "10", "Error CS0019"],
                0,
                "?? binds more loosely than +, so this is runeBonus ?? (0 + basePower). The rune has a value, 5, so that's the answer, and the base power is lost. (runeBonus ?? 0) + basePower would give 15."),
            new PredictQuestion(
                """
                int? firstKillRound = null;
                firstKillRound ??= 12;
                firstKillRound ??= 30;
                Console.WriteLine($"First kill on round {firstKillRound}");
                """,
                "What does this print?",
                ["First kill on round 12", "First kill on round 30", "First kill on round 42", "Error: ??= only works on reference types"],
                0,
                "The first ??= finds null and stores 12. The second finds 12 already there and does nothing. ??= works on nullable value types too."),
            new PredictQuestion(
                """
                string? answer = "";
                Console.WriteLine($"[{answer ?? "Stranger"}]");
                """,
                "What does this print?",
                ["[]", "[Stranger]", "[null]", "Error CS0019"],
                0,
                "An empty string isn't null, so ?? keeps it. Use string.IsNullOrWhiteSpace when blank text should count as missing too."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.13.5.e1",
                Tier = ExerciseTier.Core,
                Title = "Every foe gets a name",
                Prompt = """
                    Some foes have an epithet and some don't. Use `??` inside the braces, so a foe without one is called `a beast of the wilds`. It should print:

                    ```
                    Grey wolf, the Hungry
                    Marsh adder, a beast of the wilds
                    Old Tusk, the Unbroken
                    ```
                    """,
                StarterCode = """
                    Foe[] foes =
                    [
                        new Foe("Grey wolf", "the Hungry"),
                        new Foe("Marsh adder", null),
                        new Foe("Old Tusk", "the Unbroken"),
                    ];

                    foreach (var foe in foes)
                    {
                        Console.WriteLine($"{foe.Name}, {foe.Epithet}");
                    }

                    record Foe(string Name, string? Epithet);
                    """,
                ExpectedOutput = "Grey wolf, the Hungry\nMarsh adder, a beast of the wilds\nOld Tusk, the Unbroken",
                MustContain = ["?? \"a beast of the wilds\""],
                Hint = "An interpolation hole can hold any expression: {foe.Epithet ?? \"a beast of the wilds\"}.",
                Solution = """
                    Foe[] foes =
                    [
                        new Foe("Grey wolf", "the Hungry"),
                        new Foe("Marsh adder", null),
                        new Foe("Old Tusk", "the Unbroken"),
                    ];

                    foreach (var foe in foes)
                    {
                        Console.WriteLine($"{foe.Name}, {foe.Epithet ?? "a beast of the wilds"}");
                    }

                    record Foe(string Name, string? Epithet);
                    """,
            },
            new Exercise
            {
                Id = "2.13.5.e2",
                Tier = ExerciseTier.Core,
                Title = "No bonus is a bonus of 0",
                Prompt = """
                    `int bonus = weapon.Bonus;` is error **CS0266**: Cannot implicitly convert type 'int?' to 'int'. An explicit conversion exists (are you missing a cast?). A weapon with no bonus should count as 0. Fix that line with `??`. It should print:

                    ```
                    Ash spear: 14 + 3 = 17
                    Rusted blade: 9 + 0 = 9
                    Emberglass dagger: 11 + 6 = 17
                    ```
                    """,
                StarterCode = """
                    Weapon[] rack =
                    [
                        new Weapon("Ash spear", 14, 3),
                        new Weapon("Rusted blade", 9, null),
                        new Weapon("Emberglass dagger", 11, 6),
                    ];

                    foreach (var weapon in rack)
                    {
                        int bonus = weapon.Bonus;
                        Console.WriteLine($"{weapon.Name}: {weapon.Damage} + {bonus} = {weapon.Damage + bonus}");
                    }

                    record Weapon(string Name, int Damage, int? Bonus);
                    """,
                ExpectedOutput = "Ash spear: 14 + 3 = 17\nRusted blade: 9 + 0 = 9\nEmberglass dagger: 11 + 6 = 17",
                MustContain = ["weapon.Bonus ?? 0"],
                MustNotContain = ["(int)", ".Value"],
                Hint = "int? ?? int gives a plain int, so weapon.Bonus ?? 0 fits straight into int bonus.",
                Solution = """
                    Weapon[] rack =
                    [
                        new Weapon("Ash spear", 14, 3),
                        new Weapon("Rusted blade", 9, null),
                        new Weapon("Emberglass dagger", 11, 6),
                    ];

                    foreach (var weapon in rack)
                    {
                        int bonus = weapon.Bonus ?? 0;
                        Console.WriteLine($"{weapon.Name}: {weapon.Damage} + {bonus} = {weapon.Damage + bonus}");
                    }

                    record Weapon(string Name, int Damage, int? Bonus);
                    """,
            },
            new Exercise
            {
                Id = "2.13.5.e3",
                Tier = ExerciseTier.Core,
                Title = "The first title sticks",
                Prompt = "A hero keeps the first title she earns, but `Grant` overwrites it every time. Change `Grant` to use `??=`, so later titles are ignored. It should print `Ayla (no title)` and then `Ayla the Bold`.",
                StarterCode = """
                    var ayla = new Hero("Ayla");
                    Console.WriteLine($"{ayla.Name} {ayla.Title ?? "(no title)"}");
                    ayla.Grant("the Bold");
                    ayla.Grant("the Swift");
                    Console.WriteLine($"{ayla.Name} {ayla.Title}");

                    class Hero(string name)
                    {
                        public string Name { get; } = name;

                        public string? Title { get; private set; }

                        public void Grant(string title) => Title = title;
                    }
                    """,
                ExpectedOutput = "Ayla (no title)\nAyla the Bold",
                MustContain = ["Title ??= title"],
                Hint = "??= only assigns when the left side is null. After the first grant, Title isn't null any more.",
                Solution = """
                    var ayla = new Hero("Ayla");
                    Console.WriteLine($"{ayla.Name} {ayla.Title ?? "(no title)"}");
                    ayla.Grant("the Bold");
                    ayla.Grant("the Swift");
                    Console.WriteLine($"{ayla.Name} {ayla.Title}");

                    class Hero(string name)
                    {
                        public string Name { get; } = name;

                        public string? Title { get; private set; }

                        public void Grant(string title) => Title ??= title;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.13.5.e4",
                Tier = ExerciseTier.Core,
                Title = "Evening at the inn",
                Prompt = """
                    The innkeeper greets each guest by nickname if they have one, otherwise by name, otherwise as `traveller`. Use one chain of `??` inside the braces. It should print:

                    ```
                    Evening, Wrennie.
                    Evening, Corin.
                    Evening, traveller.
                    ```
                    """,
                StarterCode = """
                    Guest[] guests =
                    [
                        new Guest("Wren", "Wrennie"),
                        new Guest("Corin", null),
                        new Guest(null, null),
                    ];

                    foreach (var guest in guests)
                    {
                        Console.WriteLine($"Evening, {guest.Name}.");
                    }

                    record Guest(string? Name, string? Nickname);
                    """,
                ExpectedOutput = "Evening, Wrennie.\nEvening, Corin.\nEvening, traveller.",
                MustContain = ["guest.Nickname ?? guest.Name ?? \"traveller\""],
                Hint = "A chain tries each value from left to right and stops at the first one that isn't null. Put the nickname first.",
                Solution = """
                    Guest[] guests =
                    [
                        new Guest("Wren", "Wrennie"),
                        new Guest("Corin", null),
                        new Guest(null, null),
                    ];

                    foreach (var guest in guests)
                    {
                        Console.WriteLine($"Evening, {guest.Nickname ?? guest.Name ?? "traveller"}.");
                    }

                    record Guest(string? Name, string? Nickname);
                    """,
            },
            new Exercise
            {
                Id = "2.13.5.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Refuse a nameless quest",
                Prompt = "Quests will come from the quest table, so the constructor takes `string?`. Storing them straight into the `string` properties gives warning **CS8601**: Possible null reference assignment. Make the constructor fail fast instead: `Id = id ?? throw new ArgumentNullException(nameof(id));`, and the same for `title`. It should print `Z03-Q002: Embers under ice`.",
                StarterCode = """
                    var quest = new Quest("Z03-Q002", "Embers under ice");
                    Console.WriteLine($"{quest.Id}: {quest.Title}");

                    class Quest
                    {
                        public Quest(string? id, string? title)
                        {
                            Id = id;
                            Title = title;
                        }

                        public string Id { get; }

                        public string Title { get; }
                    }
                    """,
                ExpectedOutput = "Z03-Q002: Embers under ice",
                MustContain = ["id ?? throw new ArgumentNullException(nameof(id))", "title ?? throw new ArgumentNullException(nameof(title))"],
                Hint = "A throw expression can sit on the right of ??. It only runs when the left side is null, and afterwards the compiler knows the property holds a real string.",
                Solution = """
                    var quest = new Quest("Z03-Q002", "Embers under ice");
                    Console.WriteLine($"{quest.Id}: {quest.Title}");

                    class Quest
                    {
                        public Quest(string? id, string? title)
                        {
                            Id = id ?? throw new ArgumentNullException(nameof(id));
                            Title = title ?? throw new ArgumentNullException(nameof(title));
                        }

                        public string Id { get; }

                        public string Title { get; }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.13.5.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Build it once",
                Prompt = """
                    Every read of `Summary` builds the bestiary text again. Keep it in `_summary` with `??=`, so it's only built the first time. It should print:

                    ```
                    Marsh adder, level 4: strikes from the reeds
                    Marsh adder, level 4: strikes from the reeds
                    Summaries built: 1
                    ```
                    """,
                StarterCode = """
                    var adder = new BestiaryEntry("Marsh adder", 4);
                    Console.WriteLine(adder.Summary);
                    Console.WriteLine(adder.Summary);
                    Console.WriteLine($"Summaries built: {adder.Builds}");

                    class BestiaryEntry(string name, int level)
                    {
                        private string? _summary;

                        public int Builds { get; private set; }

                        public string Summary => BuildSummary();

                        private string BuildSummary()
                        {
                            Builds++;
                            return $"{name}, level {level}: strikes from the reeds";
                        }
                    }
                    """,
                ExpectedOutput = "Marsh adder, level 4: strikes from the reeds\nMarsh adder, level 4: strikes from the reeds\nSummaries built: 1",
                MustContain = ["_summary ??= BuildSummary()"],
                Hint = "Only the Summary line changes. ??= calls BuildSummary when _summary is null, stores the result, and returns it.",
                Solution = """
                    var adder = new BestiaryEntry("Marsh adder", 4);
                    Console.WriteLine(adder.Summary);
                    Console.WriteLine(adder.Summary);
                    Console.WriteLine($"Summaries built: {adder.Builds}");

                    class BestiaryEntry(string name, int level)
                    {
                        private string? _summary;

                        public int Builds { get; private set; }

                        public string Summary => _summary ??= BuildSummary();

                        private string BuildSummary()
                        {
                            Builds++;
                            return $"{name}, level {level}: strikes from the reeds";
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.13.5.e7",
                Tier = ExerciseTier.Stretch,
                Title = "A name made of spaces",
                Prompt = """
                    At the stable you name your horse, and no name means `Old Faithful`. `??` catches the null that `ReadLine` gives when the input runs out, but a name made of spaces slips straight through. Use `string.IsNullOrWhiteSpace(typed)` with `?:` instead, and trim the name you keep. With the input `Ember`, then a line of spaces, then nothing more, it should print:

                    ```
                    Your horse: Ember
                    Your horse: Old Faithful
                    Your horse: Old Faithful
                    ```
                    """,
                StarterCode = """
                    for (int i = 0; i < 3; i++)
                    {
                        string? typed = Console.ReadLine();
                        string horse = typed ?? "Old Faithful";
                        Console.WriteLine($"Your horse: {horse}");
                    }
                    """,
                ExpectedOutput = "Your horse: Ember\nYour horse: Old Faithful\nYour horse: Old Faithful",
                Input = ["Ember", "   "],
                MustContain = ["string.IsNullOrWhiteSpace(typed)"],
                Hint = "?? only reacts to null, and \"   \" isn't null. string.IsNullOrWhiteSpace is true for null, empty text and spaces.",
                Solution = """
                    for (int i = 0; i < 3; i++)
                    {
                        string? typed = Console.ReadLine();
                        string horse = string.IsNullOrWhiteSpace(typed) ? "Old Faithful" : typed.Trim();
                        Console.WriteLine($"Your horse: {horse}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.13.5.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Muster the party",
                Prompt = """
                    Write `Party.Muster`. For each recruit:

                    - The name is required: `recruit.Name ?? throw new ArgumentException("Every recruit needs a name.", nameof(recruit))`.
                    - A recruit with no title is `the Untested`. One with no weapon fights with `bare fists`, for 2 damage.
                    - Print a line such as `Corin the Untested joins with bare fists (2 damage).`
                    - The first recruit becomes the leader: store the name in `_leader` with `??=`.
                    - Add the damage to `Damage`.

                    It should print:

                    ```
                    Isolde the Quiet joins with Ash spear (14 damage).
                    Corin the Untested joins with bare fists (2 damage).
                    Wren the Untested joins with Hunting bow (11 damage).
                    Leader: Isolde
                    Party damage: 27
                    ```
                    """,
                StarterCode = """
                    Recruit[] recruits =
                    [
                        new Recruit("Isolde", "the Quiet", new Weapon("Ash spear", 14)),
                        new Recruit("Corin", null, null),
                        new Recruit("Wren", null, new Weapon("Hunting bow", 11)),
                    ];

                    var party = new Party();
                    foreach (var recruit in recruits)
                    {
                        party.Muster(recruit);
                    }
                    Console.WriteLine($"Leader: {party.Leader}");
                    Console.WriteLine($"Party damage: {party.Damage}");

                    record Weapon(string Name, int Damage);

                    record Recruit(string? Name, string? Title, Weapon? Weapon);

                    class Party
                    {
                        private string? _leader;

                        public string Leader => _leader ?? "nobody";

                        public int Damage { get; private set; }

                        public void Muster(Recruit recruit)
                        {
                        }
                    }
                    """,
                ExpectedOutput = "Isolde the Quiet joins with Ash spear (14 damage).\nCorin the Untested joins with bare fists (2 damage).\nWren the Untested joins with Hunting bow (11 damage).\nLeader: Isolde\nParty damage: 27",
                MustContain = ["?? throw", "??=", "?? \"the Untested\"", "?? \"bare fists\""],
                Hint = "recruit.Weapon?.Damage is an int? that's null when there's no weapon, so recruit.Weapon?.Damage ?? 2 is a plain int. Do the same with ?.Name for the weapon's name.",
                Solution = """
                    Recruit[] recruits =
                    [
                        new Recruit("Isolde", "the Quiet", new Weapon("Ash spear", 14)),
                        new Recruit("Corin", null, null),
                        new Recruit("Wren", null, new Weapon("Hunting bow", 11)),
                    ];

                    var party = new Party();
                    foreach (var recruit in recruits)
                    {
                        party.Muster(recruit);
                    }
                    Console.WriteLine($"Leader: {party.Leader}");
                    Console.WriteLine($"Party damage: {party.Damage}");

                    record Weapon(string Name, int Damage);

                    record Recruit(string? Name, string? Title, Weapon? Weapon);

                    class Party
                    {
                        private string? _leader;

                        public string Leader => _leader ?? "nobody";

                        public int Damage { get; private set; }

                        public void Muster(Recruit recruit)
                        {
                            string name = recruit.Name ?? throw new ArgumentException("Every recruit needs a name.", nameof(recruit));
                            int damage = recruit.Weapon?.Damage ?? 2;
                            Console.WriteLine($"{name} {recruit.Title ?? "the Untested"} joins with {recruit.Weapon?.Name ?? "bare fists"} ({damage} damage).");
                            _leader ??= name;
                            Damage += damage;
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
                Prompt = "A rune adds its bonus to the spell's base power of 20, so this should print `Spell power: 24`, then `Spell power: 20` for the spell with no rune. The first line says `Spell power: 4`.",
                BrokenCode = """
                    int basePower = 20;
                    int?[] runeBonuses = [4, null];

                    foreach (int? bonus in runeBonuses)
                    {
                        int power = bonus ?? 0 + basePower;
                        Console.WriteLine($"Spell power: {power}");
                    }
                    """,
                ExpectedOutput = "Spell power: 24\nSpell power: 20",
                Hint = "?? binds more loosely than +. Which two things does the compiler add together first?",
                Solution = """
                    int basePower = 20;
                    int?[] runeBonuses = [4, null];

                    foreach (int? bonus in runeBonuses)
                    {
                        int power = (bonus ?? 0) + basePower;
                        Console.WriteLine($"Spell power: {power}");
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.13.5.d2",
                Prompt = "This should print `Bram the Wanderer`. The compiler says **CS0201**: Only assignment, call, increment, decrement, await, and new object expressions can be used as a statement.",
                BrokenCode = """
                    var bram = new Hero("Bram");
                    bram.EnsureTitle();
                    Console.WriteLine($"{bram.Name} {bram.Title}");

                    class Hero(string name)
                    {
                        public string Name { get; } = name;

                        public string? Title { get; private set; }

                        public void EnsureTitle()
                        {
                            Title ?? "the Wanderer";
                        }
                    }
                    """,
                ExpectedOutput = "Bram the Wanderer",
                Hint = "?? works out a value but never stores it. Which operator stores the fallback when the title is null?",
                Solution = """
                    var bram = new Hero("Bram");
                    bram.EnsureTitle();
                    Console.WriteLine($"{bram.Name} {bram.Title}");

                    class Hero(string name)
                    {
                        public string Name { get; } = name;

                        public string? Title { get; private set; }

                        public void EnsureTitle()
                        {
                            Title ??= "the Wanderer";
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does `title ?? BuildTitle()` do when `title` already has a value?",
                null,
                ["Gives title, and never calls BuildTitle", "Calls BuildTitle, then ignores its result", "Gives the result of BuildTitle", "Calls BuildTitle, then gives title"],
                0,
                "The right side of ?? is only worked out when the left side is null."),
            new QuizQuestion(
                "`int? bonus = 3;` What's the type of `bonus ?? 0`?",
                null,
                ["int", "int?", "object", "bool"],
                0,
                "When the right side is a plain int, ?? drops the ?, because the result can never be null."),
            new QuizQuestion(
                "What does `_map ??= LoadMap();` do?",
                null,
                ["Calls LoadMap and stores the result, but only when _map is null", "Calls LoadMap every time, and only stores the result when _map is null", "Sets _map to null when LoadMap returns null", "Compares _map with the result of LoadMap"],
                0,
                "??= does nothing at all when _map already has a value. LoadMap isn't even called."),
            new QuizQuestion(
                "How does the compiler read `bonus ?? 0 + basePower`?",
                null,
                ["bonus ?? (0 + basePower)", "(bonus ?? 0) + basePower", "(bonus ?? 0) + (bonus ?? basePower)", "As an error, because ?? can't be mixed with +"],
                0,
                "?? binds more loosely than arithmetic. Brackets, (bonus ?? 0) + basePower, say what you mean."),
            new QuizQuestion(
                "`string? name = \"\";` What's `name ?? \"Stranger\"`?",
                null,
                ["\"\", the empty string", "\"Stranger\"", "null", "A compile error"],
                0,
                "?? only reacts to null. An empty string is a real string, so it's kept."),
            new QuizQuestion(
                "Why doesn't `int lives = 3; int shown = lives ?? 1;` compile?",
                null,
                ["lives is a plain int, which can never be null (CS0019)", "The right side of ?? must be a string", "1 needs to be written as an int?", "?? only works inside interpolated strings"],
                0,
                "?? needs a left side that can be null: a reference type or a nullable value type such as int?."),
        ],
        RecapCards =
        [
            new RecapCard("2.13.5.c1", "What does x ?? y do?", "Gives x unless it's null, then y. y is only worked out when it's needed, and chains like a ?? b ?? c give the first value that isn't null."),
            new RecapCard("2.13.5.c2", "What does x ??= y do?", "Sets x to y, but only when x is null. It's the tool for lazy set-up: _summary ??= BuildSummary(); builds it once."),
            new RecapCard("2.13.5.c3", "Why write (bonus ?? 0) + basePower with brackets?", "?? binds more loosely than +, so without them it means bonus ?? (0 + basePower), which drops the base power whenever there's a bonus."),
            new RecapCard("2.13.5.c4", "How do you fail fast when a value must not be null?", "Put a throw expression after ??: Id = id ?? throw new ArgumentNullException(nameof(id));"),
        ],
    };

    private static LessonContent NullConditionalAssignment() => new()
    {
        LessonId = "2.13.6",
        Concept = """
            Lesson 2.13.4 used `?.` and `?[]` to read through something that might be null. Since C# 14, they also work on the left of `=`. This is **null-conditional assignment**:

            ```
            companion?.Stance = "Guard";
            ```

            If `companion` is null, nothing happens. If it isn't, `Stance` is set, exactly as with a plain dot. Before C# 14 you had to write the check out yourself, and you'll meet this in plenty of older code:

            ```
            if (companion is not null)
            {
                companion.Stance = "Guard";
            }
            ```

            The long form is still right when you need to do several things with the companion. For a single "set this, if it's there", the short form says it in one line.

            Think of a captain giving orders at night. "Tent three: stand watch." If someone's in tent three, they get up. If the tent is empty, the order simply isn't carried out, and nobody shouts at an empty bedroll.

            **The rules.**

            - `a?.B = c;` sets `B` only when `a` isn't null. `a?[i] = c;` does the same for an array slot or an indexer (lesson 2.11.3).
            - **The right side only runs when it's needed.** In `target?.Mark = RollMark();`, if there's no target, `RollMark` is never called. It's the same short-circuit as reading: everything after the `?` is skipped.
            - **Compound assignment works too**: `chest?.Gold += 25;` and `hero?.Health -= damage;`. Reading the old value, working out the new one and storing it all happen only when there's an object.
            - **`++` and `--` aren't allowed** with it. Write `tracker?.Kills += 1;` instead of `tracker?.Kills++;`.
            - **It only guards the link before it**, just like reading. `hero?.Weapon.Charges = 3;` still throws a NullReferenceException when the hero exists but has no weapon. Put a `?` at every link that can be null: `hero?.Weapon?.Charges = 3;`.
            - **It doesn't change what can be set.** A property with no setter is still read-only, with or without the `?`.
            - **Write it as a statement**, on a line of its own. It's for doing a job, not for producing a value.

            **When it's the wrong tool.** "Nothing happened" is only the right result when nobody being there is normal: an empty tent, a companion who stayed in town, no target in range. If the object should always be there, `?.` turns a bug into silence. The quest is never marked done, the reward is never paid, and nothing tells you why. Check with `is null` and say something, or fail fast with `?? throw` (lesson 2.13.5).

            **Errors to know:**

            - Warning **CS8602**: Dereference of a possibly null reference. A link further along the chain can be null but has a plain dot, as in `hero?.Weapon.Charges = 3;` when `Weapon` is a `Weapon?`.
            - **CS0200**: Property or indexer 'Hero.Name' cannot be assigned to -- it is read only. `?.` doesn't add a setter.
            - **NullReferenceException** at run time: an unguarded link turned out to be null after all.
            """,
        UnderTheHood = """
            **The same hidden temporary.** The compiler rewrites `companion?.Stance = "Guard";` much as it rewrites a read (lesson 2.13.4):

            ```
            Companion? temp = companion;
            if (temp is not null)
            {
                temp.Stance = "Guard";
            }
            ```

            The left side is worked out once, into a temporary, and the whole assignment sits inside the `if`, right side included. That's why `RollMark()` never runs when there's no target, and why `Find(board, id)?.Done = true;` searches the board only once.

            **Compound assignment** expands inside the same `if`. `chest?.Gold += 25;` becomes `temp.Gold = temp.Gold + 25;`, so the property's getter and setter both run only when there's a chest.

            **Arrays and indexers.** `belt?[slot] = "Antidote";` tests `belt` first. Only when there is a belt does it work out `slot` and the value, then store into the array slot, or call the indexer's setter.

            **A plain null test.** Like reading, the test is a raw reference check, so an overloaded `==` (lesson 2.10.4) never runs.

            **Why it took until C# 14.** Before then, `a?.B` was only ever a value, and a value isn't a place you can store something, so it couldn't stand on the left of `=`. C# 14, which came with .NET 10, made the whole assignment conditional instead.

            **Flow analysis learns nothing.** After `companion?.Stance = "Guard";`, the compiler still treats `companion` as maybe-null, because the line didn't prove anything about it. If you're going to use the companion several times, check it once with `is null` and use plain dots after that.
            """,
        Examples =
        [
            new WorkedExample(
                "Set it, if anyone's there",
                """
                Companion? scout = null;
                PostWatch(scout);

                scout = new Companion("Wren");
                PostWatch(scout);

                static void PostWatch(Companion? scout)
                {
                    scout?.Stance = "Watch";
                    Console.WriteLine($"Scout: {scout?.Name ?? "nobody"}, stance: {scout?.Stance ?? "-"}");
                }

                class Companion(string name)
                {
                    public string Name { get; } = name;

                    public string Stance { get; set; } = "Follow";
                }
                """,
                """
                It prints:

                ```
                Scout: nobody, stance: -
                Scout: Wren, stance: Watch
                ```

                - The first time, `scout` is null, so `scout?.Stance = "Watch";` does nothing at all. No crash, and no new companion appears from nowhere.
                - The second time there's a scout, so the line sets her stance, just as `scout.Stance = "Watch";` would.
                - The `WriteLine` reads with `?.` and `??` (lessons 2.13.4 and 2.13.5), so the empty post prints sensibly too.

                Change `scout?.Stance` to `scout.Stance` and run it. The editor warns CS8602, and the first call crashes with a NullReferenceException.
                """),
            new WorkedExample(
                "The right side waits",
                """
                int rolls = 0;

                Foe? target = null;
                target?.Mark = RollMark();
                Console.WriteLine($"Rolls so far: {rolls}");

                target = new Foe("Marsh adder");
                target?.Mark = RollMark();
                Console.WriteLine($"Rolls so far: {rolls}");
                Console.WriteLine($"The {target.Name} bears the {target.Mark}.");

                string RollMark()
                {
                    rolls++;
                    return "hunter's mark";
                }

                class Foe(string name)
                {
                    public string Name { get; } = name;

                    public string Mark { get; set; } = "no mark";
                }
                """,
                """
                It prints:

                ```
                Rolls so far: 0
                Rolls so far: 1
                The Marsh adder bears the hunter's mark.
                ```

                - With no target, everything after `?.` is skipped, the call to `RollMark` included, so the count stays at 0.
                - Once there's an adder, the right side runs, the count goes up, and the mark is stored.
                - The last line uses plain dots, because by then the compiler knows `target` holds a foe.

                Try rolling first: `string mark = RollMark();` and then `target?.Mark = mark;` for the first assignment. Now the first line says `Rolls so far: 1`, because the roll happened before anyone checked for a target.
                """),
            new WorkedExample(
                "Compound assignment and array slots",
                """
                Chest?[] vault = [new Chest(40), null, new Chest(15)];
                for (int i = 0; i < vault.Length; i++)
                {
                    vault[i]?.Gold += 10;
                }

                foreach (var chest in vault)
                {
                    Console.WriteLine(chest is null ? "Empty alcove" : $"Chest: {chest.Gold} gold");
                }

                string?[]? belt = null;
                belt?[0] = "Antidote";
                Console.WriteLine($"Belt: {belt?[0] ?? "no belt"}");

                belt = new string?[2];
                belt?[0] = "Antidote";
                Console.WriteLine($"Belt: {belt?[0] ?? "no belt"}");

                class Chest(int gold)
                {
                    public int Gold { get; set; } = gold;
                }
                """,
                """
                It prints:

                ```
                Chest: 50 gold
                Empty alcove
                Chest: 25 gold
                Belt: no belt
                Belt: Antidote
                ```

                - `vault[i]?.Gold += 10;` adds 10 gold to each chest that's there, and skips the empty alcove. Reading `Gold`, adding and writing it back all happen inside the check.
                - `belt?[0] = "Antidote";` does nothing while there's no belt. Once there is one, it fills slot 0.
                - The `?` on `string?[]?` matters twice: the belt may be missing, and each slot may be empty (lesson 2.13.3).

                Change `vault[i]?.Gold += 10;` to `vault[i].Gold += 10;`. The editor warns CS8602, and the empty alcove crashes the loop.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Chest? chest = null;
                chest?.Gold += 50;

                chest = new Chest(10);
                chest?.Gold += 5;
                Console.WriteLine(chest.Gold);

                class Chest(int gold)
                {
                    public int Gold { get; set; } = gold;
                }
                """,
                "What does this print?",
                ["15", "65", "60", "Nothing: it crashes with a NullReferenceException on line 2"],
                0,
                "The first += finds no chest and does nothing, so its 50 gold goes nowhere. The second finds a chest holding 10 and adds 5."),
            new PredictQuestion(
                """
                var bram = new Hero("Bram", null);
                bram?.Weapon.Charges = 3;
                Console.WriteLine("Charged.");

                class Weapon
                {
                    public int Charges { get; set; }
                }

                class Hero(string name, Weapon? weapon)
                {
                    public string Name { get; } = name;

                    public Weapon? Weapon { get; } = weapon;
                }
                """,
                "What happens?",
                ["It crashes with a NullReferenceException", "It prints Charged.", "Nothing: ?. skips the whole line, then it prints Charged.", "Error CS0200: Weapon has no setter"],
                0,
                "?. only guards bram, which isn't null. Bram's Weapon is null, and .Charges reaches through it. hero?.Weapon?.Charges would skip the assignment instead."),
            new PredictQuestion(
                """
                Foe? target = null;
                int arrows = 3;
                target?.Wounds += Shoot();
                Console.WriteLine($"Arrows left: {arrows}");

                int Shoot()
                {
                    arrows--;
                    return 1;
                }

                class Foe
                {
                    public int Wounds { get; set; }
                }
                """,
                "What does this print?",
                ["Arrows left: 3", "Arrows left: 2", "Arrows left: 0", "Nothing: it crashes with a NullReferenceException"],
                0,
                "There's no target, so nothing after ?. runs, and Shoot is never called. No arrow is wasted on empty air."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.13.6.e1",
                Tier = ExerciseTier.Core,
                Title = "Guard the camp",
                Prompt = """
                    One tent is empty, so setting every companion's stance crashes with a **NullReferenceException** (the editor warns **CS8602** first). Use null-conditional assignment in the first loop, so empty tents are skipped. It should print:

                    ```
                    Isolde: Guard
                    (empty tent)
                    Tam: Guard
                    ```
                    """,
                StarterCode = """
                    Companion?[] camp = [new Companion("Isolde"), null, new Companion("Tam")];

                    foreach (var companion in camp)
                    {
                        companion.Stance = "Guard";
                    }

                    foreach (var companion in camp)
                    {
                        Console.WriteLine(companion is null ? "(empty tent)" : $"{companion.Name}: {companion.Stance}");
                    }

                    class Companion(string name)
                    {
                        public string Name { get; } = name;

                        public string Stance { get; set; } = "Rest";
                    }
                    """,
                ExpectedOutput = "Isolde: Guard\n(empty tent)\nTam: Guard",
                MustContain = ["companion?.Stance = \"Guard\";"],
                Hint = "Put ? between companion and the dot. When the tent is empty, the line does nothing.",
                Solution = """
                    Companion?[] camp = [new Companion("Isolde"), null, new Companion("Tam")];

                    foreach (var companion in camp)
                    {
                        companion?.Stance = "Guard";
                    }

                    foreach (var companion in camp)
                    {
                        Console.WriteLine(companion is null ? "(empty tent)" : $"{companion.Name}: {companion.Stance}");
                    }

                    class Companion(string name)
                    {
                        public string Name { get; } = name;

                        public string Stance { get; set; } = "Rest";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.13.6.e2",
                Tier = ExerciseTier.Core,
                Title = "Share the spoils",
                Prompt = """
                    Every pouch that's there gets 15 gold from the spoils. Fill in the first loop with one compound null-conditional assignment. It should print:

                    ```
                    Ayla: 27 gold
                    (no pouch)
                    Bram: 45 gold
                    ```
                    """,
                StarterCode = """
                    Pouch?[] pouches = [new Pouch("Ayla", 12), null, new Pouch("Bram", 30)];

                    foreach (var pouch in pouches)
                    {
                        // Add 15 gold to the pouch, if there is one.
                    }

                    foreach (var pouch in pouches)
                    {
                        Console.WriteLine(pouch is null ? "(no pouch)" : $"{pouch.Owner}: {pouch.Gold} gold");
                    }

                    class Pouch(string owner, int gold)
                    {
                        public string Owner { get; } = owner;

                        public int Gold { get; set; } = gold;
                    }
                    """,
                ExpectedOutput = "Ayla: 27 gold\n(no pouch)\nBram: 45 gold",
                MustContain = ["pouch?.Gold += 15;"],
                Hint = "Compound operators work with ?. on the left: the read, the sum and the write all happen only when there's a pouch.",
                Solution = """
                    Pouch?[] pouches = [new Pouch("Ayla", 12), null, new Pouch("Bram", 30)];

                    foreach (var pouch in pouches)
                    {
                        pouch?.Gold += 15;
                    }

                    foreach (var pouch in pouches)
                    {
                        Console.WriteLine(pouch is null ? "(no pouch)" : $"{pouch.Owner}: {pouch.Gold} gold");
                    }

                    class Pouch(string owner, int gold)
                    {
                        public string Owner { get; } = owner;

                        public int Gold { get; set; } = gold;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.13.6.e3",
                Tier = ExerciseTier.Core,
                Title = "Herbs for the satchel",
                Prompt = """
                    `StoreHerb` crashes with a **NullReferenceException** when there's no satchel yet. Make it store the herb only when there is one, using `?[]` on the left of `=`. It should print:

                    ```
                    No satchel.
                    Pocket 1: empty
                    Pocket 2: Moonleaf
                    Pocket 3: empty
                    ```
                    """,
                StarterCode = """
                    string?[]? satchel = null;
                    StoreHerb(satchel, 0, "Moonleaf");
                    Show(satchel);

                    satchel = new string?[3];
                    StoreHerb(satchel, 1, "Moonleaf");
                    Show(satchel);

                    static void StoreHerb(string?[]? satchel, int pocket, string herb)
                    {
                        satchel[pocket] = herb;
                    }

                    static void Show(string?[]? satchel)
                    {
                        if (satchel is null)
                        {
                            Console.WriteLine("No satchel.");
                            return;
                        }

                        for (int i = 0; i < satchel.Length; i++)
                        {
                            Console.WriteLine($"Pocket {i + 1}: {satchel[i] ?? "empty"}");
                        }
                    }
                    """,
                ExpectedOutput = "No satchel.\nPocket 1: empty\nPocket 2: Moonleaf\nPocket 3: empty",
                MustContain = ["satchel?[pocket] = herb;"],
                Hint = "?[] works on the left of = too. When satchel is null, the whole assignment is skipped.",
                Solution = """
                    string?[]? satchel = null;
                    StoreHerb(satchel, 0, "Moonleaf");
                    Show(satchel);

                    satchel = new string?[3];
                    StoreHerb(satchel, 1, "Moonleaf");
                    Show(satchel);

                    static void StoreHerb(string?[]? satchel, int pocket, string herb)
                    {
                        satchel?[pocket] = herb;
                    }

                    static void Show(string?[]? satchel)
                    {
                        if (satchel is null)
                        {
                            Console.WriteLine("No satchel.");
                            return;
                        }

                        for (int i = 0; i < satchel.Length; i++)
                        {
                            Console.WriteLine($"Pocket {i + 1}: {satchel[i] ?? "empty"}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.13.6.e4",
                Tier = ExerciseTier.Core,
                Title = "Only roll for a real target",
                Prompt = """
                    The volley rolls damage for every slot, even the empty ones, so it reports 4 rolls. Replace the body of the first loop with one line, `target?.Wounds += RollDamage();`, so damage is only rolled when there's a target. It should print:

                    ```
                    Rolls: 2
                    Grey wolf: 7 wounds
                    Ash wolf: 7 wounds
                    ```
                    """,
                StarterCode = """
                    int rolls = 0;
                    Foe?[] targets = [new Foe("Grey wolf"), null, null, new Foe("Ash wolf")];

                    foreach (var target in targets)
                    {
                        int damage = RollDamage();
                        if (target is not null)
                        {
                            target.Wounds += damage;
                        }
                    }

                    Console.WriteLine($"Rolls: {rolls}");
                    foreach (var target in targets)
                    {
                        if (target is not null)
                        {
                            Console.WriteLine($"{target.Name}: {target.Wounds} wounds");
                        }
                    }

                    int RollDamage()
                    {
                        rolls++;
                        return 7;
                    }

                    class Foe(string name)
                    {
                        public string Name { get; } = name;

                        public int Wounds { get; set; }
                    }
                    """,
                ExpectedOutput = "Rolls: 2\nGrey wolf: 7 wounds\nAsh wolf: 7 wounds",
                MustContain = ["target?.Wounds += RollDamage();"],
                Hint = "The right side of a null-conditional assignment only runs when the left side isn't null, so an empty slot never rolls.",
                Solution = """
                    int rolls = 0;
                    Foe?[] targets = [new Foe("Grey wolf"), null, null, new Foe("Ash wolf")];

                    foreach (var target in targets)
                    {
                        target?.Wounds += RollDamage();
                    }

                    Console.WriteLine($"Rolls: {rolls}");
                    foreach (var target in targets)
                    {
                        if (target is not null)
                        {
                            Console.WriteLine($"{target.Name}: {target.Wounds} wounds");
                        }
                    }

                    int RollDamage()
                    {
                        rolls++;
                        return 7;
                    }

                    class Foe(string name)
                    {
                        public string Name { get; } = name;

                        public int Wounds { get; set; }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.13.6.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Every link that can be null",
                Prompt = """
                    Every wand in the party gains 3 charges at the shrine. Bram has no wand, so the program crashes on him with a **NullReferenceException** (the editor warns **CS8602**). Fix the chain in the first loop. It should print:

                    ```
                    Ayla's wand: 5 charges
                    Bram has no wand.
                    (empty slot)
                    ```
                    """,
                StarterCode = """
                    Hero?[] party = [new Hero("Ayla", new Wand(2)), new Hero("Bram", null), null];

                    foreach (var hero in party)
                    {
                        hero?.Wand.Charges += 3;
                    }

                    foreach (var hero in party)
                    {
                        if (hero is null)
                        {
                            Console.WriteLine("(empty slot)");
                        }
                        else if (hero.Wand is null)
                        {
                            Console.WriteLine($"{hero.Name} has no wand.");
                        }
                        else
                        {
                            Console.WriteLine($"{hero.Name}'s wand: {hero.Wand.Charges} charges");
                        }
                    }

                    class Wand(int charges)
                    {
                        public int Charges { get; set; } = charges;
                    }

                    class Hero(string name, Wand? wand)
                    {
                        public string Name { get; } = name;

                        public Wand? Wand { get; } = wand;
                    }
                    """,
                ExpectedOutput = "Ayla's wand: 5 charges\nBram has no wand.\n(empty slot)",
                MustContain = ["hero?.Wand?.Charges += 3;"],
                Hint = "?. only guards the link before it. The hero can be missing, and so can the hero's wand.",
                Solution = """
                    Hero?[] party = [new Hero("Ayla", new Wand(2)), new Hero("Bram", null), null];

                    foreach (var hero in party)
                    {
                        hero?.Wand?.Charges += 3;
                    }

                    foreach (var hero in party)
                    {
                        if (hero is null)
                        {
                            Console.WriteLine("(empty slot)");
                        }
                        else if (hero.Wand is null)
                        {
                            Console.WriteLine($"{hero.Name} has no wand.");
                        }
                        else
                        {
                            Console.WriteLine($"{hero.Name}'s wand: {hero.Wand.Charges} charges");
                        }
                    }

                    class Wand(int charges)
                    {
                        public int Charges { get; set; } = charges;
                    }

                    class Hero(string name, Wand? wand)
                    {
                        public string Name { get; } = name;

                        public Wand? Wand { get; } = wand;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.13.6.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Don't hide a missing quest",
                Prompt = """
                    `Complete` uses `?.` on the left, so a quest id that isn't on the board is skipped in silence, and nobody learns about the typo. A missing quest here is a mistake, not a normal state. Rewrite `Complete` to look the quest up once, print `No quest Z04-Q021 on the board.` (with the real id) when it's missing, and otherwise mark it done and print `Z04-Q012 completed.`. It should print:

                    ```
                    Z04-Q012 completed.
                    No quest Z04-Q021 on the board.
                    Z04-Q011 Wolves at the mill: open
                    Z04-Q012 The drowned bell: done
                    ```
                    """,
                StarterCode = """
                    Quest[] board = [new Quest("Z04-Q011", "Wolves at the mill"), new Quest("Z04-Q012", "The drowned bell")];

                    Complete(board, "Z04-Q012");
                    Complete(board, "Z04-Q021");

                    foreach (var quest in board)
                    {
                        Console.WriteLine($"{quest.Id} {quest.Title}: {(quest.Done ? "done" : "open")}");
                    }

                    static void Complete(Quest[] board, string id)
                    {
                        Find(board, id)?.Done = true;
                    }

                    static Quest? Find(Quest[] board, string id)
                    {
                        foreach (var quest in board)
                        {
                            if (quest.Id == id)
                            {
                                return quest;
                            }
                        }

                        return null;
                    }

                    class Quest(string id, string title)
                    {
                        public string Id { get; } = id;

                        public string Title { get; } = title;

                        public bool Done { get; set; }
                    }
                    """,
                ExpectedOutput = "Z04-Q012 completed.\nNo quest Z04-Q021 on the board.\nZ04-Q011 Wolves at the mill: open\nZ04-Q012 The drowned bell: done",
                MustContain = ["quest is null"],
                Hint = "Keep the result of Find in a Quest? local. A guard clause handles the missing quest; after it, a plain dot sets Done.",
                Solution = """
                    Quest[] board = [new Quest("Z04-Q011", "Wolves at the mill"), new Quest("Z04-Q012", "The drowned bell")];

                    Complete(board, "Z04-Q012");
                    Complete(board, "Z04-Q021");

                    foreach (var quest in board)
                    {
                        Console.WriteLine($"{quest.Id} {quest.Title}: {(quest.Done ? "done" : "open")}");
                    }

                    static void Complete(Quest[] board, string id)
                    {
                        Quest? quest = Find(board, id);
                        if (quest is null)
                        {
                            Console.WriteLine($"No quest {id} on the board.");
                            return;
                        }

                        quest.Done = true;
                        Console.WriteLine($"{id} completed.");
                    }

                    static Quest? Find(Quest[] board, string id)
                    {
                        foreach (var quest in board)
                        {
                            if (quest.Id == id)
                            {
                                return quest;
                            }
                        }

                        return null;
                    }

                    class Quest(string id, string title)
                    {
                        public string Id { get; } = id;

                        public string Title { get; } = title;

                        public bool Done { get; set; }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.13.6.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The old way, shortened",
                Prompt = """
                    `Rest` works, but it's written the pre-C# 14 way, with nested `if`s. Rewrite its body as two null-conditional assignments and no `if` at all: the hero gains 20 health, and the hero's lantern, if there is one, is refilled to 10 oil. The output stays the same:

                    ```
                    Ayla: 120 health, lantern 10 oil
                    Bram: 120 health, lantern none
                    ```
                    """,
                StarterCode = """
                    var ayla = new Hero("Ayla", new Lantern(3));
                    var bram = new Hero("Bram", null);
                    Hero? nobody = null;

                    Rest(ayla);
                    Rest(bram);
                    Rest(nobody);

                    Console.WriteLine($"Ayla: {ayla.Health} health, lantern {ayla.Lantern?.Oil} oil");
                    Console.WriteLine($"Bram: {bram.Health} health, lantern {bram.Lantern?.Oil.ToString() ?? "none"}");

                    static void Rest(Hero? hero)
                    {
                        if (hero is not null)
                        {
                            hero.Health += 20;
                            if (hero.Lantern is not null)
                            {
                                hero.Lantern.Oil = 10;
                            }
                        }
                    }

                    class Lantern(int oil)
                    {
                        public int Oil { get; set; } = oil;
                    }

                    class Hero(string name, Lantern? lantern)
                    {
                        public string Name { get; } = name;

                        public int Health { get; set; } = 100;

                        public Lantern? Lantern { get; } = lantern;
                    }
                    """,
                ExpectedOutput = "Ayla: 120 health, lantern 10 oil\nBram: 120 health, lantern none",
                MustContain = ["hero?.Health += 20;", "hero?.Lantern?.Oil = 10;"],
                MustNotContain = ["is not null"],
                Hint = "One line per job. The lantern line needs a ? after hero and another after Lantern, because both can be missing.",
                Solution = """
                    var ayla = new Hero("Ayla", new Lantern(3));
                    var bram = new Hero("Bram", null);
                    Hero? nobody = null;

                    Rest(ayla);
                    Rest(bram);
                    Rest(nobody);

                    Console.WriteLine($"Ayla: {ayla.Health} health, lantern {ayla.Lantern?.Oil} oil");
                    Console.WriteLine($"Bram: {bram.Health} health, lantern {bram.Lantern?.Oil.ToString() ?? "none"}");

                    static void Rest(Hero? hero)
                    {
                        hero?.Health += 20;
                        hero?.Lantern?.Oil = 10;
                    }

                    class Lantern(int oil)
                    {
                        public int Oil { get; set; } = oil;
                    }

                    class Hero(string name, Lantern? lantern)
                    {
                        public string Name { get; } = name;

                        public int Health { get; set; } = 100;

                        public Lantern? Lantern { get; } = lantern;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.13.6.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Nightfall at the keep",
                Prompt = """
                    Write the two empty methods of `Keep`:

                    - `Nightfall()`: for every room, the companion in it (if any) goes to the `Watch` stance and adds 1 to `Nights`, and that companion's mount (if any) loses 4 stamina. Use null-conditional assignments, with no `if`.
                    - `Report()`: print each room, numbered from 1, as `Room 2: empty` or `Room 1: Isolde, Watch, 2 nights, on foot`, ending with `Thistle (12 stamina)` instead of `on foot` for a companion with a mount.

                    It should print:

                    ```
                    Room 1: Isolde, Watch, 2 nights, on foot
                    Room 2: empty
                    Room 3: Tam, Watch, 2 nights, Thistle (12 stamina)
                    ```
                    """,
                StarterCode = """
                    var keep = new Keep();
                    keep.Assign(0, new Companion("Isolde"));
                    keep.Assign(2, new Companion("Tam") { Mount = new Mount("Thistle") });

                    keep.Nightfall();
                    keep.Nightfall();
                    keep.Report();

                    class Mount(string name)
                    {
                        public string Name { get; } = name;

                        public int Stamina { get; set; } = 20;
                    }

                    class Companion(string name)
                    {
                        public string Name { get; } = name;

                        public string Stance { get; set; } = "Rest";

                        public int Nights { get; set; }

                        public Mount? Mount { get; init; }
                    }

                    class Keep
                    {
                        private readonly Companion?[] _rooms = new Companion?[3];

                        public void Assign(int room, Companion companion) => _rooms[room] = companion;

                        public void Nightfall()
                        {
                        }

                        public void Report()
                        {
                        }
                    }
                    """,
                ExpectedOutput = "Room 1: Isolde, Watch, 2 nights, on foot\nRoom 2: empty\nRoom 3: Tam, Watch, 2 nights, Thistle (12 stamina)",
                MustContain = ["?.Stance = \"Watch\";", "?.Nights += 1;", "?.Mount?.Stamina -= 4;"],
                Hint = "In Nightfall, loop over the rooms and write three lines, each starting companion?. In Report, a for loop gives you the room number; copy each room into a Companion? local and check it once with is null.",
                Solution = """
                    var keep = new Keep();
                    keep.Assign(0, new Companion("Isolde"));
                    keep.Assign(2, new Companion("Tam") { Mount = new Mount("Thistle") });

                    keep.Nightfall();
                    keep.Nightfall();
                    keep.Report();

                    class Mount(string name)
                    {
                        public string Name { get; } = name;

                        public int Stamina { get; set; } = 20;
                    }

                    class Companion(string name)
                    {
                        public string Name { get; } = name;

                        public string Stance { get; set; } = "Rest";

                        public int Nights { get; set; }

                        public Mount? Mount { get; init; }
                    }

                    class Keep
                    {
                        private readonly Companion?[] _rooms = new Companion?[3];

                        public void Assign(int room, Companion companion) => _rooms[room] = companion;

                        public void Nightfall()
                        {
                            foreach (var companion in _rooms)
                            {
                                companion?.Stance = "Watch";
                                companion?.Nights += 1;
                                companion?.Mount?.Stamina -= 4;
                            }
                        }

                        public void Report()
                        {
                            for (int i = 0; i < _rooms.Length; i++)
                            {
                                Companion? companion = _rooms[i];
                                if (companion is null)
                                {
                                    Console.WriteLine($"Room {i + 1}: empty");
                                    continue;
                                }

                                string mount = companion.Mount is null ? "on foot" : $"{companion.Mount.Name} ({companion.Mount.Stamina} stamina)";
                                Console.WriteLine($"Room {i + 1}: {companion.Name}, {companion.Stance}, {companion.Nights} nights, {mount}");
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
                Id = "2.13.6.d1",
                Prompt = "Everyone in camp should hold position. This should print `Isolde: Hold`, `(empty tent)` and `Tam: Hold`. It crashes with a **NullReferenceException** in `HoldPosition`, and the editor warns **CS8602**: Dereference of a possibly null reference.",
                BrokenCode = """
                    Companion?[] camp = [new Companion("Isolde"), null, new Companion("Tam")];
                    HoldPosition(null);
                    HoldPosition(camp);

                    foreach (var companion in camp)
                    {
                        Console.WriteLine(companion is null ? "(empty tent)" : $"{companion.Name}: {companion.Stance}");
                    }

                    static void HoldPosition(Companion?[]? tents)
                    {
                        int count = tents?.Length ?? 0;
                        for (int i = 0; i < count; i++)
                        {
                            tents?[i].Stance = "Hold";
                        }
                    }

                    class Companion(string name)
                    {
                        public string Name { get; } = name;

                        public string Stance { get; set; } = "Follow";
                    }
                    """,
                ExpectedOutput = "Isolde: Hold\n(empty tent)\nTam: Hold",
                Hint = "tents?[i] guards against a missing camp, not an empty tent. Which link can still be null when the camp exists?",
                Solution = """
                    Companion?[] camp = [new Companion("Isolde"), null, new Companion("Tam")];
                    HoldPosition(null);
                    HoldPosition(camp);

                    foreach (var companion in camp)
                    {
                        Console.WriteLine(companion is null ? "(empty tent)" : $"{companion.Name}: {companion.Stance}");
                    }

                    static void HoldPosition(Companion?[]? tents)
                    {
                        int count = tents?.Length ?? 0;
                        for (int i = 0; i < count; i++)
                        {
                            tents?[i]?.Stance = "Hold";
                        }
                    }

                    class Companion(string name)
                    {
                        public string Name { get; } = name;

                        public string Stance { get; set; } = "Follow";
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.13.6.d2",
                Prompt = "The party's leader should be named `the Bold`, so this should print `Ayla the Bold`. It prints `Ayla the Untested` instead, with no crash and no warning.",
                BrokenCode = """
                    var party = new Party();
                    party.Leader?.Title = "the Bold";
                    party.Choose(new Hero("Ayla"));
                    Console.WriteLine($"{party.Leader?.Name} {party.Leader?.Title}");

                    class Hero(string name)
                    {
                        public string Name { get; } = name;

                        public string Title { get; set; } = "the Untested";
                    }

                    class Party
                    {
                        public Hero? Leader { get; private set; }

                        public void Choose(Hero hero) => Leader = hero;
                    }
                    """,
                ExpectedOutput = "Ayla the Bold",
                Hint = "With ?. on the left, a missing object means the line quietly does nothing. Who leads the party at the moment the title is handed out?",
                Solution = """
                    var party = new Party();
                    party.Choose(new Hero("Ayla"));
                    party.Leader?.Title = "the Bold";
                    Console.WriteLine($"{party.Leader?.Name} {party.Leader?.Title}");

                    class Hero(string name)
                    {
                        public string Name { get; } = name;

                        public string Title { get; set; } = "the Untested";
                    }

                    class Party
                    {
                        public Hero? Leader { get; private set; }

                        public void Choose(Hero hero) => Leader = hero;
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "`scout` is null. What does `scout?.Stance = \"Watch\";` do?",
                null,
                ["Nothing: the assignment is skipped", "Throws a NullReferenceException", "Makes a new scout and sets its stance", "Sets scout to null again"],
                0,
                "Null-conditional assignment only sets the property when there's an object to set it on."),
            new QuizQuestion(
                "`target` is null. In `target?.Mark = RollMark();`, does `RollMark` run?",
                null,
                ["No: the right side only runs when there's a target", "Yes, and its result is thrown away", "Yes, and Mark is set to null", "Only the first time the line runs"],
                0,
                "Everything after the ?, the right side included, sits inside the hidden null check."),
            new QuizQuestion(
                "A hero exists but has no weapon (`Weapon` is null). Which line throws?",
                null,
                ["hero?.Weapon.Charges = 3;", "hero?.Weapon?.Charges = 3;", "hero?.Health = 50;", "hero?.Title = \"the Bold\";"],
                0,
                "?. only guards the link before it. hero isn't null, so .Weapon runs, and .Charges then reaches through a null weapon."),
            new QuizQuestion(
                "Which of these can you use with `?.` on the left?",
                null,
                ["chest?.Gold += 10;", "chest?.Gold++;", "chest?.Gold--;", "None of them: ?. only reads"],
                0,
                "Since C# 14, = and the compound operators such as += work with ?. on the left. ++ and -- don't, so write += 1."),
            new QuizQuestion(
                "When is null-conditional assignment the wrong choice?",
                null,
                ["When the object should always be there, because a missing one is skipped in silence", "Whenever the property is an int", "Whenever the object is in an array", "When the right side calls a method"],
                0,
                "If a missing object is a bug, quietly doing nothing hides it. Check with is null and report it, or fail fast."),
        ],
        RecapCards =
        [
            new RecapCard("2.13.6.c1", "What does a?.B = c; do?", "Sets B only when a isn't null. When a is null, nothing happens, and c isn't even worked out."),
            new RecapCard("2.13.6.c2", "Which assignments work with ?. or ?[] on the left?", "= and compound operators such as += and -=, on properties, fields, array slots and indexers. ++ and -- don't."),
            new RecapCard("2.13.6.c3", "Why hero?.Weapon?.Charges = 3; rather than hero?.Weapon.Charges = 3;?", "?. only guards the link before it. If Weapon can be null, it needs its own ? or the assignment throws."),
            new RecapCard("2.13.6.c4", "When shouldn't you use null-conditional assignment?", "When the object must be there. A missing one is skipped in silence, so check with is null and report it, or fail fast."),
        ],
    };

    private static LessonContent NullForgivingOperator() => new()
    {
        LessonId = "2.13.7",
        Concept = """
            Write `!` straight after an expression, and the compiler stops warning that it might be null. This is the **null-forgiving operator**:

            ```
            string title = TitleOf(roster, "Ayla")!;
            ```

            It means "I know this isn't null: trust me". The compiler believes you, treats the value as not-null, and the warning goes away. That's all it does. It checks nothing, and nothing about it exists when the program runs.

            Think of a guard who waves a cart through the castle gate because the driver says "it's only hay". Most days it is. On the day it isn't, nobody finds out until the cart is deep inside the walls.

            **What it does.**

            - It sets the expression's null-state (lesson 2.13.3) to not-null, so warnings such as **CS8600**, **CS8602**, **CS8603** and **CS8604** disappear.
            - It works after any expression: a variable, a call or a property, as in `hero.Title!` or `Find(den, "wolf")!.Name`.
            - `null!` is a null the compiler is told to accept. You'll see it as a starting value: `public string Name { get; set; } = null!;`.
            - It's a different `!` from logical not. `!ready` comes *before* a `bool` and flips it. `title!` comes *after* an expression and only talks to the compiler.

            **What it doesn't do.**

            - It doesn't check, convert or throw. If the value is null, it stays null.
            - So the crash still comes, just later and somewhere else: at the first line that reaches through the value. After `string name = maybe!;`, a null sits in a variable that promised a real string, and the NullReferenceException turns up wherever `name` is used, perhaps in another method, perhaps an hour of play later.
            - It doesn't change the type. An `int?` stays an `int?`, so `int bonus = runeBonus!;` is still **CS0266**.

            **When it's a lie.** Most `!`s in beginner code are:

            - `Console.ReadLine()!`: input can run out, and then `ReadLine` returns null.
            - `Find(pack, name)!`: "not found" is exactly what the `?` on Find's return type was warning you about.
            - `= null!;` on a property that nothing ever sets.

            **Honest fixes come first.** Before you reach for `!`, try these:

            1. Make the value really not null: set it in the constructor, give it a starting value, or mark it `required` (lesson 2.2.7).
            2. Check it: `if (x is null) { ... return; }`, and flow analysis does the rest.
            3. Give a fallback: `x ?? "the Wanderer"`, or `x?.Name` when null is a fine answer (lessons 2.13.4 and 2.13.5).
            4. Fail fast: `x ?? throw new ArgumentNullException(nameof(x))`, or `ArgumentNullException.ThrowIfNull(x);`, which throws when `x` is null. After either one, the compiler knows `x` isn't null.

            **When it's honest.** Sometimes you really do know more than the compiler:

            - A helper method checked the value, and the compiler can't see inside it. Lesson 2.13.8 shows how to tell the compiler what a method checks, which removes most of these.
            - Test code that hands a method null on purpose, to prove it refuses it: `new Quest(null!, "Untitled")`. Unit 4.4 covers tests.
            - A framework fills a property in after the object is made. You'll meet `= null!;` in database code (unit 9.5) for that reason.

            When you do write `!`, add a comment saying why it's true, unless the line above makes it obvious. Good reviewers treat every `!` as a question.

            **Errors to know:**

            - **NullReferenceException**: the usual result of a wrong `!`, thrown later, where the value is used.
            - **CS0266**: Cannot implicitly convert type 'int?' to 'int'. An explicit conversion exists (are you missing a cast?). `!` can't turn an `int?` into an `int`: use `?? 0` or another fallback.
            - Warnings **CS8600**, **CS8602**, **CS8603** and **CS8604**: the ones `!` silences. Each is a question to answer, not a noise to switch off.
            """,
        UnderTheHood = """
            **It compiles to nothing.** In the IL, `title!` is exactly the same as `title`. There's no instruction for it at all. The operator only exists while compiling, inside the nullable analysis, where it marks that one expression as not-null.

            **Why the crash moves.** A NullReferenceException happens where a reference is used, not where it was stored (lesson 2.13.1). Without `!`, the warning points at the line that let null in. With `!`, there's no warning, and the first sign of trouble is the crash at the line that reaches through the value, which may be far away. That's why a wrong `!` costs more than the warning it silenced.

            **null! as a starting value.** `public string Name { get; set; } = null!;` stores a real null in a property typed `string`. The constructor check, CS8618, is satisfied, because the property now has a starting value that the compiler was told is not-null. Anyone who reads `Name` before it's set gets a null from a property that promised it wouldn't.

            **Why the operator exists at all.** Nullable reference types arrived in C# 8, long after most .NET code was written. The analysis is deliberately simple, and some facts are beyond it: what a helper method checked, or what a framework will fill in later. `!` is the small escape hatch for those cases, and `#nullable disable` (lesson 2.13.3) is the big one for whole files that haven't been updated yet.

            **How ThrowIfNull convinces the compiler.** `ArgumentNullException.ThrowIfNull(name)` arrived in .NET 6. It's an ordinary static method that throws when its argument is null. Its parameter carries an attribute saying "if this method returns, the argument wasn't null", which is why the compiler treats `name` as not-null afterwards. Lesson 2.13.8 shows those attributes. A second attribute fills in the parameter's name for the error message by itself, so you don't write `nameof(name)`. Lesson 4.2.2 covers it and its cousins.
            """,
        Examples =
        [
            new WorkedExample(
                "Silenced, not fixed",
                """
                Hero[] roster = [new Hero("Ayla", "the Bold"), new Hero("Bram", null)];

                string title = TitleOf(roster, "Ayla")!;
                Console.WriteLine($"Ayla's title has {title.Length} letters.");

                static string? TitleOf(Hero[] roster, string name)
                {
                    foreach (var hero in roster)
                    {
                        if (hero.Name == name)
                        {
                            return hero.Title;
                        }
                    }

                    return null;
                }

                record Hero(string Name, string? Title);
                """,
                """
                It prints:

                ```
                Ayla's title has 8 letters.
                ```

                - `TitleOf` returns `string?`: a hero may have no title, or not be on the roster at all.
                - Putting that straight into `string title` would be warning CS8600. The `!` makes the warning go away.
                - For Ayla, the promise happens to be true, so everything works.

                Change `"Ayla"` to `"Bram"` and run it. There's still no warning anywhere, but the program crashes with a NullReferenceException on the `WriteLine` line, not on the line with the `!`. That's the trouble with a wrong promise: it blows up later, somewhere else.
                """),
            new WorkedExample(
                "Honest fixes instead",
                """
                Hero[] party = [new Hero("Ayla", "the Bold"), new Hero("Bram", null)];

                foreach (var hero in party)
                {
                    // Tempting: hero.Title!.ToUpperInvariant()
                    // Honest: having no title is normal, so give a fallback.
                    Console.WriteLine($"{hero.Name}: {hero.Title?.ToUpperInvariant() ?? "NO TITLE"}");
                }

                // Tempting: Find(party, "Isolde")!.Name
                // Honest: check, and handle "not found".
                Hero? found = Find(party, "Isolde");
                Console.WriteLine(found is null ? "Isolde isn't in the party." : $"Found {found.Name}.");

                var hall = new Hall("Hall of Embers");
                Console.WriteLine(hall.Name);

                static Hero? Find(Hero[] party, string name)
                {
                    foreach (var hero in party)
                    {
                        if (hero.Name == name)
                        {
                            return hero;
                        }
                    }

                    return null;
                }

                record Hero(string Name, string? Title);

                class Hall
                {
                    public Hall(string? name)
                    {
                        // Tempting: Name = name!;
                        // Honest: a hall with no name is a bug, so stop right here.
                        ArgumentNullException.ThrowIfNull(name);
                        Name = name;
                    }

                    public string Name { get; }
                }
                """,
                """
                It prints:

                ```
                Ayla: THE BOLD
                Bram: NO TITLE
                Isolde isn't in the party.
                Hall of Embers
                ```

                Each comment shows the tempting `!` and what replaced it:

                - A missing title is normal, so `?.` and `??` turn it into words.
                - A missing party member is a real answer from `Find`, so the code checks and says so.
                - A hall with no name would be a bug, so `ThrowIfNull` stops it at the door. After that line, the compiler knows `name` isn't null, and `Name = name;` gets no warning.

                Add `var ruin = new Hall(null);` before the last `WriteLine`. The program stops at once with an ArgumentNullException: Value cannot be null. (Parameter 'name'). The mistake is reported where it happened, not wherever the name is first used.
                """),
            new WorkedExample(
                "A ! that tells the truth",
                """
                Hero[] party = [new Hero("Ayla", new Weapon("Ashwood staff", 14)), new Hero("Bram", null)];

                foreach (var hero in party)
                {
                    if (IsArmed(hero))
                    {
                        // IsArmed checked Weapon, but the compiler can't see inside it.
                        Console.WriteLine($"{hero.Name} attacks with the {hero.Weapon!.Name}.");
                    }
                    else
                    {
                        Console.WriteLine($"{hero.Name} raises a pair of fists.");
                    }
                }

                static bool IsArmed(Hero hero) => hero.Weapon is not null;

                record Weapon(string Name, int Damage);

                record Hero(string Name, Weapon? Weapon);
                """,
                """
                It prints:

                ```
                Ayla attacks with the Ashwood staff.
                Bram raises a pair of fists.
                ```

                - `IsArmed` really does check the weapon, so inside the `if`, `hero.Weapon` is never null. The `!` is true.
                - The compiler only sees the call `IsArmed(hero)`, which returns a `bool`. It has no idea what was checked, so without the `!` it would warn CS8602.
                - The comment says why the `!` is safe, for the next person who reads it.

                It's still fragile. If someone later changes `IsArmed` to check something else, the `!` becomes a lie, and nothing warns them. Lesson 2.13.8 lets `IsArmed` tell the compiler what it checked, so the `!` can go. Delete the `!` now and you'll see the CS8602 warning appear, though the program still runs the same.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                string? title = null;
                string shown = title!;
                Console.WriteLine("So far, so good.");
                Console.WriteLine(shown.Length);
                """,
                "What happens?",
                ["It prints So far, so good. and then crashes with a NullReferenceException", "It crashes on line 2, at the !", "It prints So far, so good. and then 0", "Error CS8600: it won't compile"],
                0,
                "! checks nothing, so the null slips into shown. The crash only comes when .Length reaches through it."),
            new PredictQuestion(
                """
                int? runeBonus = 4;
                int bonus = runeBonus!;
                Console.WriteLine(bonus);
                """,
                "What happens?",
                ["Error CS0266: runeBonus! is still an int?", "It prints 4", "It prints 0", "It crashes with a NullReferenceException"],
                0,
                "! only changes what the compiler believes about null. It doesn't change the type, and an int? doesn't go into an int without a fallback or a cast."),
            new PredictQuestion(
                """
                bool ready = false;
                string? name = "Wren";
                Console.WriteLine(!ready);
                Console.WriteLine(name!);
                """,
                "What does this print?",
                ["True, then Wren", "False, then Wren", "True, then an empty line", "Error: ! can't be used on a string"],
                0,
                "!ready is logical not, so it flips false to true. name! is the null-forgiving operator, which does nothing at run time, so Wren prints as usual."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.13.7.e1",
                Tier = ExerciseTier.Core,
                Title = "No page in the bestiary",
                Prompt = """
                    `Look` trusts that every creature is in the bestiary, and the Ash drake isn't, so the program crashes with a **NullReferenceException**. Remove the `!`, keep the result in an `Entry?`, and check it: print `No page for the Ash drake yet.` when it's missing. It should print:

                    ```
                    Grey wolf: Beast, 30 health
                    No page for the Ash drake yet.
                    ```
                    """,
                StarterCode = """
                    Entry[] bestiary = [new Entry("Grey wolf", "Beast", 30), new Entry("Barrow wight", "Undead", 65)];

                    Look(bestiary, "Grey wolf");
                    Look(bestiary, "Ash drake");

                    static void Look(Entry[] bestiary, string name)
                    {
                        Entry entry = Find(bestiary, name)!;
                        Console.WriteLine($"{entry.Name}: {entry.Family}, {entry.Health} health");
                    }

                    static Entry? Find(Entry[] bestiary, string name)
                    {
                        foreach (var entry in bestiary)
                        {
                            if (entry.Name == name)
                            {
                                return entry;
                            }
                        }

                        return null;
                    }

                    record Entry(string Name, string Family, int Health);
                    """,
                ExpectedOutput = "Grey wolf: Beast, 30 health\nNo page for the Ash drake yet.",
                MustContain = ["is null"],
                MustNotContain = [")!"],
                Hint = "Entry? entry = Find(bestiary, name); then a guard clause: if it's null, print the message and return.",
                Solution = """
                    Entry[] bestiary = [new Entry("Grey wolf", "Beast", 30), new Entry("Barrow wight", "Undead", 65)];

                    Look(bestiary, "Grey wolf");
                    Look(bestiary, "Ash drake");

                    static void Look(Entry[] bestiary, string name)
                    {
                        Entry? entry = Find(bestiary, name);
                        if (entry is null)
                        {
                            Console.WriteLine($"No page for the {name} yet.");
                            return;
                        }

                        Console.WriteLine($"{entry.Name}: {entry.Family}, {entry.Health} health");
                    }

                    static Entry? Find(Entry[] bestiary, string name)
                    {
                        foreach (var entry in bestiary)
                        {
                            if (entry.Name == name)
                            {
                                return entry;
                            }
                        }

                        return null;
                    }

                    record Entry(string Name, string Family, int Health);
                    """,
            },
            new Exercise
            {
                Id = "2.13.7.e2",
                Tier = ExerciseTier.Core,
                Title = "The input runs out",
                Prompt = """
                    The innkeeper greets three guests, but only two names arrive. The third `ReadLine` returns null, and `ReadLine()!` lets it through, so `Trim` crashes with a **NullReferenceException**. Replace the `!` with `?? "traveller"`. With the input `Ayla` and ` Bram `, it should print:

                    ```
                    Welcome to the Ember Inn, Ayla.
                    Welcome to the Ember Inn, Bram.
                    Welcome to the Ember Inn, traveller.
                    ```
                    """,
                StarterCode = """
                    for (int i = 0; i < 3; i++)
                    {
                        string name = Console.ReadLine()!;
                        Console.WriteLine($"Welcome to the Ember Inn, {name.Trim()}.");
                    }
                    """,
                ExpectedOutput = "Welcome to the Ember Inn, Ayla.\nWelcome to the Ember Inn, Bram.\nWelcome to the Ember Inn, traveller.",
                Input = ["Ayla", " Bram "],
                MustContain = ["Console.ReadLine() ?? \"traveller\""],
                MustNotContain = ["ReadLine()!"],
                Hint = "?? gives the right side whenever the left side is null, and its result is a plain string.",
                Solution = """
                    for (int i = 0; i < 3; i++)
                    {
                        string name = Console.ReadLine() ?? "traveller";
                        Console.WriteLine($"Welcome to the Ember Inn, {name.Trim()}.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.13.7.e3",
                Tier = ExerciseTier.Core,
                Title = "Two lies in a constructor",
                Prompt = """
                    Both `!`s in the constructor are lies, and Tam's line prints with a gap: `Tam carries .`. A companion with no name is a bug, so check it with `ArgumentNullException.ThrowIfNull(name);` before storing it. A companion with no weapon is normal, so fall back to `bare fists` with `??`. It should print:

                    ```
                    Isolde carries Ash spear.
                    Tam carries bare fists.
                    ```
                    """,
                StarterCode = """
                    var isolde = new Companion("Isolde", "Ash spear");
                    var tam = new Companion("Tam", null);
                    Console.WriteLine(isolde.Describe());
                    Console.WriteLine(tam.Describe());

                    class Companion
                    {
                        public Companion(string? name, string? weapon)
                        {
                            Name = name!;
                            Weapon = weapon!;
                        }

                        public string Name { get; }

                        public string Weapon { get; }

                        public string Describe() => $"{Name} carries {Weapon}.";
                    }
                    """,
                ExpectedOutput = "Isolde carries Ash spear.\nTam carries bare fists.",
                MustContain = ["ArgumentNullException.ThrowIfNull(name);", "weapon ?? \"bare fists\""],
                MustNotContain = ["!;"],
                Hint = "After ThrowIfNull(name), the compiler knows name isn't null, so Name = name; needs no !.",
                Solution = """
                    var isolde = new Companion("Isolde", "Ash spear");
                    var tam = new Companion("Tam", null);
                    Console.WriteLine(isolde.Describe());
                    Console.WriteLine(tam.Describe());

                    class Companion
                    {
                        public Companion(string? name, string? weapon)
                        {
                            ArgumentNullException.ThrowIfNull(name);
                            Name = name;
                            Weapon = weapon ?? "bare fists";
                        }

                        public string Name { get; }

                        public string Weapon { get; }

                        public string Describe() => $"{Name} carries {Weapon}.";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.13.7.e4",
                Tier = ExerciseTier.Core,
                Title = "Not a cast",
                Prompt = "`int value = bonus!;` is error **CS0266**: Cannot implicitly convert type 'int?' to 'int'. An explicit conversion exists (are you missing a cast?). `!` only quiets warnings about null; it can't turn an `int?` into an `int`. A missing bonus counts as 0, so fix the line with `??`. It should print `Total bonus: 8`.",
                StarterCode = """
                    int?[] bonuses = [3, null, 5];
                    int total = 0;
                    foreach (int? bonus in bonuses)
                    {
                        int value = bonus!;
                        total += value;
                    }

                    Console.WriteLine($"Total bonus: {total}");
                    """,
                ExpectedOutput = "Total bonus: 8",
                MustContain = ["bonus ?? 0"],
                MustNotContain = ["bonus!", "(int)"],
                Hint = "int? ?? int gives a plain int, so bonus ?? 0 fits straight into int value.",
                Solution = """
                    int?[] bonuses = [3, null, 5];
                    int total = 0;
                    foreach (int? bonus in bonuses)
                    {
                        int value = bonus ?? 0;
                        total += value;
                    }

                    Console.WriteLine($"Total bonus: {total}");
                    """,
            },
            new Exercise
            {
                Id = "2.13.7.e5",
                Tier = ExerciseTier.Stretch,
                Title = "A quest with no title",
                Prompt = """
                    `= null!` let the quest be made without a title, and the program crashes with a **NullReferenceException** when it shouts the title. Delete both `= null!`s and mark both properties `required` (lesson 2.2.7). The compiler then refuses the `new` until you give the quest its title, with **CS9035**. Its title is `Smoke over the mill`. It should print:

                    ```
                    Z01-Q003: SMOKE OVER THE MILL
                    ```
                    """,
                StarterCode = """
                    var quest = new Quest { Id = "Z01-Q003" };
                    Console.WriteLine($"{quest.Id}: {quest.Title.ToUpperInvariant()}");

                    class Quest
                    {
                        public string Id { get; init; } = null!;

                        public string Title { get; init; } = null!;
                    }
                    """,
                ExpectedOutput = "Z01-Q003: SMOKE OVER THE MILL",
                MustContain = ["public required string Id", "public required string Title"],
                MustNotContain = ["null!"],
                Hint = "public required string Title { get; init; } with no starting value. Then add Title = \"Smoke over the mill\" to the object initializer.",
                Solution = """
                    var quest = new Quest { Id = "Z01-Q003", Title = "Smoke over the mill" };
                    Console.WriteLine($"{quest.Id}: {quest.Title.ToUpperInvariant()}");

                    class Quest
                    {
                        public required string Id { get; init; }

                        public required string Title { get; init; }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.13.7.e6",
                Tier = ExerciseTier.Stretch,
                Title = "The helper was wrong",
                Prompt = """
                    `IsArmed` was meant to check the weapon but checks the name, so the `!` it vouches for is a lie, and Bram crashes the program with a **NullReferenceException**. Don't trust a helper the compiler can't see into. Delete `IsArmed`, and let a pattern check and unwrap the weapon in one go: `if (hero.Weapon is Weapon weapon)`. It should print:

                    ```
                    Ayla attacks with the Ashwood staff for 14.
                    Bram fights bare-handed.
                    ```
                    """,
                StarterCode = """
                    Hero[] party = [new Hero("Ayla", new Weapon("Ashwood staff", 14)), new Hero("Bram", null)];

                    foreach (var hero in party)
                    {
                        if (IsArmed(hero))
                        {
                            Console.WriteLine($"{hero.Name} attacks with the {hero.Weapon!.Name} for {hero.Weapon.Damage}.");
                        }
                        else
                        {
                            Console.WriteLine($"{hero.Name} fights bare-handed.");
                        }
                    }

                    static bool IsArmed(Hero hero) => hero.Name is not null;

                    record Weapon(string Name, int Damage);

                    record Hero(string Name, Weapon? Weapon);
                    """,
                ExpectedOutput = "Ayla attacks with the Ashwood staff for 14.\nBram fights bare-handed.",
                MustContain = ["hero.Weapon is Weapon weapon"],
                MustNotContain = ["!.", "IsArmed"],
                Hint = "A type pattern (lesson 2.7.4) is true only when the value isn't null, and it gives you a non-null variable, weapon, to use inside the if.",
                Solution = """
                    Hero[] party = [new Hero("Ayla", new Weapon("Ashwood staff", 14)), new Hero("Bram", null)];

                    foreach (var hero in party)
                    {
                        if (hero.Weapon is Weapon weapon)
                        {
                            Console.WriteLine($"{hero.Name} attacks with the {weapon.Name} for {weapon.Damage}.");
                        }
                        else
                        {
                            Console.WriteLine($"{hero.Name} fights bare-handed.");
                        }
                    }

                    record Weapon(string Name, int Damage);

                    record Hero(string Name, Weapon? Weapon);
                    """,
            },
            new Exercise
            {
                Id = "2.13.7.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Make it true",
                Prompt = """
                    `TitleFor` promises a `string`, but `return title!;` lets a null out below level 10, and the crash happens in the caller. Don't silence it, make the promise true: start `title` as `Recruit`, so it's a plain `string` that's never null, and return it without `!`. It should print:

                    ```
                    Level 5: RECRUIT
                    Level 15: VETERAN
                    Level 25: CHAMPION
                    ```
                    """,
                StarterCode = """
                    for (int level = 5; level <= 25; level += 10)
                    {
                        Console.WriteLine($"Level {level}: {TitleFor(level).ToUpperInvariant()}");
                    }

                    static string TitleFor(int level)
                    {
                        string? title = null;
                        if (level >= 20)
                        {
                            title = "Champion";
                        }
                        else if (level >= 10)
                        {
                            title = "Veteran";
                        }

                        return title!;
                    }
                    """,
                ExpectedOutput = "Level 5: RECRUIT\nLevel 15: VETERAN\nLevel 25: CHAMPION",
                MustContain = ["string title = \"Recruit\";"],
                MustNotContain = ["title!", "string?"],
                Hint = "With a starting value, every path through the method leaves title holding a real string, so it can be a plain string.",
                Solution = """
                    for (int level = 5; level <= 25; level += 10)
                    {
                        Console.WriteLine($"Level {level}: {TitleFor(level).ToUpperInvariant()}");
                    }

                    static string TitleFor(int level)
                    {
                        string title = "Recruit";
                        if (level >= 20)
                        {
                            title = "Champion";
                        }
                        else if (level >= 10)
                        {
                            title = "Veteran";
                        }

                        return title;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.13.7.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Audit the bangs",
                Prompt = """
                    The inn's room book has three `!`s, and all three are lies. With the input `Ayla` and ` Bram `, the third `ReadLine` returns null, room 3 stays empty, and nobody called Wren has a room. Remove every `!` and handle each null honestly:

                    - A missing answer leaves the room empty (`?.` is enough).
                    - An empty room prints as `EMPTY`.
                    - `Where` prints `Wren has no room.` when `RoomOf` finds nothing.

                    It should print:

                    ```
                    Room 1: AYLA
                    Room 2: BRAM
                    Room 3: EMPTY
                    Bram sleeps in room 2.
                    Wren has no room.
                    ```
                    """,
                StarterCode = """
                    string?[] rooms = new string?[3];
                    for (int i = 0; i < rooms.Length; i++)
                    {
                        string typed = Console.ReadLine()!;
                        rooms[i] = typed.Trim();
                    }

                    for (int i = 0; i < rooms.Length; i++)
                    {
                        string guest = rooms[i]!;
                        Console.WriteLine($"Room {i + 1}: {guest.ToUpperInvariant()}");
                    }

                    Console.WriteLine(Where(rooms, "Bram"));
                    Console.WriteLine(Where(rooms, "Wren"));

                    static string Where(string?[] rooms, string name)
                    {
                        int room = RoomOf(rooms, name)!.Value;
                        return $"{name} sleeps in room {room}.";
                    }

                    static int? RoomOf(string?[] rooms, string name)
                    {
                        for (int i = 0; i < rooms.Length; i++)
                        {
                            if (rooms[i] == name)
                            {
                                return i + 1;
                            }
                        }

                        return null;
                    }
                    """,
                ExpectedOutput = "Room 1: AYLA\nRoom 2: BRAM\nRoom 3: EMPTY\nBram sleeps in room 2.\nWren has no room.",
                Input = ["Ayla", " Bram "],
                MustNotContain = ["!.", ")!", "]!"],
                Hint = "Console.ReadLine()?.Trim() is null when the input has run out. rooms[i]?.ToUpperInvariant() ?? \"EMPTY\" handles an empty room. In Where, keep RoomOf's answer in an int? and check it with is null before you use it.",
                Solution = """
                    string?[] rooms = new string?[3];
                    for (int i = 0; i < rooms.Length; i++)
                    {
                        rooms[i] = Console.ReadLine()?.Trim();
                    }

                    for (int i = 0; i < rooms.Length; i++)
                    {
                        Console.WriteLine($"Room {i + 1}: {rooms[i]?.ToUpperInvariant() ?? "EMPTY"}");
                    }

                    Console.WriteLine(Where(rooms, "Bram"));
                    Console.WriteLine(Where(rooms, "Wren"));

                    static string Where(string?[] rooms, string name)
                    {
                        int? room = RoomOf(rooms, name);
                        return room is null ? $"{name} has no room." : $"{name} sleeps in room {room}.";
                    }

                    static int? RoomOf(string?[] rooms, string name)
                    {
                        for (int i = 0; i < rooms.Length; i++)
                        {
                            if (rooms[i] == name)
                            {
                                return i + 1;
                            }
                        }

                        return null;
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.13.7.d1",
                Prompt = "This should print `The Grey wolf lets out a low growl.`. It crashes with a **NullReferenceException** in `Howl`, and there's no nullable warning anywhere: `= null!` switched it off.",
                BrokenCode = """
                    var wolf = new Foe("Grey wolf", "A low growl");
                    wolf.Howl();

                    class Foe(string name, string cry)
                    {
                        public string Name { get; } = name;

                        public string Cry { get; } = null!;

                        public void Howl() => Console.WriteLine($"The {Name} lets out {Cry.ToLowerInvariant()}.");
                    }
                    """,
                ExpectedOutput = "The Grey wolf lets out a low growl.",
                Hint = "The constructor is handed a cry. Where does it go? Look at what Cry starts as.",
                Solution = """
                    var wolf = new Foe("Grey wolf", "A low growl");
                    wolf.Howl();

                    class Foe(string name, string cry)
                    {
                        public string Name { get; } = name;

                        public string Cry { get; } = cry;

                        public void Howl() => Console.WriteLine($"The {Name} lets out {Cry.ToLowerInvariant()}.");
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.13.7.d2",
                Prompt = "This should print `Wolves at the mill, from Miller Hobb` and then `Bounty: marsh adders, from the notice board`. It crashes with a **NullReferenceException** on the second quest. A bounty pinned to the board has no giver, so `Giver` is an `Npc?` for a reason: the `!` hid the warning that would have told you.",
                BrokenCode = """
                    Quest[] board =
                    [
                        new Quest("Wolves at the mill", new Npc("Miller Hobb")),
                        new Quest("Bounty: marsh adders", null),
                    ];

                    foreach (var quest in board)
                    {
                        Console.WriteLine($"{quest.Title}, from {quest.Giver!.Name}");
                    }

                    record Npc(string Name);

                    record Quest(string Title, Npc? Giver);
                    """,
                ExpectedOutput = "Wolves at the mill, from Miller Hobb\nBounty: marsh adders, from the notice board",
                Hint = "Having no giver is normal here. Which two operators turn a missing giver's name into a fallback?",
                Solution = """
                    Quest[] board =
                    [
                        new Quest("Wolves at the mill", new Npc("Miller Hobb")),
                        new Quest("Bounty: marsh adders", null),
                    ];

                    foreach (var quest in board)
                    {
                        Console.WriteLine($"{quest.Title}, from {quest.Giver?.Name ?? "the notice board"}");
                    }

                    record Npc(string Name);

                    record Quest(string Title, Npc? Giver);
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does the `!` in `title!` do when the program runs?",
                null,
                ["Nothing: it only changes what the compiler believes about null", "Throws an exception if title is null", "Turns a null title into an empty string", "Flips true to false"],
                0,
                "The null-forgiving operator compiles to nothing. It only switches off the warning for that expression."),
            new QuizQuestion(
                "`string name = maybe!;` and `maybe` is null. Where does the program crash?",
                null,
                ["Later, at the first line that reaches through name", "On this line, at the !", "Nowhere: the ! makes it safe", "It doesn't compile: CS8600"],
                0,
                "! lets the null into name without a check, so the NullReferenceException comes wherever name is first used, often far away."),
            new QuizQuestion(
                "Which of these is an honest use of `!`?",
                null,
                ["A test that passes null! on purpose to prove a constructor refuses it", "Console.ReadLine()! in a loop that reads until input runs out", "Find(pack, name)! when the item might not be in the pack", "= null! on a property that nothing ever sets"],
                0,
                "In a test, the null is the point. The others are promises that can be false, which ends in a NullReferenceException."),
            new QuizQuestion(
                "Heroes may have no title, and `hero.Title.Length` gets warning CS8602. What's the best fix?",
                null,
                ["Handle it: hero.Title?.Length ?? 0, or check for null first", "hero.Title!.Length", "Change Title from string? to string and leave it unset", "Put #nullable disable at the top of the file"],
                0,
                "Having no title is a real state, so the code should deal with it. The other three just hide the warning, and the crash is still there."),
            new QuizQuestion(
                "`int? bonus = 3;` What happens with `int b = bonus!;`?",
                null,
                ["Error CS0266: bonus! is still an int?", "b is 3", "b is 0", "It compiles, but crashes when it runs"],
                0,
                "! doesn't change types. Use bonus ?? 0, or bonus.Value after a check."),
        ],
        RecapCards =
        [
            new RecapCard("2.13.7.c1", "What does ! after an expression do?", "It tells the compiler the value isn't null, so the warning goes away. It checks nothing and does nothing when the program runs."),
            new RecapCard("2.13.7.c2", "Why is a wrong ! worse than the warning it silenced?", "The null still gets through, and the crash happens later, wherever the value is used, far from the real mistake."),
            new RecapCard("2.13.7.c3", "What should you try before reaching for !?", "Make the value really not null, check it, give a fallback with ??, or fail fast with ?? throw or ArgumentNullException.ThrowIfNull."),
            new RecapCard("2.13.7.c4", "When is ! honest?", "When you truly know more than the compiler: a check it can't see, a value a framework fills in later, or null passed on purpose in a test."),
        ],
    };

    private static LessonContent NullableAttributes() => new()
    {
        LessonId = "2.13.8",
        Concept = """
            When you call a method, flow analysis only sees its signature: the parameter types and the return type, with their `?`s. It never looks inside. Often that's enough, but some methods make promises a `?` can't express:

            - `TryFind(den, name, out Foe? foe)` returns `true` with a real foe, or `false` with null. One `?` can't say "null only when it returns false".
            - `IsArmed(hero)` checks the hero's weapon, but the caller can't see that, which is why lesson 2.13.7 needed a `!`.

            **Nullable attributes** fill the gap. They're labels from the namespace `System.Diagnostics.CodeAnalysis` that describe a method's null promises in more detail. You met attributes in lessons 1.16.4 and 2.3.8. These ones are read only by the nullable analysis, and they change nothing when the program runs.

            Think of a dungeon map with notes in the margin: "This door is locked unless the lever is pulled." The door's symbol alone can't say that. The note can, and anyone reading the map plans better.

            **Try methods: `[NotNullWhen(true)]`.** On an `out` parameter, it means "when I return `true`, this isn't null":

            ```
            static bool TryFind(Foe[] den, string name, [NotNullWhen(true)] out Foe? foe)
            ```

            Callers then need no check and no `!`: inside `if (TryFind(den, "Grey wolf", out Foe? foe))`, `foe.Name` gets no warning. .NET uses the same attribute on `string.IsNullOrEmpty([NotNullWhen(false)] string? value)`. That's why, after `if (string.IsNullOrWhiteSpace(typed)) return;`, you could call `typed.Trim()` with no warning in lesson 2.13.5.

            **A check in a property: `[MemberNotNullWhen]`.**

            ```
            [MemberNotNullWhen(true, nameof(Weapon))]
            public bool IsArmed => Weapon is not null;
            ```

            When `IsArmed` is true, `Weapon` isn't null, so `if (hero.IsArmed) Console.WriteLine(hero.Weapon.Name);` needs no `!`.

            **Set-up helpers: `[MemberNotNull]`.** A constructor that calls a helper to set a field still gets **CS8618**, because the compiler doesn't look inside the helper. `[MemberNotNull(nameof(_story))]` on the helper says "after this runs, `_story` is set".

            **Methods that never come back: `[DoesNotReturn]`.** Mark a method that always throws, such as `Fail(string message)`. After `if (save is null) Guard.Fail("No save.");`, the compiler knows that path ended, so `save` isn't null below it.

            **Three more you'll meet:**

            - `[NotNull]` on a parameter: "if this method returns, the argument wasn't null". `ArgumentNullException.ThrowIfNull` uses it (lesson 2.13.7).
            - `[return: NotNullIfNotNull(nameof(text))]`: a real string in means a real string out. The `return:` puts the attribute on the return value instead of the method.
            - `[AllowNull]` on a property: it can be *set* to null, but never *reads* as null, because the setter swaps null for something else. `[DisallowNull]` is the reverse.

            There's also `[MaybeNull]` and `[MaybeNullWhen(false)]`, mostly for generic code (unit 2.14).

            **They're promises, so keep them.** The compiler checks the method's own body against its attributes. Return `true` from `TryFind` while `foe` might still be null, and you get **CS8762**. But nothing is checked while the program runs, so a wrong attribute lets null through just like a wrong `!`.

            **Errors to know:**

            - **CS0246**: the attribute's name can't be found, because `using System.Diagnostics.CodeAnalysis;` is missing.
            - **CS8762**: Parameter 'foe' must have a non-null value when exiting with 'true'.
            - **CS8774**: Member '_story' must have a non-null value when exiting. A `[MemberNotNull]` helper forgot to set its field.
            """,
        UnderTheHood = """
            **Stored, not run.** Like `[Flags]`, these attributes are written into the compiled program's metadata alongside the method. The runtime never looks at them. The compiler reads them whenever it analyses a call, whether the method is yours or one of .NET's, which is how it knows what `string.IsNullOrEmpty` promises.

            **Two directions.** At the call, the compiler uses an attribute to update null-state: after `TryFind` returns true, `foe` becomes not-null. Inside the method, it uses the same attribute as a rule to check: every `return true;` must leave `foe` not-null, which is where CS8762 comes from.

            **Conditional states.** For a method that returns `bool`, the analysis keeps two null-states for each affected variable, one for when the result is true and one for when it's false, and picks the right one at each branch. That's why `if (!TryFind(den, name, out Foe? foe)) { return; }` works too: the `!` swaps the two states, and below the `if` only the "found" state is left.

            **nameof in attributes.** An attribute's arguments must be constants, and `nameof(Weapon)` is the constant string `"Weapon"`. Writing `nameof` rather than the string means that renaming the property with your editor renames it here as well. Since C# 11, `nameof` can also name the method's own parameters in an attribute on that method, which `[return: NotNullIfNotNull(nameof(text))]` relies on.

            **Found by name.** The compiler recognises these attributes by their full name, `System.Diagnostics.CodeAnalysis.NotNullWhenAttribute` and so on. Most of them arrived with .NET Core 3.0, and `[MemberNotNull]` and `[MemberNotNullWhen]` with .NET 5. Libraries for older platforms sometimes declare their own copies with the same names, which the compiler treats the same way.

            **How far the analysis goes.** These attributes describe a method from the outside, so the caller's analysis stays quick: it never has to read the method's body. That's also why helpers need them. Without the attribute, there's no way for the caller to know what happened inside.
            """,
        Examples =
        [
            new WorkedExample(
                "A Try method the compiler understands",
                """
                using System.Diagnostics.CodeAnalysis;

                Foe[] den = [new Foe("Grey wolf", 30), new Foe("Cave bear", 90)];
                string[] tracks = ["Cave bear", "Marsh troll"];

                foreach (string track in tracks)
                {
                    if (TryFind(den, track, out Foe? foe))
                    {
                        Console.WriteLine($"The tracks lead to a {foe.Name} ({foe.Health} health).");
                    }
                    else
                    {
                        Console.WriteLine($"No {track} lives here.");
                    }
                }

                static bool TryFind(Foe[] den, string name, [NotNullWhen(true)] out Foe? foe)
                {
                    foreach (var candidate in den)
                    {
                        if (candidate.Name == name)
                        {
                            foe = candidate;
                            return true;
                        }
                    }

                    foe = null;
                    return false;
                }

                record Foe(string Name, int Health);
                """,
                """
                It prints:

                ```
                The tracks lead to a Cave bear (90 health).
                No Marsh troll lives here.
                ```

                - `using System.Diagnostics.CodeAnalysis;` brings in the attributes. It isn't one of the implicit usings, so you add it yourself.
                - `foe` is a `Foe?`, because a failed search leaves it null.
                - `[NotNullWhen(true)]` adds the rest of the story: whenever `TryFind` returns `true`, `foe` holds a real foe. So inside the `if`, `foe.Name` gets no warning, and no `!` is needed.

                Delete `[NotNullWhen(true)]` and look at `foe.Name`: warning CS8602 appears. Run it anyway, and the output is exactly the same. The attribute only changes what the compiler knows.
                """),
            new WorkedExample(
                "A property that vouches for another",
                """
                using System.Diagnostics.CodeAnalysis;

                Hero[] party =
                [
                    new Hero("Ayla") { Weapon = new Weapon("Ashwood staff", 14) },
                    new Hero("Bram"),
                ];

                foreach (var hero in party)
                {
                    if (hero.IsArmed)
                    {
                        Console.WriteLine($"{hero.Name} strikes with the {hero.Weapon.Name} for {hero.Weapon.Damage}.");
                    }
                    else
                    {
                        Console.WriteLine($"{hero.Name} fights bare-handed.");
                    }
                }

                record Weapon(string Name, int Damage);

                class Hero(string name)
                {
                    public string Name { get; } = name;

                    public Weapon? Weapon { get; init; }

                    [MemberNotNullWhen(true, nameof(Weapon))]
                    public bool IsArmed => Weapon is not null;
                }
                """,
                """
                It prints:

                ```
                Ayla strikes with the Ashwood staff for 14.
                Bram fights bare-handed.
                ```

                - `IsArmed` checks `Weapon`, and the attribute tells the compiler so: when `IsArmed` is true, `Weapon` isn't null.
                - Inside `if (hero.IsArmed)`, `hero.Weapon.Name` and `hero.Weapon.Damage` need no `!`. Compare lesson 2.13.7, where a plain `IsArmed` method needed one.
                - `nameof(Weapon)` is the text `"Weapon"`, checked by the compiler, so a typo or a rename can't leave the attribute pointing at nothing.

                Change the property to `public bool IsArmed => Name.Length > 0;` and run it. Bram has a name, so `IsArmed` is true for him, and `hero.Weapon.Name` crashes with a NullReferenceException. A wrong attribute is a lie, just like a wrong `!`.
                """),
            new WorkedExample(
                "A set-up helper, and a method that never returns",
                """
                using System.Diagnostics.CodeAnalysis;

                var slot = new SaveSlot("Ayla, level 7, at the Emberfall gate");
                Console.WriteLine(Describe(slot));
                slot.Clear();
                Console.WriteLine(Describe(slot));

                static string Describe(SaveSlot? slot)
                {
                    if (slot is null)
                    {
                        Guard.Fail("There's no save slot.");
                    }

                    return $"Slot holds: {slot.Summary}";
                }

                static class Guard
                {
                    [DoesNotReturn]
                    public static void Fail(string message) => throw new InvalidOperationException(message);
                }

                class SaveSlot
                {
                    private string _summary;

                    public SaveSlot(string summary) => Write(summary);

                    public string Summary => _summary;

                    public void Clear() => Write("(empty)");

                    [MemberNotNull(nameof(_summary))]
                    private void Write(string summary) => _summary = summary;
                }
                """,
                """
                It prints:

                ```
                Slot holds: Ayla, level 7, at the Emberfall gate
                Slot holds: (empty)
                ```

                - `SaveSlot`'s constructor never sets `_summary` itself: it calls `Write`. `[MemberNotNull(nameof(_summary))]` tells the compiler that `Write` always sets it, so there's no CS8618 on the constructor.
                - `Guard.Fail` always throws, and `[DoesNotReturn]` says so. After `if (slot is null) Guard.Fail(...);`, the compiler knows the null path has ended, so `slot.Summary` gets no warning.
                - Neither attribute does anything at run time. The program behaves the same without them; it just gets warnings.

                Delete `[DoesNotReturn]` and look at `slot.Summary`: warning CS8602, because as far as the compiler knows, `Fail` might come back.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Foe[] den = [new Foe("Grey wolf")];
                if (TryFind(den, "Grey wolf", out Foe? foe))
                {
                    Console.WriteLine(foe.Name);
                }

                static bool TryFind(Foe[] den, string name, out Foe? foe)
                {
                    foe = den[0].Name == name ? den[0] : null;
                    return foe is not null;
                }

                record Foe(string Name);
                """,
                "There's no nullable attribute here. What happens?",
                ["Warning CS8602 on foe.Name, but it runs and prints Grey wolf", "It doesn't compile: CS8602 is an error", "It prints Grey wolf with no warning", "It crashes with a NullReferenceException"],
                0,
                "Without [NotNullWhen(true)], the caller can't tell that true means found, so foe is still maybe-null there. The warning doesn't stop it running, and here the foe really is there."),
            new PredictQuestion(
                """
                using System.Diagnostics.CodeAnalysis;

                string? typed = "   ";
                if (IsBlank(typed))
                {
                    Console.WriteLine("Blank");
                }
                else
                {
                    Console.WriteLine(typed.Trim().Length);
                }

                static bool IsBlank([NotNullWhen(false)] string? text) => string.IsNullOrWhiteSpace(text);
                """,
                "What does this print?",
                ["Blank", "0", "3", "Error CS8602 on typed.Trim()"],
                0,
                "Three spaces count as blank, so IsBlank returns true. The attribute only says that when it returns false, text isn't null, which is why the else branch has no warning."),
            new PredictQuestion(
                """
                using System.Diagnostics.CodeAnalysis;

                Foe[] den = [new Foe("Cave bear")];
                if (!TryFind(den, "Ash drake", out Foe? foe))
                {
                    Console.WriteLine("Not here.");
                    return;
                }

                Console.WriteLine(foe.Name);

                static bool TryFind(Foe[] den, string name, [NotNullWhen(true)] out Foe? foe)
                {
                    foe = den[0].Name == name ? den[0] : null;
                    return foe is not null;
                }

                record Foe(string Name);
                """,
                "Does `foe.Name` on the last line get a warning, and what does the program print?",
                ["No warning, and it prints Not here.", "Warning CS8602, and it prints Not here.", "No warning, and it crashes with a NullReferenceException", "Error CS0165: foe is unassigned"],
                0,
                "The last line is only reached when TryFind returned true, so the attribute makes foe not-null there. For the Ash drake, TryFind returns false, so the program prints Not here. and stops."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.13.8.e1",
                Tier = ExerciseTier.Core,
                Title = "Try the quest board",
                Prompt = """
                    Write `TryFind`: set `quest` to the quest with the given id and return `true`, or set it to `null` and return `false`. Mark the out parameter `[NotNullWhen(true)]`, so the caller can use `quest.Title` with no warning. It should print:

                    ```
                    Z04-Q012: The drowned bell
                    Z04-Q099 isn't on the board.
                    ```
                    """,
                StarterCode = """
                    using System.Diagnostics.CodeAnalysis;

                    Quest[] board = [new Quest("Z04-Q011", "Wolves at the mill"), new Quest("Z04-Q012", "The drowned bell")];
                    string[] wanted = ["Z04-Q012", "Z04-Q099"];

                    foreach (string id in wanted)
                    {
                        if (TryFind(board, id, out Quest? quest))
                        {
                            Console.WriteLine($"{quest.Id}: {quest.Title}");
                        }
                        else
                        {
                            Console.WriteLine($"{id} isn't on the board.");
                        }
                    }

                    static bool TryFind(Quest[] board, string id, out Quest? quest)
                    {
                        quest = null;
                        return false;
                    }

                    record Quest(string Id, string Title);
                    """,
                ExpectedOutput = "Z04-Q012: The drowned bell\nZ04-Q099 isn't on the board.",
                MustContain = ["[NotNullWhen(true)] out Quest? quest"],
                Hint = "Loop over the board. On a match, set quest and return true. After the loop, set quest to null and return false. Every path must set an out parameter.",
                Solution = """
                    using System.Diagnostics.CodeAnalysis;

                    Quest[] board = [new Quest("Z04-Q011", "Wolves at the mill"), new Quest("Z04-Q012", "The drowned bell")];
                    string[] wanted = ["Z04-Q012", "Z04-Q099"];

                    foreach (string id in wanted)
                    {
                        if (TryFind(board, id, out Quest? quest))
                        {
                            Console.WriteLine($"{quest.Id}: {quest.Title}");
                        }
                        else
                        {
                            Console.WriteLine($"{id} isn't on the board.");
                        }
                    }

                    static bool TryFind(Quest[] board, string id, [NotNullWhen(true)] out Quest? quest)
                    {
                        foreach (var candidate in board)
                        {
                            if (candidate.Id == id)
                            {
                                quest = candidate;
                                return true;
                            }
                        }

                        quest = null;
                        return false;
                    }

                    record Quest(string Id, string Title);
                    """,
            },
            new Exercise
            {
                Id = "2.13.8.e2",
                Tier = ExerciseTier.Core,
                Title = "Armed, says who?",
                Prompt = """
                    `IsArmed` always says `false`, and the loop needs a `!` to read the weapon. Make `IsArmed` true when the hero has a weapon, mark it `[MemberNotNullWhen(true, nameof(Weapon))]`, and delete the `!`. It should print:

                    ```
                    Isolde strikes with the Ash spear for 12.
                    Tam fights bare-handed.
                    ```
                    """,
                StarterCode = """
                    using System.Diagnostics.CodeAnalysis;

                    Hero[] party =
                    [
                        new Hero("Isolde") { Weapon = new Weapon("Ash spear", 12) },
                        new Hero("Tam"),
                    ];

                    foreach (var hero in party)
                    {
                        if (hero.IsArmed)
                        {
                            Console.WriteLine($"{hero.Name} strikes with the {hero.Weapon!.Name} for {hero.Weapon.Damage}.");
                        }
                        else
                        {
                            Console.WriteLine($"{hero.Name} fights bare-handed.");
                        }
                    }

                    record Weapon(string Name, int Damage);

                    class Hero(string name)
                    {
                        public string Name { get; } = name;

                        public Weapon? Weapon { get; init; }

                        public bool IsArmed => false;
                    }
                    """,
                ExpectedOutput = "Isolde strikes with the Ash spear for 12.\nTam fights bare-handed.",
                MustContain = ["[MemberNotNullWhen(true, nameof(Weapon))]", "Weapon is not null"],
                MustNotContain = ["!."],
                Hint = "The attribute goes on the line above the property. The property itself is Weapon is not null.",
                Solution = """
                    using System.Diagnostics.CodeAnalysis;

                    Hero[] party =
                    [
                        new Hero("Isolde") { Weapon = new Weapon("Ash spear", 12) },
                        new Hero("Tam"),
                    ];

                    foreach (var hero in party)
                    {
                        if (hero.IsArmed)
                        {
                            Console.WriteLine($"{hero.Name} strikes with the {hero.Weapon.Name} for {hero.Weapon.Damage}.");
                        }
                        else
                        {
                            Console.WriteLine($"{hero.Name} fights bare-handed.");
                        }
                    }

                    record Weapon(string Name, int Damage);

                    class Hero(string name)
                    {
                        public string Name { get; } = name;

                        public Weapon? Weapon { get; init; }

                        [MemberNotNullWhen(true, nameof(Weapon))]
                        public bool IsArmed => Weapon is not null;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.13.8.e3",
                Tier = ExerciseTier.Core,
                Title = "Blank means blank",
                Prompt = """
                    At the stable, no name means `Old Faithful`. `IsBlank` only catches null, so a name made of spaces slips through, and the caller needs a `!`. Make `IsBlank` use `string.IsNullOrWhiteSpace`, mark its parameter `[NotNullWhen(false)]`, and delete the `!`. With the input `Ember`, then a line of spaces, then nothing more, it should print:

                    ```
                    Your horse: Ember
                    Your horse: Old Faithful
                    Your horse: Old Faithful
                    ```
                    """,
                StarterCode = """
                    using System.Diagnostics.CodeAnalysis;

                    for (int i = 0; i < 3; i++)
                    {
                        string? typed = Console.ReadLine();
                        string horse = IsBlank(typed) ? "Old Faithful" : typed!.Trim();
                        Console.WriteLine($"Your horse: {horse}");
                    }

                    static bool IsBlank(string? text) => text is null;
                    """,
                ExpectedOutput = "Your horse: Ember\nYour horse: Old Faithful\nYour horse: Old Faithful",
                Input = ["Ember", "   "],
                MustContain = ["[NotNullWhen(false)] string? text", "string.IsNullOrWhiteSpace(text)"],
                MustNotContain = ["typed!"],
                Hint = "When IsBlank returns false, the text is a real string. That's exactly what [NotNullWhen(false)] says.",
                Solution = """
                    using System.Diagnostics.CodeAnalysis;

                    for (int i = 0; i < 3; i++)
                    {
                        string? typed = Console.ReadLine();
                        string horse = IsBlank(typed) ? "Old Faithful" : typed.Trim();
                        Console.WriteLine($"Your horse: {horse}");
                    }

                    static bool IsBlank([NotNullWhen(false)] string? text) => string.IsNullOrWhiteSpace(text);
                    """,
            },
            new Exercise
            {
                Id = "2.13.8.e4",
                Tier = ExerciseTier.Core,
                Title = "Rekindle the fire",
                Prompt = """
                    The constructor calls `Rekindle`, but `Rekindle` forgets the story, so the first line prints a gap (and the constructor gets **CS8618**). Mark `Rekindle` with `[MemberNotNull(nameof(_story))]`. The compiler now checks its body and warns **CS8774** until it sets `_story` too: make it `Flames leap up.`. It should print:

                    ```
                    Flames leap up. (3 logs)
                    The embers settle. (2 logs)
                    Flames leap up. (3 logs)
                    ```
                    """,
                StarterCode = """
                    using System.Diagnostics.CodeAnalysis;

                    var fire = new Campfire();
                    Console.WriteLine(fire.Describe());
                    fire.Burn();
                    Console.WriteLine(fire.Describe());
                    fire.Rekindle();
                    Console.WriteLine(fire.Describe());

                    class Campfire
                    {
                        private string _story;
                        private int _logs;

                        public Campfire() => Rekindle();

                        public void Burn()
                        {
                            _logs--;
                            _story = "The embers settle.";
                        }

                        public void Rekindle()
                        {
                            _logs = 3;
                        }

                        public string Describe() => $"{_story} ({_logs} logs)";
                    }
                    """,
                ExpectedOutput = "Flames leap up. (3 logs)\nThe embers settle. (2 logs)\nFlames leap up. (3 logs)",
                MustContain = ["[MemberNotNull(nameof(_story))]"],
                Hint = "The attribute goes on the line above public void Rekindle(). Inside it, set _story as well as _logs.",
                Solution = """
                    using System.Diagnostics.CodeAnalysis;

                    var fire = new Campfire();
                    Console.WriteLine(fire.Describe());
                    fire.Burn();
                    Console.WriteLine(fire.Describe());
                    fire.Rekindle();
                    Console.WriteLine(fire.Describe());

                    class Campfire
                    {
                        private string _story;
                        private int _logs;

                        public Campfire() => Rekindle();

                        public void Burn()
                        {
                            _logs--;
                            _story = "The embers settle.";
                        }

                        [MemberNotNull(nameof(_story))]
                        public void Rekindle()
                        {
                            _logs = 3;
                            _story = "Flames leap up.";
                        }

                        public string Describe() => $"{_story} ({_logs} logs)";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.13.8.e5",
                Tier = ExerciseTier.Stretch,
                Title = "The road that ends",
                Prompt = """
                    `Guard.Fail` always throws, but the compiler doesn't know that, so `Enter` needs a `!` after the null check. Mark `Fail` with `[DoesNotReturn]`, and delete the `!`. It should print `Entering the Ashwood (levels 1-9).`.
                    """,
                StarterCode = """
                    using System.Diagnostics.CodeAnalysis;

                    Zone? next = new Zone("the Ashwood", 1, 9);
                    Enter(next);

                    static void Enter(Zone? zone)
                    {
                        if (zone is null)
                        {
                            Guard.Fail("There's no road that way.");
                        }

                        Console.WriteLine($"Entering {zone!.Name} (levels {zone.MinLevel}-{zone.MaxLevel}).");
                    }

                    static class Guard
                    {
                        public static void Fail(string message) => throw new InvalidOperationException(message);
                    }

                    record Zone(string Name, int MinLevel, int MaxLevel);
                    """,
                ExpectedOutput = "Entering the Ashwood (levels 1-9).",
                MustContain = ["[DoesNotReturn]"],
                MustNotContain = ["!."],
                Hint = "[DoesNotReturn] goes on the line above Fail. Once the compiler knows the null path ends there, zone is not-null on the line below the if.",
                Solution = """
                    using System.Diagnostics.CodeAnalysis;

                    Zone? next = new Zone("the Ashwood", 1, 9);
                    Enter(next);

                    static void Enter(Zone? zone)
                    {
                        if (zone is null)
                        {
                            Guard.Fail("There's no road that way.");
                        }

                        Console.WriteLine($"Entering {zone.Name} (levels {zone.MinLevel}-{zone.MaxLevel}).");
                    }

                    static class Guard
                    {
                        [DoesNotReturn]
                        public static void Fail(string message) => throw new InvalidOperationException(message);
                    }

                    record Zone(string Name, int MinLevel, int MaxLevel);
                    """,
            },
            new Exercise
            {
                Id = "2.13.8.e6",
                Tier = ExerciseTier.Stretch,
                Title = "A real name in, a real name out",
                Prompt = """
                    Write `Names.Capitalise`: null stays null, and any other name comes back with a capital first letter and the rest in lower case. Mark it `[return: NotNullIfNotNull(nameof(name))]`, so a real name in means a `string` out, with no warning in the loop. It should print:

                    ```
                    Ayla (4 letters)
                    Bram (4 letters)
                    (no name)
                    ```
                    """,
                StarterCode = """
                    using System.Diagnostics.CodeAnalysis;

                    string[] names = ["ayla", "bRAM"];
                    foreach (string name in names)
                    {
                        string shown = Names.Capitalise(name);
                        Console.WriteLine($"{shown} ({shown.Length} letters)");
                    }

                    string? missing = null;
                    Console.WriteLine(Names.Capitalise(missing) ?? "(no name)");

                    static class Names
                    {
                        public static string? Capitalise(string? name)
                        {
                            return name;
                        }
                    }
                    """,
                ExpectedOutput = "Ayla (4 letters)\nBram (4 letters)\n(no name)",
                MustContain = ["[return: NotNullIfNotNull(nameof(name))]"],
                Hint = "Return name straight away when string.IsNullOrEmpty(name). Otherwise join char.ToUpperInvariant(name[0]) with name[1..].ToLowerInvariant().",
                Solution = """
                    using System.Diagnostics.CodeAnalysis;

                    string[] names = ["ayla", "bRAM"];
                    foreach (string name in names)
                    {
                        string shown = Names.Capitalise(name);
                        Console.WriteLine($"{shown} ({shown.Length} letters)");
                    }

                    string? missing = null;
                    Console.WriteLine(Names.Capitalise(missing) ?? "(no name)");

                    static class Names
                    {
                        [return: NotNullIfNotNull(nameof(name))]
                        public static string? Capitalise(string? name)
                        {
                            if (string.IsNullOrEmpty(name))
                            {
                                return name;
                            }

                            return char.ToUpperInvariant(name[0]) + name[1..].ToLowerInvariant();
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.13.8.e7",
                Tier = ExerciseTier.Stretch,
                Title = "A title that takes null",
                Prompt = """
                    Setting `Title` to null should mean "no title", which reads as `the Untitled`. Right now the null is stored, and the second line prints with a gap (and the editor warns **CS8625** at the call). Mark the property `[AllowNull]`, and make its setter store `value ?? "the Untitled"`. It should print:

                    ```
                    Ayla the Bold
                    Ayla the Untitled
                    ```
                    """,
                StarterCode = """
                    using System.Diagnostics.CodeAnalysis;

                    var ayla = new Hero("Ayla");
                    ayla.Title = "the Bold";
                    Console.WriteLine($"{ayla.Name} {ayla.Title}");
                    ayla.Title = null;
                    Console.WriteLine($"{ayla.Name} {ayla.Title}");

                    class Hero(string name)
                    {
                        private string _title = "the Untitled";

                        public string Name { get; } = name;

                        public string Title
                        {
                            get => _title;
                            set => _title = value;
                        }
                    }
                    """,
                ExpectedOutput = "Ayla the Bold\nAyla the Untitled",
                MustContain = ["[AllowNull]", "value ?? \"the Untitled\""],
                Hint = "[AllowNull] goes above public string Title. The getter never returns null, so the property stays a plain string.",
                Solution = """
                    using System.Diagnostics.CodeAnalysis;

                    var ayla = new Hero("Ayla");
                    ayla.Title = "the Bold";
                    Console.WriteLine($"{ayla.Name} {ayla.Title}");
                    ayla.Title = null;
                    Console.WriteLine($"{ayla.Name} {ayla.Title}");

                    class Hero(string name)
                    {
                        private string _title = "the Untitled";

                        public string Name { get; } = name;

                        [AllowNull]
                        public string Title
                        {
                            get => _title;
                            set => _title = value ?? "the Untitled";
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.13.8.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The book of saves",
                Prompt = """
                    Finish `SaveBook`:

                    - `TryLoad(int slot, out Save? save)` returns `true` with the save in that slot, or `false` with null when the slot is empty or doesn't exist (slot 4 here). Mark `save` with `[NotNullWhen(true)]`.
                    - `HasWritten` is true once any save has been written. Mark it `[MemberNotNullWhen(true, nameof(LastWritten))]`.

                    The calling code already uses both with no `!`. It should print:

                    ```
                    Slot 1: Ayla, level 7, at the Emberfall gate
                    Slot 2: empty
                    Slot 3: Bram, level 3, in the Ashwood
                    Slot 4: empty
                    Last written: Bram
                    ```
                    """,
                StarterCode = """
                    using System.Diagnostics.CodeAnalysis;

                    var book = new SaveBook(3);
                    book.Write(0, new Save("Ayla", 7, "at the Emberfall gate"));
                    book.Write(2, new Save("Bram", 3, "in the Ashwood"));

                    for (int i = 0; i < 4; i++)
                    {
                        if (book.TryLoad(i, out Save? save))
                        {
                            Console.WriteLine($"Slot {i + 1}: {save.Hero}, level {save.Level}, {save.Place}");
                        }
                        else
                        {
                            Console.WriteLine($"Slot {i + 1}: empty");
                        }
                    }

                    if (book.HasWritten)
                    {
                        Console.WriteLine($"Last written: {book.LastWritten.Hero}");
                    }

                    record Save(string Hero, int Level, string Place);

                    class SaveBook(int size)
                    {
                        private readonly Save?[] _slots = new Save?[size];

                        public Save? LastWritten { get; private set; }

                        public bool HasWritten => false;

                        public void Write(int slot, Save save)
                        {
                            _slots[slot] = save;
                            LastWritten = save;
                        }

                        public bool TryLoad(int slot, out Save? save)
                        {
                            save = null;
                            return false;
                        }
                    }
                    """,
                ExpectedOutput = "Slot 1: Ayla, level 7, at the Emberfall gate\nSlot 2: empty\nSlot 3: Bram, level 3, in the Ashwood\nSlot 4: empty\nLast written: Bram",
                MustContain = ["[NotNullWhen(true)] out Save? save", "[MemberNotNullWhen(true, nameof(LastWritten))]"],
                Hint = "In TryLoad, a slot below 0 or at _slots.Length or above doesn't exist: set save to null and return false. Otherwise copy the slot into save and return save is not null. HasWritten is LastWritten is not null.",
                Solution = """
                    using System.Diagnostics.CodeAnalysis;

                    var book = new SaveBook(3);
                    book.Write(0, new Save("Ayla", 7, "at the Emberfall gate"));
                    book.Write(2, new Save("Bram", 3, "in the Ashwood"));

                    for (int i = 0; i < 4; i++)
                    {
                        if (book.TryLoad(i, out Save? save))
                        {
                            Console.WriteLine($"Slot {i + 1}: {save.Hero}, level {save.Level}, {save.Place}");
                        }
                        else
                        {
                            Console.WriteLine($"Slot {i + 1}: empty");
                        }
                    }

                    if (book.HasWritten)
                    {
                        Console.WriteLine($"Last written: {book.LastWritten.Hero}");
                    }

                    record Save(string Hero, int Level, string Place);

                    class SaveBook(int size)
                    {
                        private readonly Save?[] _slots = new Save?[size];

                        public Save? LastWritten { get; private set; }

                        [MemberNotNullWhen(true, nameof(LastWritten))]
                        public bool HasWritten => LastWritten is not null;

                        public void Write(int slot, Save save)
                        {
                            _slots[slot] = save;
                            LastWritten = save;
                        }

                        public bool TryLoad(int slot, [NotNullWhen(true)] out Save? save)
                        {
                            if (slot < 0 || slot >= _slots.Length)
                            {
                                save = null;
                                return false;
                            }

                            save = _slots[slot];
                            return save is not null;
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
                Prompt = "This should print `Found the Cave bear.`. The compiler reports **CS0246**: it can't find the type or namespace name `NotNullWhen`.",
                BrokenCode = """
                    Foe[] den = [new Foe("Grey wolf"), new Foe("Cave bear")];
                    if (TryFind(den, "Cave bear", out Foe? foe))
                    {
                        Console.WriteLine($"Found the {foe.Name}.");
                    }

                    static bool TryFind(Foe[] den, string name, [NotNullWhen(true)] out Foe? foe)
                    {
                        foreach (var candidate in den)
                        {
                            if (candidate.Name == name)
                            {
                                foe = candidate;
                                return true;
                            }
                        }

                        foe = null;
                        return false;
                    }

                    record Foe(string Name);
                    """,
                ExpectedOutput = "Found the Cave bear.",
                Hint = "The nullable attributes live in a namespace that isn't one of the implicit usings. Which using line brings them in?",
                Solution = """
                    using System.Diagnostics.CodeAnalysis;

                    Foe[] den = [new Foe("Grey wolf"), new Foe("Cave bear")];
                    if (TryFind(den, "Cave bear", out Foe? foe))
                    {
                        Console.WriteLine($"Found the {foe.Name}.");
                    }

                    static bool TryFind(Foe[] den, string name, [NotNullWhen(true)] out Foe? foe)
                    {
                        foreach (var candidate in den)
                        {
                            if (candidate.Name == name)
                            {
                                foe = candidate;
                                return true;
                            }
                        }

                        foe = null;
                        return false;
                    }

                    record Foe(string Name);
                    """,
            },
            new DebugDrill
            {
                Id = "2.13.8.d2",
                Prompt = "This should print `The Cave bear has 90 health.` and then `No Ash drake here.`. It crashes with a **NullReferenceException** in the caller, where there's no warning. The warning is inside `TryFind`: **CS8762**: Parameter 'foe' must have a non-null value when exiting with 'true'.",
                BrokenCode = """
                    using System.Diagnostics.CodeAnalysis;

                    Foe[] den = [new Foe("Grey wolf", 30), new Foe("Cave bear", 90)];
                    string[] names = ["Cave bear", "Ash drake"];

                    foreach (string name in names)
                    {
                        if (TryFind(den, name, out Foe? foe))
                        {
                            Console.WriteLine($"The {foe.Name} has {foe.Health} health.");
                        }
                        else
                        {
                            Console.WriteLine($"No {name} here.");
                        }
                    }

                    static bool TryFind(Foe[] den, string name, [NotNullWhen(true)] out Foe? foe)
                    {
                        foe = null;
                        foreach (var candidate in den)
                        {
                            if (candidate.Name == name)
                            {
                                foe = candidate;
                            }
                        }

                        return true;
                    }

                    record Foe(string Name, int Health);
                    """,
                ExpectedOutput = "The Cave bear has 90 health.\nNo Ash drake here.",
                Hint = "The attribute promises a real foe whenever TryFind returns true. Does it always have one when it gets to return true;?",
                Solution = """
                    using System.Diagnostics.CodeAnalysis;

                    Foe[] den = [new Foe("Grey wolf", 30), new Foe("Cave bear", 90)];
                    string[] names = ["Cave bear", "Ash drake"];

                    foreach (string name in names)
                    {
                        if (TryFind(den, name, out Foe? foe))
                        {
                            Console.WriteLine($"The {foe.Name} has {foe.Health} health.");
                        }
                        else
                        {
                            Console.WriteLine($"No {name} here.");
                        }
                    }

                    static bool TryFind(Foe[] den, string name, [NotNullWhen(true)] out Foe? foe)
                    {
                        foe = null;
                        foreach (var candidate in den)
                        {
                            if (candidate.Name == name)
                            {
                                foe = candidate;
                            }
                        }

                        return foe is not null;
                    }

                    record Foe(string Name, int Health);
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What do nullable attributes change when the program runs?",
                null,
                ["Nothing: they only inform the compiler's null-state analysis", "They throw when a promise is broken", "They turn null into a default value", "They make the method run faster"],
                0,
                "Like the ? annotations, they're stored for the compiler and ignored by the runtime. A wrong one lets null through, just like a wrong !."),
            new QuizQuestion(
                "In `bool TryFind(string name, [NotNullWhen(true)] out Foe? foe)`, what does the attribute promise?",
                null,
                ["Whenever the method returns true, foe isn't null", "foe is never null", "The method never returns false", "name isn't null when the method returns true"],
                0,
                "It ties foe's null-state to the result. When it returns false, foe may well be null."),
            new QuizQuestion(
                "Which attribute tells the compiler that a method always throws?",
                null,
                ["[DoesNotReturn]", "[NotNull]", "[MemberNotNull]", "[DisallowNull]"],
                0,
                "After a call to a [DoesNotReturn] method, the compiler treats that path as finished, so null checks before it count."),
            new QuizQuestion(
                "A constructor calls `Reset()`, which sets `_name`, yet the compiler warns CS8618. What's the fix that keeps the helper?",
                null,
                ["Put [MemberNotNull(nameof(_name))] on Reset", "Put ! after the call: Reset()!", "Make _name a string?", "Put [NotNull] on the constructor"],
                0,
                "The compiler doesn't look inside Reset. The attribute tells it what Reset guarantees, and then checks Reset keeps the promise."),
            new QuizQuestion(
                "Why is there no warning on `typed.Trim()` after `if (string.IsNullOrWhiteSpace(typed)) return;`?",
                null,
                ["Its parameter is marked [NotNullWhen(false)]", "Trim checks for null itself", "The compiler reads the body of IsNullOrWhiteSpace", "string can never be null"],
                0,
                "When IsNullOrWhiteSpace returns false, the attribute promises the text isn't null, and the return means only that path reaches Trim."),
        ],
        RecapCards =
        [
            new RecapCard("2.13.8.c1", "What is [NotNullWhen(true)] for?", "Try methods. On an out parameter, it promises a real value whenever the method returns true, so callers need no check and no !."),
            new RecapCard("2.13.8.c2", "What does [MemberNotNullWhen(true, nameof(Weapon))] on IsArmed do?", "Tells the compiler that Weapon isn't null whenever IsArmed is true, so hero.Weapon.Name needs no ! inside the check."),
            new RecapCard("2.13.8.c3", "When do you use [MemberNotNull] and [DoesNotReturn]?", "[MemberNotNull] on a helper that sets fields, so constructors calling it avoid CS8618. [DoesNotReturn] on a method that always throws."),
            new RecapCard("2.13.8.c4", "Do nullable attributes check anything at run time?", "No. The compiler checks the method keeps its promise (CS8762, CS8774), but at run time a wrong attribute lets null through like a wrong !."),
        ],
    };

    private static LessonContent DesigningNullSafeApis() => new()
    {
        LessonId = "2.13.9",
        Concept = """
            You now have every tool for handling null. This lesson is about using them in the code other code calls: the public methods, properties and constructors of your classes, called an **API** (lesson 2.4.7 called it a class's public surface). A **null-safe API** makes null rare, makes it visible in the types where it does appear, and makes it hard to forget.

            Think of a good quartermaster. When a crate is empty, they say "we're out" plainly, rather than handing over an empty crate and letting you find out in the field. And they won't sign off a requisition with the name left blank.

            **1. Not-null is the default.** Start every member without a `?`. Add one only where "nothing" is a real state that callers must handle: no title yet, no companion, no target in range. Every `?` is a question each caller has to answer, so spend them carefully.

            **2. Check at the door, trust inside.** Validate what comes in through public constructors and methods, once: `?? throw`, `ArgumentNullException.ThrowIfNull(hero)` (lesson 2.13.7), or `ArgumentException.ThrowIfNullOrWhiteSpace(name)`, which also refuses empty and blank text. Then the code inside can rely on the types. Public methods often check even a non-nullable parameter, because a caller with the warnings switched off, or with a careless `!`, can still pass null.

            **3. Stop nulls at the boundary.** Most nulls come from outside the program: typed input, save files and JSON (units 4.7 and 4.8), and older libraries. Convert them where they arrive, `Console.ReadLine() ?? ""`, so they never travel further in.

            **4. Never return null for "none".** A method that returns many things returns an empty array when there are none: `return [];`. Callers can loop over it, count it and join it with no checks. The same goes for text that's always shown: prefer `""` or a better word to null.

            **5. Say in the name how "not found" works.** .NET follows three habits, and so should you:

            - `Find` returns `T?`: null means "not found". `Item? Find(string name)`.
            - `TryFind` returns `bool`, with the value in an `out` parameter marked `[NotNullWhen(true)]` (lesson 2.13.8), like `int.TryParse`.
            - `Get` returns a plain `T` and throws when it's missing, because a missing one is a bug. `Item Get(string name)`.

            A caller can then tell from the name alone whether to check.

            **6. Use a stand-in where one fits.** A null object (lesson 2.13.1), such as bare fists for an unarmed hero, removes checks entirely. When nothing makes a sensible default, `?` is the honest answer.

            **7. Don't let null mean two things.** If a `bool? IsDone(string id)` returns null for "never taken", callers have to know a secret. Name every state instead, with an enum such as `QuestState.NotTaken`. `int? BestRound` is fine, because null there means exactly one thing: no best round yet.

            **8. Keep `!` out of your design.** If you need one, ask whether a type is wrong. Usually the fix is a constructor that sets the value, a fallback, or an attribute that tells the compiler the truth.

            **Errors to know:**

            - **KeyNotFoundException**: what a `Get`-style lookup usually throws when the thing is missing. .NET's own dictionaries do (unit 3.2).
            - **ArgumentNullException** and **ArgumentException**: what the door checks throw, naming the parameter that was wrong.
            - Warnings **CS8602**, **CS8603** and **CS8618** in *callers'* code are a sign the API asks too many questions.
            """,
        UnderTheHood = """
            **Annotations are part of the API.** The `?`s on your public members are stored in the compiled program (lesson 2.13.3), so a project that uses yours gets warnings from them. Adding a `?` to a return type, or removing one from a parameter, gives every caller new warnings, so library authors treat those changes with care.

            **How .NET is designed.** The base library follows the same habits you've just read. `string.Split` always returns an array, never null. `Console.ReadLine` returns `string?`, because input can run out. `int.TryParse` is the Try pattern. `Array.Find` returns null, or the default, when nothing matches. And collections use `Get`-style indexers that throw for a missing key. Reading .NET's signatures is a good way to learn API design.

            **An empty array costs nothing.** For an array, `return [];` becomes `Array.Empty<T>()` (lesson 1.15.1), one shared empty array per element type. Returning "none" this way allocates nothing, so there's no reason to return null to save memory.

            **Where the checks go.** A check at the door runs once per call, and it's cheap: one comparison with zero (lesson 2.13.1). Checks scattered through the inside of a class run again and again, and each one is a place to forget. Checking once and letting the types carry the promise is faster and safer.

            **Exceptions as part of the contract.** A `Get` that throws is a promise too: "missing is a bug". The exception's type and message are part of what callers see, so make the message say what was missing, as in `The bestiary has no page for Ash drake.` Unit 4.1 covers catching exceptions and designing them.
            """,
        Examples =
        [
            new WorkedExample(
                "Find, TryFind and Get",
                """
                using System.Diagnostics.CodeAnalysis;

                var bestiary = new Bestiary([new Entry("Grey wolf", "Beast", 30), new Entry("Barrow wight", "Undead", 65)]);

                Entry? wolf = bestiary.Find("Grey wolf");
                Console.WriteLine($"Grey wolf: {wolf?.Family ?? "unknown"}");

                if (bestiary.TryFind("Ash drake", out Entry? drake))
                {
                    Console.WriteLine($"{drake.Name}: {drake.Health} health");
                }
                else
                {
                    Console.WriteLine("No page for the Ash drake yet.");
                }

                Entry wight = bestiary.Get("Barrow wight");
                Console.WriteLine($"{wight.Name} ({wight.Family}): {wight.Health} health");

                record Entry(string Name, string Family, int Health);

                class Bestiary(Entry[] entries)
                {
                    public Entry? Find(string name)
                    {
                        foreach (var entry in entries)
                        {
                            if (entry.Name == name)
                            {
                                return entry;
                            }
                        }

                        return null;
                    }

                    public bool TryFind(string name, [NotNullWhen(true)] out Entry? entry)
                    {
                        entry = Find(name);
                        return entry is not null;
                    }

                    public Entry Get(string name) =>
                        Find(name) ?? throw new KeyNotFoundException($"The bestiary has no page for {name}.");
                }
                """,
                """
                It prints:

                ```
                Grey wolf: Beast
                No page for the Ash drake yet.
                Barrow wight (Undead): 65 health
                ```

                Three methods, three promises, and each name says which:

                - `Find` returns `Entry?`. The caller sees the `?` and handles "not found" with `?.` and `??`.
                - `TryFind` returns `bool` and hands the entry back through `out`. Thanks to `[NotNullWhen(true)]`, `drake.Name` needs no check inside the `if`.
                - `Get` returns a plain `Entry`. Calling it says "this page must exist", so the caller uses it directly. Both `TryFind` and `Get` are built on `Find`, so the search is written once.

                Change `Get("Barrow wight")` to `Get("Ash drake")`. The program stops with a KeyNotFoundException whose message names the missing page.
                """),
            new WorkedExample(
                "Check at the door, stop nulls at the boundary",
                """
                string?[] answers = ["  Ayla ", null, "   "];

                foreach (string? answer in answers)
                {
                    var hero = new Hero(CleanName(answer));
                    Console.WriteLine($"{hero.Name} carries {hero.Pack.Length} items.");
                }

                // The boundary: whatever comes in, a real name goes out.
                static string CleanName(string? answer) =>
                    string.IsNullOrWhiteSpace(answer) ? "Traveller" : answer.Trim();

                class Hero
                {
                    public Hero(string name)
                    {
                        // The door: a blank name would be a bug, so refuse it here.
                        ArgumentException.ThrowIfNullOrWhiteSpace(name);
                        Name = name;
                    }

                    public string Name { get; }

                    public string[] Pack { get; private set; } = [];
                }
                """,
                """
                It prints:

                ```
                Ayla carries 0 items.
                Traveller carries 0 items.
                Traveller carries 0 items.
                ```

                - `answers` stands in for what `ReadLine` might hand you: a name with spaces, a null when input ran out, and a blank line.
                - `CleanName` is the boundary. It turns every one of those into a real name, so nothing past this point sees a null.
                - The constructor is the door. `ArgumentException.ThrowIfNullOrWhiteSpace` refuses null, empty and blank names, so `Name` can promise a real one.
                - `Pack` starts as an empty array, never null, so `hero.Pack.Length` is always safe.

                Replace `CleanName(answer)` with `answer!` and run it. The null gets through the boundary, and the door stops it with an ArgumentNullException. Checking at both places means a mistake at one is caught by the other.
                """),
            new WorkedExample(
                "Name every state",
                """
                string[] ids = ["Z04-Q011", "Z04-Q012", "Z04-Q013"];

                var log = new QuestLog();
                log.Accept("Z04-Q011");
                log.Accept("Z04-Q012");
                log.Complete("Z04-Q011");

                foreach (string id in ids)
                {
                    Console.WriteLine($"{id}: {log.StateOf(id)}");
                }

                enum QuestState
                {
                    NotTaken,
                    Active,
                    Done,
                }

                class QuestLog
                {
                    private string[] _active = [];
                    private string[] _done = [];

                    public void Accept(string id) => _active = [.. _active, id];

                    public void Complete(string id)
                    {
                        int index = Array.IndexOf(_active, id);
                        if (index == -1)
                        {
                            return;
                        }

                        _active = [.. _active[..index], .. _active[(index + 1)..]];
                        _done = [.. _done, id];
                    }

                    public QuestState StateOf(string id)
                    {
                        if (Array.IndexOf(_done, id) >= 0)
                        {
                            return QuestState.Done;
                        }

                        return Array.IndexOf(_active, id) >= 0 ? QuestState.Active : QuestState.NotTaken;
                    }
                }
                """,
                """
                It prints:

                ```
                Z04-Q011: Done
                Z04-Q012: Active
                Z04-Q013: NotTaken
                ```

                - A quest has three states, and the enum names all of them. A `bool? IsDone` would squeeze "never taken" into null, and every caller would need to know that.
                - `_active` and `_done` start as empty arrays, so `Array.IndexOf` and the spreads (lesson 1.15.1) never meet a null.
                - `StateOf` always returns a real answer. There's nothing for a caller to check.

                Add `log.Complete("Z04-Q013");` before the loop. Nothing changes, because a quest that was never taken can't be completed: `Complete` checks for that itself.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                string[] drops = DropsFor("Training dummy");
                Console.WriteLine($"Drops: {drops.Length}");
                foreach (string drop in drops)
                {
                    Console.WriteLine(drop);
                }
                Console.WriteLine("Done.");

                static string[] DropsFor(string foe)
                {
                    if (foe == "Grey wolf")
                    {
                        return ["Wolf pelt", "Fang"];
                    }

                    return [];
                }
                """,
                "What does this print?",
                ["Drops: 0, then Done.", "It crashes with a NullReferenceException", "Drops: , then Done.", "Drops: 0, then an empty line, then Done."],
                0,
                "An empty array is a real array with no elements. Length is 0 and the loop runs zero times. No check was needed."),
            new PredictQuestion(
                """
                var party = new Party();
                Console.WriteLine(party.Leader?.Name ?? "No leader");
                Console.WriteLine(party.Members.Length);

                record Hero(string Name);

                class Party
                {
                    public Hero? Leader { get; private set; }

                    public Hero[] Members { get; private set; } = [];
                }
                """,
                "What does this print?",
                ["No leader, then 0", "It crashes on the second line", "No leader, then an empty line", "Error CS8618: Members has no value"],
                0,
                "Leader is honestly nullable, so the caller handles it. Members is never null, because it starts as an empty array, so .Length just works."),
            new PredictQuestion(
                """
                var bestiary = new Bestiary([new Entry("Grey wolf", 30)]);
                Console.WriteLine(bestiary.Find("Ash drake") is null);
                Console.WriteLine(bestiary.Get("Ash drake").Health);

                record Entry(string Name, int Health);

                class Bestiary(Entry[] entries)
                {
                    public Entry? Find(string name)
                    {
                        foreach (var entry in entries)
                        {
                            if (entry.Name == name)
                            {
                                return entry;
                            }
                        }

                        return null;
                    }

                    public Entry Get(string name) =>
                        Find(name) ?? throw new KeyNotFoundException($"No page for {name}.");
                }
                """,
                "What happens?",
                ["It prints True, then stops with a KeyNotFoundException", "It prints True, then 0", "It prints True, then crashes with a NullReferenceException", "It prints False, then 30"],
                0,
                "Find answers \"not found\" with null. Get promises a real entry, so when there isn't one it throws straight away, with a message that names what was missing."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.13.9.e1",
                Tier = ExerciseTier.Core,
                Title = "Empty, not null",
                Prompt = """
                    `DropsFor` returns null when a foe drops nothing, and the caller crashes with a **NullReferenceException**. Change it to return a plain `string[]`, with `return [];` for no drops. The caller then needs no check. It should print:

                    ```
                    Grey wolf drops 2 items.
                    Training dummy drops 0 items.
                    ```
                    """,
                StarterCode = """
                    string[] foes = ["Grey wolf", "Training dummy"];
                    foreach (string foe in foes)
                    {
                        string[]? drops = DropsFor(foe);
                        Console.WriteLine($"{foe} drops {drops.Length} items.");
                    }

                    static string[]? DropsFor(string foe)
                    {
                        if (foe == "Grey wolf")
                        {
                            return ["Wolf pelt", "Fang"];
                        }

                        return null;
                    }
                    """,
                ExpectedOutput = "Grey wolf drops 2 items.\nTraining dummy drops 0 items.",
                MustContain = ["return [];"],
                MustNotContain = ["string[]?", "return null"],
                Hint = "Change the return type to string[] (no ?) and the last return to an empty collection expression. Then the caller's drops can be a plain string[] too.",
                Solution = """
                    string[] foes = ["Grey wolf", "Training dummy"];
                    foreach (string foe in foes)
                    {
                        string[] drops = DropsFor(foe);
                        Console.WriteLine($"{foe} drops {drops.Length} items.");
                    }

                    static string[] DropsFor(string foe)
                    {
                        if (foe == "Grey wolf")
                        {
                            return ["Wolf pelt", "Fang"];
                        }

                        return [];
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.13.9.e2",
                Tier = ExerciseTier.Core,
                Title = "Check at the door",
                Prompt = """
                    The `Companion` constructor stores whatever it's given, so names arrive with stray spaces. Make it check first with `ArgumentException.ThrowIfNullOrWhiteSpace(name);`, then store `name.Trim()`. It should print:

                    ```
                    [Isolde]
                    [Tam]
                    ```
                    """,
                StarterCode = """
                    var isolde = new Companion("  Isolde");
                    var tam = new Companion("Tam  ");
                    Console.WriteLine($"[{isolde.Name}]");
                    Console.WriteLine($"[{tam.Name}]");

                    class Companion
                    {
                        public Companion(string name)
                        {
                            Name = name;
                        }

                        public string Name { get; }
                    }
                    """,
                ExpectedOutput = "[Isolde]\n[Tam]",
                MustContain = ["ArgumentException.ThrowIfNullOrWhiteSpace(name);", "name.Trim()"],
                Hint = "Two lines in the constructor: the check, then Name = name.Trim();. If the check passes, name is a real string with something in it.",
                Solution = """
                    var isolde = new Companion("  Isolde");
                    var tam = new Companion("Tam  ");
                    Console.WriteLine($"[{isolde.Name}]");
                    Console.WriteLine($"[{tam.Name}]");

                    class Companion
                    {
                        public Companion(string name)
                        {
                            ArgumentException.ThrowIfNullOrWhiteSpace(name);
                            Name = name.Trim();
                        }

                        public string Name { get; }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.13.9.e3",
                Tier = ExerciseTier.Core,
                Title = "Clean at the boundary",
                Prompt = """
                    `Companion` refuses blank names at the door, so the program crashes with an **ArgumentException** when the second answer is a line of spaces. Fix the boundary instead: write `CleanName(string? answer)`, which returns `Traveller` for null or blank answers and the trimmed answer otherwise, and pass every answer through it. With the input ` Wren`, then a line of spaces, then nothing more, it should print:

                    ```
                    Welcome, Wren.
                    Welcome, Traveller.
                    Welcome, Traveller.
                    ```
                    """,
                StarterCode = """
                    for (int i = 0; i < 3; i++)
                    {
                        string? answer = Console.ReadLine();
                        var guest = new Companion(answer ?? "Traveller");
                        Console.WriteLine($"Welcome, {guest.Name}.");
                    }

                    class Companion
                    {
                        public Companion(string name)
                        {
                            ArgumentException.ThrowIfNullOrWhiteSpace(name);
                            Name = name.Trim();
                        }

                        public string Name { get; }
                    }
                    """,
                ExpectedOutput = "Welcome, Wren.\nWelcome, Traveller.\nWelcome, Traveller.",
                Input = [" Wren", "   "],
                MustContain = ["CleanName(string? answer)", "new Companion(CleanName(answer))"],
                Hint = "string.IsNullOrWhiteSpace(answer) ? \"Traveller\" : answer.Trim() covers all three kinds of answer.",
                Solution = """
                    for (int i = 0; i < 3; i++)
                    {
                        string? answer = Console.ReadLine();
                        var guest = new Companion(CleanName(answer));
                        Console.WriteLine($"Welcome, {guest.Name}.");
                    }

                    static string CleanName(string? answer) =>
                        string.IsNullOrWhiteSpace(answer) ? "Traveller" : answer.Trim();

                    class Companion
                    {
                        public Companion(string name)
                        {
                            ArgumentException.ThrowIfNullOrWhiteSpace(name);
                            Name = name.Trim();
                        }

                        public string Name { get; }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.13.9.e4",
                Tier = ExerciseTier.Core,
                Title = "Notes are never null",
                Prompt = """
                    A quest's notes can be null or empty, and both mean "no notes", so every caller has to check. Simplify the API: make `Notes` a plain `string` that starts as `""`. The caller can then use `Notes.Length` directly. It should print:

                    ```
                    Z04-Q011: 21 characters of notes
                    Z04-Q012: 0 characters of notes
                    ```
                    """,
                StarterCode = """
                    var mill = new Quest("Z04-Q011") { Notes = "Miller Hobb is lying." };
                    var bell = new Quest("Z04-Q012");

                    Quest[] journal = [mill, bell];
                    foreach (var quest in journal)
                    {
                        Console.WriteLine($"{quest.Id}: {quest.Notes.Length} characters of notes");
                    }

                    class Quest(string id)
                    {
                        public string Id { get; } = id;

                        public string? Notes { get; init; }
                    }
                    """,
                ExpectedOutput = "Z04-Q011: 21 characters of notes\nZ04-Q012: 0 characters of notes",
                MustContain = ["public string Notes { get; init; } = \"\";"],
                MustNotContain = ["string?"],
                Hint = "Remove the ? and give the property a starting value. An empty string prints as nothing and has a Length of 0.",
                Solution = """
                    var mill = new Quest("Z04-Q011") { Notes = "Miller Hobb is lying." };
                    var bell = new Quest("Z04-Q012");

                    Quest[] journal = [mill, bell];
                    foreach (var quest in journal)
                    {
                        Console.WriteLine($"{quest.Id}: {quest.Notes.Length} characters of notes");
                    }

                    class Quest(string id)
                    {
                        public string Id { get; } = id;

                        public string Notes { get; init; } = "";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.13.9.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Name the states",
                Prompt = """
                    `IsDone` returns `bool?`, where null secretly means "never taken", and the report prints `True`, `False` and a blank. Replace it with an enum, `QuestState`, with the members `NotTaken`, `Active` and `Done`, and a method `QuestState StateOf(string id)`. It should print:

                    ```
                    Z04-Q011: Done
                    Z04-Q012: Active
                    Z04-Q013: NotTaken
                    ```
                    """,
                StarterCode = """
                    string[] ids = ["Z04-Q011", "Z04-Q012", "Z04-Q013"];
                    var log = new QuestLog(["Z04-Q011", "Z04-Q012"], ["Z04-Q011"]);

                    foreach (string id in ids)
                    {
                        Console.WriteLine($"{id}: {log.IsDone(id)}");
                    }

                    class QuestLog(string[] taken, string[] done)
                    {
                        public bool? IsDone(string id)
                        {
                            if (Array.IndexOf(taken, id) == -1)
                            {
                                return null;
                            }

                            return Array.IndexOf(done, id) >= 0;
                        }
                    }
                    """,
                ExpectedOutput = "Z04-Q011: Done\nZ04-Q012: Active\nZ04-Q013: NotTaken",
                MustContain = ["enum QuestState", "QuestState StateOf(string id)"],
                MustNotContain = ["bool?"],
                Hint = "Check the order carefully: not taken first, then done, and anything left is active. Return QuestState.NotTaken and so on.",
                Solution = """
                    string[] ids = ["Z04-Q011", "Z04-Q012", "Z04-Q013"];
                    var log = new QuestLog(["Z04-Q011", "Z04-Q012"], ["Z04-Q011"]);

                    foreach (string id in ids)
                    {
                        Console.WriteLine($"{id}: {log.StateOf(id)}");
                    }

                    enum QuestState
                    {
                        NotTaken,
                        Active,
                        Done,
                    }

                    class QuestLog(string[] taken, string[] done)
                    {
                        public QuestState StateOf(string id)
                        {
                            if (Array.IndexOf(taken, id) == -1)
                            {
                                return QuestState.NotTaken;
                            }

                            return Array.IndexOf(done, id) >= 0 ? QuestState.Done : QuestState.Active;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.13.9.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Find, TryFind and Get",
                Prompt = """
                    The shop has `Find`. Add the other two habits, both built on `Find`:

                    - `TryFind(string name, out Item? item)`, with `[NotNullWhen(true)]` on `item`.
                    - `Get(string name)`, which returns a plain `Item`, or throws `new KeyNotFoundException($"The shop has no {name}.")` with `?? throw`.

                    It should print:

                    ```
                    Lantern: 25 silver
                    No dragon eggs today.
                    Rope: 8 silver
                    ```
                    """,
                StarterCode = """
                    using System.Diagnostics.CodeAnalysis;

                    var shop = new Shop([new Item("Rope", 8), new Item("Lantern", 25)]);

                    if (shop.TryFind("Lantern", out Item? lantern))
                    {
                        Console.WriteLine($"{lantern.Name}: {lantern.Price} silver");
                    }

                    if (!shop.TryFind("Dragon egg", out _))
                    {
                        Console.WriteLine("No dragon eggs today.");
                    }

                    Item rope = shop.Get("Rope");
                    Console.WriteLine($"{rope.Name}: {rope.Price} silver");

                    record Item(string Name, int Price);

                    class Shop(Item[] stock)
                    {
                        public Item? Find(string name)
                        {
                            foreach (var item in stock)
                            {
                                if (item.Name == name)
                                {
                                    return item;
                                }
                            }

                            return null;
                        }

                        public bool TryFind(string name, out Item? item)
                        {
                            item = null;
                            return false;
                        }

                        public Item Get(string name)
                        {
                            throw new NotImplementedException();
                        }
                    }
                    """,
                ExpectedOutput = "Lantern: 25 silver\nNo dragon eggs today.\nRope: 8 silver",
                MustContain = ["[NotNullWhen(true)] out Item? item", "?? throw new KeyNotFoundException"],
                Hint = "TryFind: item = Find(name); return item is not null;. Get can be one expression-bodied line: Find(name) ?? throw ...",
                Solution = """
                    using System.Diagnostics.CodeAnalysis;

                    var shop = new Shop([new Item("Rope", 8), new Item("Lantern", 25)]);

                    if (shop.TryFind("Lantern", out Item? lantern))
                    {
                        Console.WriteLine($"{lantern.Name}: {lantern.Price} silver");
                    }

                    if (!shop.TryFind("Dragon egg", out _))
                    {
                        Console.WriteLine("No dragon eggs today.");
                    }

                    Item rope = shop.Get("Rope");
                    Console.WriteLine($"{rope.Name}: {rope.Price} silver");

                    record Item(string Name, int Price);

                    class Shop(Item[] stock)
                    {
                        public Item? Find(string name)
                        {
                            foreach (var item in stock)
                            {
                                if (item.Name == name)
                                {
                                    return item;
                                }
                            }

                            return null;
                        }

                        public bool TryFind(string name, [NotNullWhen(true)] out Item? item)
                        {
                            item = Find(name);
                            return item is not null;
                        }

                        public Item Get(string name) =>
                            Find(name) ?? throw new KeyNotFoundException($"The shop has no {name}.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.13.9.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Fewer questions for callers",
                Prompt = """
                    Every property of `Companion` is nullable, so nothing stops a companion being made without a role, and Tam's line prints with a gap. Only the nickname is really optional. Make `Name` and `Role` `required string` properties, keep `Nickname` as `string?`, and give Tam his role, `scout`, which the compiler will now insist on. It should print:

                    ```
                    Isolde (healer)
                    Tam "Tinker" (scout)
                    ```
                    """,
                StarterCode = """
                    Companion[] camp =
                    [
                        new Companion { Name = "Isolde", Role = "healer" },
                        new Companion { Name = "Tam", Nickname = "Tinker" },
                    ];

                    foreach (var companion in camp)
                    {
                        Console.WriteLine(companion.Describe());
                    }

                    class Companion
                    {
                        public string? Name { get; init; }

                        public string? Role { get; init; }

                        public string? Nickname { get; init; }

                        public string Describe() =>
                            Nickname is null ? $"{Name} ({Role})" : $"{Name} \"{Nickname}\" ({Role})";
                    }
                    """,
                ExpectedOutput = "Isolde (healer)\nTam \"Tinker\" (scout)",
                MustContain = ["public required string Name", "public required string Role", "public string? Nickname"],
                Hint = "A required member must be set in every object initializer (CS9035 otherwise), so the compiler points straight at Tam.",
                Solution = """
                    Companion[] camp =
                    [
                        new Companion { Name = "Isolde", Role = "healer" },
                        new Companion { Name = "Tam", Role = "scout", Nickname = "Tinker" },
                    ];

                    foreach (var companion in camp)
                    {
                        Console.WriteLine(companion.Describe());
                    }

                    class Companion
                    {
                        public required string Name { get; init; }

                        public required string Role { get; init; }

                        public string? Nickname { get; init; }

                        public string Describe() =>
                            Nickname is null ? $"{Name} ({Role})" : $"{Name} \"{Nickname}\" ({Role})";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.13.9.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The quartermaster",
                Prompt = """
                    Write the `Armoury` class so the calling code works as it is. It holds an array of `Item`s, its stock, and has:

                    - A constructor taking `Item[] stock`, which checks it with `ArgumentNullException.ThrowIfNull(stock);`.
                    - `Item? Find(string name)`: the item with that name, or null.
                    - `bool TryTake(string name, [NotNullWhen(true)] out Item? item)`: finds the item, removes it from the stock and returns `true`, or returns `false` with null.
                    - `Item[] ForSlot(string slot)`: every item in stock for that slot, in stock order, or an empty array.

                    It should print:

                    ```
                    Taken: Iron helm
                    No Dragonscale cloak in the armoury.
                    Head: Leather cap
                    Feet: none
                    Still in stock: Leather cap, Ash spear
                    ```
                    """,
                StarterCode = """
                    using System.Diagnostics.CodeAnalysis;

                    var armoury = new Armoury([new Item("Iron helm", "Head"), new Item("Leather cap", "Head"), new Item("Ash spear", "Weapon")]);

                    string[] wanted = ["Iron helm", "Dragonscale cloak"];
                    foreach (string name in wanted)
                    {
                        Console.WriteLine(armoury.TryTake(name, out Item? item) ? $"Taken: {item.Name}" : $"No {name} in the armoury.");
                    }

                    Console.WriteLine($"Head: {Names(armoury.ForSlot("Head"))}");
                    Console.WriteLine($"Feet: {Names(armoury.ForSlot("Feet"))}");
                    Console.WriteLine($"Still in stock: {armoury.Find("Leather cap")?.Name}, {armoury.Find("Ash spear")?.Name}");

                    static string Names(Item[] items)
                    {
                        if (items.Length == 0)
                        {
                            return "none";
                        }

                        string[] names = new string[items.Length];
                        for (int i = 0; i < items.Length; i++)
                        {
                            names[i] = items[i].Name;
                        }

                        return string.Join(", ", names);
                    }

                    record Item(string Name, string Slot);

                    class Armoury
                    {
                    }
                    """,
                ExpectedOutput = "Taken: Iron helm\nNo Dragonscale cloak in the armoury.\nHead: Leather cap\nFeet: none\nStill in stock: Leather cap, Ash spear",
                MustContain = ["ArgumentNullException.ThrowIfNull(stock);", "[NotNullWhen(true)] out Item? item", "Item[] ForSlot(string slot)"],
                Hint = "Keep the stock in a private Item[] field. To remove the item at index i, rebuild the array with spreads: [.. _stock[..i], .. _stock[(i + 1)..]]. For ForSlot, count the matches first, make an array that size, then fill it.",
                Solution = """
                    using System.Diagnostics.CodeAnalysis;

                    var armoury = new Armoury([new Item("Iron helm", "Head"), new Item("Leather cap", "Head"), new Item("Ash spear", "Weapon")]);

                    string[] wanted = ["Iron helm", "Dragonscale cloak"];
                    foreach (string name in wanted)
                    {
                        Console.WriteLine(armoury.TryTake(name, out Item? item) ? $"Taken: {item.Name}" : $"No {name} in the armoury.");
                    }

                    Console.WriteLine($"Head: {Names(armoury.ForSlot("Head"))}");
                    Console.WriteLine($"Feet: {Names(armoury.ForSlot("Feet"))}");
                    Console.WriteLine($"Still in stock: {armoury.Find("Leather cap")?.Name}, {armoury.Find("Ash spear")?.Name}");

                    static string Names(Item[] items)
                    {
                        if (items.Length == 0)
                        {
                            return "none";
                        }

                        string[] names = new string[items.Length];
                        for (int i = 0; i < items.Length; i++)
                        {
                            names[i] = items[i].Name;
                        }

                        return string.Join(", ", names);
                    }

                    record Item(string Name, string Slot);

                    class Armoury
                    {
                        private Item[] _stock;

                        public Armoury(Item[] stock)
                        {
                            ArgumentNullException.ThrowIfNull(stock);
                            _stock = stock;
                        }

                        public Item? Find(string name)
                        {
                            foreach (var item in _stock)
                            {
                                if (item.Name == name)
                                {
                                    return item;
                                }
                            }

                            return null;
                        }

                        public bool TryTake(string name, [NotNullWhen(true)] out Item? item)
                        {
                            for (int i = 0; i < _stock.Length; i++)
                            {
                                if (_stock[i].Name == name)
                                {
                                    item = _stock[i];
                                    _stock = [.. _stock[..i], .. _stock[(i + 1)..]];
                                    return true;
                                }
                            }

                            item = null;
                            return false;
                        }

                        public Item[] ForSlot(string slot)
                        {
                            int count = 0;
                            foreach (var item in _stock)
                            {
                                if (item.Slot == slot)
                                {
                                    count++;
                                }
                            }

                            var found = new Item[count];
                            int next = 0;
                            foreach (var item in _stock)
                            {
                                if (item.Slot == slot)
                                {
                                    found[next] = item;
                                    next++;
                                }
                            }

                            return found;
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.13.9.d1",
                Prompt = "This should print each quest's rewards, with nothing at all for a quest that has none. It crashes with a **NullReferenceException** at the `foreach`, because `RewardsFor` returns null for \"no rewards\".",
                BrokenCode = """
                    string[] quests = ["Wolves at the mill", "A letter for the smith"];
                    foreach (string quest in quests)
                    {
                        Console.WriteLine($"{quest}:");
                        foreach (string reward in RewardsFor(quest)!)
                        {
                            Console.WriteLine($"  {reward}");
                        }
                    }

                    static string[]? RewardsFor(string quest)
                    {
                        if (quest == "Wolves at the mill")
                        {
                            return ["12 silver", "Miller's thanks"];
                        }

                        return null;
                    }
                    """,
                ExpectedOutput = "Wolves at the mill:\n  12 silver\n  Miller's thanks\nA letter for the smith:",
                Hint = "Don't patch the caller. A method that returns many things should answer \"none\" with an empty array, and then the ! isn't needed either.",
                Solution = """
                    string[] quests = ["Wolves at the mill", "A letter for the smith"];
                    foreach (string quest in quests)
                    {
                        Console.WriteLine($"{quest}:");
                        foreach (string reward in RewardsFor(quest))
                        {
                            Console.WriteLine($"  {reward}");
                        }
                    }

                    static string[] RewardsFor(string quest)
                    {
                        if (quest == "Wolves at the mill")
                        {
                            return ["12 silver", "Miller's thanks"];
                        }

                        return [];
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.13.9.d2",
                Prompt = "This should print `Type a name to search.`, then `No foe called Ash drake.`, then `Grey wolf (30 health)`. The first line comes out as `No foe called .` instead: a blank search and a missing foe both reach the caller as null, so it can't tell them apart.",
                BrokenCode = """
                    Foe[] bestiary = [new Foe("Grey wolf", 30), new Foe("Cave bear", 90)];
                    string[] searches = ["  ", "Ash drake", "Grey wolf"];

                    foreach (string search in searches)
                    {
                        Foe? foe = Search(bestiary, search);
                        Console.WriteLine(foe is null ? $"No foe called {search.Trim()}." : $"{foe.Name} ({foe.Health} health)");
                    }

                    static Foe? Search(Foe[] bestiary, string search)
                    {
                        foreach (var foe in bestiary)
                        {
                            if (foe.Name == search.Trim())
                            {
                                return foe;
                            }
                        }

                        return null;
                    }

                    record Foe(string Name, int Health);
                    """,
                ExpectedOutput = "Type a name to search.\nNo foe called Ash drake.\nGrey wolf (30 health)",
                Hint = "A blank search isn't \"not found\": it's a different situation. Deal with it at the boundary, in the loop, before you search, so null from Search only ever means one thing.",
                Solution = """
                    Foe[] bestiary = [new Foe("Grey wolf", 30), new Foe("Cave bear", 90)];
                    string[] searches = ["  ", "Ash drake", "Grey wolf"];

                    foreach (string search in searches)
                    {
                        if (string.IsNullOrWhiteSpace(search))
                        {
                            Console.WriteLine("Type a name to search.");
                            continue;
                        }

                        Foe? foe = Search(bestiary, search);
                        Console.WriteLine(foe is null ? $"No foe called {search.Trim()}." : $"{foe.Name} ({foe.Health} health)");
                    }

                    static Foe? Search(Foe[] bestiary, string search)
                    {
                        foreach (var foe in bestiary)
                        {
                            if (foe.Name == search.Trim())
                            {
                                return foe;
                            }
                        }

                        return null;
                    }

                    record Foe(string Name, int Health);
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "A method returns every potion in a bag. What should it return when there are none?",
                null,
                ["An empty array", "null", "An array holding one null", "Nothing: it should throw"],
                0,
                "An empty array lets every caller loop, count and join with no checks. Having no potions is normal, not an error."),
            new QuizQuestion(
                "Following .NET's naming habits, which method returns null when nothing matches?",
                null,
                ["Item? Find(string name)", "Item Get(string name)", "bool TryGet(string name, out Item? item)", "int Count(string name)"],
                0,
                "Find answers \"not found\" with null. Get throws instead, and TryGet returns false."),
            new QuizQuestion(
                "Where should a public method check its arguments for null?",
                null,
                ["At the start, before it stores or uses them", "Just before each place it uses them", "Nowhere: the types already promise it", "At the end, before it returns"],
                0,
                "Check once at the door. Afterwards the code inside can trust the types. Callers with warnings off, or a careless !, can still pass null, so the check still matters."),
            new QuizQuestion(
                "Why is `bool? IsDone(string id)` a poor design when null means \"never taken\"?",
                null,
                ["null hides a third state that callers have to know about, where an enum would name it", "bool? can't be returned from a method", "It's slower than bool", "Nullable value types can't be compared"],
                0,
                "When null means something specific, give it a name. QuestState.NotTaken says what it means."),
            new QuizQuestion(
                "When is a `?` on a property the right choice?",
                null,
                ["When having no value is a real, normal state, such as no title yet", "Whenever the compiler warns about the property", "On every property, just in case", "Never: nullable properties are bad design"],
                0,
                "Not-null is the default. Use ? only where nothing is a state the callers must handle."),
        ],
        RecapCards =
        [
            new RecapCard("2.13.9.c1", "What should a method that returns many things return when there are none?", "An empty array, return [];, never null, so callers can loop, count and join with no checks."),
            new RecapCard("2.13.9.c2", "Find, TryFind and Get: what does each promise?", "Find returns T?, null when missing. TryFind returns bool, with the value in an out marked [NotNullWhen(true)]. Get returns T and throws when it's missing."),
            new RecapCard("2.13.9.c3", "Where do nulls come from, and where should you stop them?", "Mostly from outside: input, files and older code. Convert them at the boundary and check arguments at the door, so the inside of your code is null-free."),
            new RecapCard("2.13.9.c4", "When should a member be nullable?", "Only when nothing is a real state callers must handle, like no title or no target. Everything else is non-null by default."),
        ],
    };
}
