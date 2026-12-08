namespace Sharpen.Core.Learning.Content;

/// <summary>
/// Unit 3.3, Other collections: Queue&lt;T&gt;, first in, first out; Stack&lt;T&gt;, last in, first out;
/// PriorityQueue&lt;TElement, TPriority&gt;, lowest priority first; LinkedList&lt;T&gt; and its nodes; immutable collections from
/// System.Collections.Immutable; frozen collections from System.Collections.Frozen; and how to choose between every
/// collection so far, ending with the turn order. It's for someone who has finished Parts 1 and 2 and units 3.1 and 3.2,
/// and uses no delegates, lambdas or LINQ, which come later in Part 3. Every program prints the same thing on every run:
/// priority queues never have to choose between equal priorities, and dictionaries and sets are sorted or looked up by
/// key before anything is printed.
/// </summary>
internal static class Unit_3_3
{
    public static IReadOnlyList<LessonContent> Lessons { get; } =
    [
        QueueFirstInFirstOut(),
        StackLastInFirstOut(),
        PriorityQueueMostUrgentFirst(),
        LinkedLists(),
        ImmutableCollections(),
        FrozenCollections(),
        ChoosingACollection(),
        ProjectTheTurnOrder(),
    ];

    private static LessonContent QueueFirstInFirstOut() => new()
    {
        LessonId = "3.3.1",
        Concept = """
            Some jobs are done in the order they were asked for. Orders at the inn's kitchen, travellers at the ferry, work left with the smith: the first one in is the first one dealt with. A **queue** is a collection where items leave in the order they arrived, like people waiting in line. That rule has a name, **FIFO**: first in, first out. The first item added is the first one taken out. .NET's queue is `Queue<T>`.

            **Why you'd want it.** You could keep the kitchen's orders in a list, adding with Add and serving with `orders[0]` and `RemoveAt(0)`. It works, but nothing stops other code from serving an order from the middle, and every RemoveAt(0) moves all the items behind it along (lesson 3.1.4). A queue can only do the two things a line is for: join at the back, leave from the front. Its type also tells anyone reading the code that orders are served in turn.

            Think of the line at the ferry. Newcomers join at the back, and the ferryman takes whoever is at the front. Nobody pushes in, and he can see who's next without letting them aboard yet.

            **A queue in action:**

            ```
            Queue<string> orders = new();
            orders.Enqueue("stew");
            orders.Enqueue("ale");
            orders.Enqueue("bread");

            Console.WriteLine(orders.Dequeue());
            Console.WriteLine(orders.Peek());
            Console.WriteLine($"{orders.Count} orders waiting");
            ```

            ```text
            stew
            ale
            2 orders waiting
            ```

            **Piece by piece:**

            - `Queue<string>` is a queue of strings. Like List<T>, it's a generic class from System.Collections.Generic, so it needs no using directive. `new()` makes an empty one (lesson 2.1.3).
            - `Enqueue` puts an item on the back of the queue. After three of them, stew is at the front and bread at the back.
            - `Dequeue` takes the item at the front out of the queue and gives it back: stew, the first one in.
            - `Peek` gives back the item at the front without taking it out. Ale is next, and it stays in the queue.
            - `Count` is how many items are waiting, as it is for a list.

            **Serving until it's empty.** The usual shape is a while loop that runs while anything is left. Each turn takes one item off the front, so Count goes down, and the loop ends when the queue is empty:

            ```
            while (orders.Count > 0)
            {
                string order = orders.Dequeue();
                Console.WriteLine($"Serving {order}");
            }
            ```

            **Taking one, if there is one.** `TryDequeue` is the safe way when the queue might be empty. It's shaped like TryGetValue (lesson 3.2.3): it gives back true and hands over the front item through an out argument, or gives back false if there's nothing there.

            ```
            if (orders.TryDequeue(out string? next))
            {
                Console.WriteLine($"Serving {next}");
            }
            else
            {
                Console.WriteLine("No orders.");
            }
            ```

            `TryPeek(out ...)` does the same without taking the item out.

            **Looking without taking.** foreach walks a queue from the front to the back, and string.Join works on it too, but neither takes anything out. `Contains` says whether an item is waiting anywhere in the line. There's no index, though: a queue only lets you at its front.

            **Making one from an array.** `new Queue<string>(arrivals)` makes a queue holding the array's items in order, with the first at the front. A queue has no Add method, so the square brackets that fill a list with items can't fill a queue.

            **The rules:**

            1. `Enqueue(item)` puts an item on the back; `Dequeue()` takes the front one out and gives it back.
            2. `Peek()` gives back the front item and leaves it there.
            3. Count says how many are waiting. Serve them all with `while (queue.Count > 0)`.
            4. `TryDequeue` and `TryPeek` give back false, instead of stopping the program, when the queue is empty.
            5. foreach and string.Join go from front to back, and take nothing out.

            **Common mistakes:**

            - Dequeue or Peek on an empty queue. It stops the program with an InvalidOperationException: Queue empty. Check Count first, or use TryDequeue.
            - Peek in a loop where you meant Dequeue. Peek takes nothing out, so Count never goes down and the loop never ends.
            - `orders.Add("pie");` is **CS1061**, which says 'Queue<string>' does not contain a definition for 'Add'. A queue joins with Enqueue.
            - `orders[0]` is **CS0021**, Cannot apply indexing with [] to an expression of type 'Queue<string>'. Peek reads the front.
            - Dequeue inside a foreach over the same queue. It stops with an InvalidOperationException, Collection was modified, as a list does (lesson 3.1.7). Use the while loop.
            """,
        UnderTheHood = """
            **A ring of places.** A Queue<T> keeps its items in an ordinary array, as a list does, but it remembers two places in it: the head, where the front item is, and the tail, where the next item will go. Enqueue writes at the tail and moves the tail on by one. Dequeue reads at the head and moves the head on by one. Nothing else moves. When the tail reaches the end of the array and there's room at the start, it carries on from index 0, so the places are used round and round, like the seats of a roundabout.

            **Why it beats a list.** `RemoveAt(0)` on a list of 10,000 items moves 9,999 items back one place (lesson 3.1.4). Dequeue moves none: it just moves the head along. So serving the front of a queue takes the same time whether 3 are waiting or 3 million.

            **Growing.** When every place is full, the queue makes a bigger array and copies its items across, front first, the way a list grows (lesson 3.1.8). `new Queue<string>(100)` starts with room for 100, as a list can.

            **Letting go.** When Dequeue hands back an object, it also clears the place it read from. So once an order is served and nothing else refers to it, the garbage collector can reclaim it (lesson 2.11.2).

            **A version number.** Like a list, a queue counts every change, and the helper foreach uses checks that count at every step. That's why changing a queue inside a foreach over it stops the program at the next step.
            """,
        Examples =
        [
            new WorkedExample(
                "The inn's kitchen",
                """
                Queue<string> orders = new();
                orders.Enqueue("stew");
                orders.Enqueue("ale");
                orders.Enqueue("bread");
                Console.WriteLine($"{orders.Count} orders, first up: {orders.Peek()}");

                while (orders.Count > 0)
                {
                    string order = orders.Dequeue();
                    Console.WriteLine($"Serving {order}");
                }

                Console.WriteLine("The kitchen is quiet.");
                """,
                """
                This prints:

                ```text
                3 orders, first up: stew
                Serving stew
                Serving ale
                Serving bread
                The kitchen is quiet.
                ```

                Three Enqueues line the orders up, first at the front. Peek reads the front without taking it, so Count is still 3 when the loop starts. Each turn of the loop Dequeues one order, the oldest left, so they come out in exactly the order they went in. When the last one is served, Count is 0 and the loop ends.

                **Try this:** change `Dequeue()` in the loop to `Peek()`. The program prints Serving stew over and over, because nothing ever leaves the queue. Stop it with the Stop button.
                """),
            new WorkedExample(
                "The ferry takes two",
                """
                string[] arrivals = ["Ayla", "Bram", "Cole", "Dara", "Wren"];
                Queue<string> line = new Queue<string>(arrivals);
                int trip = 1;

                while (line.Count > 0)
                {
                    string first = line.Dequeue();
                    if (line.TryDequeue(out string? second))
                    {
                        Console.WriteLine($"Trip {trip}: {first} and {second}");
                    }
                    else
                    {
                        Console.WriteLine($"Trip {trip}: {first} alone");
                    }

                    trip++;
                }
                """,
                """
                This prints:

                ```text
                Trip 1: Ayla and Bram
                Trip 2: Cole and Dara
                Trip 3: Wren alone
                ```

                `new Queue<string>(arrivals)` lines the travellers up in the array's order. The loop runs while anyone is waiting, so Dequeue for the first passenger is always safe. The second might not be there, so it's taken with TryDequeue: on the last trip only Wren is left, TryDequeue gives back false, and she crosses alone.

                **Try this:** add `"Finn"` to the end of the array. Now the third trip carries Wren and Finn.
                """),
            new WorkedExample(
                "Back of the line",
                """
                Queue<(string Name, int Hurt)> patients = new();
                patients.Enqueue(("Bram", 4));
                patients.Enqueue(("Ayla", 12));
                patients.Enqueue(("Cole", 6));

                while (patients.Count > 0)
                {
                    var (name, hurt) = patients.Dequeue();
                    int left = hurt - 5;
                    if (left > 0)
                    {
                        Console.WriteLine($"{name} goes to the back, {left} still to heal.");
                        patients.Enqueue((name, left));
                    }
                    else
                    {
                        Console.WriteLine($"{name} is healed.");
                    }
                }
                """,
                """
                This prints:

                ```text
                Bram is healed.
                Ayla goes to the back, 7 still to heal.
                Cole goes to the back, 1 still to heal.
                Ayla goes to the back, 2 still to heal.
                Cole is healed.
                Ayla is healed.
                ```

                The healer heals 5 at each visit. Each item is a tuple (lesson 1.16.5) of a name and how much healing they still need, and Dequeue's answer is deconstructed into two variables (lesson 1.16.6). Anyone who still needs more joins the back of the line again with the smaller number, so everyone gets a turn before anyone gets a second one. That's fair, and it's what a queue is for.

                **Try this:** make the healer heal 10 at each visit instead of 5. Only Ayla needs a second visit now.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Queue<string> line = new();
                line.Enqueue("Ayla");
                line.Enqueue("Bram");
                line.Dequeue();
                line.Enqueue("Cole");
                Console.WriteLine(line.Dequeue());
                Console.WriteLine(line.Count);
                """,
                "What does this print?",
                ["Bram, then 1", "Cole, then 1", "Ayla, then 2", "Bram, then 2"],
                0,
                "The first Dequeue takes Ayla. Cole joins behind Bram, so the second Dequeue takes Bram, leaving only Cole."),
            new PredictQuestion(
                """
                Queue<int> rolls = new();
                rolls.Enqueue(4);
                rolls.Enqueue(6);
                Console.WriteLine(rolls.Peek());
                Console.WriteLine(rolls.Peek());
                Console.WriteLine(rolls.Count);
                """,
                "What does this print, line by line?",
                ["4, 4, 2", "4, 6, 0", "6, 6, 2", "4, 6, 2"],
                0,
                "Peek gives back the front item without taking it out, so it gives 4 both times, and both rolls are still waiting."),
            new PredictQuestion(
                """
                string[] jobs = ["shoe the horse", "mend the gate", "sharpen the axe"];
                Queue<string> work = new Queue<string>(jobs);
                work.Dequeue();
                Console.WriteLine(string.Join(", ", work));
                """,
                "What does this print?",
                ["mend the gate, sharpen the axe", "shoe the horse, mend the gate", "shoe the horse, mend the gate, sharpen the axe", "sharpen the axe, mend the gate"],
                0,
                "The array's first item is at the front, so Dequeue takes the horseshoeing. string.Join then lists what's left, front to back."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "3.3.1.e1",
                Tier = ExerciseTier.Core,
                Title = "Orders up",
                Prompt = """
                    Write a program that makes an empty `Queue<string>` called `orders`, Enqueues `stew`, `pie` and `cider`, then serves them all with a while loop that runs while Count is more than 0. Last, print `All served.`:

                    ```text
                    Serving stew
                    Serving pie
                    Serving cider
                    All served.
                    ```
                    """,
                ExpectedOutput = "Serving stew\nServing pie\nServing cider\nAll served.",
                MustContain = ["Queue<string>", ".Enqueue(", ".Dequeue()", "while ("],
                MustNotContain = ["Serving stew", "Serving pie"],
                Hint = "Queue<string> orders = new(); makes it. Inside while (orders.Count > 0), Dequeue one order into a variable and print it with $\"Serving {order}\".",
                Solution = """
                    Queue<string> orders = new();
                    orders.Enqueue("stew");
                    orders.Enqueue("pie");
                    orders.Enqueue("cider");

                    while (orders.Count > 0)
                    {
                        string order = orders.Dequeue();
                        Console.WriteLine($"Serving {order}");
                    }

                    Console.WriteLine("All served.");
                    """,
            },
            new Exercise
            {
                Id = "3.3.1.e2",
                Tier = ExerciseTier.Core,
                Title = "Who's next at the ferry",
                Prompt = """
                    Write a program that makes a `Queue<string>` called `line` and Enqueues Ayla, Bram and Cole. Print who's next with Peek and how many are waiting. Then Dequeue one, say they board, and print who's next and how many are waiting again:

                    ```text
                    Next: Ayla
                    Waiting: 3
                    Ayla boards.
                    Next: Bram
                    Waiting: 2
                    ```
                    """,
                ExpectedOutput = "Next: Ayla\nWaiting: 3\nAyla boards.\nNext: Bram\nWaiting: 2",
                MustContain = ["Queue<string>", ".Peek()", ".Dequeue()", ".Count"],
                MustNotContain = ["Next: Bram", "Waiting: 2", "Ayla boards"],
                Hint = "Peek reads the front and leaves it there; Dequeue takes it out and gives it back, so you can print its name: $\"{line.Dequeue()} boards.\".",
                Solution = """
                    Queue<string> line = new();
                    line.Enqueue("Ayla");
                    line.Enqueue("Bram");
                    line.Enqueue("Cole");

                    Console.WriteLine($"Next: {line.Peek()}");
                    Console.WriteLine($"Waiting: {line.Count}");

                    string boarding = line.Dequeue();
                    Console.WriteLine($"{boarding} boards.");
                    Console.WriteLine($"Next: {line.Peek()}");
                    Console.WriteLine($"Waiting: {line.Count}");
                    """,
            },
            new Exercise
            {
                Id = "3.3.1.e3",
                Tier = ExerciseTier.Core,
                Title = "From a list to a queue",
                Prompt = """
                    This program uses a list as a queue: it reads index 0, then removes it. Change `jobs` to a `Queue<string>`, filled with Enqueue and served with Dequeue. It should still print:

                    ```text
                    The smith will shoe the horse.
                    The smith will mend the gate.
                    The smith will sharpen the axe.
                    ```
                    """,
                StarterCode = """
                    List<string> jobs = [];
                    jobs.Add("shoe the horse");
                    jobs.Add("mend the gate");
                    jobs.Add("sharpen the axe");

                    while (jobs.Count > 0)
                    {
                        string job = jobs[0];
                        jobs.RemoveAt(0);
                        Console.WriteLine($"The smith will {job}.");
                    }
                    """,
                ExpectedOutput = "The smith will shoe the horse.\nThe smith will mend the gate.\nThe smith will sharpen the axe.",
                MustContain = ["Queue<string>", ".Enqueue(", ".Dequeue()"],
                MustNotContain = ["List<", "RemoveAt", "jobs[0]"],
                Hint = "Make it with Queue<string> jobs = new();. Each Add becomes Enqueue, and the two lines that read and remove index 0 become one: string job = jobs.Dequeue();.",
                Solution = """
                    Queue<string> jobs = new();
                    jobs.Enqueue("shoe the horse");
                    jobs.Enqueue("mend the gate");
                    jobs.Enqueue("sharpen the axe");

                    while (jobs.Count > 0)
                    {
                        string job = jobs.Dequeue();
                        Console.WriteLine($"The smith will {job}.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.3.1.e4",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the ferry line",
                Prompt = """
                    Without looking back, write a program that makes a queue from this array with `new Queue<string>(arrivals)`, lets the first two travellers board, one Dequeue each, and then prints who's still waiting, front first, with string.Join:

                    ```
                    string[] arrivals = ["Wren", "Dara", "Cole", "Ayla"];
                    ```

                    ```text
                    Wren boards.
                    Dara boards.
                    Still waiting: Cole, Ayla
                    ```
                    """,
                ExpectedOutput = "Wren boards.\nDara boards.\nStill waiting: Cole, Ayla",
                MustContain = ["new Queue<string>(arrivals)", ".Dequeue()", "string.Join("],
                MustNotContain = ["Cole, Ayla", "Wren boards", "Dara boards"],
                Hint = "Two lines like Console.WriteLine($\"{line.Dequeue()} boards.\"); then string.Join(\", \", line) lists what's left, front to back.",
                Solution = """
                    string[] arrivals = ["Wren", "Dara", "Cole", "Ayla"];
                    Queue<string> line = new Queue<string>(arrivals);

                    Console.WriteLine($"{line.Dequeue()} boards.");
                    Console.WriteLine($"{line.Dequeue()} boards.");
                    Console.WriteLine($"Still waiting: {string.Join(", ", line)}");
                    """,
            },
            new Exercise
            {
                Id = "3.3.1.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Nothing left to forge",
                Prompt = """
                    The smith has two jobs waiting: a `sword` and a `shield`. Write a program that puts them in a queue, then tries to take a job three times with a for loop and TryDequeue. When there's a job, say she forges it; when there isn't, say there's no more work:

                    ```text
                    Forging the sword.
                    Forging the shield.
                    No more jobs today.
                    ```
                    """,
                ExpectedOutput = "Forging the sword.\nForging the shield.\nNo more jobs today.",
                MustContain = ["Queue<string>", "TryDequeue(out", "for ("],
                MustNotContain = ["Forging the sword", "Forging the shield"],
                Hint = "if (jobs.TryDequeue(out string? job)) is true only when there was a job, and then job holds it. The else branch is the empty queue.",
                Solution = """
                    Queue<string> jobs = new();
                    jobs.Enqueue("sword");
                    jobs.Enqueue("shield");

                    for (int i = 0; i < 3; i++)
                    {
                        if (jobs.TryDequeue(out string? job))
                        {
                            Console.WriteLine($"Forging the {job}.");
                        }
                        else
                        {
                            Console.WriteLine("No more jobs today.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.3.1.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Places in line",
                Prompt = """
                    Write a program that makes a queue from this array, then uses foreach to print each traveller with their place in line, counting from 1. Then print whether Dara is waiting, with Contains, and show that nobody left the line, with Count:

                    ```
                    string[] arrivals = ["Ayla", "Bram", "Dara"];
                    ```

                    ```text
                    1. Ayla
                    2. Bram
                    3. Dara
                    Dara is waiting: True
                    Still in line: 3
                    ```
                    """,
                ExpectedOutput = "1. Ayla\n2. Bram\n3. Dara\nDara is waiting: True\nStill in line: 3",
                MustContain = ["Queue<string>", "foreach (", ".Contains(", ".Count"],
                MustNotContain = ["1. Ayla", "Still in line: 3", "waiting: True"],
                Hint = "Keep a counter that starts at 1 and goes up inside the foreach. foreach only looks at the queue, so Count is still 3 afterwards.",
                Solution = """
                    string[] arrivals = ["Ayla", "Bram", "Dara"];
                    Queue<string> line = new Queue<string>(arrivals);

                    int place = 1;
                    foreach (string traveller in line)
                    {
                        Console.WriteLine($"{place}. {traveller}");
                        place++;
                    }

                    Console.WriteLine($"Dara is waiting: {line.Contains("Dara")}");
                    Console.WriteLine($"Still in line: {line.Count}");
                    """,
            },
            new Exercise
            {
                Id = "3.3.1.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The bards take turns",
                Prompt = """
                    Three bards share the stage at the inn, one song at a time. Write a program with a `Queue<(string Name, int Songs)>` holding Lio with 2 songs, Mira with 1 and Tam with 3. While anyone is waiting, take the bard at the front, let them play one song, and print how many they have left. A bard with songs left goes to the back of the line. At the end, print `The bards are done.`:

                    ```text
                    Lio plays, 1 to go.
                    Mira plays, 0 to go.
                    Tam plays, 2 to go.
                    Lio plays, 0 to go.
                    Tam plays, 1 to go.
                    Tam plays, 0 to go.
                    The bards are done.
                    ```
                    """,
                ExpectedOutput = "Lio plays, 1 to go.\nMira plays, 0 to go.\nTam plays, 2 to go.\nLio plays, 0 to go.\nTam plays, 1 to go.\nTam plays, 0 to go.\nThe bards are done.",
                MustContain = ["Queue<(string Name, int Songs)>", ".Dequeue()", ".Enqueue("],
                MustNotContain = ["Lio plays, 1", "Tam plays, 2"],
                Hint = "var (name, songs) = bards.Dequeue(); unpacks the front bard. Work out left = songs - 1, print it, and if left > 0, Enqueue((name, left)) to send them to the back.",
                Solution = """
                    Queue<(string Name, int Songs)> bards = new();
                    bards.Enqueue(("Lio", 2));
                    bards.Enqueue(("Mira", 1));
                    bards.Enqueue(("Tam", 3));

                    while (bards.Count > 0)
                    {
                        var (name, songs) = bards.Dequeue();
                        int left = songs - 1;
                        Console.WriteLine($"{name} plays, {left} to go.");
                        if (left > 0)
                        {
                            bards.Enqueue((name, left));
                        }
                    }

                    Console.WriteLine("The bards are done.");
                    """,
            },
            new Exercise
            {
                Id = "3.3.1.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The ferry with room for three",
                Prompt = """
                    The ferry crosses four times, carrying up to three travellers each trip. Before each trip, that trip's newcomers join the back of the line:

                    ```
                    string[][] arrivals =
                    [
                        ["Ayla", "Bram"],
                        ["Cole", "Dara", "Wren", "Finn"],
                        ["Hal"],
                        [],
                    ];
                    ```

                    Write a program that keeps the line in one `Queue<string>`. For each trip, Enqueue the newcomers, then take up to three from the front into a list of who's aboard. Print the trip number, who's aboard and how many are still waiting, or `nobody to carry` when the ferry crosses empty:

                    ```text
                    Trip 1: Ayla, Bram (0 waiting)
                    Trip 2: Cole, Dara, Wren (1 waiting)
                    Trip 3: Finn, Hal (0 waiting)
                    Trip 4: nobody to carry
                    ```
                    """,
                ExpectedOutput = "Trip 1: Ayla, Bram (0 waiting)\nTrip 2: Cole, Dara, Wren (1 waiting)\nTrip 3: Finn, Hal (0 waiting)\nTrip 4: nobody to carry",
                MustContain = ["Queue<string>", ".Enqueue(", ".Dequeue()"],
                MustNotContain = ["Trip 2: Cole", "1 waiting"],
                Hint = "A for loop over the trips. Inside, a foreach Enqueues arrivals[trip - 1], then while (aboard.Count < 3 && line.Count > 0) moves travellers from the line to the aboard list. Finn waits for trip 3, so he crosses before Hal.",
                Solution = """
                    string[][] arrivals =
                    [
                        ["Ayla", "Bram"],
                        ["Cole", "Dara", "Wren", "Finn"],
                        ["Hal"],
                        [],
                    ];
                    Queue<string> line = new();

                    for (int trip = 1; trip <= arrivals.Length; trip++)
                    {
                        foreach (string traveller in arrivals[trip - 1])
                        {
                            line.Enqueue(traveller);
                        }

                        List<string> aboard = [];
                        while (aboard.Count < 3 && line.Count > 0)
                        {
                            aboard.Add(line.Dequeue());
                        }

                        if (aboard.Count == 0)
                        {
                            Console.WriteLine($"Trip {trip}: nobody to carry");
                        }
                        else
                        {
                            Console.WriteLine($"Trip {trip}: {string.Join(", ", aboard)} ({line.Count} waiting)");
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "3.3.1.d1",
                Prompt = """
                    This program serves three orders and then stops with an InvalidOperationException: Queue empty. Fix it so it serves every order, however many there are, and then prints:

                    ```text
                    Serving stew
                    Serving ale
                    Serving pie
                    All served.
                    ```
                    """,
                BrokenCode = """
                    Queue<string> orders = new();
                    orders.Enqueue("stew");
                    orders.Enqueue("ale");
                    orders.Enqueue("pie");

                    for (int i = 0; i < 4; i++)
                    {
                        Console.WriteLine($"Serving {orders.Dequeue()}");
                    }

                    Console.WriteLine("All served.");
                    """,
                ExpectedOutput = "Serving stew\nServing ale\nServing pie\nAll served.",
                Hint = "The loop always goes round 4 times, but only 3 orders are waiting, and Dequeue on an empty queue stops the program. Loop while there's something left instead.",
                Solution = """
                    Queue<string> orders = new();
                    orders.Enqueue("stew");
                    orders.Enqueue("ale");
                    orders.Enqueue("pie");

                    while (orders.Count > 0)
                    {
                        Console.WriteLine($"Serving {orders.Dequeue()}");
                    }

                    Console.WriteLine("All served.");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does FIFO mean for a queue?",
                null,
                ["First in, first out: the first item added is the first one taken out", "Fast in, fast out: a queue is quicker than a list", "The first item added is the last one taken out", "Items come out in order of their value, smallest first"],
                0,
                "A queue serves items in the order they arrived, like people waiting in line."),
            new QuizQuestion(
                "What's the difference between Dequeue and Peek?",
                null,
                ["Dequeue takes the front item out and gives it back; Peek gives it back and leaves it there", "Dequeue takes the back item; Peek takes the front one", "Peek takes the item out; Dequeue only looks", "There's none: they're two names for the same method"],
                0,
                "Both give you the front item. Only Dequeue removes it, so only Dequeue makes Count go down."),
            new QuizQuestion(
                "What happens here, if the queue is empty?",
                "string next = orders.Dequeue();",
                ["The program stops with an InvalidOperationException: Queue empty", "next is null", "next is an empty string", "It waits until something is added"],
                0,
                "There's no front item to give. Check Count first, or use TryDequeue, which gives back false instead."),
            new QuizQuestion(
                "Why use a Queue<T> instead of a list with RemoveAt(0)?",
                null,
                ["A queue only allows joining at the back and leaving from the front, and Dequeue moves no items, while RemoveAt(0) moves them all", "A queue keeps its items sorted", "A list can't hold strings", "RemoveAt(0) removes the last item"],
                0,
                "The queue's type says what it's for, and serving the front costs the same however long the line is."),
            new QuizQuestion(
                "After this foreach, how many items are in the queue?",
                "string[] names = [\"Ayla\", \"Bram\", \"Cole\"];\nQueue<string> line = new Queue<string>(names);\nforeach (string name in line)\n{\n    Console.WriteLine(name);\n}",
                ["3", "0", "1", "2"],
                0,
                "foreach only looks at each item, front to back. It never takes anything out of the queue."),
        ],
        RecapCards =
        [
            new RecapCard("3.3.1.c1", "What is a queue?", "A collection where items leave in the order they arrived: first in, first out (FIFO). .NET's is Queue<T>."),
            new RecapCard("3.3.1.c2", "What do Enqueue, Dequeue and Peek do?", "Enqueue puts an item on the back. Dequeue takes the front item out and gives it back. Peek gives back the front item and leaves it there."),
            new RecapCard("3.3.1.c3", "How do you take from a queue that might be empty?", "With TryDequeue(out var item), which gives back false when it's empty, or by checking Count > 0 first. Dequeue on an empty queue throws."),
            new RecapCard("3.3.1.c4", "How do you serve everything in a queue?", "while (queue.Count > 0) { var item = queue.Dequeue(); ... }. Each turn takes one off the front, so the loop ends when it's empty."),
        ],
    };

    private static LessonContent StackLastInFirstOut() => new()
    {
        LessonId = "3.3.2",
        Concept = """
            A queue serves the oldest item first. Sometimes you want the newest. The player taps Undo: the move to take back is the last one made. They tap Back: the screen to close is the one opened last. That rule is **LIFO**: last in, first out. The last item added is the first one taken out. .NET's collection for it is `Stack<T>`.

            **Why you'd want it.** Undo, Back, and retracing your steps out of a maze all work newest first. So does the call stack from lesson 1.14.3: each method call goes on top, and the one on top finishes first. Whenever the next thing to deal with is the most recent one, it's a stack.

            Think of the pile of clean plates in the inn's kitchen. Each washed plate goes on top, and the next plate used is taken from the top. The plate at the bottom waits the longest.

            **A stack in action:**

            ```
            Stack<string> screens = new();
            screens.Push("Map");
            screens.Push("Bag");
            screens.Push("Potion");

            Console.WriteLine(screens.Pop());
            Console.WriteLine(screens.Peek());
            Console.WriteLine($"{screens.Count} screens open");
            ```

            ```text
            Potion
            Bag
            2 screens open
            ```

            **Piece by piece:**

            - `Stack<string>` is a stack of strings, another generic class from System.Collections.Generic. `new()` makes an empty one.
            - To **push** is to put an item on top of a Stack<T>, with `Push`. The player opened the map, then the bag, then a potion's details, so Potion is on top.
            - To **pop** is to take the top item off a Stack<T>. `Pop` does it and gives the item back: Potion, the last one pushed.
            - `Peek` gives back the top item without taking it off. Bag is on top now, and stays there.
            - `Count` is how many items the stack holds.

            **The rest is like a queue.** `TryPop(out ...)` and `TryPeek(out ...)` give back false, instead of stopping the program, when the stack is empty. Contains, Clear and Count work as they do on a queue. There's no index and no Add: a stack only lets you at its top.

            **Looking without taking.** foreach and string.Join go from the top down, the order Pop would give: newest first. So `string.Join(", ", screens)` above gives `Bag, Map`.

            **Making one from an array.** `new Stack<string>(rooms)` pushes the array's items in order, first to last. That leaves the last item of the array on top.

            **A word you know already.** The stack in lesson 2.11.2, the memory for the local variables of the methods running now, is named after this idea. Each method call puts its variables on top, and they're cleared, newest first, as each method returns.

            **The rules:**

            1. `Push(item)` puts an item on top; `Pop()` takes the top item off and gives it back.
            2. `Peek()` gives back the top item and leaves it there.
            3. The last item pushed is the first one popped.
            4. `TryPop` and `TryPeek` give back false when the stack is empty.
            5. foreach and string.Join go from the top down, newest first.

            **Common mistakes:**

            - Pop or Peek on an empty stack. It stops the program with an InvalidOperationException: Stack empty. Check Count, or use TryPop.
            - Expecting foreach to give the oldest item first. It gives the newest.
            - Expecting `new Stack<string>(rooms)` to put the array's first item on top. The last item ends up on top.
            - `screens.Enqueue("Map");` is **CS1061**: a stack has Push, not Enqueue. When the oldest should come out first, you wanted a queue.
            - `screens[0]` is **CS0021**, Cannot apply indexing with [] to an expression of type 'Stack<string>'. Peek reads the top.
            """,
        UnderTheHood = """
            **An array, used from the end.** A Stack<T> keeps its items in an array with a count, like a list. Push writes the new item at index Count and adds one to Count. Pop takes one off Count and reads the item at that index. Only the end of the array is ever touched, so nothing moves, and Push and Pop take the same time however big the stack is. When the array is full, Push makes a bigger one and copies the items across, as a list does (lesson 3.1.8).

            **A list could do it, too.** Add, `list[^1]` and `RemoveAt(list.Count - 1)` make a list behave like a stack, and they're quick, because the end of a list is the cheap end (lesson 3.1.4). Stack<T> is still the better choice: it can only do what a stack does, and its name tells the reader how it's used.

            **The call stack is a stack.** When a method calls another, the runtime pushes a stack frame for it (lesson 1.14.3), and when it returns, the frame is popped. Recursion that never reaches its base case keeps pushing frames and never pops them, which is a stack overflow (lesson 1.14.4). Many recursive methods can be written with a Stack<T> of your own instead: push the work still to do, then pop and do it until the stack is empty. That's an iterative solution (lesson 1.14.5).

            **Undo and redo.** Games and editors usually keep two stacks. Each action is pushed onto the undo stack. Undo pops it and pushes it onto the redo stack; Redo pops it back. A new action clears the redo stack, because the future it remembered is gone.
            """,
        Examples =
        [
            new WorkedExample(
                "Closing the screens",
                """
                Stack<string> screens = new();
                screens.Push("Map");
                screens.Push("Bag");
                screens.Push("Potion");
                Console.WriteLine($"On top: {screens.Peek()}");

                while (screens.Count > 0)
                {
                    Console.WriteLine($"Closing {screens.Pop()}");
                }

                Console.WriteLine("Back to the game.");
                """,
                """
                This prints:

                ```text
                On top: Potion
                Closing Potion
                Closing Bag
                Closing Map
                Back to the game.
                ```

                The screens were opened Map, Bag, Potion, and they close Potion, Bag, Map: the reverse order. That's LIFO. Peek reads the top without taking it, so all three are still open when the loop starts, and each Pop takes one off the top until none are left.

                **Try this:** push a fourth screen, `"Recipe"`, after the potion. It's on top now, so it closes first.
                """),
            new WorkedExample(
                "Undo",
                """
                string[] walked = ["north", "east", "east", "south"];
                Stack<string> moves = new();

                foreach (string move in walked)
                {
                    moves.Push(move);
                    Console.WriteLine($"You go {move}.");
                }

                for (int i = 0; i < 2; i++)
                {
                    Console.WriteLine($"Undo: you step back from going {moves.Pop()}.");
                }

                Console.WriteLine($"Moves kept: {string.Join(", ", moves)}");
                """,
                """
                This prints:

                ```text
                You go north.
                You go east.
                You go east.
                You go south.
                Undo: you step back from going south.
                Undo: you step back from going east.
                Moves kept: east, north
                ```

                Each move is pushed as it's made, so the newest is always on top. The first undo pops south, the last move; the second pops the east before it. string.Join lists what's left from the top down, so it says east before north, although north was first. A stack shows its newest item first.

                **Try this:** change the for loop to undo 4 times. Every move is taken back, and the last line says `Moves kept: ` with nothing after it.
                """),
            new WorkedExample(
                "Running back out",
                """
                string[] path = ["gate", "hall", "stair", "crypt"];
                Stack<string> trail = new Stack<string>(path);

                Console.WriteLine($"The floor shakes in the {trail.Peek()}. Run!");
                while (trail.TryPop(out string? room))
                {
                    Console.WriteLine($"Back through the {room}");
                }

                Console.WriteLine("You burst out into the daylight.");
                """,
                """
                This prints:

                ```text
                The floor shakes in the crypt. Run!
                Back through the crypt
                Back through the stair
                Back through the hall
                Back through the gate
                You burst out into the daylight.
                ```

                `new Stack<string>(path)` pushes the rooms in the order the hero walked them, so the crypt, pushed last, is on top. Popping retraces the path backwards, the only way out of a dungeon. `while (trail.TryPop(out string? room))` pops until TryPop gives back false, which happens once the stack is empty, so the loop needs no Count check.

                **Try this:** make the trail with `new Stack<string>()` and push the rooms yourself in a foreach. The output doesn't change: the constructor does exactly that.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Stack<int> pile = new();
                pile.Push(1);
                pile.Push(2);
                pile.Push(3);
                pile.Pop();
                pile.Push(4);
                Console.WriteLine(pile.Pop());
                Console.WriteLine(pile.Peek());
                """,
                "What does this print, line by line?",
                ["4, then 2", "1, then 2", "4, then 3", "3, then 4"],
                0,
                "The first Pop takes 3 off the top. 4 goes on top of 2, so the next Pop gives 4, and 2 is left on top for Peek."),
            new PredictQuestion(
                """
                string[] rooms = ["gate", "hall", "vault"];
                Stack<string> trail = new Stack<string>(rooms);
                Console.WriteLine(trail.Peek());
                Console.WriteLine(string.Join(", ", trail));
                """,
                "What does this print?",
                ["vault, then vault, hall, gate", "gate, then gate, hall, vault", "vault, then gate, hall, vault", "gate, then vault, hall, gate"],
                0,
                "The constructor pushes gate, then hall, then vault, so vault is on top. string.Join goes from the top down."),
            new PredictQuestion(
                """
                Stack<string> spells = new();
                spells.Push("spark");
                Console.WriteLine(spells.TryPop(out string? first));
                Console.WriteLine(spells.TryPop(out string? second));
                Console.WriteLine(spells.Count);
                """,
                "What does this print, line by line?",
                ["True, False, 0", "True, True, 0", "False, False, 1", "It stops with an InvalidOperationException on the second TryPop"],
                0,
                "The first TryPop takes the spark and gives back true. The stack is then empty, so the second gives back false instead of stopping the program."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "3.3.2.e1",
                Tier = ExerciseTier.Core,
                Title = "A pile of plates",
                Prompt = """
                    Write a program that makes an empty `Stack<string>` called `plates` and pushes `blue plate`, `red plate` and `white plate`, in that order. Then wash them all with a while loop that pops one at a time while Count is more than 0, and print `Every plate is clean.`:

                    ```text
                    Washing the white plate
                    Washing the red plate
                    Washing the blue plate
                    Every plate is clean.
                    ```
                    """,
                ExpectedOutput = "Washing the white plate\nWashing the red plate\nWashing the blue plate\nEvery plate is clean.",
                MustContain = ["Stack<string>", ".Push(", ".Pop()", "while ("],
                MustNotContain = ["Washing the white", "Washing the blue"],
                Hint = "Push them blue, red, white, and white ends up on top. Inside while (plates.Count > 0), print $\"Washing the {plates.Pop()}\".",
                Solution = """
                    Stack<string> plates = new();
                    plates.Push("blue plate");
                    plates.Push("red plate");
                    plates.Push("white plate");

                    while (plates.Count > 0)
                    {
                        Console.WriteLine($"Washing the {plates.Pop()}");
                    }

                    Console.WriteLine("Every plate is clean.");
                    """,
            },
            new Exercise
            {
                Id = "3.3.2.e2",
                Tier = ExerciseTier.Core,
                Title = "What's on top",
                Prompt = """
                    Write a program that makes a `Stack<string>` called `screens`, pushes `Map` and then `Bag`, and prints what's showing, with Peek, and how many are open. Then Pop one, saying it closes, and print what's showing and how many are open again:

                    ```text
                    Showing: Bag
                    Open: 2
                    Closing Bag
                    Showing: Map
                    Open: 1
                    ```
                    """,
                ExpectedOutput = "Showing: Bag\nOpen: 2\nClosing Bag\nShowing: Map\nOpen: 1",
                MustContain = ["Stack<string>", ".Peek()", ".Pop()", ".Count"],
                MustNotContain = ["Showing: Map", "Closing Bag", "Open: 1"],
                Hint = "Peek reads the top and leaves it; Pop takes it off and gives it back, so $\"Closing {screens.Pop()}\" both closes it and prints its name.",
                Solution = """
                    Stack<string> screens = new();
                    screens.Push("Map");
                    screens.Push("Bag");

                    Console.WriteLine($"Showing: {screens.Peek()}");
                    Console.WriteLine($"Open: {screens.Count}");

                    Console.WriteLine($"Closing {screens.Pop()}");
                    Console.WriteLine($"Showing: {screens.Peek()}");
                    Console.WriteLine($"Open: {screens.Count}");
                    """,
            },
            new Exercise
            {
                Id = "3.3.2.e3",
                Tier = ExerciseTier.Core,
                Title = "From a list to a stack",
                Prompt = """
                    This program uses a list as a stack: it reads the last item with `^1` and removes it. Change `spells` to a `Stack<string>`, filled with Push and emptied with Pop. It should still print:

                    ```text
                    Unweaving ward
                    Unweaving frost
                    Unweaving spark
                    ```
                    """,
                StarterCode = """
                    List<string> spells = [];
                    spells.Add("spark");
                    spells.Add("frost");
                    spells.Add("ward");

                    while (spells.Count > 0)
                    {
                        string last = spells[^1];
                        spells.RemoveAt(spells.Count - 1);
                        Console.WriteLine($"Unweaving {last}");
                    }
                    """,
                ExpectedOutput = "Unweaving ward\nUnweaving frost\nUnweaving spark",
                MustContain = ["Stack<string>", ".Push(", ".Pop()"],
                MustNotContain = ["List<", "RemoveAt", "[^1]"],
                Hint = "Make it with Stack<string> spells = new();. Each Add becomes Push, and the two lines that read and remove the last item become one: string last = spells.Pop();.",
                Solution = """
                    Stack<string> spells = new();
                    spells.Push("spark");
                    spells.Push("frost");
                    spells.Push("ward");

                    while (spells.Count > 0)
                    {
                        string last = spells.Pop();
                        Console.WriteLine($"Unweaving {last}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.3.2.e4",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: words backwards",
                Prompt = """
                    The ghost speaks backwards. Without looking back, write a program that pushes each word of this array onto a stack, then pops them all into a list, and prints the list with a space between the words:

                    ```
                    string[] words = ["the", "gate", "opens", "slowly"];
                    ```

                    ```text
                    slowly opens gate the
                    ```
                    """,
                ExpectedOutput = "slowly opens gate the",
                MustContain = ["Stack<string>", ".Push(", ".Pop()"],
                MustNotContain = ["slowly opens", "Array.Reverse", ".Reverse("],
                Hint = "A foreach pushes every word. Then while the stack has anything in it, Add what Pop gives back to a List<string>, and print it with string.Join(\" \", ...).",
                Solution = """
                    string[] words = ["the", "gate", "opens", "slowly"];
                    Stack<string> pile = new();
                    foreach (string word in words)
                    {
                        pile.Push(word);
                    }

                    List<string> backwards = [];
                    while (pile.Count > 0)
                    {
                        backwards.Add(pile.Pop());
                    }

                    Console.WriteLine(string.Join(" ", backwards));
                    """,
            },
            new Exercise
            {
                Id = "3.3.2.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Nothing to undo",
                Prompt = """
                    The hero has moved `north` and then `west`. Write a program that pushes both moves onto a stack, then tries to undo three times with a for loop and TryPop. Each time there's a move, say which one was undone; when there isn't, say there's nothing to undo:

                    ```text
                    Undid west
                    Undid north
                    Nothing to undo.
                    ```
                    """,
                ExpectedOutput = "Undid west\nUndid north\nNothing to undo.",
                MustContain = ["Stack<string>", "TryPop(out", "for ("],
                MustNotContain = ["Undid west", "Undid north"],
                Hint = "if (moves.TryPop(out string? move)) is true only when there was a move to take back, and then move holds it.",
                Solution = """
                    Stack<string> moves = new();
                    moves.Push("north");
                    moves.Push("west");

                    for (int i = 0; i < 3; i++)
                    {
                        if (moves.TryPop(out string? move))
                        {
                            Console.WriteLine($"Undid {move}");
                        }
                        else
                        {
                            Console.WriteLine("Nothing to undo.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.3.2.e6",
                Tier = ExerciseTier.Stretch,
                Title = "The line turned round",
                Prompt = """
                    The ferryman wants the line the other way round. Write a program that makes a queue from this array, prints it, then moves everyone from the queue onto a stack and from the stack back into the queue, and prints it again:

                    ```
                    string[] arrivals = ["Ayla", "Bram", "Cole", "Dara"];
                    ```

                    ```text
                    Before: Ayla, Bram, Cole, Dara
                    After: Dara, Cole, Bram, Ayla
                    ```
                    """,
                ExpectedOutput = "Before: Ayla, Bram, Cole, Dara\nAfter: Dara, Cole, Bram, Ayla",
                MustContain = ["Queue<string>", "Stack<string>", ".Push(", ".Enqueue("],
                MustNotContain = ["Dara, Cole", "Reverse"],
                Hint = "Two while loops. The first Dequeues every traveller and Pushes them, so the last to leave the queue is on top. The second Pops every one and Enqueues them, so the top of the stack is the new front.",
                Solution = """
                    string[] arrivals = ["Ayla", "Bram", "Cole", "Dara"];
                    Queue<string> line = new Queue<string>(arrivals);
                    Console.WriteLine($"Before: {string.Join(", ", line)}");

                    Stack<string> turned = new();
                    while (line.Count > 0)
                    {
                        turned.Push(line.Dequeue());
                    }

                    while (turned.Count > 0)
                    {
                        line.Enqueue(turned.Pop());
                    }

                    Console.WriteLine($"After: {string.Join(", ", line)}");
                    """,
            },
            new Exercise
            {
                Id = "3.3.2.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Back through the menus",
                Prompt = """
                    Write a program that keeps the open screens in a stack and reads commands until the player types `done`, printing `Command?` before each one:

                    - `open NAME` pushes the screen and prints `Showing NAME`.
                    - `back` closes the top screen and prints `Back to NAME` with the screen now on top, or `Back to the game` if none are left. With nothing open, it prints `Nothing to close.`
                    - anything else prints `Try open NAME, back or done.`

                    If the player types `open Map`, `open Bag`, `open Potion`, `back`, `back`, `back`, `back` and `done`, it prints:

                    ```text
                    Command?
                    Showing Map
                    Command?
                    Showing Bag
                    Command?
                    Showing Potion
                    Command?
                    Back to Bag
                    Command?
                    Back to Map
                    Command?
                    Back to the game
                    Command?
                    Nothing to close.
                    Command?
                    ```
                    """,
                ExpectedOutput = "Command?\nShowing Map\nCommand?\nShowing Bag\nCommand?\nShowing Potion\nCommand?\nBack to Bag\nCommand?\nBack to Map\nCommand?\nBack to the game\nCommand?\nNothing to close.\nCommand?",
                Input = ["open Map", "open Bag", "open Potion", "back", "back", "back", "back", "done"],
                MustContain = ["Stack<string>", "Console.ReadLine()", ".Push(", ".Pop()"],
                MustNotContain = ["Back to Bag", "Showing Map"],
                Hint = "A while (true) loop that breaks on done. For open, Substring(5) is the name. For back, check Count first; after the Pop, TryPeek says whether a screen is still open, and gives you its name.",
                Solution = """
                    Stack<string> screens = new();

                    while (true)
                    {
                        Console.WriteLine("Command?");
                        string line = Console.ReadLine() ?? "done";
                        if (line == "done")
                        {
                            break;
                        }

                        if (line.StartsWith("open "))
                        {
                            string screen = line.Substring(5);
                            screens.Push(screen);
                            Console.WriteLine($"Showing {screen}");
                        }
                        else if (line == "back")
                        {
                            if (screens.Count == 0)
                            {
                                Console.WriteLine("Nothing to close.");
                            }
                            else
                            {
                                screens.Pop();
                                if (screens.TryPeek(out string? top))
                                {
                                    Console.WriteLine($"Back to {top}");
                                }
                                else
                                {
                                    Console.WriteLine("Back to the game");
                                }
                            }
                        }
                        else
                        {
                            Console.WriteLine("Try open NAME, back or done.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.3.2.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The rune seals",
                Prompt = """
                    A seal on the crypt door is a row of runes: `(`, `[` and `{` open a ward, and `)`, `]` and `}` close one. A seal holds only if every ward is closed by its own partner, and the ward opened most recently is always the next one closed. `([])` holds. `([)]` breaks, because the `[` was opened last but the `)` tries to close the `(`. A seal with wards left open, or a closer with nothing open, breaks too.

                    Write a program with a method `bool Holds(string seal)` that checks a seal with a `Stack<char>`: push each opener; for each closer, pop the most recent opener and check it's the right partner. Check these seals:

                    ```
                    string[] seals = ["([])", "([)]", "{[()()]}", "((", "())"];
                    ```

                    ```text
                    ([]) holds
                    ([)] breaks
                    {[()()]} holds
                    (( breaks
                    ()) breaks
                    ```
                    """,
                ExpectedOutput = "([]) holds\n([)] breaks\n{[()()]} holds\n(( breaks\n()) breaks",
                MustContain = ["Stack<char>", ".Push(", "bool Holds(string seal)"],
                MustNotContain = ["([]) holds", "(( breaks"],
                Hint = "foreach (char rune in seal). An opener is pushed. For a closer, TryPop gives back false when nothing is open, which breaks the seal; otherwise compare what it popped with the opener that closer needs. At the end, the seal holds only if the stack is empty.",
                Solution = """
                    string[] seals = ["([])", "([)]", "{[()()]}", "((", "())"];

                    foreach (string seal in seals)
                    {
                        string verdict = Holds(seal) ? "holds" : "breaks";
                        Console.WriteLine($"{seal} {verdict}");
                    }

                    bool Holds(string seal)
                    {
                        Stack<char> open = new();
                        foreach (char rune in seal)
                        {
                            if (rune == '(' || rune == '[' || rune == '{')
                            {
                                open.Push(rune);
                            }
                            else if (!open.TryPop(out char last) || last != OpenerFor(rune))
                            {
                                return false;
                            }
                        }

                        return open.Count == 0;
                    }

                    char OpenerFor(char closer) => closer switch
                    {
                        ')' => '(',
                        ']' => '[',
                        _ => '{',
                    };
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "3.3.2.d1",
                Prompt = """
                    The player taps Undo three times, but only two moves were made, and the program stops with an InvalidOperationException: Stack empty. Fix it so a tap with nothing left to undo says so, and it prints:

                    ```text
                    Undid east
                    Undid north
                    Nothing left to undo.
                    ```
                    """,
                BrokenCode = """
                    Stack<string> moves = new();
                    moves.Push("north");
                    moves.Push("east");

                    for (int tap = 0; tap < 3; tap++)
                    {
                        Console.WriteLine($"Undid {moves.Pop()}");
                    }
                    """,
                ExpectedOutput = "Undid east\nUndid north\nNothing left to undo.",
                Hint = "Pop on an empty stack stops the program. TryPop gives back false instead, so an if around it can choose what to print.",
                Solution = """
                    Stack<string> moves = new();
                    moves.Push("north");
                    moves.Push("east");

                    for (int tap = 0; tap < 3; tap++)
                    {
                        if (moves.TryPop(out string? move))
                        {
                            Console.WriteLine($"Undid {move}");
                        }
                        else
                        {
                            Console.WriteLine("Nothing left to undo.");
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "3.3.2.d2",
                Prompt = """
                    This program should show the hero's path from where they started, oldest room first, but it prints the rooms the wrong way round. Keep the trail as a stack, and fix the printing so it shows:

                    ```text
                    Your path so far: gate, hall, vault
                    You stand in the vault.
                    ```
                    """,
                BrokenCode = """
                    Stack<string> trail = new();
                    trail.Push("gate");
                    trail.Push("hall");
                    trail.Push("vault");

                    Console.WriteLine($"Your path so far: {string.Join(", ", trail)}");
                    Console.WriteLine($"You stand in the {trail.Peek()}.");
                    """,
                ExpectedOutput = "Your path so far: gate, hall, vault\nYou stand in the vault.",
                Hint = "string.Join gives a stack's items from the top down, newest first. Copy them into a list with new List<string>(trail), turn the list round with its Reverse method (lesson 3.1.6), and join that.",
                Solution = """
                    Stack<string> trail = new();
                    trail.Push("gate");
                    trail.Push("hall");
                    trail.Push("vault");

                    List<string> path = new List<string>(trail);
                    path.Reverse();
                    Console.WriteLine($"Your path so far: {string.Join(", ", path)}");
                    Console.WriteLine($"You stand in the {trail.Peek()}.");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does LIFO mean for a stack?",
                null,
                ["Last in, first out: the last item added is the first one taken out", "Last in, last out: items leave in the order they arrived", "The largest item comes out first", "Items can be taken from anywhere in the stack"],
                0,
                "A stack works like a pile of plates: the plate put on last is the first one taken off."),
            new QuizQuestion(
                "What does this print?",
                "Stack<string> s = new();\ns.Push(\"a\");\ns.Push(\"b\");\ns.Push(\"c\");\nConsole.WriteLine(s.Pop());",
                ["c", "a", "b", "abc"],
                0,
                "c was pushed last, so it's on top, and Pop takes the top item."),
            new QuizQuestion(
                "In what order does foreach go through a stack?",
                null,
                ["From the top down: newest first, the order Pop would give", "From the bottom up: oldest first", "In order of value", "In no promised order"],
                0,
                "foreach and string.Join both start at the top. To show oldest first, copy the items into a list and Reverse it."),
            new QuizQuestion(
                "Which of these jobs suits a stack?",
                null,
                ["Undoing the player's moves, newest first", "Serving travellers at the ferry in the order they arrived", "Finding an item's price by its name", "Keeping the rooms visited, so a visit counts once"],
                0,
                "Undo always takes back the most recent move first: last in, first out. The others are a queue, a dictionary and a set."),
            new QuizQuestion(
                "Which room is on top?",
                "string[] rooms = [\"gate\", \"hall\", \"crypt\"];\nStack<string> trail = new Stack<string>(rooms);\nConsole.WriteLine(trail.Peek());",
                ["crypt", "gate", "hall", "It doesn't compile: a stack can't be made from an array"],
                0,
                "The constructor pushes the array's items first to last, so the last one, crypt, ends up on top."),
        ],
        RecapCards =
        [
            new RecapCard("3.3.2.c1", "What does LIFO mean?", "Last in, first out: the last item added is the first one taken out, as with a pile of plates. Stack<T> works this way."),
            new RecapCard("3.3.2.c2", "What do Push, Pop and Peek do?", "Push puts an item on top. Pop takes the top item off and gives it back. Peek gives back the top item and leaves it there."),
            new RecapCard("3.3.2.c3", "In what order does foreach go through a Stack<T>?", "From the top down, newest first: the order Pop would give them."),
            new RecapCard("3.3.2.c4", "When do you choose a stack?", "When the next thing to deal with is the most recent one: undo, a Back button, retracing your steps."),
        ],
    };

    private static LessonContent PriorityQueueMostUrgentFirst() => new()
    {
        LessonId = "3.3.3",
        Concept = """
            A queue serves whoever came first. The healer's tent doesn't work that way: a hero with a broken arm is seen before one with a scratch, however long the scratch has waited. A **priority queue** is a queue where the item with the lowest priority number comes out first, whatever order the items went in. Each item goes in with a priority number, so 1 can mean "see me first". .NET's is `PriorityQueue<TElement, TPriority>`.

            **Why you'd want it.** The healer sees the worst hurt first. Emberfall's world clock runs whatever is due soonest: the bell at hour 6 before the market at hour 8, whatever order they were planned in. A foe picks the most dangerous hero to strike. Each time, the question is "which one is most urgent?", and a priority queue answers it without sorting everything.

            Think of the board in the healer's tent. Each patient gets a ticket: 1 for urgent, 2 for serious, 3 for minor. The healer always takes the lowest number on the board, and new tickets can go up at any time.

            **A priority queue in action:**

            ```
            PriorityQueue<string, int> patients = new();
            patients.Enqueue("Bram, a scratch", 3);
            patients.Enqueue("Ayla, a broken arm", 1);
            patients.Enqueue("Cole, a fever", 2);

            while (patients.Count > 0)
            {
                Console.WriteLine($"The healer sees {patients.Dequeue()}.");
            }
            ```

            ```text
            The healer sees Ayla, a broken arm.
            The healer sees Cole, a fever.
            The healer sees Bram, a scratch.
            ```

            **Piece by piece:**

            - `PriorityQueue<string, int>` has two type arguments, like a dictionary. The first, TElement, is the type of the items: strings here. The second, TPriority, is the type of their priorities: ints.
            - `Enqueue("Bram, a scratch", 3)` puts in an item with its priority: the item first, then the priority.
            - `Dequeue()` takes out the item with the lowest priority and gives back the item, not its priority. Ayla's 1 is lowest, so she's first, although she arrived second.
            - `Count` is how many are waiting, and `Peek()` gives back the next item without taking it out, as on a Queue.

            **The item and its priority.** `TryDequeue` gives you both, through two out arguments, or gives back false when the queue is empty:

            ```
            while (events.TryDequeue(out string? happening, out int hour))
            {
                Console.WriteLine($"Hour {hour}: {happening}");
            }
            ```

            **Highest first.** Lowest first suits urgency and time. For the biggest first, such as the richest reward, hand the constructor a comparer that puts bigger numbers first, just as SortedSet took one in lesson 3.2.8:

            ```
            PriorityQueue<string, int> rewards = new(new HighestFirst());

            class HighestFirst : IComparer<int>
            {
                public int Compare(int x, int y) => y.CompareTo(x);
            }
            ```

            **Equal priorities.** Microsoft's documentation says a PriorityQueue doesn't promise first in, first out for items with the same priority. Two patients with a 2 may come out either way round. So break ties yourself, by making the priority a tuple (lesson 1.16.5) with a second number that settles them, such as the order they arrived in:

            ```
            PriorityQueue<string, (int Urgency, int Arrival)> tent = new();
            tent.Enqueue("Bram", (2, 1));
            tent.Enqueue("Cole", (1, 2));
            tent.Enqueue("Dara", (2, 3));
            ```

            Tuples compare their first items, and only when those are equal, their second. So Cole comes first, then Bram, who arrived before Dara.

            **No foreach.** A priority queue can't be walked with foreach. Its items aren't kept in order inside (see under the hood), so the only order it offers is one Dequeue at a time.

            **The rules:**

            1. `PriorityQueue<TElement, TPriority>`: the items' type, then the priorities' type.
            2. `Enqueue(item, priority)` puts an item in.
            3. `Dequeue()` and `Peek()` give the item with the lowest priority; `TryDequeue(out item, out priority)` gives both, or false.
            4. For highest first, pass a comparer to the constructor.
            5. Equal priorities come out in no promised order: break ties with a tuple.

            **Common mistakes:**

            - Expecting the biggest number first. The lowest comes first, unless you pass a comparer.
            - The arguments the wrong way round. On a `PriorityQueue<string, int>`, `Enqueue(1, "Ayla")` is **CS1503**, starting with Argument 1: cannot convert from 'int' to 'string'. The item comes first.
            - foreach over it: **CS1579**, which says foreach can't work on a PriorityQueue because it has no public definition for GetEnumerator.
            - Counting on the order of ties. It may look right today and change with one more item.
            - Dequeue or Peek on an empty priority queue stops the program with an InvalidOperationException, as on a Queue. Check Count, or use TryDequeue.
            """,
        UnderTheHood = """
            **Sorted just enough.** Keeping every item in order would cost work on each Enqueue. A PriorityQueue doesn't do that. It keeps its items in an array arranged as a tree: each item can have up to four children below it, and the one rule is that no item has a bigger priority than its children. So the lowest priority is always at the top, at index 0, and Peek just reads it. Microsoft's documentation calls this a min-heap: a different use of the word heap from the memory in lesson 2.11.2.

            **Enqueue and Dequeue.** Enqueue puts the new item at the end of the array, then swaps it with the item above it for as long as its priority is lower, so it climbs to its level. Dequeue takes the top item, moves the last item into the top place, then swaps that down past any child with a lower priority. Each climb or fall is one level at a time, and a tree with four children per item is only about ten levels deep for a million items, so both stay quick however full the queue gets.

            **Why ties come out any way round.** Where an item ends up depends on the swaps, and those depend on everything else in the tree. So when two items have the same priority, which one reaches the top first is down to the shape of the tree at that moment, not to which went in first.

            **Why there's no foreach.** The array is only sorted enough to find the lowest, so walking it would give a jumble. When you need every item and the order doesn't matter, such as adding up how many patients are waiting, the `UnorderedItems` property can be walked with foreach. It gives each item with its priority, in no promised order.

            **Sorting instead.** You could keep a List and Sort it after every Add, so the lowest is at index 0. That sorts everything each time. A priority queue does only the work needed to keep the lowest on top.
            """,
        Examples =
        [
            new WorkedExample(
                "The healer's tent",
                """
                PriorityQueue<string, int> patients = new();
                patients.Enqueue("Bram, a scratch", 3);
                patients.Enqueue("Ayla, a broken arm", 1);
                patients.Enqueue("Cole, a fever", 2);
                Console.WriteLine($"{patients.Count} waiting. First: {patients.Peek()}");

                while (patients.Count > 0)
                {
                    Console.WriteLine($"The healer sees {patients.Dequeue()}.");
                }
                """,
                """
                This prints:

                ```text
                3 waiting. First: Ayla, a broken arm
                The healer sees Ayla, a broken arm.
                The healer sees Cole, a fever.
                The healer sees Bram, a scratch.
                ```

                Bram arrived first, but his priority is 3, the highest number, so he's seen last. Peek shows who's next without taking her out, so all three are still waiting when the loop starts. Each Dequeue takes whoever has the lowest priority among those left.

                **Try this:** enqueue `"Dara, a deep cut"` with priority 1 as well. Ayla and Dara now share the top priority, and nothing promises which of them is seen first. The next example shows how to settle it.
                """),
            new WorkedExample(
                "The world clock",
                """
                PriorityQueue<string, int> events = new();
                events.Enqueue("The market opens", 8);
                events.Enqueue("The night watch ends", 6);
                events.Enqueue("The ferry leaves", 12);
                events.Enqueue("The bell rings", 7);

                while (events.TryDequeue(out string? happening, out int hour))
                {
                    Console.WriteLine($"Hour {hour}: {happening}");
                }
                """,
                """
                This prints:

                ```text
                Hour 6: The night watch ends
                Hour 7: The bell rings
                Hour 8: The market opens
                Hour 12: The ferry leaves
                ```

                The priority here is the hour, so lowest first means soonest first, whatever order the events were planned in. TryDequeue hands back both the event and its hour through its two out arguments, and gives back false once the queue is empty, which ends the loop.

                **Try this:** enqueue `"Breakfast at the inn"` for hour 7 too. It ties with the bell, and either could come out first, so give one of them hour 7 and the other a different hour.
                """),
            new WorkedExample(
                "Settling ties",
                """
                (string Name, int Urgency)[] arrivals = [("Bram", 2), ("Cole", 1), ("Dara", 2), ("Ayla", 1)];
                PriorityQueue<string, (int Urgency, int Arrival)> tent = new();

                for (int i = 0; i < arrivals.Length; i++)
                {
                    tent.Enqueue(arrivals[i].Name, (arrivals[i].Urgency, i + 1));
                }

                while (tent.TryDequeue(out string? name, out var priority))
                {
                    Console.WriteLine($"{name}: urgency {priority.Urgency}, arrived {priority.Arrival}");
                }
                """,
                """
                This prints:

                ```text
                Cole: urgency 1, arrived 2
                Ayla: urgency 1, arrived 4
                Bram: urgency 2, arrived 1
                Dara: urgency 2, arrived 3
                ```

                Each priority is a tuple of the urgency and the arrival number, which the for loop counts from 1. Tuples compare their first items first, so the urgent 1s come before the 2s. Within each urgency, the second item settles it: whoever arrived first is seen first. No two patients share a whole priority, so the order is the same on every run. `out var priority` lets var take the tuple type from TryDequeue's parameter.

                **Try this:** swap the tuple round to `(i + 1, arrivals[i].Urgency)`, and the type to `(int Arrival, int Urgency)`. Now arrival decides everything, and the tent is just a queue.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                PriorityQueue<string, int> foes = new();
                foes.Enqueue("wolf", 3);
                foes.Enqueue("bear", 1);
                foes.Enqueue("rat", 5);
                Console.WriteLine(foes.Dequeue());
                Console.WriteLine(foes.Peek());
                """,
                "What does this print?",
                ["bear, then wolf", "wolf, then bear", "rat, then wolf", "bear, then bear"],
                0,
                "Dequeue takes the lowest priority, the bear's 1. Of what's left, the wolf's 3 is lowest, and Peek shows it without taking it out."),
            new PredictQuestion(
                """
                PriorityQueue<string, int> loot = new(new HighestFirst());
                loot.Enqueue("ring", 40);
                loot.Enqueue("pelt", 4);
                loot.Enqueue("shard", 90);
                Console.WriteLine(loot.Dequeue());

                class HighestFirst : IComparer<int>
                {
                    public int Compare(int x, int y) => y.CompareTo(x);
                }
                """,
                "What does this print?",
                ["shard", "pelt", "ring", "It doesn't compile: a priority queue can't take a comparer"],
                0,
                "The comparer puts bigger numbers first, so the shard's 90 counts as the lowest priority and comes out first."),
            new PredictQuestion(
                """
                PriorityQueue<string, int> events = new();
                events.Enqueue("The bell rings", 7);
                events.Enqueue("The market opens", 8);
                foreach (string happening in events)
                {
                    Console.WriteLine(happening);
                }
                """,
                "What happens?",
                ["Error CS1579: foreach can't go through a PriorityQueue", "It prints the bell, then the market", "It prints the market, then the bell", "It prints nothing, because foreach empties the queue"],
                0,
                "A PriorityQueue has no GetEnumerator, so foreach can't use it. Take items out with Dequeue or TryDequeue, lowest priority first."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "3.3.3.e1",
                Tier = ExerciseTier.Core,
                Title = "The quest board",
                Prompt = """
                    Write a program that makes a `PriorityQueue<string, int>` called `quests` and Enqueues three quests with their urgency: `Find the lost goat` with 3, `Stop the raiders` with 1 and `Gather herbs` with 2. Then Dequeue them all in a while loop, most urgent first:

                    ```text
                    Next quest: Stop the raiders
                    Next quest: Gather herbs
                    Next quest: Find the lost goat
                    ```
                    """,
                ExpectedOutput = "Next quest: Stop the raiders\nNext quest: Gather herbs\nNext quest: Find the lost goat",
                MustContain = ["PriorityQueue<string, int>", ".Enqueue(", ".Dequeue()"],
                MustNotContain = ["Next quest: Stop", "Next quest: Gather"],
                Hint = "Enqueue takes the item first, then its priority: quests.Enqueue(\"Stop the raiders\", 1);. Then loop while (quests.Count > 0) and print each Dequeue.",
                Solution = """
                    PriorityQueue<string, int> quests = new();
                    quests.Enqueue("Find the lost goat", 3);
                    quests.Enqueue("Stop the raiders", 1);
                    quests.Enqueue("Gather herbs", 2);

                    while (quests.Count > 0)
                    {
                        Console.WriteLine($"Next quest: {quests.Dequeue()}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.3.3.e2",
                Tier = ExerciseTier.Core,
                Title = "Who's next in the tent",
                Prompt = """
                    Write a program that makes a `PriorityQueue<string, int>` called `tent`, and Enqueues Bram with priority 2, Ayla with 3 and Cole with 1. Print who's next, with Peek, and how many are waiting. Then Dequeue one, saying the healer sees them, and print who's next and how many are waiting again:

                    ```text
                    Next: Cole
                    Waiting: 3
                    The healer sees Cole.
                    Next: Bram
                    Waiting: 2
                    ```
                    """,
                ExpectedOutput = "Next: Cole\nWaiting: 3\nThe healer sees Cole.\nNext: Bram\nWaiting: 2",
                MustContain = ["PriorityQueue<string, int>", ".Peek()", ".Dequeue()", ".Count"],
                MustNotContain = ["Next: Cole", "Next: Bram", "sees Cole"],
                Hint = "Peek and Count work as on a Queue. Cole's 1 is the lowest priority, so he's next, although he arrived last.",
                Solution = """
                    PriorityQueue<string, int> tent = new();
                    tent.Enqueue("Bram", 2);
                    tent.Enqueue("Ayla", 3);
                    tent.Enqueue("Cole", 1);

                    Console.WriteLine($"Next: {tent.Peek()}");
                    Console.WriteLine($"Waiting: {tent.Count}");

                    Console.WriteLine($"The healer sees {tent.Dequeue()}.");
                    Console.WriteLine($"Next: {tent.Peek()}");
                    Console.WriteLine($"Waiting: {tent.Count}");
                    """,
            },
            new Exercise
            {
                Id = "3.3.3.e3",
                Tier = ExerciseTier.Core,
                Title = "Worst hurt first",
                Prompt = """
                    This tent serves patients in the order they arrived, but the healer must see the worst hurt first. Change `tent` to a `PriorityQueue<string, int>`, using the number in each comment as that patient's priority. It should print:

                    ```text
                    The healer sees Ayla.
                    The healer sees Cole.
                    The healer sees Bram.
                    ```
                    """,
                StarterCode = """
                    Queue<string> tent = new();
                    tent.Enqueue("Bram");   // a scratch: 3
                    tent.Enqueue("Ayla");   // a broken arm: 1
                    tent.Enqueue("Cole");   // a fever: 2

                    while (tent.Count > 0)
                    {
                        Console.WriteLine($"The healer sees {tent.Dequeue()}.");
                    }
                    """,
                ExpectedOutput = "The healer sees Ayla.\nThe healer sees Cole.\nThe healer sees Bram.",
                MustContain = ["PriorityQueue<string, int>", ".Enqueue(\"Bram\", 3)"],
                MustNotContain = ["Queue<string> tent"],
                Hint = "Only the type and the Enqueues change: each one gets the patient's priority as a second argument. Dequeue and Count work the same.",
                Solution = """
                    PriorityQueue<string, int> tent = new();
                    tent.Enqueue("Bram", 3);   // a scratch
                    tent.Enqueue("Ayla", 1);   // a broken arm
                    tent.Enqueue("Cole", 2);   // a fever

                    while (tent.Count > 0)
                    {
                        Console.WriteLine($"The healer sees {tent.Dequeue()}.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.3.3.e4",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the village day",
                Prompt = """
                    Without looking back, write a program that plans the village's day in a `PriorityQueue<string, int>`, with each event's hour as its priority, then takes them out with TryDequeue in a while loop and prints each one's hour and name:

                    - `The tavern closes` at 23
                    - `The baker lights the oven` at 5
                    - `The guard changes` at 18
                    - `The miller opens the sluice` at 7

                    ```text
                    Hour 5: The baker lights the oven
                    Hour 7: The miller opens the sluice
                    Hour 18: The guard changes
                    Hour 23: The tavern closes
                    ```
                    """,
                ExpectedOutput = "Hour 5: The baker lights the oven\nHour 7: The miller opens the sluice\nHour 18: The guard changes\nHour 23: The tavern closes",
                MustContain = ["PriorityQueue<string, int>", "TryDequeue(out"],
                MustNotContain = ["Hour 5", "Hour 7"],
                Hint = "while (day.TryDequeue(out string? happening, out int hour)) gives you both the event and its hour, and ends when the queue is empty.",
                Solution = """
                    PriorityQueue<string, int> day = new();
                    day.Enqueue("The tavern closes", 23);
                    day.Enqueue("The baker lights the oven", 5);
                    day.Enqueue("The guard changes", 18);
                    day.Enqueue("The miller opens the sluice", 7);

                    while (day.TryDequeue(out string? happening, out int hour))
                    {
                        Console.WriteLine($"Hour {hour}: {happening}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.3.3.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Richest first",
                Prompt = """
                    The hero can only carry the most valuable loot. Write a program with a comparer class `HighestFirst` that implements `IComparer<int>` and puts bigger numbers first, and a `PriorityQueue<string, int>` made with it. Enqueue each item with its value, then print them all, richest first, with TryDequeue:

                    - `silver ring`, 40 gold
                    - `wolf pelt`, 4 gold
                    - `old map`, 15 gold
                    - `ember shard`, 90 gold

                    ```text
                    ember shard (90 gold)
                    silver ring (40 gold)
                    old map (15 gold)
                    wolf pelt (4 gold)
                    ```
                    """,
                ExpectedOutput = "ember shard (90 gold)\nsilver ring (40 gold)\nold map (15 gold)\nwolf pelt (4 gold)",
                MustContain = ["IComparer<int>", "PriorityQueue<string, int>", "new HighestFirst()"],
                MustNotContain = ["ember shard (", "silver ring ("],
                Hint = "Compare(int x, int y) => y.CompareTo(x); compares the other way round, so bigger comes first. Pass new HighestFirst() to the PriorityQueue's constructor.",
                Solution = """
                    PriorityQueue<string, int> loot = new(new HighestFirst());
                    loot.Enqueue("silver ring", 40);
                    loot.Enqueue("wolf pelt", 4);
                    loot.Enqueue("old map", 15);
                    loot.Enqueue("ember shard", 90);

                    while (loot.TryDequeue(out string? item, out int value))
                    {
                        Console.WriteLine($"{item} ({value} gold)");
                    }

                    class HighestFirst : IComparer<int>
                    {
                        public int Compare(int x, int y) => y.CompareTo(x);
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.3.3.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Fair ties",
                Prompt = """
                    Patients arrive at the tent in this order, each with an urgency:

                    ```
                    (string Name, int Urgency)[] arrivals = [("Bram", 2), ("Cole", 3), ("Dara", 1), ("Ayla", 2), ("Finn", 1)];
                    ```

                    Write a program that puts them in a `PriorityQueue<string, (int Urgency, int Arrival)>`, numbering arrivals from 1, so the most urgent are seen first and patients with the same urgency are seen in the order they arrived. Print each one as they're seen:

                    ```text
                    Dara (urgency 1)
                    Finn (urgency 1)
                    Bram (urgency 2)
                    Ayla (urgency 2)
                    Cole (urgency 3)
                    ```
                    """,
                ExpectedOutput = "Dara (urgency 1)\nFinn (urgency 1)\nBram (urgency 2)\nAyla (urgency 2)\nCole (urgency 3)",
                MustContain = ["PriorityQueue<string, (int Urgency, int Arrival)>", ".Enqueue("],
                MustNotContain = ["Dara (urgency", "Bram (urgency"],
                Hint = "A for loop over the arrivals gives each one i + 1 as its arrival number: tent.Enqueue(arrivals[i].Name, (arrivals[i].Urgency, i + 1));. TryDequeue with out var priority gives the tuple back, and priority.Urgency reads its first item.",
                Solution = """
                    (string Name, int Urgency)[] arrivals = [("Bram", 2), ("Cole", 3), ("Dara", 1), ("Ayla", 2), ("Finn", 1)];
                    PriorityQueue<string, (int Urgency, int Arrival)> tent = new();

                    for (int i = 0; i < arrivals.Length; i++)
                    {
                        tent.Enqueue(arrivals[i].Name, (arrivals[i].Urgency, i + 1));
                    }

                    while (tent.TryDequeue(out string? name, out var priority))
                    {
                        Console.WriteLine($"{name} (urgency {priority.Urgency})");
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.3.3.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Heal the weakest",
                Prompt = """
                    Each turn, the cleric heals whoever has the least health by 10. Write a program that keeps the party in a `PriorityQueue<string, int>` with each hero's health as their priority: Ayla 14, Bram 30 and Cole 22. For 3 turns, take out the weakest with TryDequeue, add 10 to their health, say so, and Enqueue them again with their new health. Then take everyone out, weakest first, and print their health:

                    ```text
                    Turn 1: Ayla heals to 24.
                    Turn 2: Cole heals to 32.
                    Turn 3: Ayla heals to 34.
                    Bram: 30
                    Cole: 32
                    Ayla: 34
                    ```
                    """,
                ExpectedOutput = "Turn 1: Ayla heals to 24.\nTurn 2: Cole heals to 32.\nTurn 3: Ayla heals to 34.\nBram: 30\nCole: 32\nAyla: 34",
                MustContain = ["PriorityQueue<string, int>", "TryDequeue(out", ".Enqueue("],
                MustNotContain = ["Ayla heals to", "Bram: 30"],
                Hint = "In a for loop from 1 to 3: if (party.TryDequeue(out string? hero, out int health)), work out the new health, print it, and Enqueue the hero with it. Putting them back is how their new health changes their place.",
                Solution = """
                    PriorityQueue<string, int> party = new();
                    party.Enqueue("Ayla", 14);
                    party.Enqueue("Bram", 30);
                    party.Enqueue("Cole", 22);

                    for (int turn = 1; turn <= 3; turn++)
                    {
                        if (party.TryDequeue(out string? hero, out int health))
                        {
                            int healed = health + 10;
                            Console.WriteLine($"Turn {turn}: {hero} heals to {healed}.");
                            party.Enqueue(hero, healed);
                        }
                    }

                    while (party.TryDequeue(out string? hero, out int health))
                    {
                        Console.WriteLine($"{hero}: {health}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.3.3.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The bell that rings again",
                Prompt = """
                    The world clock can plan new events as it goes. Write a program with a `PriorityQueue<string, int>` called `clock`, holding these events by hour:

                    - `The bell rings` at 0
                    - `The market opens` at 8
                    - `The market closes` at 16
                    - `The tavern opens` at 17

                    Take events out with TryDequeue until there are none left, printing each with its hour. Whenever the bell rings, plan it again 6 hours later, as long as that's no later than hour 18. Last, print `The day is over.`:

                    ```text
                    Hour 0: The bell rings
                    Hour 6: The bell rings
                    Hour 8: The market opens
                    Hour 12: The bell rings
                    Hour 16: The market closes
                    Hour 17: The tavern opens
                    Hour 18: The bell rings
                    The day is over.
                    ```
                    """,
                ExpectedOutput = "Hour 0: The bell rings\nHour 6: The bell rings\nHour 8: The market opens\nHour 12: The bell rings\nHour 16: The market closes\nHour 17: The tavern opens\nHour 18: The bell rings\nThe day is over.",
                MustContain = ["PriorityQueue<string, int>", "TryDequeue(out", "clock.Enqueue("],
                MustNotContain = ["Hour 6", "Hour 12", "Hour 18"],
                Hint = "Inside the while (clock.TryDequeue(...)) loop, after printing, check whether the event is the bell and hour + 6 <= 18. If so, Enqueue the bell again with hour + 6. The queue slots it in among the other events by its new hour.",
                Solution = """
                    PriorityQueue<string, int> clock = new();
                    clock.Enqueue("The bell rings", 0);
                    clock.Enqueue("The market opens", 8);
                    clock.Enqueue("The market closes", 16);
                    clock.Enqueue("The tavern opens", 17);

                    while (clock.TryDequeue(out string? happening, out int hour))
                    {
                        Console.WriteLine($"Hour {hour}: {happening}");
                        if (happening == "The bell rings" && hour + 6 <= 18)
                        {
                            clock.Enqueue(happening, hour + 6);
                        }
                    }

                    Console.WriteLine("The day is over.");
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "3.3.3.d1",
                Prompt = """
                    The bounty board should offer the biggest reward first, but this program offers the smallest. Fix it, keeping the PriorityQueue, so it prints:

                    ```text
                    The Ash Drake: 120 gold
                    The bandit chief: 50 gold
                    Wolves at the mill: 15 gold
                    ```
                    """,
                BrokenCode = """
                    PriorityQueue<string, int> bounties = new();
                    bounties.Enqueue("Wolves at the mill", 15);
                    bounties.Enqueue("The Ash Drake", 120);
                    bounties.Enqueue("The bandit chief", 50);

                    while (bounties.TryDequeue(out string? bounty, out int reward))
                    {
                        Console.WriteLine($"{bounty}: {reward} gold");
                    }
                    """,
                ExpectedOutput = "The Ash Drake: 120 gold\nThe bandit chief: 50 gold\nWolves at the mill: 15 gold",
                Hint = "A PriorityQueue gives the lowest priority first unless you hand its constructor a comparer. Write a HighestFirst class that implements IComparer<int>, and pass one in.",
                Solution = """
                    PriorityQueue<string, int> bounties = new(new HighestFirst());
                    bounties.Enqueue("Wolves at the mill", 15);
                    bounties.Enqueue("The Ash Drake", 120);
                    bounties.Enqueue("The bandit chief", 50);

                    while (bounties.TryDequeue(out string? bounty, out int reward))
                    {
                        Console.WriteLine($"{bounty}: {reward} gold");
                    }

                    class HighestFirst : IComparer<int>
                    {
                        public int Compare(int x, int y) => y.CompareTo(x);
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Which item does a PriorityQueue's Dequeue give you?",
                null,
                ["The one with the lowest priority, whenever it went in", "The one that went in first", "The one with the highest priority", "The one that went in last"],
                0,
                "Lowest priority first, so 1 means most urgent. For highest first, pass a comparer to the constructor."),
            new QuizQuestion(
                "Two items have the same priority. Which comes out first?",
                null,
                ["Nothing promises which: break ties yourself, such as with a tuple holding an arrival number", "The one that went in first", "The one that went in last", "The one whose item comes first A to Z"],
                0,
                "Microsoft's documentation says a PriorityQueue doesn't keep first in, first out order for equal priorities. A tuple priority like (urgency, arrival) settles every tie."),
            new QuizQuestion(
                "What do the two type arguments of PriorityQueue<string, int> mean?",
                null,
                ["The items are strings and their priorities are ints", "The keys are strings and the values are ints", "It holds strings and ints mixed together", "The priorities are strings and the items are ints"],
                0,
                "TElement comes first, then TPriority, and Enqueue takes them in the same order: the item, then its priority."),
            new QuizQuestion(
                "How do you get both the item and its priority as you take it out?",
                null,
                ["TryDequeue(out var item, out var priority)", "Dequeue(), which gives back a tuple", "Peek(), then Dequeue()", "foreach over the queue"],
                0,
                "Dequeue and Peek give only the item. TryDequeue hands back both through out arguments, and false when the queue is empty."),
            new QuizQuestion(
                "Why is a PriorityQueue usually better than a List that's sorted after every Add?",
                null,
                ["It does only the work needed to keep the lowest priority on top, instead of sorting everything each time", "A List can't be sorted by number", "A PriorityQueue keeps all its items in order, so foreach is quicker", "A List can't hold more than a few items"],
                0,
                "Inside, a PriorityQueue is a min-heap: sorted just enough that the lowest is always at the top."),
        ],
        RecapCards =
        [
            new RecapCard("3.3.3.c1", "What is a priority queue?", "A queue where the item with the lowest priority number comes out first, whatever order the items went in. .NET's is PriorityQueue<TElement, TPriority>."),
            new RecapCard("3.3.3.c2", "How do you put an item in a PriorityQueue, and take one out?", "Enqueue(item, priority) puts it in. Dequeue() gives back the item with the lowest priority; TryDequeue(out item, out priority) gives both, or false when it's empty."),
            new RecapCard("3.3.3.c3", "How do you make a PriorityQueue give the highest first?", "Pass its constructor a comparer that puts bigger first, such as a class implementing IComparer<int> with y.CompareTo(x)."),
            new RecapCard("3.3.3.c4", "What happens to equal priorities, and what do you do about it?", "They come out in no promised order. Make the priority a tuple with a tie-breaker, such as (urgency, arrival number)."),
        ],
    };

    private static LessonContent LinkedLists() => new()
    {
        LessonId = "3.3.4",
        Concept = """
            A List<T> keeps its items side by side in one array, so putting an item in the middle means moving every item behind it along one place (lesson 3.1.3). A **linked list** is a collection where each item holds links to its neighbours, so items can be added or removed in the middle without moving the rest. Each item lives in a **node**: its value, and the links to the items before and after it. .NET's linked list is `LinkedList<T>`, and its nodes are `LinkedListNode<T>`.

            **Why you'd want it.** A caravan on the road: a guard joins right behind the spice wagon, a lame mule drops out from the middle, a scout rides up to the front. A patrol route gains a stop between the mill and the bridge. When you already know where in the line the change goes, a linked list makes it at once, with nothing shuffled along.

            Think of a line of people holding hands. To join between Ayla and Bram, nobody else moves: Ayla lets go of Bram and takes your hand, and you take Bram's. Leaving is the same in reverse: your two neighbours take each other's hands.

            **A linked list in action:**

            ```
            LinkedList<string> caravan = new();
            caravan.AddLast("Ox cart");
            caravan.AddLast("Spice wagon");
            LinkedListNode<string> scout = caravan.AddFirst("Scout");
            caravan.AddAfter(scout, "Guard");

            Console.WriteLine(string.Join(" -> ", caravan));
            ```

            ```text
            Scout -> Guard -> Ox cart -> Spice wagon
            ```

            **Piece by piece:**

            - `LinkedList<string>` is a linked list of strings, from System.Collections.Generic. `new()` makes an empty one.
            - `AddLast` puts an item at the end, and `AddFirst` puts one at the start.
            - Each Add gives back the node it made. `LinkedListNode<string> scout = ...` keeps the scout's node, which says where the scout is in the line.
            - `AddAfter(scout, "Guard")` puts a new item right after that node. `AddBefore` puts one right before it.
            - string.Join and foreach go from the first item to the last, giving the values.

            **Nodes.** `First` and `Last` give the first and last nodes, or null when the list is empty. Each node has three properties: `Value` is its item, `Next` is the node after it, and `Previous` is the node before it. Next is null on the last node, and Previous is null on the first. So you can walk a linked list node by node:

            ```
            for (LinkedListNode<string>? node = caravan.First; node is not null; node = node.Next)
            {
                Console.WriteLine(node.Value);
            }
            ```

            **Finding a place.** `Find(value)` gives back the first node holding that value, or null if there isn't one. It's a linear search (lesson 3.1.5), from the first node on. Check for null before you use its answer:

            ```
            LinkedListNode<string>? wagon = caravan.Find("Spice wagon");
            if (wagon is not null)
            {
                caravan.AddBefore(wagon, "Mule");
            }
            ```

            **Taking items out.** `Remove(value)` takes out the first node holding that value, and gives back true, or false if there's none. `Remove(node)` takes out that node. `RemoveFirst()` and `RemoveLast()` take out the ends. Count, Contains and Clear work as on a list. There's no index, though: to reach the third item, you walk from First.

            **The rules:**

            1. Each item lives in a node, with a Value, a Next and a Previous.
            2. AddFirst, AddLast, AddBefore and AddAfter add an item and give back its node.
            3. First and Last give the end nodes; Next and Previous are null past the ends.
            4. Find gives back a node or null: check before you use it.
            5. Removing changes the links around the node; nothing else moves.
            6. There's no index.

            **Common mistakes:**

            - Using Find's answer without checking it. `caravan.AddAfter(caravan.Find("Mule"), "Cart");` is warning **CS8604**, a possible null reference argument, and if there's no Mule it stops with an ArgumentNullException.
            - `caravan.First.Value` with no check: warning **CS8602**, because an empty list has no First. Check for null, or use `caravan.First?.Value` (lesson 2.5.7).
            - `caravan[0]` is **CS0021**, Cannot apply indexing with [] to an expression of type 'LinkedList<string>'.
            - Removing the node you're on while walking, then moving on with its Next. A removed node's Next is null, so the walk stops early. Keep the next node in a variable before you remove.
            - Choosing a linked list to read items by position. Reaching item 500 means walking past 499 nodes.
            """,
        UnderTheHood = """
            **Nodes on the heap.** Each node is a small object of its own (lesson 2.11.2), holding its value and two references: one to the next node and one to the previous node. The list keeps a reference to its first node, and its Count. Because every node links both ways, you can walk a linked list backwards as easily as forwards, from Last with Previous. That's called a doubly linked list.

            **Why adding in the middle is quick.** AddAfter makes one new node and changes four references: the new node's two links, and one link in each of its neighbours. Nothing is copied or moved along, so it takes the same time in a list of 5 or 5 million. Remove(node) is the same in reverse.

            **The catch: finding the place.** Find, Contains and Remove(value) are linear searches, one node after another. So a linked list is only quick in the middle when you already hold the node: one an Add gave back, or the one a walk has reached.

            **Why List<T> usually wins anyway.** A list's items sit side by side in one array, which computers read very quickly. A linked list's nodes are separate objects, each with two extra references, scattered around memory. For most jobs, even with some inserting, a List is quicker and smaller. Choose a LinkedList when you add and remove in the middle a lot, at nodes you're already holding.

            **Removing while walking.** Remove(node) clears the removed node's links, which is why its Next is null afterwards. Walking node by node with Next doesn't use foreach, so the list is free to change as you go, as long as you keep hold of the next node first. A foreach over a linked list refuses changes, as a list's does (lesson 3.1.7).
            """,
        Examples =
        [
            new WorkedExample(
                "The caravan",
                """
                LinkedList<string> caravan = new();
                caravan.AddLast("Ox cart");
                caravan.AddLast("Spice wagon");
                LinkedListNode<string> scout = caravan.AddFirst("Scout");
                caravan.AddAfter(scout, "Guard");

                Console.WriteLine(string.Join(" -> ", caravan));
                Console.WriteLine($"{caravan.Count} in the caravan, led by the {caravan.First?.Value}");
                """,
                """
                This prints:

                ```text
                Scout -> Guard -> Ox cart -> Spice wagon
                4 in the caravan, led by the Scout
                ```

                The ox cart and the spice wagon join at the end. The scout goes to the front, and AddFirst hands back the scout's node, which is kept in a variable. AddAfter then slots the guard in right behind the scout. Nothing already in the caravan moved: only the links on either side of the guard changed. `caravan.First?.Value` reads the first node's value, and gives null instead of a warning if the list could be empty (lesson 2.5.7).

                **Try this:** add `caravan.AddBefore(scout, "Herald");`. The herald now leads, and First is the herald's node.
                """),
            new WorkedExample(
                "The patrol route",
                """
                string[] stops = ["Gate", "Mill", "Bridge", "Watchtower"];
                LinkedList<string> route = new LinkedList<string>(stops);

                LinkedListNode<string>? mill = route.Find("Mill");
                if (mill is not null)
                {
                    route.AddAfter(mill, "Well");
                }

                Console.WriteLine($"Bridge removed: {route.Remove("Bridge")}");
                Console.WriteLine($"Castle removed: {route.Remove("Castle")}");

                int number = 1;
                for (LinkedListNode<string>? node = route.First; node is not null; node = node.Next)
                {
                    Console.WriteLine($"{number}. {node.Value}");
                    number++;
                }
                """,
                """
                This prints:

                ```text
                Bridge removed: True
                Castle removed: False
                1. Gate
                2. Mill
                3. Well
                4. Watchtower
                ```

                `new LinkedList<string>(stops)` makes a node for each stop, in order. Find walks from the gate until it reaches the mill's node, and AddAfter puts the well right behind it. `Find` could have given back null, so the AddAfter is inside an if. Remove gives back true for the bridge, which was there, and false for the castle, which wasn't. The for loop starts at the first node and follows each Next until it runs off the end, where Next is null.

                **Try this:** change `"Mill"` in the Find to `"Granary"`. There's no granary, so Find gives back null, the well is never added, and the route has three stops.
                """),
            new WorkedExample(
                "Heading home",
                """
                string[] stops = ["Gate", "Mill", "Well", "Watchtower"];
                LinkedList<string> route = new LinkedList<string>(stops);

                List<string> homeward = [];
                for (LinkedListNode<string>? node = route.Last; node is not null; node = node.Previous)
                {
                    homeward.Add(node.Value);
                }

                Console.WriteLine($"Out: {string.Join(", ", route)}");
                Console.WriteLine($"Home: {string.Join(", ", homeward)}");
                """,
                """
                This prints:

                ```text
                Out: Gate, Mill, Well, Watchtower
                Home: Watchtower, Well, Mill, Gate
                ```

                Each node links both ways, so the walk home starts at Last and follows Previous until it runs off the front, where Previous is null. The route itself is unchanged: walking only reads the nodes.

                **Try this:** walk from `route.Find("Well")` instead of `route.Last`. Home now starts at the well.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                LinkedList<string> line = new();
                line.AddLast("Ayla");
                line.AddFirst("Bram");
                line.AddLast("Cole");
                Console.WriteLine(string.Join(", ", line));
                """,
                "What does this print?",
                ["Bram, Ayla, Cole", "Ayla, Bram, Cole", "Ayla, Cole, Bram", "Cole, Ayla, Bram"],
                0,
                "Ayla goes in first. AddFirst puts Bram in front of her, and AddLast puts Cole at the end."),
            new PredictQuestion(
                """
                string[] stops = ["Gate", "Mill", "Inn"];
                LinkedList<string> route = new LinkedList<string>(stops);
                LinkedListNode<string>? inn = route.Find("Inn");
                Console.WriteLine(inn?.Previous?.Value);
                Console.WriteLine(inn?.Next is null);
                """,
                "What does this print?",
                ["Mill, then True", "Gate, then False", "Mill, then False", "Inn, then True"],
                0,
                "The inn's node comes after the mill's, so its Previous holds Mill. The inn is the last stop, so its Next is null."),
            new PredictQuestion(
                """
                string[] stops = ["Gate", "Mill", "Inn"];
                LinkedList<string> route = new LinkedList<string>(stops);
                LinkedListNode<string>? well = route.Find("Well");
                Console.WriteLine(well is null);
                Console.WriteLine(route.Count);
                """,
                "What does this print?",
                ["True, then 3", "False, then 4", "True, then 4", "It stops with a KeyNotFoundException"],
                0,
                "There's no well, so Find gives back null. Find only looks: it never adds anything, so there are still 3 stops."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "3.3.4.e1",
                Tier = ExerciseTier.Core,
                Title = "Form the caravan",
                Prompt = """
                    Write a program that makes an empty `LinkedList<string>` called `caravan`. Add `Ox cart`, `Spice wagon` and `Mule` to the end, one at a time, then `Scout` to the front, and print the caravan with ` -> ` between the items:

                    ```text
                    Scout -> Ox cart -> Spice wagon -> Mule
                    ```
                    """,
                ExpectedOutput = "Scout -> Ox cart -> Spice wagon -> Mule",
                MustContain = ["LinkedList<string>", ".AddLast(", ".AddFirst("],
                MustNotContain = ["Scout -> Ox"],
                Hint = "AddLast three times, then AddFirst for the scout. string.Join(\" -> \", caravan) walks it first to last.",
                Solution = """
                    LinkedList<string> caravan = new();
                    caravan.AddLast("Ox cart");
                    caravan.AddLast("Spice wagon");
                    caravan.AddLast("Mule");
                    caravan.AddFirst("Scout");

                    Console.WriteLine(string.Join(" -> ", caravan));
                    """,
            },
            new Exercise
            {
                Id = "3.3.4.e2",
                Tier = ExerciseTier.Core,
                Title = "A guard joins",
                Prompt = """
                    Write a program that makes a linked list from this array, then uses Find to get the spice wagon's node and, if it's there, puts a `Guard` right after it with AddAfter. Print the caravan and how many are in it:

                    ```
                    string[] wagons = ["Scout", "Spice wagon", "Ox cart"];
                    ```

                    ```text
                    Scout, Spice wagon, Guard, Ox cart
                    4 in the caravan
                    ```
                    """,
                ExpectedOutput = "Scout, Spice wagon, Guard, Ox cart\n4 in the caravan",
                MustContain = ["LinkedList<string>", ".Find(", ".AddAfter(", "is not null"],
                MustNotContain = ["Guard, Ox", "4 in"],
                Hint = "LinkedListNode<string>? wagon = caravan.Find(\"Spice wagon\"); might be null, so put the AddAfter inside if (wagon is not null).",
                Solution = """
                    string[] wagons = ["Scout", "Spice wagon", "Ox cart"];
                    LinkedList<string> caravan = new LinkedList<string>(wagons);

                    LinkedListNode<string>? wagon = caravan.Find("Spice wagon");
                    if (wagon is not null)
                    {
                        caravan.AddAfter(wagon, "Guard");
                    }

                    Console.WriteLine(string.Join(", ", caravan));
                    Console.WriteLine($"{caravan.Count} in the caravan");
                    """,
            },
            new Exercise
            {
                Id = "3.3.4.e3",
                Tier = ExerciseTier.Core,
                Title = "Off the ends",
                Prompt = """
                    The scout rides ahead and the mule goes lame. Write a program that makes a linked list from this array, takes the first and last items out with RemoveFirst and RemoveLast, and then prints who leads, who's at the back, and how many are left, using First and Last:

                    ```
                    string[] wagons = ["Scout", "Ox cart", "Spice wagon", "Mule"];
                    ```

                    ```text
                    Leading: Ox cart
                    At the back: Spice wagon
                    Left: 2
                    ```
                    """,
                ExpectedOutput = "Leading: Ox cart\nAt the back: Spice wagon\nLeft: 2",
                MustContain = [".RemoveFirst()", ".RemoveLast()", ".First?.Value", ".Last?.Value"],
                MustNotContain = ["Leading: Ox", "Left: 2"],
                Hint = "First and Last can be null on an empty list, so read their values with ?.: $\"Leading: {caravan.First?.Value}\".",
                Solution = """
                    string[] wagons = ["Scout", "Ox cart", "Spice wagon", "Mule"];
                    LinkedList<string> caravan = new LinkedList<string>(wagons);

                    caravan.RemoveFirst();
                    caravan.RemoveLast();

                    Console.WriteLine($"Leading: {caravan.First?.Value}");
                    Console.WriteLine($"At the back: {caravan.Last?.Value}");
                    Console.WriteLine($"Left: {caravan.Count}");
                    """,
            },
            new Exercise
            {
                Id = "3.3.4.e4",
                Tier = ExerciseTier.Stretch,
                Title = "From a list to a linked list",
                Prompt = """
                    This program finds the bridge's index, then inserts a toll gate in front of it. Change `route` to a `LinkedList<string>`, and use Find and AddBefore instead of IndexOf and Insert. It should still print:

                    ```text
                    Gate, Mill, Toll gate, Bridge, Inn
                    ```
                    """,
                StarterCode = """
                    string[] stops = ["Gate", "Mill", "Bridge", "Inn"];
                    List<string> route = [.. stops];

                    int bridge = route.IndexOf("Bridge");
                    if (bridge != -1)
                    {
                        route.Insert(bridge, "Toll gate");
                    }

                    Console.WriteLine(string.Join(", ", route));
                    """,
                ExpectedOutput = "Gate, Mill, Toll gate, Bridge, Inn",
                MustContain = ["LinkedList<string>", ".Find(", ".AddBefore("],
                MustNotContain = ["IndexOf", ".Insert(", "[.. stops]"],
                Hint = "new LinkedList<string>(stops) makes the route. Find gives back the bridge's node, or null where IndexOf gave -1, so the check becomes is not null.",
                Solution = """
                    string[] stops = ["Gate", "Mill", "Bridge", "Inn"];
                    LinkedList<string> route = new LinkedList<string>(stops);

                    LinkedListNode<string>? bridge = route.Find("Bridge");
                    if (bridge is not null)
                    {
                        route.AddBefore(bridge, "Toll gate");
                    }

                    Console.WriteLine(string.Join(", ", route));
                    """,
            },
            new Exercise
            {
                Id = "3.3.4.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: there and back",
                Prompt = """
                    Without looking back, write a program that makes a linked list from this array, then walks it node by node, from First with Next, printing each stop with its number. Then walk it back, from Last with Previous, and print the stops on one line:

                    ```
                    string[] stops = ["Gate", "Mill", "Well"];
                    ```

                    ```text
                    1. Gate
                    2. Mill
                    3. Well
                    Back: Well, Mill, Gate
                    ```
                    """,
                ExpectedOutput = "1. Gate\n2. Mill\n3. Well\nBack: Well, Mill, Gate",
                MustContain = ["LinkedListNode<string>?", ".Next", ".Previous"],
                MustNotContain = ["1. Gate", "Well, Mill"],
                Hint = "for (LinkedListNode<string>? node = route.First; node is not null; node = node.Next) walks forwards. Walking back is the same with Last and Previous, adding each Value to a list to join.",
                Solution = """
                    string[] stops = ["Gate", "Mill", "Well"];
                    LinkedList<string> route = new LinkedList<string>(stops);

                    int number = 1;
                    for (LinkedListNode<string>? node = route.First; node is not null; node = node.Next)
                    {
                        Console.WriteLine($"{number}. {node.Value}");
                        number++;
                    }

                    List<string> back = [];
                    for (LinkedListNode<string>? node = route.Last; node is not null; node = node.Previous)
                    {
                        back.Add(node.Value);
                    }

                    Console.WriteLine($"Back: {string.Join(", ", back)}");
                    """,
            },
            new Exercise
            {
                Id = "3.3.4.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Tolls before every bridge",
                Prompt = """
                    The lord of the valley puts a toll before every bridge. Write a program that makes a linked list from this route, then walks it node by node and, for every stop whose name starts with `Bridge`, adds a `Toll` just before it with AddBefore. Print the route and how many stops it has:

                    ```
                    string[] stops = ["Gate", "Bridge of Ash", "Mill", "Bridge of Reeds", "Inn"];
                    ```

                    ```text
                    Gate, Toll, Bridge of Ash, Mill, Toll, Bridge of Reeds, Inn
                    7 stops
                    ```
                    """,
                ExpectedOutput = "Gate, Toll, Bridge of Ash, Mill, Toll, Bridge of Reeds, Inn\n7 stops",
                MustContain = ["LinkedList<string>", ".AddBefore(", "StartsWith(\"Bridge\")"],
                MustNotContain = ["Toll, Bridge", "7 stops"],
                Hint = "Walk with for (LinkedListNode<string>? node = route.First; node is not null; node = node.Next). A new node added before the one you're on is behind you, so the walk carries on forwards as normal.",
                Solution = """
                    string[] stops = ["Gate", "Bridge of Ash", "Mill", "Bridge of Reeds", "Inn"];
                    LinkedList<string> route = new LinkedList<string>(stops);

                    for (LinkedListNode<string>? node = route.First; node is not null; node = node.Next)
                    {
                        if (node.Value.StartsWith("Bridge"))
                        {
                            route.AddBefore(node, "Toll");
                        }
                    }

                    Console.WriteLine(string.Join(", ", route));
                    Console.WriteLine($"{route.Count} stops");
                    """,
            },
            new Exercise
            {
                Id = "3.3.4.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Stops along the way",
                Prompt = """
                    Write a program that makes a linked list from this patrol route, then finds the mill's node and walks on from the node after it, collecting every stop until it reaches the inn. Print the stops in between, and how many there are:

                    ```
                    string[] stops = ["Gate", "Mill", "Well", "Bridge", "Inn", "Watchtower"];
                    ```

                    ```text
                    From Mill to Inn: Well, Bridge
                    2 stops between
                    ```
                    """,
                ExpectedOutput = "From Mill to Inn: Well, Bridge\n2 stops between",
                MustContain = ["LinkedList<string>", ".Find(\"Mill\")", ".Next"],
                MustNotContain = ["Well, Bridge", "2 stops"],
                Hint = "route.Find(\"Mill\")?.Next is the node after the mill, or null if there's no mill. Then while (node is not null && node.Value != \"Inn\"), add node.Value to a list and move on with node = node.Next.",
                Solution = """
                    string[] stops = ["Gate", "Mill", "Well", "Bridge", "Inn", "Watchtower"];
                    LinkedList<string> route = new LinkedList<string>(stops);

                    List<string> between = [];
                    LinkedListNode<string>? node = route.Find("Mill")?.Next;
                    while (node is not null && node.Value != "Inn")
                    {
                        between.Add(node.Value);
                        node = node.Next;
                    }

                    Console.WriteLine($"From Mill to Inn: {string.Join(", ", between)}");
                    Console.WriteLine($"{between.Count} stops between");
                    """,
            },
            new Exercise
            {
                Id = "3.3.4.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The turn order shifts",
                Prompt = """
                    A fight's turn order is a linked list, made from this array:

                    ```
                    string[] start = ["Wren", "Ayla", "Wolf", "Bram"];
                    ```

                    Write a program that makes three changes, printing a line for each, and then prints the order with numbers:

                    1. Wren summons a `Spirit hawk`, which acts right after her: find her node and AddAfter it.
                    2. The Wolf falls: Remove it by value, and print the line only if Remove says it was there.
                    3. Ayla delays her turn to the end: find her node, Remove that node, then AddLast the same node.

                    ```text
                    Wren summons a Spirit hawk.
                    The Wolf falls.
                    Ayla delays her turn.
                    1. Wren
                    2. Spirit hawk
                    3. Bram
                    4. Ayla
                    ```
                    """,
                ExpectedOutput = "Wren summons a Spirit hawk.\nThe Wolf falls.\nAyla delays her turn.\n1. Wren\n2. Spirit hawk\n3. Bram\n4. Ayla",
                MustContain = ["LinkedList<string>", ".AddAfter(", ".AddLast(ayla)", ".Remove(ayla)"],
                MustNotContain = ["1. Wren", "2. Spirit"],
                Hint = "Keep Ayla's node in a variable called ayla. A removed node belongs to no list, so AddLast(ayla) can put that very node back at the end. Walk the finished order with First and Next, counting from 1.",
                Solution = """
                    string[] start = ["Wren", "Ayla", "Wolf", "Bram"];
                    LinkedList<string> order = new LinkedList<string>(start);

                    LinkedListNode<string>? wren = order.Find("Wren");
                    if (wren is not null)
                    {
                        order.AddAfter(wren, "Spirit hawk");
                        Console.WriteLine("Wren summons a Spirit hawk.");
                    }

                    if (order.Remove("Wolf"))
                    {
                        Console.WriteLine("The Wolf falls.");
                    }

                    LinkedListNode<string>? ayla = order.Find("Ayla");
                    if (ayla is not null)
                    {
                        order.Remove(ayla);
                        order.AddLast(ayla);
                        Console.WriteLine("Ayla delays her turn.");
                    }

                    int number = 1;
                    for (LinkedListNode<string>? node = order.First; node is not null; node = node.Next)
                    {
                        Console.WriteLine($"{number}. {node.Value}");
                        number++;
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "3.3.4.d1",
                Prompt = """
                    This program should clear every ruined stop from the route, but it only clears the first one and leaves the rest. There's no error. Fix it so it prints:

                    ```text
                    Gate, Bridge, Inn
                    ```
                    """,
                BrokenCode = """
                    string[] stops = ["Gate", "Ruined tower", "Ruined mill", "Bridge", "Ruined well", "Inn"];
                    LinkedList<string> route = new LinkedList<string>(stops);

                    for (LinkedListNode<string>? node = route.First; node is not null; node = node.Next)
                    {
                        if (node.Value.StartsWith("Ruined"))
                        {
                            route.Remove(node);
                        }
                    }

                    Console.WriteLine(string.Join(", ", route));
                    """,
                ExpectedOutput = "Gate, Bridge, Inn",
                Hint = "Once a node is removed, its Next is null, so node = node.Next ends the walk. Read the next node before you remove the one you're on, and move on to that.",
                Solution = """
                    string[] stops = ["Gate", "Ruined tower", "Ruined mill", "Bridge", "Ruined well", "Inn"];
                    LinkedList<string> route = new LinkedList<string>(stops);

                    LinkedListNode<string>? node = route.First;
                    while (node is not null)
                    {
                        LinkedListNode<string>? next = node.Next;
                        if (node.Value.StartsWith("Ruined"))
                        {
                            route.Remove(node);
                        }

                        node = next;
                    }

                    Console.WriteLine(string.Join(", ", route));
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a node in a LinkedList<T>?",
                null,
                ["One item of the list: its value and the links to the nodes before and after it", "The number of an item's position in the list", "The first item of the list", "A copy of the list"],
                0,
                "Every item lives in a LinkedListNode<T>, with Value, Next and Previous."),
            new QuizQuestion(
                "Why can a linked list add an item in the middle without moving the others?",
                null,
                ["Only the links on either side of the new node change; the other nodes stay where they are", "It keeps spare room in the middle of its array", "It moves the items, but very quickly", "It can't: it only adds at the ends"],
                0,
                "AddAfter and AddBefore change a few references. A List<T> has to move every item behind the new one along."),
            new QuizQuestion(
                "What does Find give back when the value isn't in the list?",
                null,
                ["null", "The last node", "-1", "It stops the program with a KeyNotFoundException"],
                0,
                "Find gives back a LinkedListNode<T>?, which is null when there's no match, so check it before using it."),
            new QuizQuestion(
                "What's the catch with a linked list?",
                null,
                ["Finding a place, or reading by position, means walking node by node; and each node costs extra memory", "It can only hold strings", "It can't remove items from the middle", "Its items are always sorted"],
                0,
                "Changes at a node you hold are quick; getting to that node is a linear search. That's why List<T> is usually the better choice."),
            new QuizQuestion(
                "Why does this loop stop after removing the first ruined stop?",
                "for (LinkedListNode<string>? node = route.First; node is not null; node = node.Next)\n{\n    if (node.Value.StartsWith(\"Ruined\"))\n    {\n        route.Remove(node);\n    }\n}",
                ["A removed node's Next is null, so node = node.Next ends the loop", "Remove(node) removes every node after it too", "Remove stops the program with an exception", "StartsWith only matches once"],
                0,
                "Removing a node clears its links. Save the next node in a variable before removing, and move on to that."),
        ],
        RecapCards =
        [
            new RecapCard("3.3.4.c1", "What is a linked list?", "A collection where each item lives in a node that links to its neighbours, so items can be added or removed in the middle without moving the rest. .NET's is LinkedList<T>."),
            new RecapCard("3.3.4.c2", "How do you walk a LinkedList<T> node by node?", "for (LinkedListNode<T>? node = list.First; node is not null; node = node.Next). Use Last and Previous to walk backwards."),
            new RecapCard("3.3.4.c3", "How do you put an item after a given one in a linked list?", "Get its node with Find, check it isn't null, then AddAfter(node, item). AddBefore puts it in front."),
            new RecapCard("3.3.4.c4", "When should you choose a LinkedList<T> over a List<T>?", "Only when you add and remove in the middle a lot, at nodes you already hold. For most jobs, a List<T> is quicker and smaller."),
        ],
    };

    private static LessonContent ImmutableCollections() => new()
    {
        LessonId = "3.3.5",
        Concept = """
            Every collection so far can be changed by any code that holds it: Add, Remove, a new value at an index. Sometimes that's exactly what you don't want. An **immutable collection** is a collection that can never change. Adding to one gives you a new collection and leaves the old one as it was. You met the idea with strings in lesson 1.9.6: Replace gives you a new string, and the old one is untouched. .NET's immutable collections are in the namespace System.Collections.Immutable.

            **Why you'd want it.** A snapshot of the hero's bag at the dungeon gate, to compare with what they carry out. A class's starting stats, which no code should change by mistake. An undo history that keeps every version of the bag, safe in the knowledge that nothing can alter an old one. Hand an immutable list to any method, and you know it can't change it.

            Think of the stone tablet in the town square that lists the laws. Nobody can rub a line out. To change the law, the mason carves a new tablet, and the old one still says what it always said.

            **An immutable list in action:**

            ```
            using System.Collections.Immutable;

            ImmutableList<string> party = ["Ayla", "Bram"];
            ImmutableList<string> bigger = party.Add("Cole");

            Console.WriteLine(string.Join(", ", party));
            Console.WriteLine(string.Join(", ", bigger));
            ```

            ```text
            Ayla, Bram
            Ayla, Bram, Cole
            ```

            **Piece by piece:**

            - `using System.Collections.Immutable;` lets the program use the immutable collections by their short names. That namespace isn't one of the implicit usings (lesson 1.18.6), so it needs a using directive of its own (lesson 1.18.5), at the very top.
            - `ImmutableList<string>` is an immutable list of strings. Square brackets make one, as they make a List.
            - `party.Add("Cole")` doesn't change party. It gives back a new immutable list, with Cole on the end, and that's stored in bigger.
            - party still holds two names. Both lists exist side by side.

            **Keeping a change.** To move on to the new version, store it back in the same variable: `party = party.Add("Cole");`. The variable now refers to the new list. Any other variable that held the old list still sees the old one, which is the whole point.

            **Every change gives back a new one.** `Add(item)`, `Remove(item)`, `Insert(index, item)`, `SetItem(index, value)` in place of `list[index] = value`, and `Clear()` all give back a new immutable list. Reading works just as on a List: the index, Count, Contains, IndexOf, foreach and string.Join.

            **The rest of the family.** `ImmutableDictionary<TKey, TValue>` works the same way: Add, `SetItem(key, value)` and `Remove(key)` give back a new dictionary, and its indexer only reads. There's also `ImmutableHashSet<T>`, and `ImmutableArray<T>`, which has a Length like an array. To make one from an ordinary collection, use `ToImmutableList()`, `ToImmutableDictionary()`, `ToImmutableHashSet()` or `ToImmutableArray()`. They copy the items, so later changes to the ordinary collection don't reach the copy:

            ```
            Dictionary<string, int> start = new() { ["Might"] = 12, ["Vigour"] = 10 };
            ImmutableDictionary<string, int> baseStats = start.ToImmutableDictionary();
            ImmutableDictionary<string, int> blessed = baseStats.SetItem("Might", 15);
            ```

            **The rules:**

            1. Put `using System.Collections.Immutable;` at the top.
            2. A method that would change the collection gives back a new one instead; the old one stays as it was.
            3. To keep a change, store what it gives back: `party = party.Add("Cole");`.
            4. SetItem replaces an item or a value; the indexer only reads.
            5. ToImmutableList and the others make an immutable copy of an ordinary collection.

            **Common mistakes:**

            - `party.Add("Cole");` on a line of its own. It compiles and runs, but the new list is thrown away, and party hasn't changed.
            - `party[0] = "Wren";` is **CS0200**, which says the indexer cannot be assigned to because it is read only. Use `party = party.SetItem(0, "Wren");`.
            - Leaving out the using: **CS0246**, which says the type or namespace name 'ImmutableList<>' could not be found, and asks whether you're missing a using directive.
            - Thinking readonly does the same job. A readonly List field can never be given a different list (lesson 2.2.4), but Add still changes the list it has.
            - Expecting the items inside to be fixed too. An immutable list of objects can't gain or lose an object, but an object with a setter can still be changed through it. Positional records, whose properties are set only when they're made, keep everything fixed.
            - Adding a key that's already there, with a different value, to an ImmutableDictionary with Add. It stops the program with an ArgumentException. SetItem adds the key or replaces its value.
            """,
        UnderTheHood = """
            **Not a full copy each time.** If every Add copied the whole list, immutable lists would be slow. Inside, an ImmutableList<T> keeps its items in a balanced tree, like the trees inside the sorted collections of lesson 3.2.8, but kept in list order. Add makes new nodes only along the path from the top of the tree down to the new item, and the new list shares every other node with the old one. Sharing is safe because nothing can ever change a node. Adding to a list of a million items makes a few dozen new nodes, not a million.

            **The price.** Reading item 500 of an ImmutableList means walking down the tree: a few dozen steps, where a List takes one. ImmutableArray<T> is the other way round: it keeps a plain array, so reading is as quick as an array's, but every Add copies the whole array. It suits small collections that are made once and read often.

            **Many changes at once.** Making a new version for every one of a hundred changes wastes work. `ToBuilder()` gives you a builder that you can change like a List, and its `ToImmutable()` then makes the new immutable list in one go.

            **Why it's worth it.** Code that holds an immutable collection knows it will never change under it. A snapshot stays a snapshot. Two variables can share one list without the surprises of aliasing (lesson 2.5.2), because neither can change it. And an undo history can keep every old version. Unit 3.10 comes back to immutable data, as a habit of functional programming.
            """,
        Examples =
        [
            new WorkedExample(
                "A new list, and the old one",
                """
                using System.Collections.Immutable;

                ImmutableList<string> party = ["Ayla", "Bram"];
                ImmutableList<string> bigger = party.Add("Cole");
                party = party.Add("Dara");

                Console.WriteLine($"party: {string.Join(", ", party)}");
                Console.WriteLine($"bigger: {string.Join(", ", bigger)}");
                """,
                """
                This prints:

                ```text
                party: Ayla, Bram, Dara
                bigger: Ayla, Bram, Cole
                ```

                Both Adds start from the same two-name list. The first gives back a list with Cole, kept in bigger. The second gives back a list with Dara, and stores it in party itself, so party moves on to the new version. bigger was made from the old version, so Dara never reaches it, and Cole never reaches party.

                **Try this:** write `party.Add("Wren");` on a line of its own, before the WriteLines. It compiles, but Wren appears nowhere: the new list was thrown away.
                """),
            new WorkedExample(
                "A snapshot at the gate",
                """
                using System.Collections.Immutable;

                List<string> bag = ["rope", "torch"];
                ImmutableList<string> atTheGate = bag.ToImmutableList();

                bag.Add("lantern");
                bag.Remove("rope");

                Console.WriteLine($"Bag now: {string.Join(", ", bag)}");
                Console.WriteLine($"Bag at the gate: {string.Join(", ", atTheGate)}");
                """,
                """
                This prints:

                ```text
                Bag now: torch, lantern
                Bag at the gate: rope, torch
                ```

                The bag is an ordinary List, because it changes all through the dungeon. At the gate, ToImmutableList copies its items into an immutable list. Adding the lantern and losing the rope change the bag, but not the snapshot, which still shows what the hero carried in.

                **Try this:** replace `bag.ToImmutableList()` with plain `bag`, and change the snapshot's type to `List<string>`. Now both lines show the same list, because there's only one list with two names.
                """),
            new WorkedExample(
                "A blessing that wears off",
                """
                using System.Collections.Immutable;

                Dictionary<string, int> start = new()
                {
                    ["Might"] = 12,
                    ["Vigour"] = 10,
                };
                ImmutableDictionary<string, int> baseStats = start.ToImmutableDictionary();
                ImmutableDictionary<string, int> blessed = baseStats.SetItem("Might", baseStats["Might"] + 3);

                Console.WriteLine($"Might: {baseStats["Might"]} -> {blessed["Might"]}");
                Console.WriteLine($"Vigour: {baseStats["Vigour"]} -> {blessed["Vigour"]}");
                """,
                """
                This prints:

                ```text
                Might: 12 -> 15
                Vigour: 10 -> 10
                ```

                The hero's base stats are made once, as an immutable dictionary copied from an ordinary one. A blessing is a new version with Might raised by 3: SetItem gives back a new dictionary and leaves the base stats alone. When the blessing wears off, the game just goes back to using baseStats, which was never touched.

                **Try this:** bless Vigour as well, by calling SetItem on blessed: `blessed = blessed.SetItem("Vigour", 12);`. The base stats still say 10.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using System.Collections.Immutable;

                ImmutableList<int> rolls = [3, 5];
                rolls.Add(6);
                Console.WriteLine(rolls.Count);
                """,
                "What does this print?",
                ["2", "3", "6", "It doesn't compile, because Add's answer isn't used"],
                0,
                "Add gives back a new list with 6 in it, but nothing keeps it. rolls itself still holds 3 and 5."),
            new PredictQuestion(
                """
                using System.Collections.Immutable;

                ImmutableList<string> a = ["rope"];
                ImmutableList<string> b = a.Add("torch");
                a = a.Add("map");
                Console.WriteLine(string.Join(", ", a));
                Console.WriteLine(string.Join(", ", b));
                """,
                "What does this print?",
                ["rope, map, then rope, torch", "rope, torch, map, then rope, torch", "rope, map, then rope, torch, map", "rope, then rope, torch"],
                0,
                "Each Add starts from the list it's called on. b was made from a when a held only rope, so it never sees the map."),
            new PredictQuestion(
                """
                using System.Collections.Immutable;

                ImmutableList<string> party = ["Ayla", "Bram"];
                party[0] = "Wren";
                """,
                "What happens?",
                ["Error CS0200: the indexer is read only", "party becomes Wren, Bram", "It compiles, but party is unchanged", "It stops with a NotSupportedException"],
                0,
                "An immutable list's indexer can only read. party = party.SetItem(0, \"Wren\"); makes a new version with Wren in front."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "3.3.5.e1",
                Tier = ExerciseTier.Core,
                Title = "The party, and the party with Cole",
                Prompt = """
                    Write a program with `using System.Collections.Immutable;` at the top. Make an `ImmutableList<string>` called `party` holding Ayla and Bram, then make `withCole` by adding Cole to it, and print both:

                    ```text
                    Party: Ayla, Bram
                    With Cole: Ayla, Bram, Cole
                    ```
                    """,
                ExpectedOutput = "Party: Ayla, Bram\nWith Cole: Ayla, Bram, Cole",
                MustContain = ["using System.Collections.Immutable;", "ImmutableList<string>", ".Add("],
                MustNotContain = ["Ayla, Bram, Cole", "Party: Ayla"],
                Hint = "ImmutableList<string> withCole = party.Add(\"Cole\"); leaves party as it was. Print each with string.Join(\", \", ...).",
                Solution = """
                    using System.Collections.Immutable;

                    ImmutableList<string> party = ["Ayla", "Bram"];
                    ImmutableList<string> withCole = party.Add("Cole");

                    Console.WriteLine($"Party: {string.Join(", ", party)}");
                    Console.WriteLine($"With Cole: {string.Join(", ", withCole)}");
                    """,
            },
            new Exercise
            {
                Id = "3.3.5.e2",
                Tier = ExerciseTier.Core,
                Title = "Without Bram, and Wren in front",
                Prompt = """
                    Write a program that makes an `ImmutableList<string>` called `party` holding Ayla, Bram and Cole. Make `withoutBram` with Remove, and `wrenInFront` with SetItem, putting Wren at index 0. Print all three:

                    ```text
                    Party: Ayla, Bram, Cole
                    Without Bram: Ayla, Cole
                    Wren in front: Wren, Bram, Cole
                    ```
                    """,
                ExpectedOutput = "Party: Ayla, Bram, Cole\nWithout Bram: Ayla, Cole\nWren in front: Wren, Bram, Cole",
                MustContain = ["ImmutableList<string>", ".Remove(", ".SetItem(0,"],
                MustNotContain = ["Ayla, Cole", "Wren, Bram"],
                Hint = "Both start from party: party.Remove(\"Bram\") and party.SetItem(0, \"Wren\"). Neither changes party, so the first line still shows all three.",
                Solution = """
                    using System.Collections.Immutable;

                    ImmutableList<string> party = ["Ayla", "Bram", "Cole"];
                    ImmutableList<string> withoutBram = party.Remove("Bram");
                    ImmutableList<string> wrenInFront = party.SetItem(0, "Wren");

                    Console.WriteLine($"Party: {string.Join(", ", party)}");
                    Console.WriteLine($"Without Bram: {string.Join(", ", withoutBram)}");
                    Console.WriteLine($"Wren in front: {string.Join(", ", wrenInFront)}");
                    """,
            },
            new Exercise
            {
                Id = "3.3.5.e3",
                Tier = ExerciseTier.Core,
                Title = "The quests that never arrived",
                Prompt = """
                    The hero accepts two more quests, but the log still shows only one. Fix the program so each Add is kept, and it prints:

                    ```text
                    3 quests
                    Herbs for the healer, Wolves at the mill, The missing ferryman
                    ```
                    """,
                StarterCode = """
                    using System.Collections.Immutable;

                    ImmutableList<string> quests = ["Herbs for the healer"];
                    quests.Add("Wolves at the mill");
                    quests.Add("The missing ferryman");

                    Console.WriteLine($"{quests.Count} quests");
                    Console.WriteLine(string.Join(", ", quests));
                    """,
                ExpectedOutput = "3 quests\nHerbs for the healer, Wolves at the mill, The missing ferryman",
                MustContain = ["ImmutableList<string>", "quests = quests.Add("],
                MustNotContain = ["List<string> quests = [\"Herbs for the healer\", "],
                Hint = "Add gives back a new list and leaves quests alone. Store what it gives back: quests = quests.Add(...);.",
                Solution = """
                    using System.Collections.Immutable;

                    ImmutableList<string> quests = ["Herbs for the healer"];
                    quests = quests.Add("Wolves at the mill");
                    quests = quests.Add("The missing ferryman");

                    Console.WriteLine($"{quests.Count} quests");
                    Console.WriteLine(string.Join(", ", quests));
                    """,
            },
            new Exercise
            {
                Id = "3.3.5.e4",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the snapshot",
                Prompt = """
                    Without looking back, write a program that makes an ordinary `List<string>` bag holding rope and torch, takes an immutable snapshot of it with ToImmutableList, then adds a lantern to the bag. Print the bag and the snapshot, with their counts:

                    ```text
                    In the bag: rope, torch, lantern (3)
                    At the gate: rope, torch (2)
                    ```
                    """,
                ExpectedOutput = "In the bag: rope, torch, lantern (3)\nAt the gate: rope, torch (2)",
                MustContain = ["ToImmutableList()", "ImmutableList<string>", "bag.Add("],
                MustNotContain = ["rope, torch, lantern", "(2)"],
                Hint = "Don't forget the using for System.Collections.Immutable. ImmutableList<string> atTheGate = bag.ToImmutableList(); copies the bag's items, so adding to the bag afterwards doesn't reach it.",
                Solution = """
                    using System.Collections.Immutable;

                    List<string> bag = ["rope", "torch"];
                    ImmutableList<string> atTheGate = bag.ToImmutableList();
                    bag.Add("lantern");

                    Console.WriteLine($"In the bag: {string.Join(", ", bag)} ({bag.Count})");
                    Console.WriteLine($"At the gate: {string.Join(", ", atTheGate)} ({atTheGate.Count})");
                    """,
            },
            new Exercise
            {
                Id = "3.3.5.e5",
                Tier = ExerciseTier.Stretch,
                Title = "The ranger's blessing",
                Prompt = """
                    Write a program that makes an ordinary dictionary of a ranger's stats, `Might` 12, `Finesse` 9 and `Vigour` 10, and turns it into an `ImmutableDictionary<string, int>` called `baseStats` with ToImmutableDictionary. A blessing raises Might by 3 and Vigour by 2: make `blessed` from baseStats with two SetItem calls. Then print each stat, in this order, before and after:

                    ```text
                    Might: 12 -> 15
                    Finesse: 9 -> 9
                    Vigour: 10 -> 12
                    ```
                    """,
                ExpectedOutput = "Might: 12 -> 15\nFinesse: 9 -> 9\nVigour: 10 -> 12",
                MustContain = ["ImmutableDictionary<string, int>", "ToImmutableDictionary()", ".SetItem("],
                MustNotContain = ["12 -> 15", "10 -> 12"],
                Hint = "blessed = baseStats.SetItem(\"Might\", baseStats[\"Might\"] + 3); then blessed = blessed.SetItem(\"Vigour\", ...). To print in a set order, loop over an array of the three names and look each one up in both dictionaries.",
                Solution = """
                    using System.Collections.Immutable;

                    Dictionary<string, int> start = new()
                    {
                        ["Might"] = 12,
                        ["Finesse"] = 9,
                        ["Vigour"] = 10,
                    };
                    ImmutableDictionary<string, int> baseStats = start.ToImmutableDictionary();

                    ImmutableDictionary<string, int> blessed = baseStats.SetItem("Might", baseStats["Might"] + 3);
                    blessed = blessed.SetItem("Vigour", blessed["Vigour"] + 2);

                    string[] names = ["Might", "Finesse", "Vigour"];
                    foreach (string name in names)
                    {
                        Console.WriteLine($"{name}: {baseStats[name]} -> {blessed[name]}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.3.5.e6",
                Tier = ExerciseTier.Stretch,
                Title = "What the world remembers",
                Prompt = """
                    Emberfall remembers the player's choices as flags. Write a program that starts from an empty `ImmutableHashSet<string>`, `ImmutableHashSet<string>.Empty`, and makes `afterMill` by adding `helped the miller` to it, then `again` by adding the same flag to afterMill. Print whether each version holds the flag, and how many flags `again` has:

                    ```text
                    At the start: False
                    After the mill: True
                    Flags after adding it twice: 1
                    ```
                    """,
                ExpectedOutput = "At the start: False\nAfter the mill: True\nFlags after adding it twice: 1",
                MustContain = ["ImmutableHashSet<string>.Empty", ".Add(", ".Contains("],
                MustNotContain = ["Start: False", "twice: 1"],
                Hint = "ImmutableHashSet<string> start = ImmutableHashSet<string>.Empty; then each Add gives back a new set. A set holds each value once, so adding the flag a second time leaves 1.",
                Solution = """
                    using System.Collections.Immutable;

                    ImmutableHashSet<string> start = ImmutableHashSet<string>.Empty;
                    ImmutableHashSet<string> afterMill = start.Add("helped the miller");
                    ImmutableHashSet<string> again = afterMill.Add("helped the miller");

                    Console.WriteLine($"At the start: {start.Contains("helped the miller")}");
                    Console.WriteLine($"After the mill: {afterMill.Contains("helped the miller")}");
                    Console.WriteLine($"Flags after adding it twice: {again.Count}");
                    """,
            },
            new Exercise
            {
                Id = "3.3.5.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Market day prices",
                Prompt = """
                    On market day, everything is half price, rounded down. Write a program that turns this dictionary into an `ImmutableDictionary<string, int>` called `prices`, then makes `sale`, starting from prices, with a foreach over prices that uses SetItem to halve each one. Print every good A to Z, with both prices:

                    ```
                    Dictionary<string, int> list = new()
                    {
                        ["torch"] = 3,
                        ["lantern"] = 8,
                        ["rope"] = 2,
                    };
                    ```

                    ```text
                    lantern: 8 -> 4
                    rope: 2 -> 1
                    torch: 3 -> 1
                    ```
                    """,
                ExpectedOutput = "lantern: 8 -> 4\nrope: 2 -> 1\ntorch: 3 -> 1",
                MustContain = ["ImmutableDictionary<string, int>", ".SetItem(", ".Sort()"],
                MustNotContain = ["8 -> 4", "lantern: 8"],
                Hint = "ImmutableDictionary<string, int> sale = prices; then foreach (var (name, price) in prices) { sale = sale.SetItem(name, price / 2); }. prices never changes, so it's safe to loop over. To print A to Z, sort a list of its keys.",
                Solution = """
                    using System.Collections.Immutable;

                    Dictionary<string, int> list = new()
                    {
                        ["torch"] = 3,
                        ["lantern"] = 8,
                        ["rope"] = 2,
                    };
                    ImmutableDictionary<string, int> prices = list.ToImmutableDictionary();

                    ImmutableDictionary<string, int> sale = prices;
                    foreach (var (name, price) in prices)
                    {
                        sale = sale.SetItem(name, price / 2);
                    }

                    List<string> names = new List<string>(prices.Keys);
                    names.Sort();
                    foreach (string name in names)
                    {
                        Console.WriteLine($"{name}: {prices[name]} -> {sale[name]}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.3.5.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Undo for the bag",
                Prompt = """
                    Write a program where the bag is an `ImmutableList<string>`, and every version it had is kept on a `Stack<ImmutableList<string>>` called `history`, so Undo can bring the last one back. Read commands until `done`, printing `Command?` before each one:

                    - `take NAME`: push the bag onto history, then add the item.
                    - `drop NAME`: if the bag has it, push the bag onto history, then remove it. If not, print `You have no NAME.` and change nothing.
                    - `undo`: pop the last version off history and make it the bag, printing `Undone.`. With no history, print `Nothing to undo.`
                    - anything else: print `Try take NAME, drop NAME, undo or done.`

                    After take, drop and a successful undo, print the bag as `Bag: rope, torch`, or `Bag: (empty)` when it's empty. If the player types `take rope`, `take torch`, `drop saddle`, `drop rope`, `undo`, `undo`, `undo`, `undo`, `sing` and `done`, it prints:

                    ```text
                    Command?
                    Bag: rope
                    Command?
                    Bag: rope, torch
                    Command?
                    You have no saddle.
                    Command?
                    Bag: torch
                    Command?
                    Undone.
                    Bag: rope, torch
                    Command?
                    Undone.
                    Bag: rope
                    Command?
                    Undone.
                    Bag: (empty)
                    Command?
                    Nothing to undo.
                    Command?
                    Try take NAME, drop NAME, undo or done.
                    Command?
                    ```
                    """,
                ExpectedOutput = "Command?\nBag: rope\nCommand?\nBag: rope, torch\nCommand?\nYou have no saddle.\nCommand?\nBag: torch\nCommand?\nUndone.\nBag: rope, torch\nCommand?\nUndone.\nBag: rope\nCommand?\nUndone.\nBag: (empty)\nCommand?\nNothing to undo.\nCommand?\nTry take NAME, drop NAME, undo or done.\nCommand?",
                Input = ["take rope", "take torch", "drop saddle", "drop rope", "undo", "undo", "undo", "undo", "sing", "done"],
                MustContain = ["Stack<ImmutableList<string>>", "ImmutableList<string>", "history.Push(bag)", "TryPop(out"],
                MustNotContain = ["Bag: rope, torch", "Bag: torch"],
                Hint = "Every old version is still whole, because nothing could change it, so undo is just bag = the popped version. A local function ShowBag() can print the bag either way. ImmutableList<string> bag = []; starts it empty.",
                Solution = """
                    using System.Collections.Immutable;

                    ImmutableList<string> bag = [];
                    Stack<ImmutableList<string>> history = new();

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
                            history.Push(bag);
                            bag = bag.Add(line.Substring(5));
                            ShowBag();
                        }
                        else if (line.StartsWith("drop "))
                        {
                            string item = line.Substring(5);
                            if (bag.Contains(item))
                            {
                                history.Push(bag);
                                bag = bag.Remove(item);
                                ShowBag();
                            }
                            else
                            {
                                Console.WriteLine($"You have no {item}.");
                            }
                        }
                        else if (line == "undo")
                        {
                            if (history.TryPop(out ImmutableList<string>? before))
                            {
                                bag = before;
                                Console.WriteLine("Undone.");
                                ShowBag();
                            }
                            else
                            {
                                Console.WriteLine("Nothing to undo.");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Try take NAME, drop NAME, undo or done.");
                        }
                    }

                    void ShowBag()
                    {
                        if (bag.Count == 0)
                        {
                            Console.WriteLine("Bag: (empty)");
                        }
                        else
                        {
                            Console.WriteLine($"Bag: {string.Join(", ", bag)}");
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "3.3.5.d1",
                Prompt = """
                    This program won't run. The compiler reports **CS0200**: the indexer of 'ImmutableList<int>' cannot be assigned to, because it is read only. A potion raises the hero's second stat to 12. Fix it, keeping stats immutable, so it prints:

                    ```text
                    Before: 10, 8, 14
                    After: 10, 12, 14
                    ```
                    """,
                BrokenCode = """
                    using System.Collections.Immutable;

                    ImmutableList<int> stats = [10, 8, 14];
                    Console.WriteLine($"Before: {string.Join(", ", stats)}");

                    stats[1] = 12;
                    Console.WriteLine($"After: {string.Join(", ", stats)}");
                    """,
                ExpectedOutput = "Before: 10, 8, 14\nAfter: 10, 12, 14",
                Hint = "An immutable list can't be changed, only replaced by a new version. SetItem(index, value) gives back the new version: store it in stats.",
                Solution = """
                    using System.Collections.Immutable;

                    ImmutableList<int> stats = [10, 8, 14];
                    Console.WriteLine($"Before: {string.Join(", ", stats)}");

                    stats = stats.SetItem(1, 12);
                    Console.WriteLine($"After: {string.Join(", ", stats)}");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does Add do on an ImmutableList<T>?",
                null,
                ["Gives back a new list with the item added, and leaves the original as it was", "Adds the item to the list, like List<T>'s Add", "Stops the program, because the list can't change", "Nothing at all"],
                0,
                "Every method that would change an immutable collection gives back a new one instead. To keep it, store what it gives back."),
            new QuizQuestion(
                "Why does this print 1?",
                "ImmutableList<string> quests = [\"Herbs\"];\nquests.Add(\"Wolves\");\nConsole.WriteLine(quests.Count);",
                ["Add's new list is thrown away; quests = quests.Add(\"Wolves\"); would keep it", "An immutable list can only hold one item", "Add only works on an empty list", "Count counts the items that were there first"],
                0,
                "The call makes a new list with two quests, but nothing refers to it, so it's lost. quests still holds one."),
            new QuizQuestion(
                "What do you need at the top of a program that uses ImmutableList<T>?",
                null,
                ["using System.Collections.Immutable;", "Nothing: it's in the implicit usings", "using System.Collections.Generic;", "using System.Linq;"],
                0,
                "System.Collections.Immutable isn't one of the implicit usings, so without the directive the compiler reports CS0246."),
            new QuizQuestion(
                "How is an immutable collection different from a readonly List field?",
                null,
                ["readonly only stops the field being given a different list; the list itself can still be changed with Add", "There's no difference", "A readonly List can't be read", "An immutable collection can be changed, but only once"],
                0,
                "readonly is about the variable. Immutable is about the collection: no code anywhere can change it."),
            new QuizQuestion(
                "Why isn't Add on an ImmutableList<T> as slow as copying the whole list?",
                null,
                ["The new list shares almost all of its tree with the old one, which is safe because neither can change", "It doesn't make a new list at all", "It only copies the first 10 items", "It changes the old list when nobody is using it"],
                0,
                "Only the few nodes on the path to the new item are made new. Everything else is shared."),
        ],
        RecapCards =
        [
            new RecapCard("3.3.5.c1", "What is an immutable collection?", "A collection that can never change. Methods like Add give back a new collection and leave the old one as it was. They're in System.Collections.Immutable."),
            new RecapCard("3.3.5.c2", "How do you keep a change to an immutable list?", "Store what the method gives back: party = party.Add(\"Cole\");. On its own, party.Add(\"Cole\"); changes nothing."),
            new RecapCard("3.3.5.c3", "How do you replace an item in an ImmutableList<T>?", "list = list.SetItem(index, value);. The indexer only reads, so list[i] = value is CS0200."),
            new RecapCard("3.3.5.c4", "How do you make an immutable copy of an ordinary collection?", "With ToImmutableList(), ToImmutableDictionary(), ToImmutableHashSet() or ToImmutableArray(). Later changes to the original don't reach the copy."),
        ],
    };

    private static LessonContent FrozenCollections() => new()
    {
        LessonId = "3.3.6",
        Concept = """
            Some tables are filled once, when the game starts, and then only ever read: the price of every item, the mana cost of every spell, the words the command parser knows. A **frozen collection** is a dictionary or set that can't change once it's made, built to be as quick as possible to read. .NET has two, in the namespace System.Collections.Frozen: `FrozenDictionary<TKey, TValue>` and `FrozenSet<T>`.

            **Why you'd want it.** Emberfall will look items, spells and foes up thousands of times a session, and those tables never change while it runs. A Dictionary would do the job, but it's built to cope with changes it will never get. A frozen dictionary does the slow part, working out the quickest way to find its keys, once, when it's made. After that, every lookup gains, and no code can change the table by mistake.

            Think of the map printed in the guide book. The printer takes far longer over it than you would over a sketch, but it's made once, it can't be redrawn, and everyone reads it quickly for years.

            **A frozen dictionary in action:**

            ```
            using System.Collections.Frozen;

            Dictionary<string, int> prices = new()
            {
                ["rope"] = 2,
                ["torch"] = 1,
                ["lantern"] = 8,
            };
            FrozenDictionary<string, int> priceList = prices.ToFrozenDictionary();

            Console.WriteLine(priceList["lantern"]);
            Console.WriteLine(priceList.ContainsKey("saddle"));
            Console.WriteLine(priceList.Count);
            ```

            ```text
            8
            False
            3
            ```

            **Piece by piece:**

            - `using System.Collections.Frozen;` lets the program use the frozen collections by their short names. It isn't one of the implicit usings, so it goes at the top.
            - The table is built as an ordinary Dictionary, which can be filled however you like.
            - `prices.ToFrozenDictionary()` makes a frozen copy of it. You can't make a FrozenDictionary with new, and it has no Add: ToFrozenDictionary is the way to make one.
            - From then on, you read it as you'd read a Dictionary: the indexer, ContainsKey, TryGetValue, GetValueOrDefault, Count, Keys, Values and foreach all work.

            **Frozen sets.** `ToFrozenSet()` makes a FrozenSet<T> from a set, a list or an array. It answers Contains as quickly as possible, and has Count and foreach:

            ```
            string[] words = ["look", "take", "go", "rest"];
            FrozenSet<string> verbs = words.ToFrozenSet();
            Console.WriteLine(verbs.Contains("go"));
            ```

            **Ignoring capitals.** A frozen collection doesn't take the comparer of the collection it's made from. With nothing passed in, ToFrozenDictionary uses the default comparer, so capitals count. To ignore them, pass the comparer again: `prices.ToFrozenDictionary(StringComparer.OrdinalIgnoreCase)`, and the same for ToFrozenSet (lesson 3.2.9).

            **Still no order.** A frozen collection's foreach promises no order, as a Dictionary's doesn't (lesson 3.2.4). To print one in order, sort a copy of its keys.

            **Frozen or immutable?** Both refuse to change. An immutable collection (lesson 3.3.5) is built to give you new versions cheaply, for data that moves on a step at a time. A frozen collection gives you no new versions at all: it's for data that's made once and only read.

            **The rules:**

            1. Put `using System.Collections.Frozen;` at the top.
            2. Build the table as a Dictionary, a HashSet, a List or an array, then freeze it with ToFrozenDictionary or ToFrozenSet.
            3. Read it the way you'd read a Dictionary or a HashSet.
            4. Nothing can be added, changed or removed.
            5. Pass a comparer, such as StringComparer.OrdinalIgnoreCase, when you freeze it if you need one.

            **Common mistakes:**

            - `priceList.Add("saddle", 30);` is **CS1061**, which says 'FrozenDictionary<string, int>' does not contain a definition for 'Add'. Setting a value with `priceList["rope"] = 3;` doesn't compile either. If the table must change while the game runs, it shouldn't be frozen.
            - Freezing a dictionary that ignores capitals, and expecting the frozen one to ignore them too. Pass the comparer to ToFrozenDictionary.
            - Freezing something used only once or twice. Making a frozen collection takes longer than making a Dictionary, and that time only pays off over many lookups.
            - Leaving out the using: **CS0246**, the type or namespace name 'FrozenDictionary<,>' could not be found.
            """,
        UnderTheHood = """
            **Studying the keys.** When a Dictionary is made, it can't know what keys will come, so it uses one way of filing that suits any keys. A frozen dictionary knows all its keys before it files a single one, and .NET uses that. ToFrozenDictionary looks at the keys and chooses a way of finding them that suits exactly those keys. For a handful of keys, it may simply compare them all. For strings, it may find that a few of the characters, or the lengths, are enough to tell them apart, and work out hash codes from just those, which is quicker than reading every character.

            **A high cost to make.** Microsoft's documentation describes FrozenDictionary as having a relatively high cost to create but excellent lookup performance, ideal for a dictionary created once, perhaps when the program starts, and used for the rest of its life. That's the deal: pay once, then read cheaply for ever.

            **No changing methods.** A FrozenDictionary simply has no Add, no Remove and no setter on its indexer, which is why trying to change one is a compile error and not a surprise while the game runs. Its Keys and Values are ImmutableArrays (lesson 3.3.5), which can't be changed either.

            **Three kinds of not changing.** Immutable collections make new versions cheaply. Frozen collections never make new versions, and read fastest. Unit 3.4 brings a third kind: a read-only view, which shares an ordinary collection with other code so that they can read it but not change it, while the code that owns it still can.
            """,
        Examples =
        [
            new WorkedExample(
                "The price list",
                """
                using System.Collections.Frozen;

                Dictionary<string, int> prices = new()
                {
                    ["rope"] = 2,
                    ["torch"] = 1,
                    ["lantern"] = 8,
                };
                FrozenDictionary<string, int> priceList = prices.ToFrozenDictionary();

                string[] asked = ["lantern", "saddle", "rope"];
                foreach (string item in asked)
                {
                    if (priceList.TryGetValue(item, out int price))
                    {
                        Console.WriteLine($"A {item} costs {price} gold.");
                    }
                    else
                    {
                        Console.WriteLine($"There's no {item} for sale.");
                    }
                }
                """,
                """
                This prints:

                ```text
                A lantern costs 8 gold.
                There's no saddle for sale.
                A rope costs 2 gold.
                ```

                The prices are filled into an ordinary Dictionary, then frozen in one call. TryGetValue works on the frozen one exactly as on a Dictionary (lesson 3.2.3): true and the price when the key is there, false when it isn't.

                **Try this:** after the freeze, add `prices["saddle"] = 30;`. The ordinary dictionary changes, but the frozen copy doesn't, so the saddle is still not for sale.
                """),
            new WorkedExample(
                "Words the parser knows",
                """
                using System.Collections.Frozen;

                string[] words = ["look", "take", "go", "rest"];
                FrozenSet<string> verbs = words.ToFrozenSet(StringComparer.OrdinalIgnoreCase);

                string[] typed = ["LOOK", "dance", "Go", "rest"];
                foreach (string word in typed)
                {
                    string answer = verbs.Contains(word) ? "known" : "unknown";
                    Console.WriteLine($"{word}: {answer}");
                }

                Console.WriteLine($"The parser knows {verbs.Count} verbs.");
                """,
                """
                This prints:

                ```text
                LOOK: known
                dance: unknown
                Go: known
                rest: known
                The parser knows 4 verbs.
                ```

                The verbs are fixed when the game is written, so they're frozen into a set at the start. Passing StringComparer.OrdinalIgnoreCase to ToFrozenSet makes it ignore capitals, so LOOK and Go are found.

                **Try this:** take out `StringComparer.OrdinalIgnoreCase`, leaving `words.ToFrozenSet()`. Now LOOK and Go are unknown, because the default comparer counts capitals.
                """),
            new WorkedExample(
                "The spell table, in order",
                """
                using System.Collections.Frozen;

                Dictionary<string, int> costs = new()
                {
                    ["spark"] = 2,
                    ["frost"] = 4,
                    ["ward"] = 3,
                };
                FrozenDictionary<string, int> spells = costs.ToFrozenDictionary();

                List<string> names = new List<string>(spells.Keys);
                names.Sort();
                foreach (string name in names)
                {
                    Console.WriteLine($"{name}: {spells[name]} mana");
                }
                """,
                """
                This prints:

                ```text
                frost: 4 mana
                spark: 2 mana
                ward: 3 mana
                ```

                A frozen dictionary promises no order, so the program copies its keys into a list, sorts the list, and looks each spell up, exactly as with a Dictionary in lesson 3.2.4. The spell table itself is never changed.

                **Try this:** add a spell, `["flare"] = 5`, to costs before it's frozen. It comes first, just before frost, because l comes before r.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using System.Collections.Frozen;

                Dictionary<string, int> stock = new() { ["rope"] = 3 };
                FrozenDictionary<string, int> frozen = stock.ToFrozenDictionary();
                stock["rope"] = 0;
                stock["torch"] = 5;
                Console.WriteLine($"{frozen["rope"]} {frozen.Count}");
                """,
                "What does this print?",
                ["3 1", "0 2", "0 1", "3 2"],
                0,
                "ToFrozenDictionary makes a copy. Changes to the ordinary dictionary afterwards don't reach it."),
            new PredictQuestion(
                """
                using System.Collections.Frozen;

                Dictionary<string, int> prices = new(StringComparer.OrdinalIgnoreCase) { ["Rope"] = 2 };
                FrozenDictionary<string, int> frozen = prices.ToFrozenDictionary();
                Console.WriteLine(prices.ContainsKey("ROPE"));
                Console.WriteLine(frozen.ContainsKey("ROPE"));
                """,
                "What does this print?",
                ["True, then False", "True, then True", "False, then False", "It doesn't compile"],
                0,
                "The ordinary dictionary ignores capitals, but the frozen copy was made with no comparer, so it uses the default one, where capitals count."),
            new PredictQuestion(
                """
                using System.Collections.Frozen;

                string[] words = ["look", "go"];
                FrozenSet<string> verbs = words.ToFrozenSet();
                verbs.Add("rest");
                """,
                "What happens?",
                ["Error CS1061: a FrozenSet has no Add", "verbs now holds 3 words", "It compiles, but verbs still holds 2", "It stops with an exception when Add runs"],
                0,
                "A frozen set can't change, so it has no Add at all. If the words must change, use a HashSet."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "3.3.6.e1",
                Tier = ExerciseTier.Core,
                Title = "Freeze the price list",
                Prompt = """
                    Write a program with `using System.Collections.Frozen;` that builds a `Dictionary<string, int>` of prices, `salve` 6, `rope` 2 and `map` 5, then freezes it into a `FrozenDictionary<string, int>` called `priceList`. From the frozen one, print the price of a map, whether it has a saddle, and how many goods it holds:

                    ```text
                    Map: 5 gold
                    Has a saddle: False
                    Goods: 3
                    ```
                    """,
                ExpectedOutput = "Map: 5 gold\nHas a saddle: False\nGoods: 3",
                MustContain = ["using System.Collections.Frozen;", "FrozenDictionary<string, int>", "ToFrozenDictionary()", "priceList["],
                MustNotContain = ["Map: 5", "Goods: 3"],
                Hint = "Fill a Dictionary with new() and braces, then FrozenDictionary<string, int> priceList = prices.ToFrozenDictionary();. Read it with priceList[\"map\"], ContainsKey and Count.",
                Solution = """
                    using System.Collections.Frozen;

                    Dictionary<string, int> prices = new()
                    {
                        ["salve"] = 6,
                        ["rope"] = 2,
                        ["map"] = 5,
                    };
                    FrozenDictionary<string, int> priceList = prices.ToFrozenDictionary();

                    Console.WriteLine($"Map: {priceList["map"]} gold");
                    Console.WriteLine($"Has a saddle: {priceList.ContainsKey("saddle")}");
                    Console.WriteLine($"Goods: {priceList.Count}");
                    """,
            },
            new Exercise
            {
                Id = "3.3.6.e2",
                Tier = ExerciseTier.Core,
                Title = "Exits that never change",
                Prompt = """
                    The hall's exits are fixed when the dungeon is built. Write a program that freezes this array into a `FrozenSet<string>` called `exits` with ToFrozenSet, then checks each direction the player tries:

                    ```
                    string[] doors = ["north", "west"];
                    string[] tried = ["north", "east", "west"];
                    ```

                    ```text
                    north: you go north.
                    east: there's no way east.
                    west: you go west.
                    ```
                    """,
                ExpectedOutput = "north: you go north.\neast: there's no way east.\nwest: you go west.",
                MustContain = ["FrozenSet<string>", "ToFrozenSet()", ".Contains("],
                MustNotContain = ["you go north", "no way east"],
                Hint = "FrozenSet<string> exits = doors.ToFrozenSet();. Then for each tried direction, exits.Contains(direction) decides which line to print.",
                Solution = """
                    using System.Collections.Frozen;

                    string[] doors = ["north", "west"];
                    string[] tried = ["north", "east", "west"];
                    FrozenSet<string> exits = doors.ToFrozenSet();

                    foreach (string direction in tried)
                    {
                        if (exits.Contains(direction))
                        {
                            Console.WriteLine($"{direction}: you go {direction}.");
                        }
                        else
                        {
                            Console.WriteLine($"{direction}: there's no way {direction}.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.3.6.e3",
                Tier = ExerciseTier.Core,
                Title = "A table that's only read",
                Prompt = """
                    This program fills a table of foes' health once, then only ever reads it. Freeze it: after filling `health`, make a `FrozenDictionary<string, int>` called `foes` from it, and do every lookup on foes instead. It should still print:

                    ```text
                    wolf: 40
                    bandit: 55
                    bear: 90
                    ```
                    """,
                StarterCode = """
                    Dictionary<string, int> health = new()
                    {
                        ["wolf"] = 40,
                        ["bandit"] = 55,
                        ["bear"] = 90,
                    };

                    string[] met = ["wolf", "bandit", "bear"];
                    foreach (string foe in met)
                    {
                        Console.WriteLine($"{foe}: {health[foe]}");
                    }
                    """,
                ExpectedOutput = "wolf: 40\nbandit: 55\nbear: 90",
                MustContain = ["using System.Collections.Frozen;", "FrozenDictionary<string, int> foes", "ToFrozenDictionary()", "foes[foe]"],
                MustNotContain = ["health[foe]"],
                Hint = "Add the using at the very top. Then FrozenDictionary<string, int> foes = health.ToFrozenDictionary(); after the braces, and look up foes[foe] in the loop.",
                Solution = """
                    using System.Collections.Frozen;

                    Dictionary<string, int> health = new()
                    {
                        ["wolf"] = 40,
                        ["bandit"] = 55,
                        ["bear"] = 90,
                    };
                    FrozenDictionary<string, int> foes = health.ToFrozenDictionary();

                    string[] met = ["wolf", "bandit", "bear"];
                    foreach (string foe in met)
                    {
                        Console.WriteLine($"{foe}: {foes[foe]}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.3.6.e4",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: any capitals",
                Prompt = """
                    Without looking back, write a program that builds a dictionary of prices, `Rope` 2 and `Lantern` 8, and freezes it into a FrozenDictionary that ignores capitals. Then look up `ROPE`, `lantern` and `Saddle` with TryGetValue, printing the price or saying there's none:

                    ```text
                    ROPE: 2 gold
                    lantern: 8 gold
                    Saddle: not for sale
                    ```
                    """,
                ExpectedOutput = "ROPE: 2 gold\nlantern: 8 gold\nSaddle: not for sale",
                MustContain = ["FrozenDictionary<string, int>", "ToFrozenDictionary(StringComparer.OrdinalIgnoreCase)", "TryGetValue("],
                MustNotContain = ["ROPE: 2", "lantern: 8"],
                Hint = "The comparer goes to ToFrozenDictionary itself; a frozen dictionary doesn't take one from the dictionary it's made from. Loop over an array of the three names.",
                Solution = """
                    using System.Collections.Frozen;

                    Dictionary<string, int> prices = new()
                    {
                        ["Rope"] = 2,
                        ["Lantern"] = 8,
                    };
                    FrozenDictionary<string, int> priceList = prices.ToFrozenDictionary(StringComparer.OrdinalIgnoreCase);

                    string[] asked = ["ROPE", "lantern", "Saddle"];
                    foreach (string name in asked)
                    {
                        if (priceList.TryGetValue(name, out int price))
                        {
                            Console.WriteLine($"{name}: {price} gold");
                        }
                        else
                        {
                            Console.WriteLine($"{name}: not for sale");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.3.6.e5",
                Tier = ExerciseTier.Stretch,
                Title = "The bestiary page",
                Prompt = """
                    Write a program that freezes this table of foes' levels into a `FrozenDictionary<string, int>`, then prints every foe A to Z with its level, and the highest level in the table:

                    ```
                    Dictionary<string, int> levels = new()
                    {
                        ["wolf"] = 3,
                        ["bear"] = 6,
                        ["bandit"] = 4,
                        ["ash drake"] = 12,
                    };
                    ```

                    ```text
                    ash drake: level 12
                    bandit: level 4
                    bear: level 6
                    wolf: level 3
                    Highest: 12
                    ```
                    """,
                ExpectedOutput = "ash drake: level 12\nbandit: level 4\nbear: level 6\nwolf: level 3\nHighest: 12",
                MustContain = ["FrozenDictionary<string, int>", ".Sort()", ".Values"],
                MustNotContain = ["Highest: 12", "drake: level"],
                Hint = "Copy the frozen dictionary's Keys into a list and Sort it to print A to Z. For the highest, go through its Values with foreach, keeping the biggest so far.",
                Solution = """
                    using System.Collections.Frozen;

                    Dictionary<string, int> levels = new()
                    {
                        ["wolf"] = 3,
                        ["bear"] = 6,
                        ["bandit"] = 4,
                        ["ash drake"] = 12,
                    };
                    FrozenDictionary<string, int> bestiary = levels.ToFrozenDictionary();

                    List<string> names = new List<string>(bestiary.Keys);
                    names.Sort();
                    foreach (string name in names)
                    {
                        Console.WriteLine($"{name}: level {bestiary[name]}");
                    }

                    int highest = 0;
                    foreach (int level in bestiary.Values)
                    {
                        highest = Math.Max(highest, level);
                    }

                    Console.WriteLine($"Highest: {highest}");
                    """,
            },
            new Exercise
            {
                Id = "3.3.6.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Bound to you",
                Prompt = """
                    Some items are bound to the hero and can never be sold. Write a program that freezes this array into a `FrozenSet<string>` called `bound`, then goes through the bag, selling every item that isn't bound and adding its price to the gold. Print each sale or refusal, then the gold:

                    ```
                    string[] boundItems = ["Ember blade", "Mother's ring"];
                    (string Name, int Price)[] bag = [("Wolf pelt", 4), ("Ember blade", 40), ("Old map", 3), ("Mother's ring", 25)];
                    ```

                    ```text
                    Sold the Wolf pelt for 4 gold.
                    The Ember blade is bound to you.
                    Sold the Old map for 3 gold.
                    The Mother's ring is bound to you.
                    Gold: 7
                    ```
                    """,
                ExpectedOutput = "Sold the Wolf pelt for 4 gold.\nThe Ember blade is bound to you.\nSold the Old map for 3 gold.\nThe Mother's ring is bound to you.\nGold: 7",
                MustContain = ["FrozenSet<string> bound", "ToFrozenSet()", "bound.Contains("],
                MustNotContain = ["Gold: 7", "Sold the Wolf"],
                Hint = "foreach (var (name, price) in bag) unpacks each item. If bound.Contains(name), refuse; otherwise print the sale and add price to the gold.",
                Solution = """
                    using System.Collections.Frozen;

                    string[] boundItems = ["Ember blade", "Mother's ring"];
                    (string Name, int Price)[] bag = [("Wolf pelt", 4), ("Ember blade", 40), ("Old map", 3), ("Mother's ring", 25)];
                    FrozenSet<string> bound = boundItems.ToFrozenSet();

                    int gold = 0;
                    foreach (var (name, price) in bag)
                    {
                        if (bound.Contains(name))
                        {
                            Console.WriteLine($"The {name} is bound to you.");
                        }
                        else
                        {
                            Console.WriteLine($"Sold the {name} for {price} gold.");
                            gold += price;
                        }
                    }

                    Console.WriteLine($"Gold: {gold}");
                    """,
            },
            new Exercise
            {
                Id = "3.3.6.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Ask the innkeeper",
                Prompt = """
                    The innkeeper knows a fixed set of rumours. Write a program that freezes this dictionary, ignoring capitals, then reads topics the player types until `done`, printing `Ask about?` before each one. For a known topic, print the rumour; for any other, print `She shrugs.`:

                    ```
                    Dictionary<string, string> rumours = new()
                    {
                        ["mill"] = "The miller hears wolves at night.",
                        ["ferry"] = "The ferryman hasn't been seen for days.",
                    };
                    ```

                    If the player types `Mill`, `dragons`, `FERRY` and `done`, it prints:

                    ```text
                    Ask about?
                    The miller hears wolves at night.
                    Ask about?
                    She shrugs.
                    Ask about?
                    The ferryman hasn't been seen for days.
                    Ask about?
                    ```
                    """,
                ExpectedOutput = "Ask about?\nThe miller hears wolves at night.\nAsk about?\nShe shrugs.\nAsk about?\nThe ferryman hasn't been seen for days.\nAsk about?",
                Input = ["Mill", "dragons", "FERRY", "done"],
                MustContain = ["FrozenDictionary<string, string>", "StringComparer.OrdinalIgnoreCase", "TryGetValue(", "Console.ReadLine()"],
                MustNotContain = ["Console.WriteLine(\"The miller"],
                Hint = "Freeze with rumours.ToFrozenDictionary(StringComparer.OrdinalIgnoreCase). In the loop, TryGetValue(topic, out string? rumour) finds it in any capitals.",
                Solution = """
                    using System.Collections.Frozen;

                    Dictionary<string, string> rumours = new()
                    {
                        ["mill"] = "The miller hears wolves at night.",
                        ["ferry"] = "The ferryman hasn't been seen for days.",
                    };
                    FrozenDictionary<string, string> known = rumours.ToFrozenDictionary(StringComparer.OrdinalIgnoreCase);

                    while (true)
                    {
                        Console.WriteLine("Ask about?");
                        string topic = Console.ReadLine() ?? "done";
                        if (topic == "done")
                        {
                            break;
                        }

                        if (known.TryGetValue(topic, out string? rumour))
                        {
                            Console.WriteLine(rumour);
                        }
                        else
                        {
                            Console.WriteLine("She shrugs.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.3.6.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The spellbook",
                Prompt = """
                    Write a program with a record `Spell(string Name, int Cost, int Damage)`, and a spellbook: a `FrozenDictionary<string, Spell>` that ignores capitals, built from this array by adding each spell under its own name to a Dictionary, then freezing it:

                    ```
                    Spell[] spells = [new Spell("Spark", 2, 6), new Spell("Frost", 4, 11), new Spell("Ember", 5, 15)];
                    ```

                    The hero has 10 mana. Read commands until `done`, printing `Cast?` before each one. For a spell in the book that the hero can afford, take its cost from the mana and print `Spark hits for 6. Mana left: 8`, using the spell's own name. For one that costs too much, print `Not enough mana for Ember.`. For anything else, print `You don't know NAME.` with the name as typed. If the player types `spark`, `FROST`, `ember`, `fireball`, `Spark` and `done`, it prints:

                    ```text
                    Cast?
                    Spark hits for 6. Mana left: 8
                    Cast?
                    Frost hits for 11. Mana left: 4
                    Cast?
                    Not enough mana for Ember.
                    Cast?
                    You don't know fireball.
                    Cast?
                    Spark hits for 6. Mana left: 2
                    Cast?
                    ```
                    """,
                ExpectedOutput = "Cast?\nSpark hits for 6. Mana left: 8\nCast?\nFrost hits for 11. Mana left: 4\nCast?\nNot enough mana for Ember.\nCast?\nYou don't know fireball.\nCast?\nSpark hits for 6. Mana left: 2\nCast?",
                Input = ["spark", "FROST", "ember", "fireball", "Spark", "done"],
                MustContain = ["record Spell(string Name, int Cost, int Damage)", "FrozenDictionary<string, Spell>", "ToFrozenDictionary(StringComparer.OrdinalIgnoreCase)", "TryGetValue("],
                MustNotContain = ["Mana left: 8", "Not enough mana for Ember"],
                Hint = "Fill a Dictionary<string, Spell> in a foreach with book.Add(spell.Name, spell), then freeze it with the comparer. TryGetValue(typed, out Spell? spell) gives you the record, with its proper Name, Cost and Damage. Check the cost before taking it off.",
                Solution = """
                    using System.Collections.Frozen;

                    Spell[] spells = [new Spell("Spark", 2, 6), new Spell("Frost", 4, 11), new Spell("Ember", 5, 15)];
                    Dictionary<string, Spell> book = [];
                    foreach (Spell spell in spells)
                    {
                        book.Add(spell.Name, spell);
                    }

                    FrozenDictionary<string, Spell> spellbook = book.ToFrozenDictionary(StringComparer.OrdinalIgnoreCase);
                    int mana = 10;

                    while (true)
                    {
                        Console.WriteLine("Cast?");
                        string typed = Console.ReadLine() ?? "done";
                        if (typed == "done")
                        {
                            break;
                        }

                        if (!spellbook.TryGetValue(typed, out Spell? spell))
                        {
                            Console.WriteLine($"You don't know {typed}.");
                        }
                        else if (spell.Cost > mana)
                        {
                            Console.WriteLine($"Not enough mana for {spell.Name}.");
                        }
                        else
                        {
                            mana -= spell.Cost;
                            Console.WriteLine($"{spell.Name} hits for {spell.Damage}. Mana left: {mana}");
                        }
                    }

                    record Spell(string Name, int Cost, int Damage);
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "3.3.6.d1",
                Prompt = """
                    The trader's price list should find goods in any capitals. The ordinary dictionary does, but the frozen one says the rope isn't for sale. Fix the freezing so it prints:

                    ```text
                    ROPE: 2 gold
                    Torch: 1 gold
                    ```
                    """,
                BrokenCode = """
                    using System.Collections.Frozen;

                    Dictionary<string, int> prices = new(StringComparer.OrdinalIgnoreCase)
                    {
                        ["rope"] = 2,
                        ["torch"] = 1,
                    };
                    FrozenDictionary<string, int> priceList = prices.ToFrozenDictionary();

                    string[] asked = ["ROPE", "Torch"];
                    foreach (string name in asked)
                    {
                        string answer = priceList.TryGetValue(name, out int price) ? $"{price} gold" : "not for sale";
                        Console.WriteLine($"{name}: {answer}");
                    }
                    """,
                ExpectedOutput = "ROPE: 2 gold\nTorch: 1 gold",
                Hint = "A frozen dictionary doesn't take the comparer of the dictionary it's made from. With nothing passed to ToFrozenDictionary, capitals count. Pass the comparer there.",
                Solution = """
                    using System.Collections.Frozen;

                    Dictionary<string, int> prices = new(StringComparer.OrdinalIgnoreCase)
                    {
                        ["rope"] = 2,
                        ["torch"] = 1,
                    };
                    FrozenDictionary<string, int> priceList = prices.ToFrozenDictionary(StringComparer.OrdinalIgnoreCase);

                    string[] asked = ["ROPE", "Torch"];
                    foreach (string name in asked)
                    {
                        string answer = priceList.TryGetValue(name, out int price) ? $"{price} gold" : "not for sale";
                        Console.WriteLine($"{name}: {answer}");
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "When is a frozen collection the right choice?",
                null,
                ["For a table made once, such as at start-up, and then read many times", "For a list that changes every turn", "For keeping old versions to undo", "For anything with fewer than ten items"],
                0,
                "A frozen collection takes longer to make, then reads as quickly as possible, and can never change. That pays off for tables read all game long."),
            new QuizQuestion(
                "How do you make a FrozenDictionary?",
                null,
                ["Build an ordinary Dictionary, then call ToFrozenDictionary() on it", "new FrozenDictionary<string, int>(), then Add each pair", "Square brackets, like a list", "Call Freeze() on a Dictionary"],
                0,
                "A FrozenDictionary can't be made with new, and has no Add. ToFrozenDictionary makes it from a collection of pairs, and ToFrozenSet makes a FrozenSet."),
            new QuizQuestion(
                "The dictionary ignores capitals. Does the frozen copy?",
                "Dictionary<string, int> prices = new(StringComparer.OrdinalIgnoreCase);\nFrozenDictionary<string, int> frozen = prices.ToFrozenDictionary();",
                ["No: with no comparer passed in, ToFrozenDictionary uses the default one, so capitals count", "Yes: it copies the comparer along with the pairs", "Only for keys added later", "It doesn't compile"],
                0,
                "Pass the comparer to ToFrozenDictionary itself: prices.ToFrozenDictionary(StringComparer.OrdinalIgnoreCase)."),
            new QuizQuestion(
                "What's the difference between a frozen and an immutable collection?",
                null,
                ["An immutable one gives you new versions cheaply; a frozen one never changes at all and is built for the quickest reads", "There's none", "A frozen one can be changed by its owner", "An immutable one is quicker to read"],
                0,
                "Both refuse to change. Immutable collections suit data that moves on a version at a time; frozen ones suit data that's made once and only read."),
            new QuizQuestion(
                "How do you print a FrozenDictionary's entries A to Z?",
                null,
                ["Copy its Keys into a list, Sort the list, and look each key up", "foreach over it: it's kept in order", "Call Sort() on it", "Print it with Console.WriteLine"],
                0,
                "A frozen dictionary promises no order, just like a Dictionary, and can't be sorted, since it can't change."),
        ],
        RecapCards =
        [
            new RecapCard("3.3.6.c1", "What is a frozen collection?", "A dictionary or set that can't change once it's made, built to be as quick as possible to read: FrozenDictionary<TKey, TValue> or FrozenSet<T>, in System.Collections.Frozen."),
            new RecapCard("3.3.6.c2", "How do you make a frozen collection?", "Build an ordinary collection, then call ToFrozenDictionary() or ToFrozenSet() on it. Pass a comparer to that call if you need one."),
            new RecapCard("3.3.6.c3", "What's the trade-off of a frozen collection?", "It costs more to make than a Dictionary, and then every lookup is quicker. It suits tables made once and read many times."),
            new RecapCard("3.3.6.c4", "Frozen, or immutable?", "Immutable when the data moves on a version at a time, with each change giving a new collection. Frozen when it's made once and only ever read."),
        ],
    };

    private static LessonContent ChoosingACollection() => new()
    {
        LessonId = "3.3.7",
        Concept = """
            You now know a dozen kinds of collection. Any of them can hold a few items, but each is quick at some jobs and slow or clumsy at others, and each one's name tells the reader how its items are used. Choosing well comes down to one question: what will the program do with these items most often? This lesson puts every collection side by side, with the questions that pick between them.

            **Why it matters.** A list of rooms visited works fine, until the map has 10,000 squares and every step searches all of them. A quest log kept in a Dictionary prints in a different order one day. A turn order kept in a List lets someone act out of turn by mistake. The right collection makes the code quicker, shorter and clearer; the wrong one hides bugs.

            Think of a workshop. Hammers hang on a pegboard, screws sit in labelled drawers, and jobs wait in a tray, oldest at the bottom. Any of them could hold a hammer, but each tool goes where it will be reached for.

            **Three jobs, three collections:**

            ```
            Queue<string> posted = new();
            posted.Enqueue("Herbs for the healer");
            posted.Enqueue("Wolves at the mill");

            Dictionary<string, int> rewards = new()
            {
                ["Herbs for the healer"] = 10,
                ["Wolves at the mill"] = 25,
            };
            HashSet<string> finished = [];

            while (posted.TryDequeue(out string? quest))
            {
                finished.Add(quest);
                Console.WriteLine($"{quest}: {rewards[quest]} gold");
            }

            Console.WriteLine($"Wolves dealt with: {finished.Contains("Wolves at the mill")}");
            ```

            ```text
            Herbs for the healer: 10 gold
            Wolves at the mill: 25 gold
            Wolves dealt with: True
            ```

            **Piece by piece:**

            - Quests are dealt with in the order they were posted, so they wait in a Queue.
            - Each reward is found by the quest's name, so rewards are a Dictionary.
            - Finished quests only ever answer "is this one done?", so they're a HashSet.

            **The questions to ask:**

            1. Is the number of items fixed? An array: stats, the days of the week, a grid.
            2. Do items come and go, kept in order, read by position? A List<T>. It's the everyday choice.
            3. Do you find items by a key, such as a name or an ID? A Dictionary<TKey, TValue>. If you need them in key order all the time, a SortedDictionary.
            4. Is the only question "is it in there?", with repeats meaning nothing? A HashSet<T>, or a SortedSet<T> to keep them in order.
            5. Is the oldest dealt with first? A Queue<T>.
            6. Is the newest dealt with first? A Stack<T>.
            7. Is the most urgent dealt with first? A PriorityQueue<TElement, TPriority>.
            8. Do you add and remove in the middle a lot, at nodes you're already holding? A LinkedList<T>, though a List is often still quicker.
            9. Must it never change? An immutable collection if you want new versions; a frozen one if it's made once and only read.

            **What each is quick at:**

            - Array and List: reading by index, and adding at the end of a list. Slow: Contains, and inserting or removing near the front of a big list.
            - Dictionary and HashSet: finding by key or value, whatever the size. No order.
            - SortedDictionary and SortedSet: always in order, with each add and lookup a little slower.
            - Queue and Stack: the front, or the top. The middle is out of reach.
            - PriorityQueue: the lowest priority. The rest are in no order.
            - LinkedList: changes at a node you hold. Finding the node is slow.
            - Immutable: a new version for each change, cheaply. Frozen: slow to make, quickest to read.

            **Collections of collections.** A Dictionary<string, Queue<string>> gives every trader her own line. A Dictionary<string, HashSet<string>> keeps the rooms each hero has seen. Choose the outer collection for how you find each group, and the inner one for what happens inside it.

            **Meaning first.** For a few hundred items, every collection is quick. So choose the one whose rules match what the items are. A Queue tells the reader "served in turn", and makes serving out of turn impossible. Speed decides only when collections grow large, or are used every turn.

            **Common mistakes:**

            - A List searched with Contains every turn, where a HashSet would go straight to the answer.
            - A Dictionary or HashSet printed in the order foreach gives, when the order matters.
            - A List used as a queue with RemoveAt(0), which moves every item each time.
            - A LinkedList chosen "because inserting is quick", for a job that mostly reads.
            - Freezing, or making immutable, something that changes every turn.
            """,
        UnderTheHood = """
            **How the work grows.** What separates collections is how much more work a job takes as the collection grows. For a collection of a million items:

            - Reading by index from an array or a List, or looking up a key in a Dictionary or HashSet, takes about 1 step, whatever the size.
            - A SortedDictionary or SortedSet lookup, a PriorityQueue's Enqueue or Dequeue, or reading an ImmutableList by index, takes a few dozen steps at most, and each time the collection doubles, only a step or two more.
            - A List's Contains, a LinkedList's Find, or inserting at the front of a List takes up to a million steps: the work grows in step with the size.

            Programmers write these three as O(1), O(log n) and O(n), said "order one", "order log n" and "order n". You'll meet them in documentation and in other people's code.

            **Memory counts too.** Arrays, Lists, Queues and Stacks keep their items side by side in one array, which computers read fastest. Dictionaries keep a little extra for their buckets. LinkedLists and the trees inside sorted and immutable collections keep extra references for every item, and their nodes are scattered around memory.

            **When unsure, measure.** For collections a game uses every frame, with thousands of items, the difference shows. For everything else, it doesn't. Choose for meaning, and if something feels slow, measure it with real amounts of data before changing anything.
            """,
        Examples =
        [
            new WorkedExample(
                "Three jobs, three collections",
                """
                Queue<string> posted = new();
                posted.Enqueue("Herbs for the healer");
                posted.Enqueue("Wolves at the mill");

                Dictionary<string, int> rewards = new()
                {
                    ["Herbs for the healer"] = 10,
                    ["Wolves at the mill"] = 25,
                };
                HashSet<string> finished = [];

                while (posted.TryDequeue(out string? quest))
                {
                    finished.Add(quest);
                    Console.WriteLine($"{quest}: {rewards[quest]} gold");
                }

                Console.WriteLine($"Wolves dealt with: {finished.Contains("Wolves at the mill")}");
                Console.WriteLine($"Ghosts dealt with: {finished.Contains("Ghosts in the well")}");
                """,
                """
                This prints:

                ```text
                Herbs for the healer: 10 gold
                Wolves at the mill: 25 gold
                Wolves dealt with: True
                Ghosts dealt with: False
                ```

                The queue gives the quests out in the order they were posted, and TryDequeue ends the loop when none are left. Each reward is looked up by name in the dictionary, which goes straight to it. Every finished quest goes into the set, which can say at once whether any quest is done, however many have been finished.

                **Try this:** post a third quest, `"Ghosts in the well"`, with a reward of 40. Now the last line says True.
                """),
            new WorkedExample(
                "A line for each trader",
                """
                (string Trader, string Customer)[] arrivals =
                [
                    ("smith", "Ayla"),
                    ("baker", "Bram"),
                    ("smith", "Cole"),
                    ("smith", "Dara"),
                    ("baker", "Wren"),
                ];
                Dictionary<string, Queue<string>> lines = [];

                foreach (var (trader, customer) in arrivals)
                {
                    if (!lines.TryGetValue(trader, out Queue<string>? line))
                    {
                        line = new Queue<string>();
                        lines[trader] = line;
                    }

                    line.Enqueue(customer);
                }

                List<string> traders = new List<string>(lines.Keys);
                traders.Sort();
                foreach (string trader in traders)
                {
                    Queue<string> line = lines[trader];
                    Console.WriteLine($"The {trader} serves {line.Dequeue()} first. Still waiting: {line.Count}");
                }
                """,
                """
                This prints:

                ```text
                The baker serves Bram first. Still waiting: 1
                The smith serves Ayla first. Still waiting: 2
                ```

                Each trader is found by name, so the outer collection is a dictionary. Each trader serves her customers in turn, so the inner one is a queue. The first time a trader's name comes up, there's no queue yet, so one is made and stored, the same shape as the list for each key in lesson 3.2.5. The traders are sorted before printing, because a dictionary promises no order.

                **Try this:** add `("baker", "Finn")` to the end of the arrivals. The baker still serves Bram first, with 2 waiting behind him.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Queue<string> line = new();
                Stack<string> pile = new();
                string[] names = ["Ayla", "Bram", "Cole"];
                foreach (string name in names)
                {
                    line.Enqueue(name);
                    pile.Push(name);
                }

                Console.WriteLine($"{line.Dequeue()} {pile.Pop()}");
                """,
                "What does this print?",
                ["Ayla Cole", "Ayla Ayla", "Cole Ayla", "Cole Cole"],
                0,
                "The same three names went into both. The queue gives back the first one in, and the stack the last one in."),
            new PredictQuestion(
                """
                string[] steps = ["hall", "cellar", "hall", "hall"];
                List<string> path = new List<string>(steps);
                HashSet<string> rooms = new HashSet<string>(steps);
                Console.WriteLine($"{path.Count} {rooms.Count}");
                """,
                "What does this print?",
                ["4 2", "4 4", "2 2", "2 4"],
                0,
                "The list keeps every step, repeats and all. The set keeps each room once."),
            new PredictQuestion(
                """
                Dictionary<string, Stack<string>> trails = [];
                trails["Ayla"] = new Stack<string>();
                trails["Ayla"].Push("gate");
                trails["Ayla"].Push("hall");
                Console.WriteLine(trails["Ayla"].Peek());
                Console.WriteLine(trails.Count);
                """,
                "What does this print, line by line?",
                ["hall, then 1", "gate, then 1", "hall, then 2", "gate, then 2"],
                0,
                "The dictionary holds one entry, Ayla's trail. Her stack has hall on top, because it was pushed last."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "3.3.7.e1",
                Tier = ExerciseTier.Core,
                Title = "Have I been here?",
                Prompt = """
                    The hero wanders a dungeon, and the game only needs to know whether each room has been seen before. Choose the collection that answers that quickly, and write a program that walks this path, printing `New room:` for each first visit, then how many rooms were seen:

                    ```
                    string[] path = ["hall", "cellar", "hall", "crypt", "cellar"];
                    ```

                    ```text
                    New room: hall
                    New room: cellar
                    New room: crypt
                    Rooms seen: 3
                    ```
                    """,
                ExpectedOutput = "New room: hall\nNew room: cellar\nNew room: crypt\nRooms seen: 3",
                MustContain = ["HashSet<string>", ".Add("],
                MustNotContain = ["List<", "New room: hall", "Rooms seen: 3"],
                Hint = "The question is only ever \"is it in there?\", so it's a set. Add gives back true only for a room it hadn't seen.",
                Solution = """
                    string[] path = ["hall", "cellar", "hall", "crypt", "cellar"];
                    HashSet<string> seen = [];

                    foreach (string room in path)
                    {
                        if (seen.Add(room))
                        {
                            Console.WriteLine($"New room: {room}");
                        }
                    }

                    Console.WriteLine($"Rooms seen: {seen.Count}");
                    """,
            },
            new Exercise
            {
                Id = "3.3.7.e2",
                Tier = ExerciseTier.Core,
                Title = "The smith's order book",
                Prompt = """
                    The smith works through her orders in the order they were placed. Choose the collection for that, put in `horseshoes`, `a gate hinge` and `an axe head`, and write a program that works through them all, then says she's done:

                    ```text
                    Making horseshoes
                    Making a gate hinge
                    Making an axe head
                    The forge cools.
                    ```
                    """,
                ExpectedOutput = "Making horseshoes\nMaking a gate hinge\nMaking an axe head\nThe forge cools.",
                MustContain = ["Queue<string>", ".Enqueue(", ".Dequeue()"],
                MustNotContain = ["List<", "Making horseshoes"],
                Hint = "Oldest first is a queue: Enqueue each order, then Dequeue them in a while loop.",
                Solution = """
                    Queue<string> orders = new();
                    orders.Enqueue("horseshoes");
                    orders.Enqueue("a gate hinge");
                    orders.Enqueue("an axe head");

                    while (orders.Count > 0)
                    {
                        Console.WriteLine($"Making {orders.Dequeue()}");
                    }

                    Console.WriteLine("The forge cools.");
                    """,
            },
            new Exercise
            {
                Id = "3.3.7.e3",
                Tier = ExerciseTier.Core,
                Title = "Unravel the last spell",
                Prompt = """
                    A ward is built from spells cast one on top of another, and must be taken down newest first. Choose the collection for that, cast `stone`, `thorn` and `flame` in that order, then take the ward down:

                    ```text
                    Unravelling flame
                    Unravelling thorn
                    Unravelling stone
                    The ward is gone.
                    ```
                    """,
                ExpectedOutput = "Unravelling flame\nUnravelling thorn\nUnravelling stone\nThe ward is gone.",
                MustContain = ["Stack<string>", ".Push(", ".Pop()"],
                MustNotContain = ["List<", "Unravelling flame"],
                Hint = "Newest first is a stack: Push each spell, then Pop them in a while loop.",
                Solution = """
                    Stack<string> ward = new();
                    ward.Push("stone");
                    ward.Push("thorn");
                    ward.Push("flame");

                    while (ward.Count > 0)
                    {
                        Console.WriteLine($"Unravelling {ward.Pop()}");
                    }

                    Console.WriteLine("The ward is gone.");
                    """,
            },
            new Exercise
            {
                Id = "3.3.7.e4",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: always A to Z",
                Prompt = """
                    The trader's price board is shown A to Z every time the hero looks, and new goods arrive during the day. Without looking back, choose a collection that keeps itself in order, so the program never sorts. Put in `torch` 1, `rope` 2 and `lantern` 8, print the board, then add `map` 5 and print it again:

                    ```text
                    lantern: 8, rope: 2, torch: 1
                    lantern: 8, map: 5, rope: 2, torch: 1
                    ```
                    """,
                ExpectedOutput = "lantern: 8, rope: 2, torch: 1\nlantern: 8, map: 5, rope: 2, torch: 1",
                MustContain = ["SortedDictionary<string, int>"],
                MustNotContain = [".Sort()", "lantern: 8"],
                Hint = "A SortedDictionary keeps its keys in order all the time (lesson 3.2.8). A local function can build each line: a list of $\"{name}: {price}\" for each entry, joined with commas.",
                Solution = """
                    SortedDictionary<string, int> board = new()
                    {
                        ["torch"] = 1,
                        ["rope"] = 2,
                        ["lantern"] = 8,
                    };
                    Show();

                    board["map"] = 5;
                    Show();

                    void Show()
                    {
                        List<string> parts = [];
                        foreach (var (name, price) in board)
                        {
                            parts.Add($"{name}: {price}");
                        }

                        Console.WriteLine(string.Join(", ", parts));
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.3.7.e5",
                Tier = ExerciseTier.Stretch,
                Title = "The greatest threat first",
                Prompt = """
                    The warden faces the most dangerous foe first, whatever order they come in. Choose the collection, with a comparer class `HighestFirst` for `int`, and give each foe its threat: `wolf` 3, `troll` 9, `bandit` 5. Print the order she faces them in:

                    ```text
                    Facing the troll (threat 9)
                    Facing the bandit (threat 5)
                    Facing the wolf (threat 3)
                    ```
                    """,
                ExpectedOutput = "Facing the troll (threat 9)\nFacing the bandit (threat 5)\nFacing the wolf (threat 3)",
                MustContain = ["PriorityQueue<string, int>", "IComparer<int>", "TryDequeue(out"],
                MustNotContain = ["Facing the troll", ".Sort("],
                Hint = "Most urgent first is a priority queue. With HighestFirst passed to its constructor, the biggest threat comes out first.",
                Solution = """
                    PriorityQueue<string, int> foes = new(new HighestFirst());
                    foes.Enqueue("wolf", 3);
                    foes.Enqueue("troll", 9);
                    foes.Enqueue("bandit", 5);

                    while (foes.TryDequeue(out string? foe, out int threat))
                    {
                        Console.WriteLine($"Facing the {foe} (threat {threat})");
                    }

                    class HighestFirst : IComparer<int>
                    {
                        public int Compare(int x, int y) => y.CompareTo(x);
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.3.7.e6",
                Tier = ExerciseTier.Stretch,
                Title = "A better book of recipes",
                Prompt = """
                    This program keeps the recipes the hero knows in a list and checks it every time an ingredient list is tried. Recipes known only ever answer "do I know this one?", and repeats mean nothing. Change `known` to the collection made for that. It should still print:

                    ```text
                    moss tea: known
                    fire salve: unknown
                    ember stew: known
                    Recipes known: 2
                    ```
                    """,
                StarterCode = """
                    List<string> known = [];
                    known.Add("moss tea");
                    known.Add("ember stew");
                    known.Add("moss tea");
                    known.Remove("moss tea");

                    string[] tried = ["moss tea", "fire salve", "ember stew"];
                    foreach (string recipe in tried)
                    {
                        string answer = known.Contains(recipe) ? "known" : "unknown";
                        Console.WriteLine($"{recipe}: {answer}");
                    }

                    Console.WriteLine($"Recipes known: {known.Count}");
                    """,
                ExpectedOutput = "moss tea: known\nfire salve: unknown\nember stew: known\nRecipes known: 2",
                MustContain = ["HashSet<string> known"],
                MustNotContain = ["List<string> known", "known.Remove("],
                Hint = "A set holds each recipe once, so the second Add of moss tea changes nothing, and the Remove that tidied up the repeat isn't needed.",
                Solution = """
                    HashSet<string> known = [];
                    known.Add("moss tea");
                    known.Add("ember stew");
                    known.Add("moss tea");

                    string[] tried = ["moss tea", "fire salve", "ember stew"];
                    foreach (string recipe in tried)
                    {
                        string answer = known.Contains(recipe) ? "known" : "unknown";
                        Console.WriteLine($"{recipe}: {answer}");
                    }

                    Console.WriteLine($"Recipes known: {known.Count}");
                    """,
            },
            new Exercise
            {
                Id = "3.3.7.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Every hero's own trail",
                Prompt = """
                    Each hero keeps their own trail of rooms, so they can each retrace their steps, newest first. Choose an outer collection that finds a trail by the hero's name, and an inner one for the trail itself. Walk these steps, making a hero's trail the first time their name comes up, then print each hero's trail, heroes A to Z, newest room first:

                    ```
                    (string Hero, string Room)[] steps = [("Bram", "gate"), ("Ayla", "gate"), ("Bram", "hall"), ("Ayla", "well"), ("Bram", "vault")];
                    ```

                    ```text
                    Ayla: well, gate
                    Bram: vault, hall, gate
                    ```
                    """,
                ExpectedOutput = "Ayla: well, gate\nBram: vault, hall, gate",
                MustContain = ["Dictionary<string, Stack<string>>", ".Push(", ".Sort()"],
                MustNotContain = ["vault, hall", "Ayla: well"],
                Hint = "if (!trails.TryGetValue(hero, out Stack<string>? trail)) is true when there's no trail yet: make one and store it in the dictionary. Then Push the room. string.Join on a stack gives newest first.",
                Solution = """
                    (string Hero, string Room)[] steps = [("Bram", "gate"), ("Ayla", "gate"), ("Bram", "hall"), ("Ayla", "well"), ("Bram", "vault")];
                    Dictionary<string, Stack<string>> trails = [];

                    foreach (var (hero, room) in steps)
                    {
                        if (!trails.TryGetValue(hero, out Stack<string>? trail))
                        {
                            trail = new Stack<string>();
                            trails[hero] = trail;
                        }

                        trail.Push(room);
                    }

                    List<string> heroes = new List<string>(trails.Keys);
                    heroes.Sort();
                    foreach (string hero in heroes)
                    {
                        Console.WriteLine($"{hero}: {string.Join(", ", trails[hero])}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.3.7.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The arena's day",
                Prompt = """
                    Fighters wait their turn at the arena. Each bout, the two at the front fight, and the stronger wins. The winner goes to the back of the line to fight again, and the loser goes home. When only one fighter is left, they're the champion. Choose a collection for each job:

                    - the line of fighters waiting their turn, starting with Ayla, Bram, Cole and Dara, in that order;
                    - each fighter's strength, found by name: Ayla 7, Bram 5, Cole 9, Dara 6;
                    - each winner's number of wins, shown A to Z at the end without ever sorting.

                    Print each bout, the champion, and the wins:

                    ```text
                    Ayla beats Bram.
                    Cole beats Dara.
                    Cole beats Ayla.
                    Champion: Cole
                    Ayla: 1 win(s)
                    Cole: 2 win(s)
                    ```
                    """,
                ExpectedOutput = "Ayla beats Bram.\nCole beats Dara.\nCole beats Ayla.\nChampion: Cole\nAyla: 1 win(s)\nCole: 2 win(s)",
                MustContain = ["Queue<string>", "Dictionary<string, int>", "SortedDictionary<string, int>"],
                MustNotContain = [".Sort()", "Champion: Cole", "beats Bram"],
                Hint = "While more than one fighter is waiting, Dequeue two and compare their strengths. Enqueue the winner again, and count the win with wins[winner] = wins.GetValueOrDefault(winner) + 1. A SortedDictionary gives the wins back A to Z.",
                Solution = """
                    string[] arrivals = ["Ayla", "Bram", "Cole", "Dara"];
                    Queue<string> line = new Queue<string>(arrivals);
                    Dictionary<string, int> strength = new()
                    {
                        ["Ayla"] = 7,
                        ["Bram"] = 5,
                        ["Cole"] = 9,
                        ["Dara"] = 6,
                    };
                    SortedDictionary<string, int> wins = [];

                    while (line.Count > 1)
                    {
                        string first = line.Dequeue();
                        string second = line.Dequeue();
                        string winner = strength[first] > strength[second] ? first : second;
                        string loser = winner == first ? second : first;

                        Console.WriteLine($"{winner} beats {loser}.");
                        wins[winner] = wins.GetValueOrDefault(winner) + 1;
                        line.Enqueue(winner);
                    }

                    Console.WriteLine($"Champion: {line.Peek()}");
                    foreach (var (fighter, count) in wins)
                    {
                        Console.WriteLine($"{fighter}: {count} win(s)");
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "3.3.7.d1",
                Prompt = """
                    Orders at the inn must be served in the order they came in, but this program serves the newest first. Choose the collection that serves oldest first, and fix it so it prints:

                    ```text
                    Serving stew
                    Serving ale
                    Serving pie
                    ```
                    """,
                BrokenCode = """
                    List<string> orders = [];
                    orders.Add("stew");
                    orders.Add("ale");
                    orders.Add("pie");

                    while (orders.Count > 0)
                    {
                        string order = orders[^1];
                        orders.RemoveAt(orders.Count - 1);
                        Console.WriteLine($"Serving {order}");
                    }
                    """,
                ExpectedOutput = "Serving stew\nServing ale\nServing pie",
                Hint = "Taking from the end of a list makes it a stack: newest first. Oldest first is a queue.",
                Solution = """
                    Queue<string> orders = new();
                    orders.Enqueue("stew");
                    orders.Enqueue("ale");
                    orders.Enqueue("pie");

                    while (orders.Count > 0)
                    {
                        string order = orders.Dequeue();
                        Console.WriteLine($"Serving {order}");
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "The game asks thousands of times a turn whether a map square has been explored. Which collection fits?",
                null,
                ["HashSet<T>: it answers Contains by going straight to the value", "List<T>: it keeps the squares in order", "Queue<T>: squares are explored in turn", "LinkedList<T>: squares are added often"],
                0,
                "The only question is \"is it in there?\", and a set answers it in about the same time however many squares there are. A list's Contains searches them all."),
            new QuizQuestion(
                "Messages to the player should be shown in the order they happened, one at a time. Which collection fits?",
                null,
                ["Queue<T>", "Stack<T>", "HashSet<T>", "SortedSet<T>"],
                0,
                "Oldest first is first in, first out: a queue."),
            new QuizQuestion(
                "Every item's price is set when the game starts and read thousands of times after. Which collection fits best?",
                null,
                ["FrozenDictionary<string, int>", "List<int>", "ImmutableList<int>", "PriorityQueue<string, int>"],
                0,
                "Found by name, made once, only read: a frozen dictionary costs a little more to make and then gives the quickest lookups."),
            new QuizQuestion(
                "Why isn't LinkedList<T> the usual choice for a list of items, even though it inserts quickly?",
                null,
                ["Finding a place is a walk, reading by position is a walk, and its scattered nodes cost memory, so a List is usually quicker", "It can't hold more than 100 items", "It can't be walked with foreach", "It sorts its items, which is slow"],
                0,
                "A linked list only wins when you change the middle a lot at nodes you already hold."),
            new QuizQuestion(
                "Which of these grows in step with the size of the collection?",
                null,
                ["A List's Contains", "A Dictionary's lookup by key", "Reading an array by index", "A Stack's Pop"],
                0,
                "Contains on a List may check every item, so a list twice as long takes up to twice as long. The others take about the same time at any size."),
        ],
        RecapCards =
        [
            new RecapCard("3.3.7.c1", "Which collection for: oldest first, newest first, most urgent first?", "A Queue<T>, a Stack<T>, and a PriorityQueue<TElement, TPriority>."),
            new RecapCard("3.3.7.c2", "Which collection for: find by key, and is it in there?", "A Dictionary<TKey, TValue> to find by key; a HashSet<T> when the only question is whether something's in it. Sorted versions keep them in order."),
            new RecapCard("3.3.7.c3", "Immutable or frozen?", "Immutable when you want new versions as things change. Frozen when it's made once and only read, as quickly as possible."),
            new RecapCard("3.3.7.c4", "What's the first question when choosing a collection?", "What will the program do with these items most often? Choose the collection that's quick at that, and whose rules match what the items mean."),
        ],
    };

    private static LessonContent ProjectTheTurnOrder() => new()
    {
        LessonId = "3.3.8",
        Concept = """
            **What you'll build:** the turn order for a fight at the ford. Five fighters, the party and their foes, take turns, fastest first. The player moves the fight on a turn at a time, lets a fighter wait until the end of the round, marks fighters who fall, and checks who's still to act. The unit's collections each have a job: a frozen table of the fighters, a comparer and a priority queue that work out who goes first, a queue for the round, and a set of the fallen.

            **The rules of the fight.** Ayla has speed 7, Bram 4, Wren 9, the Grey wolf 7 and the Bandit 5. Each round, everyone still standing acts once, fastest first; when two are equally fast, the one whose name comes first A to Z goes first. A fighter who waits gives up their place and acts at the end of the round. A fighter who falls never acts again, wherever they are in the round. When the round runs out, the next one starts, and its order is worked out again from everyone still standing. The last fighter standing can't fall.

            **A sample run.** The prompts are printed with WriteLine, and the sample shows only what the program prints, the way the checks see it. If the player types `order`, `next`, `wait`, `fall bandit`, `order`, `next`, `next`, `next`, `fall BANDIT`, `fall saddle`, `next`, `order`, `dance` and `done`, it prints:

            ```text
            Round 1: Wren, Ayla, Grey wolf, Bandit, Bram
            Command?
            Still to act: Wren, Ayla, Grey wolf, Bandit, Bram
            Command?
            Wren acts.
            Command?
            Ayla waits.
            Command?
            Bandit falls.
            Command?
            Still to act: Grey wolf, Bram, Ayla
            Command?
            Grey wolf acts.
            Command?
            Bram acts.
            Command?
            Ayla acts.
            Round 2: Wren, Ayla, Grey wolf, Bram
            Command?
            Bandit has already fallen.
            Command?
            There's no saddle in this fight.
            Command?
            Wren acts.
            Command?
            Still to act: Ayla, Grey wolf, Bram
            Command?
            Try order, next, wait, fall NAME or done.
            Command?
            The fight ends in round 2.
            ```

            **The pieces:**

            - `record Fighter(string Name, int Speed)`.
            - `fighters`, a FrozenDictionary<string, Fighter> that ignores capitals, built once from an array of fighters. The line-up never changes during the fight, and it's read every time the player names someone.
            - `class FastestFirst`, a comparer for priorities made of a speed and a name: fastest first, names A to Z when the speeds are level, so no two fighters ever share a priority.
            - `round`, a Queue<Fighter>: who's still to act this round, in order.
            - `fallen`, a HashSet<string> of the names of the fighters who have fallen, and `roundNumber`.
            - Local functions: StartRound, Names, ShowOrder, Next, Wait, Fall and Settle.
            - The command loop, which reads what the player types and calls the rest.

            **The plan:**

            1. The fighters: Fighter, and a frozen table that ignores capitals.
            2. Initiative: the FastestFirst comparer, and a priority queue.
            3. The round: a queue, filled by StartRound.
            4. Taking turns: Next.
            5. Waiting, and showing the order: Wait and ShowOrder.
            6. The fallen: a set, and Fall.
            7. Skipping the fallen: Settle.
            8. The player's commands.

            Steps 1 to 7 test the program with a few lines after the setup, which each step replaces. Step 8 swaps them for the player. Each step starts from your code for the step before.
            """,
        UnderTheHood = """
            **Plan from the outside in.** Start with the sample run, and for each line ask which job prints it and what that job needs to know. `Round 2: Wren, Ayla, Grey wolf, Bram` needs everyone still standing, in initiative order. `Bandit has already fallen.` needs to know who has fallen, and to find the Bandit from what the player typed. Each job becomes a local function, and each collection holds what one job needs.

            **Choose each collection for its job.** The line-up is made once and read on every command that names a fighter: a frozen dictionary, with a comparer that ignores capitals. Working out who goes first is "lowest first" with a comparer that puts the fastest lowest: a priority queue, so nothing is sorted by hand. The round is served in turn, and a waiting fighter joins the back: a queue. "Has this fighter fallen?" is a yes or no about a name: a set.

            **Never let the priority queue choose.** A PriorityQueue promises nothing about equal priorities. Ayla and the Grey wolf both have speed 7, so the priority is the speed and the name together, and FastestFirst compares the names when the speeds are level. Every fighter's priority is different, so the order is the same on every run.

            **Skip, don't dig.** A queue can't take someone out of the middle. Rather than rebuilding the round when a fighter falls, the program marks them in the set and leaves them where they are. Settle throws fallen fighters away when they reach the front, and Names leaves them out when it shows the order. Marking and skipping is a common trick for queues, stacks and priority queues alike.

            **Keep a promise after every change.** After every command, the fighter at the front of the round is someone who can act. StartRound makes it true; Settle makes it true again after anything that could break it: Next, Wait and Fall. That's why Next can Dequeue without checking first. Fall's last guard, that the last fighter standing can't fall, keeps it true for ever, because there's always someone for StartRound to put in the round.

            **Test the edges.** The tests try what should be refused as well as what should work: a name that isn't in the fight, a fighter who has already fallen, the last one standing, a fall in the middle of the round, a wait, and the end of a round. Every path through Fall and Settle runs at least once.
            """,
        Examples =
        [
            new WorkedExample(
                "A smaller turn order: breakfast at the inn",
                """
                (string Guest, int Wakes)[] guests = [("Bram", 7), ("Ayla", 6), ("Cole", 7), ("Dara", 5)];
                PriorityQueue<string, (int Wakes, string Guest)> waking = new();
                foreach (var (guest, wakes) in guests)
                {
                    waking.Enqueue(guest, (wakes, guest));
                }

                Queue<string> breakfast = new();
                while (waking.Count > 0)
                {
                    breakfast.Enqueue(waking.Dequeue());
                }

                Console.WriteLine($"Breakfast order: {string.Join(", ", breakfast)}");

                string sleepy = breakfast.Dequeue();
                breakfast.Enqueue(sleepy);
                Console.WriteLine($"{sleepy} wants more sleep. Now: {string.Join(", ", breakfast)}");
                """,
                """
                This prints:

                ```text
                Breakfast order: Dara, Ayla, Bram, Cole
                Dara wants more sleep. Now: Ayla, Bram, Cole, Dara
                ```

                The same shape as the turn order, with no player. The priority queue works out the order: earliest riser first, and when two wake at the same hour, as Bram and Cole do, the tuple's second item, the name, settles it. The order is then poured into a queue, which serves breakfast in turn. Wanting more sleep is a Dequeue and an Enqueue of the same guest, which sends Dara to the back.

                **Try this:** make Ayla wake at 5 too. She and Dara now share the hour, and Ayla comes first, because her name comes first.
                """),
            new WorkedExample(
                "A smaller command loop: the ferry line",
                """
                Queue<string> line = new();

                while (true)
                {
                    Console.WriteLine("Command?");
                    string command = Console.ReadLine() ?? "done";
                    if (command == "done")
                    {
                        break;
                    }

                    if (command.StartsWith("join "))
                    {
                        string traveller = command.Substring(5);
                        line.Enqueue(traveller);
                        Console.WriteLine($"{traveller} joins the line.");
                    }
                    else if (command == "board")
                    {
                        if (line.TryDequeue(out string? traveller))
                        {
                            Console.WriteLine($"{traveller} boards the ferry.");
                        }
                        else
                        {
                            Console.WriteLine("Nobody is waiting.");
                        }
                    }
                    else if (command == "line")
                    {
                        Console.WriteLine($"Waiting: {string.Join(", ", line)}");
                    }
                    else
                    {
                        Console.WriteLine("Try join NAME, board, line or done.");
                    }
                }
                """,
                """
                The shape of step 8, with one queue: ask, read a line, and let each command do one job. TryDequeue means boarding never stops the program, even when nobody is waiting.

                Run it and type `join Ayla`, `join Bram`, `board`, `line`, `board`, `board` and `done`. After each `Command?`, it prints `Ayla joins the line.`, `Bram joins the line.`, `Ayla boards the ferry.`, `Waiting: Bram`, `Bram boards the ferry.` and `Nobody is waiting.`

                **Try this:** add a command `skip`, which sends whoever is at the front to the back of the line, as Wait does in the turn order.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                PriorityQueue<string, (int Speed, string Name)> initiative = new(new FastestFirst());
                initiative.Enqueue("Grey wolf", (7, "Grey wolf"));
                initiative.Enqueue("Bram", (4, "Bram"));
                initiative.Enqueue("Ayla", (7, "Ayla"));
                Console.WriteLine(initiative.Dequeue());
                Console.WriteLine(initiative.Dequeue());

                class FastestFirst : IComparer<(int Speed, string Name)>
                {
                    public int Compare((int Speed, string Name) x, (int Speed, string Name) y)
                    {
                        if (x.Speed != y.Speed)
                        {
                            return y.Speed.CompareTo(x.Speed);
                        }

                        return string.Compare(x.Name, y.Name, StringComparison.Ordinal);
                    }
                }
                """,
                "What does this print, line by line?",
                ["Ayla, then Grey wolf", "Grey wolf, then Ayla", "Bram, then Ayla", "Ayla, then Bram"],
                0,
                "Ayla and the Grey wolf are both fastest, at 7, so the names decide, and A comes before G. Bram, the slowest, is last."),
            new PredictQuestion(
                """
                string[] order = ["Wren", "Ayla", "Bram"];
                Queue<string> round = new Queue<string>(order);
                string waiting = round.Dequeue();
                round.Enqueue(waiting);
                Console.WriteLine(string.Join(", ", round));
                """,
                "What does this print?",
                ["Ayla, Bram, Wren", "Wren, Ayla, Bram", "Bram, Ayla, Wren", "Ayla, Bram"],
                0,
                "Wren was at the front. Waiting takes her out and puts her on the back, so everyone else moves up."),
            new PredictQuestion(
                """
                string[] order = ["Bandit", "Grey wolf", "Bram"];
                Queue<string> round = new Queue<string>(order);
                HashSet<string> fallen = ["Bandit", "Bram"];

                while (round.TryPeek(out string? front) && fallen.Contains(front))
                {
                    round.Dequeue();
                }

                Console.WriteLine($"{round.Peek()} {round.Count}");
                """,
                "What does this print?",
                ["Grey wolf 2", "Grey wolf 1", "Bram 1", "Bandit 3"],
                0,
                "The loop only drops fallen fighters from the front. It stops at the Grey wolf, who is standing, so Bram, fallen but further back, is still in the queue."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "3.3.8.e1",
                Tier = ExerciseTier.Core,
                Title = "Step 1: the fighters",
                Prompt = """
                    Without looking back, write a program that starts with the comment `// The turn order` and has:

                    - `using System.Collections.Frozen;` straight after the comment;
                    - a record `Fighter(string Name, int Speed)`;
                    - an array `lineUp` holding Ayla (speed 7), Bram (4), Wren (9), Grey wolf (7) and Bandit (5), in that order;
                    - a `Dictionary<string, Fighter>` called `byName`, filled by a foreach that Adds each fighter under their own name;
                    - a `FrozenDictionary<string, Fighter>` called `fighters`, frozen from byName so that it ignores capitals.

                    Test it by looking up the names `WREN`, `grey wolf` and `saddle` with TryGetValue. For each one that's found, print the fighter's own name and speed; otherwise say there's no such fighter:

                    ```text
                    Wren: speed 9
                    Grey wolf: speed 7
                    No such fighter: saddle
                    ```
                    """,
                ExpectedOutput = "Wren: speed 9\nGrey wolf: speed 7\nNo such fighter: saddle",
                MustContain = ["record Fighter(string Name, int Speed)", "FrozenDictionary<string, Fighter>", "ToFrozenDictionary(StringComparer.OrdinalIgnoreCase)", "TryGetValue("],
                MustNotContain = ["speed 9", "Grey wolf: speed"],
                Hint = "Build byName first, then freeze it with byName.ToFrozenDictionary(StringComparer.OrdinalIgnoreCase): a frozen dictionary doesn't take the comparer of the one it's made from (lesson 3.3.6). TryGetValue(name, out Fighter? found) gives back the record, with its own Name.",
                Solution = """
                    // The turn order
                    using System.Collections.Frozen;

                    Fighter[] lineUp =
                    [
                        new Fighter("Ayla", 7),
                        new Fighter("Bram", 4),
                        new Fighter("Wren", 9),
                        new Fighter("Grey wolf", 7),
                        new Fighter("Bandit", 5),
                    ];
                    Dictionary<string, Fighter> byName = [];
                    foreach (Fighter fighter in lineUp)
                    {
                        byName.Add(fighter.Name, fighter);
                    }

                    FrozenDictionary<string, Fighter> fighters = byName.ToFrozenDictionary(StringComparer.OrdinalIgnoreCase);

                    string[] asked = ["WREN", "grey wolf", "saddle"];
                    foreach (string name in asked)
                    {
                        if (fighters.TryGetValue(name, out Fighter? found))
                        {
                            Console.WriteLine($"{found.Name}: speed {found.Speed}");
                        }
                        else
                        {
                            Console.WriteLine($"No such fighter: {name}");
                        }
                    }

                    record Fighter(string Name, int Speed);
                    """,
            },
            new Exercise
            {
                Id = "3.3.8.e2",
                Tier = ExerciseTier.Core,
                Title = "Step 2: initiative",
                Prompt = """
                    Initiative decides who acts first: the fastest, and when two are equally fast, the one whose name comes first A to Z, so the priority queue never has a tie to settle. After the statements, add a comparer class:

                    ```
                    class FastestFirst : IComparer<(int Speed, string Name)>
                    ```

                    Its Compare puts the bigger Speed first, and when the speeds are equal, compares the names with string.Compare and StringComparison.Ordinal (lesson 3.1.6). Then replace the test lines with these, which put every fighter into a priority queue made with your comparer, and take them out again:

                    ```
                    PriorityQueue<Fighter, (int Speed, string Name)> initiative = new(new FastestFirst());
                    foreach (Fighter fighter in fighters.Values)
                    {
                        initiative.Enqueue(fighter, (fighter.Speed, fighter.Name));
                    }

                    while (initiative.Count > 0)
                    {
                        Fighter next = initiative.Dequeue();
                        Console.WriteLine($"{next.Name} ({next.Speed})");
                    }
                    ```

                    It should print:

                    ```text
                    Wren (9)
                    Ayla (7)
                    Grey wolf (7)
                    Bandit (5)
                    Bram (4)
                    ```
                    """,
                StarterCode = """
                    // The turn order
                    using System.Collections.Frozen;

                    Fighter[] lineUp =
                    [
                        new Fighter("Ayla", 7),
                        new Fighter("Bram", 4),
                        new Fighter("Wren", 9),
                        new Fighter("Grey wolf", 7),
                        new Fighter("Bandit", 5),
                    ];
                    Dictionary<string, Fighter> byName = [];
                    foreach (Fighter fighter in lineUp)
                    {
                        byName.Add(fighter.Name, fighter);
                    }

                    FrozenDictionary<string, Fighter> fighters = byName.ToFrozenDictionary(StringComparer.OrdinalIgnoreCase);

                    string[] asked = ["WREN", "grey wolf", "saddle"];
                    foreach (string name in asked)
                    {
                        if (fighters.TryGetValue(name, out Fighter? found))
                        {
                            Console.WriteLine($"{found.Name}: speed {found.Speed}");
                        }
                        else
                        {
                            Console.WriteLine($"No such fighter: {name}");
                        }
                    }

                    record Fighter(string Name, int Speed);
                    """,
                ExpectedOutput = "Wren (9)\nAyla (7)\nGrey wolf (7)\nBandit (5)\nBram (4)",
                MustContain = ["class FastestFirst : IComparer<(int Speed, string Name)>", "PriorityQueue<Fighter, (int Speed, string Name)>", "new FastestFirst()"],
                MustNotContain = ["Wren (9)"],
                Hint = "In Compare: if (x.Speed != y.Speed), return y.Speed.CompareTo(x.Speed), which puts the faster one first. Otherwise return string.Compare(x.Name, y.Name, StringComparison.Ordinal). Ayla and the Grey wolf are both 7, so their names decide.",
                Solution = """
                    // The turn order
                    using System.Collections.Frozen;

                    Fighter[] lineUp =
                    [
                        new Fighter("Ayla", 7),
                        new Fighter("Bram", 4),
                        new Fighter("Wren", 9),
                        new Fighter("Grey wolf", 7),
                        new Fighter("Bandit", 5),
                    ];
                    Dictionary<string, Fighter> byName = [];
                    foreach (Fighter fighter in lineUp)
                    {
                        byName.Add(fighter.Name, fighter);
                    }

                    FrozenDictionary<string, Fighter> fighters = byName.ToFrozenDictionary(StringComparer.OrdinalIgnoreCase);

                    PriorityQueue<Fighter, (int Speed, string Name)> initiative = new(new FastestFirst());
                    foreach (Fighter fighter in fighters.Values)
                    {
                        initiative.Enqueue(fighter, (fighter.Speed, fighter.Name));
                    }

                    while (initiative.Count > 0)
                    {
                        Fighter next = initiative.Dequeue();
                        Console.WriteLine($"{next.Name} ({next.Speed})");
                    }

                    class FastestFirst : IComparer<(int Speed, string Name)>
                    {
                        public int Compare((int Speed, string Name) x, (int Speed, string Name) y)
                        {
                            if (x.Speed != y.Speed)
                            {
                                return y.Speed.CompareTo(x.Speed);
                            }

                            return string.Compare(x.Name, y.Name, StringComparison.Ordinal);
                        }
                    }

                    record Fighter(string Name, int Speed);
                    """,
            },
            new Exercise
            {
                Id = "3.3.8.e3",
                Tier = ExerciseTier.Core,
                Title = "Step 3: the round",
                Prompt = """
                    Each round, everyone acts once, in initiative order, so the round is a line: a queue. Under the frozen table, add:

                    ```
                    Queue<Fighter> round = new();
                    int roundNumber = 0;
                    ```

                    Then add two local functions after the statements:

                    - `StartRound()` makes a priority queue of every fighter, as your test did, clears round, then moves the fighters from the priority queue into round, fastest first. It adds 1 to roundNumber and prints the round's number and its fighters, as `Round 1: Wren, Ayla, ...`.
                    - `Names()` gives back the names of the fighters in round, front first, joined with commas.

                    Replace the test lines with these:

                    ```
                    StartRound();
                    Console.WriteLine($"Waiting to act: {round.Count}");
                    StartRound();
                    Console.WriteLine($"Waiting to act: {round.Count}");
                    ```

                    It should print:

                    ```text
                    Round 1: Wren, Ayla, Grey wolf, Bandit, Bram
                    Waiting to act: 5
                    Round 2: Wren, Ayla, Grey wolf, Bandit, Bram
                    Waiting to act: 5
                    ```
                    """,
                StarterCode = """
                    // The turn order
                    using System.Collections.Frozen;

                    Fighter[] lineUp =
                    [
                        new Fighter("Ayla", 7),
                        new Fighter("Bram", 4),
                        new Fighter("Wren", 9),
                        new Fighter("Grey wolf", 7),
                        new Fighter("Bandit", 5),
                    ];
                    Dictionary<string, Fighter> byName = [];
                    foreach (Fighter fighter in lineUp)
                    {
                        byName.Add(fighter.Name, fighter);
                    }

                    FrozenDictionary<string, Fighter> fighters = byName.ToFrozenDictionary(StringComparer.OrdinalIgnoreCase);

                    PriorityQueue<Fighter, (int Speed, string Name)> initiative = new(new FastestFirst());
                    foreach (Fighter fighter in fighters.Values)
                    {
                        initiative.Enqueue(fighter, (fighter.Speed, fighter.Name));
                    }

                    while (initiative.Count > 0)
                    {
                        Fighter next = initiative.Dequeue();
                        Console.WriteLine($"{next.Name} ({next.Speed})");
                    }

                    class FastestFirst : IComparer<(int Speed, string Name)>
                    {
                        public int Compare((int Speed, string Name) x, (int Speed, string Name) y)
                        {
                            if (x.Speed != y.Speed)
                            {
                                return y.Speed.CompareTo(x.Speed);
                            }

                            return string.Compare(x.Name, y.Name, StringComparison.Ordinal);
                        }
                    }

                    record Fighter(string Name, int Speed);
                    """,
                ExpectedOutput = "Round 1: Wren, Ayla, Grey wolf, Bandit, Bram\nWaiting to act: 5\nRound 2: Wren, Ayla, Grey wolf, Bandit, Bram\nWaiting to act: 5",
                MustContain = ["Queue<Fighter> round", "void StartRound()", "round.Clear()", "string Names()"],
                MustNotContain = ["Round 1:", "Waiting to act: 5"],
                Hint = "StartRound is your step 2 test, moved into a method, with round.Enqueue(initiative.Dequeue()) in its while loop. Clear empties round first, which is why round 2 still has 5. In Names, foreach over round gives the fighters front first: Add each Name to a list, and join it.",
                Solution = """
                    // The turn order
                    using System.Collections.Frozen;

                    Fighter[] lineUp =
                    [
                        new Fighter("Ayla", 7),
                        new Fighter("Bram", 4),
                        new Fighter("Wren", 9),
                        new Fighter("Grey wolf", 7),
                        new Fighter("Bandit", 5),
                    ];
                    Dictionary<string, Fighter> byName = [];
                    foreach (Fighter fighter in lineUp)
                    {
                        byName.Add(fighter.Name, fighter);
                    }

                    FrozenDictionary<string, Fighter> fighters = byName.ToFrozenDictionary(StringComparer.OrdinalIgnoreCase);

                    Queue<Fighter> round = new();
                    int roundNumber = 0;

                    StartRound();
                    Console.WriteLine($"Waiting to act: {round.Count}");
                    StartRound();
                    Console.WriteLine($"Waiting to act: {round.Count}");

                    void StartRound()
                    {
                        PriorityQueue<Fighter, (int Speed, string Name)> initiative = new(new FastestFirst());
                        foreach (Fighter fighter in fighters.Values)
                        {
                            initiative.Enqueue(fighter, (fighter.Speed, fighter.Name));
                        }

                        round.Clear();
                        while (initiative.Count > 0)
                        {
                            round.Enqueue(initiative.Dequeue());
                        }

                        roundNumber++;
                        Console.WriteLine($"Round {roundNumber}: {Names()}");
                    }

                    string Names()
                    {
                        List<string> names = [];
                        foreach (Fighter fighter in round)
                        {
                            names.Add(fighter.Name);
                        }

                        return string.Join(", ", names);
                    }

                    class FastestFirst : IComparer<(int Speed, string Name)>
                    {
                        public int Compare((int Speed, string Name) x, (int Speed, string Name) y)
                        {
                            if (x.Speed != y.Speed)
                            {
                                return y.Speed.CompareTo(x.Speed);
                            }

                            return string.Compare(x.Name, y.Name, StringComparison.Ordinal);
                        }
                    }

                    record Fighter(string Name, int Speed);
                    """,
            },
            new Exercise
            {
                Id = "3.3.8.e4",
                Tier = ExerciseTier.Core,
                Title = "Step 4: taking turns",
                Prompt = """
                    Now the fighters take their turns. Add a local function `Next()`: it takes the fighter at the front of the round out, prints that they act, as `Wren acts.`, and if that was the last fighter in the round, starts the next round. Replace the test lines with these:

                    ```
                    StartRound();
                    for (int turn = 0; turn < 6; turn++)
                    {
                        Next();
                    }
                    ```

                    It should print:

                    ```text
                    Round 1: Wren, Ayla, Grey wolf, Bandit, Bram
                    Wren acts.
                    Ayla acts.
                    Grey wolf acts.
                    Bandit acts.
                    Bram acts.
                    Round 2: Wren, Ayla, Grey wolf, Bandit, Bram
                    Wren acts.
                    ```
                    """,
                StarterCode = """
                    // The turn order
                    using System.Collections.Frozen;

                    Fighter[] lineUp =
                    [
                        new Fighter("Ayla", 7),
                        new Fighter("Bram", 4),
                        new Fighter("Wren", 9),
                        new Fighter("Grey wolf", 7),
                        new Fighter("Bandit", 5),
                    ];
                    Dictionary<string, Fighter> byName = [];
                    foreach (Fighter fighter in lineUp)
                    {
                        byName.Add(fighter.Name, fighter);
                    }

                    FrozenDictionary<string, Fighter> fighters = byName.ToFrozenDictionary(StringComparer.OrdinalIgnoreCase);

                    Queue<Fighter> round = new();
                    int roundNumber = 0;

                    StartRound();
                    Console.WriteLine($"Waiting to act: {round.Count}");
                    StartRound();
                    Console.WriteLine($"Waiting to act: {round.Count}");

                    void StartRound()
                    {
                        PriorityQueue<Fighter, (int Speed, string Name)> initiative = new(new FastestFirst());
                        foreach (Fighter fighter in fighters.Values)
                        {
                            initiative.Enqueue(fighter, (fighter.Speed, fighter.Name));
                        }

                        round.Clear();
                        while (initiative.Count > 0)
                        {
                            round.Enqueue(initiative.Dequeue());
                        }

                        roundNumber++;
                        Console.WriteLine($"Round {roundNumber}: {Names()}");
                    }

                    string Names()
                    {
                        List<string> names = [];
                        foreach (Fighter fighter in round)
                        {
                            names.Add(fighter.Name);
                        }

                        return string.Join(", ", names);
                    }

                    class FastestFirst : IComparer<(int Speed, string Name)>
                    {
                        public int Compare((int Speed, string Name) x, (int Speed, string Name) y)
                        {
                            if (x.Speed != y.Speed)
                            {
                                return y.Speed.CompareTo(x.Speed);
                            }

                            return string.Compare(x.Name, y.Name, StringComparison.Ordinal);
                        }
                    }

                    record Fighter(string Name, int Speed);
                    """,
                ExpectedOutput = "Round 1: Wren, Ayla, Grey wolf, Bandit, Bram\nWren acts.\nAyla acts.\nGrey wolf acts.\nBandit acts.\nBram acts.\nRound 2: Wren, Ayla, Grey wolf, Bandit, Bram\nWren acts.",
                MustContain = ["void Next()", "round.Dequeue()"],
                MustNotContain = ["Wren acts"],
                Hint = "Dequeue gives you the fighter at the front and takes them out. Check round.Count afterwards: 0 means everyone has acted, so call StartRound().",
                Solution = """
                    // The turn order
                    using System.Collections.Frozen;

                    Fighter[] lineUp =
                    [
                        new Fighter("Ayla", 7),
                        new Fighter("Bram", 4),
                        new Fighter("Wren", 9),
                        new Fighter("Grey wolf", 7),
                        new Fighter("Bandit", 5),
                    ];
                    Dictionary<string, Fighter> byName = [];
                    foreach (Fighter fighter in lineUp)
                    {
                        byName.Add(fighter.Name, fighter);
                    }

                    FrozenDictionary<string, Fighter> fighters = byName.ToFrozenDictionary(StringComparer.OrdinalIgnoreCase);

                    Queue<Fighter> round = new();
                    int roundNumber = 0;

                    StartRound();
                    for (int turn = 0; turn < 6; turn++)
                    {
                        Next();
                    }

                    void StartRound()
                    {
                        PriorityQueue<Fighter, (int Speed, string Name)> initiative = new(new FastestFirst());
                        foreach (Fighter fighter in fighters.Values)
                        {
                            initiative.Enqueue(fighter, (fighter.Speed, fighter.Name));
                        }

                        round.Clear();
                        while (initiative.Count > 0)
                        {
                            round.Enqueue(initiative.Dequeue());
                        }

                        roundNumber++;
                        Console.WriteLine($"Round {roundNumber}: {Names()}");
                    }

                    string Names()
                    {
                        List<string> names = [];
                        foreach (Fighter fighter in round)
                        {
                            names.Add(fighter.Name);
                        }

                        return string.Join(", ", names);
                    }

                    void Next()
                    {
                        Fighter acting = round.Dequeue();
                        Console.WriteLine($"{acting.Name} acts.");
                        if (round.Count == 0)
                        {
                            StartRound();
                        }
                    }

                    class FastestFirst : IComparer<(int Speed, string Name)>
                    {
                        public int Compare((int Speed, string Name) x, (int Speed, string Name) y)
                        {
                            if (x.Speed != y.Speed)
                            {
                                return y.Speed.CompareTo(x.Speed);
                            }

                            return string.Compare(x.Name, y.Name, StringComparison.Ordinal);
                        }
                    }

                    record Fighter(string Name, int Speed);
                    """,
            },
            new Exercise
            {
                Id = "3.3.8.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Step 5: waiting, and the order",
                Prompt = """
                    A fighter can wait: they give up their place and act at the end of this round instead. Add two local functions:

                    - `Wait()` takes the fighter at the front out of the round, puts them on the back, and prints that they wait, as `Ayla waits.`.
                    - `ShowOrder()` prints `Still to act:` and the names of the fighters in the round.

                    Replace the test lines with these:

                    ```
                    StartRound();
                    ShowOrder();
                    Next();
                    Wait();
                    ShowOrder();
                    Wait();
                    Wait();
                    ShowOrder();
                    ```

                    It should print:

                    ```text
                    Round 1: Wren, Ayla, Grey wolf, Bandit, Bram
                    Still to act: Wren, Ayla, Grey wolf, Bandit, Bram
                    Wren acts.
                    Ayla waits.
                    Still to act: Grey wolf, Bandit, Bram, Ayla
                    Grey wolf waits.
                    Bandit waits.
                    Still to act: Bram, Ayla, Grey wolf, Bandit
                    ```
                    """,
                StarterCode = """
                    // The turn order
                    using System.Collections.Frozen;

                    Fighter[] lineUp =
                    [
                        new Fighter("Ayla", 7),
                        new Fighter("Bram", 4),
                        new Fighter("Wren", 9),
                        new Fighter("Grey wolf", 7),
                        new Fighter("Bandit", 5),
                    ];
                    Dictionary<string, Fighter> byName = [];
                    foreach (Fighter fighter in lineUp)
                    {
                        byName.Add(fighter.Name, fighter);
                    }

                    FrozenDictionary<string, Fighter> fighters = byName.ToFrozenDictionary(StringComparer.OrdinalIgnoreCase);

                    Queue<Fighter> round = new();
                    int roundNumber = 0;

                    StartRound();
                    for (int turn = 0; turn < 6; turn++)
                    {
                        Next();
                    }

                    void StartRound()
                    {
                        PriorityQueue<Fighter, (int Speed, string Name)> initiative = new(new FastestFirst());
                        foreach (Fighter fighter in fighters.Values)
                        {
                            initiative.Enqueue(fighter, (fighter.Speed, fighter.Name));
                        }

                        round.Clear();
                        while (initiative.Count > 0)
                        {
                            round.Enqueue(initiative.Dequeue());
                        }

                        roundNumber++;
                        Console.WriteLine($"Round {roundNumber}: {Names()}");
                    }

                    string Names()
                    {
                        List<string> names = [];
                        foreach (Fighter fighter in round)
                        {
                            names.Add(fighter.Name);
                        }

                        return string.Join(", ", names);
                    }

                    void Next()
                    {
                        Fighter acting = round.Dequeue();
                        Console.WriteLine($"{acting.Name} acts.");
                        if (round.Count == 0)
                        {
                            StartRound();
                        }
                    }

                    class FastestFirst : IComparer<(int Speed, string Name)>
                    {
                        public int Compare((int Speed, string Name) x, (int Speed, string Name) y)
                        {
                            if (x.Speed != y.Speed)
                            {
                                return y.Speed.CompareTo(x.Speed);
                            }

                            return string.Compare(x.Name, y.Name, StringComparison.Ordinal);
                        }
                    }

                    record Fighter(string Name, int Speed);
                    """,
                ExpectedOutput = "Round 1: Wren, Ayla, Grey wolf, Bandit, Bram\nStill to act: Wren, Ayla, Grey wolf, Bandit, Bram\nWren acts.\nAyla waits.\nStill to act: Grey wolf, Bandit, Bram, Ayla\nGrey wolf waits.\nBandit waits.\nStill to act: Bram, Ayla, Grey wolf, Bandit",
                MustContain = ["void Wait()", "void ShowOrder()", "round.Enqueue(waiting)"],
                MustNotContain = ["Ayla waits", "Still to act: Grey"],
                Hint = "Waiting is a Dequeue, then an Enqueue of the same fighter. ShowOrder can use Names().",
                Solution = """
                    // The turn order
                    using System.Collections.Frozen;

                    Fighter[] lineUp =
                    [
                        new Fighter("Ayla", 7),
                        new Fighter("Bram", 4),
                        new Fighter("Wren", 9),
                        new Fighter("Grey wolf", 7),
                        new Fighter("Bandit", 5),
                    ];
                    Dictionary<string, Fighter> byName = [];
                    foreach (Fighter fighter in lineUp)
                    {
                        byName.Add(fighter.Name, fighter);
                    }

                    FrozenDictionary<string, Fighter> fighters = byName.ToFrozenDictionary(StringComparer.OrdinalIgnoreCase);

                    Queue<Fighter> round = new();
                    int roundNumber = 0;

                    StartRound();
                    ShowOrder();
                    Next();
                    Wait();
                    ShowOrder();
                    Wait();
                    Wait();
                    ShowOrder();

                    void StartRound()
                    {
                        PriorityQueue<Fighter, (int Speed, string Name)> initiative = new(new FastestFirst());
                        foreach (Fighter fighter in fighters.Values)
                        {
                            initiative.Enqueue(fighter, (fighter.Speed, fighter.Name));
                        }

                        round.Clear();
                        while (initiative.Count > 0)
                        {
                            round.Enqueue(initiative.Dequeue());
                        }

                        roundNumber++;
                        Console.WriteLine($"Round {roundNumber}: {Names()}");
                    }

                    string Names()
                    {
                        List<string> names = [];
                        foreach (Fighter fighter in round)
                        {
                            names.Add(fighter.Name);
                        }

                        return string.Join(", ", names);
                    }

                    void ShowOrder()
                    {
                        Console.WriteLine($"Still to act: {Names()}");
                    }

                    void Next()
                    {
                        Fighter acting = round.Dequeue();
                        Console.WriteLine($"{acting.Name} acts.");
                        if (round.Count == 0)
                        {
                            StartRound();
                        }
                    }

                    void Wait()
                    {
                        Fighter waiting = round.Dequeue();
                        round.Enqueue(waiting);
                        Console.WriteLine($"{waiting.Name} waits.");
                    }

                    class FastestFirst : IComparer<(int Speed, string Name)>
                    {
                        public int Compare((int Speed, string Name) x, (int Speed, string Name) y)
                        {
                            if (x.Speed != y.Speed)
                            {
                                return y.Speed.CompareTo(x.Speed);
                            }

                            return string.Compare(x.Name, y.Name, StringComparison.Ordinal);
                        }
                    }

                    record Fighter(string Name, int Speed);
                    """,
            },
            new Exercise
            {
                Id = "3.3.8.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Step 6: the fallen",
                Prompt = """
                    Fighters fall. Keep the names of the fallen in a set, between round and roundNumber:

                    ```
                    HashSet<string> fallen = [];
                    ```

                    Add a local function `Fall(string typed)`, which finds the fighter by the name typed, in any capitals, and marks them fallen. Make every check first, each a guard clause with an early return (lesson 1.12.5):

                    - no such fighter: `There's no saddle in this fight.`, with the name as it was typed;
                    - already fallen: `Bandit has already fallen.`;
                    - the only fighter still standing: `Bram is the last one standing.`, because a fight must always have someone left to act.

                    Otherwise, add their name to fallen and print `Bandit falls.`. A fallen fighter never acts again, so StartRound must leave the fallen out of the initiative, and Names must leave them out of the names it gives. Replace the test lines with these:

                    ```
                    StartRound();
                    Fall("bandit");
                    Fall("BANDIT");
                    Fall("saddle");
                    ShowOrder();
                    Next();
                    Wait();
                    ShowOrder();
                    Fall("wren");
                    Fall("ayla");
                    Fall("Grey Wolf");
                    Fall("bram");
                    StartRound();
                    ```

                    It should print:

                    ```text
                    Round 1: Wren, Ayla, Grey wolf, Bandit, Bram
                    Bandit falls.
                    Bandit has already fallen.
                    There's no saddle in this fight.
                    Still to act: Wren, Ayla, Grey wolf, Bram
                    Wren acts.
                    Ayla waits.
                    Still to act: Grey wolf, Bram, Ayla
                    Wren falls.
                    Ayla falls.
                    Grey wolf falls.
                    Bram is the last one standing.
                    Round 2: Bram
                    ```
                    """,
                StarterCode = """
                    // The turn order
                    using System.Collections.Frozen;

                    Fighter[] lineUp =
                    [
                        new Fighter("Ayla", 7),
                        new Fighter("Bram", 4),
                        new Fighter("Wren", 9),
                        new Fighter("Grey wolf", 7),
                        new Fighter("Bandit", 5),
                    ];
                    Dictionary<string, Fighter> byName = [];
                    foreach (Fighter fighter in lineUp)
                    {
                        byName.Add(fighter.Name, fighter);
                    }

                    FrozenDictionary<string, Fighter> fighters = byName.ToFrozenDictionary(StringComparer.OrdinalIgnoreCase);

                    Queue<Fighter> round = new();
                    int roundNumber = 0;

                    StartRound();
                    ShowOrder();
                    Next();
                    Wait();
                    ShowOrder();
                    Wait();
                    Wait();
                    ShowOrder();

                    void StartRound()
                    {
                        PriorityQueue<Fighter, (int Speed, string Name)> initiative = new(new FastestFirst());
                        foreach (Fighter fighter in fighters.Values)
                        {
                            initiative.Enqueue(fighter, (fighter.Speed, fighter.Name));
                        }

                        round.Clear();
                        while (initiative.Count > 0)
                        {
                            round.Enqueue(initiative.Dequeue());
                        }

                        roundNumber++;
                        Console.WriteLine($"Round {roundNumber}: {Names()}");
                    }

                    string Names()
                    {
                        List<string> names = [];
                        foreach (Fighter fighter in round)
                        {
                            names.Add(fighter.Name);
                        }

                        return string.Join(", ", names);
                    }

                    void ShowOrder()
                    {
                        Console.WriteLine($"Still to act: {Names()}");
                    }

                    void Next()
                    {
                        Fighter acting = round.Dequeue();
                        Console.WriteLine($"{acting.Name} acts.");
                        if (round.Count == 0)
                        {
                            StartRound();
                        }
                    }

                    void Wait()
                    {
                        Fighter waiting = round.Dequeue();
                        round.Enqueue(waiting);
                        Console.WriteLine($"{waiting.Name} waits.");
                    }

                    class FastestFirst : IComparer<(int Speed, string Name)>
                    {
                        public int Compare((int Speed, string Name) x, (int Speed, string Name) y)
                        {
                            if (x.Speed != y.Speed)
                            {
                                return y.Speed.CompareTo(x.Speed);
                            }

                            return string.Compare(x.Name, y.Name, StringComparison.Ordinal);
                        }
                    }

                    record Fighter(string Name, int Speed);
                    """,
                ExpectedOutput = "Round 1: Wren, Ayla, Grey wolf, Bandit, Bram\nBandit falls.\nBandit has already fallen.\nThere's no saddle in this fight.\nStill to act: Wren, Ayla, Grey wolf, Bram\nWren acts.\nAyla waits.\nStill to act: Grey wolf, Bram, Ayla\nWren falls.\nAyla falls.\nGrey wolf falls.\nBram is the last one standing.\nRound 2: Bram",
                MustContain = ["HashSet<string> fallen", "void Fall(string typed)", "fallen.Contains("],
                MustNotContain = ["Bandit falls", "Round 2: Bram"],
                Hint = "fighters.TryGetValue(typed, out Fighter? fighter) turns what was typed into the fighter, with their own Name. Only one is still standing when fallen.Count is one less than fighters.Count. In StartRound and Names, an if (!fallen.Contains(fighter.Name)) around the Enqueue or the Add leaves the fallen out.",
                Solution = """
                    // The turn order
                    using System.Collections.Frozen;

                    Fighter[] lineUp =
                    [
                        new Fighter("Ayla", 7),
                        new Fighter("Bram", 4),
                        new Fighter("Wren", 9),
                        new Fighter("Grey wolf", 7),
                        new Fighter("Bandit", 5),
                    ];
                    Dictionary<string, Fighter> byName = [];
                    foreach (Fighter fighter in lineUp)
                    {
                        byName.Add(fighter.Name, fighter);
                    }

                    FrozenDictionary<string, Fighter> fighters = byName.ToFrozenDictionary(StringComparer.OrdinalIgnoreCase);

                    Queue<Fighter> round = new();
                    HashSet<string> fallen = [];
                    int roundNumber = 0;

                    StartRound();
                    Fall("bandit");
                    Fall("BANDIT");
                    Fall("saddle");
                    ShowOrder();
                    Next();
                    Wait();
                    ShowOrder();
                    Fall("wren");
                    Fall("ayla");
                    Fall("Grey Wolf");
                    Fall("bram");
                    StartRound();

                    void StartRound()
                    {
                        PriorityQueue<Fighter, (int Speed, string Name)> initiative = new(new FastestFirst());
                        foreach (Fighter fighter in fighters.Values)
                        {
                            if (!fallen.Contains(fighter.Name))
                            {
                                initiative.Enqueue(fighter, (fighter.Speed, fighter.Name));
                            }
                        }

                        round.Clear();
                        while (initiative.Count > 0)
                        {
                            round.Enqueue(initiative.Dequeue());
                        }

                        roundNumber++;
                        Console.WriteLine($"Round {roundNumber}: {Names()}");
                    }

                    string Names()
                    {
                        List<string> names = [];
                        foreach (Fighter fighter in round)
                        {
                            if (!fallen.Contains(fighter.Name))
                            {
                                names.Add(fighter.Name);
                            }
                        }

                        return string.Join(", ", names);
                    }

                    void ShowOrder()
                    {
                        Console.WriteLine($"Still to act: {Names()}");
                    }

                    void Next()
                    {
                        Fighter acting = round.Dequeue();
                        Console.WriteLine($"{acting.Name} acts.");
                        if (round.Count == 0)
                        {
                            StartRound();
                        }
                    }

                    void Wait()
                    {
                        Fighter waiting = round.Dequeue();
                        round.Enqueue(waiting);
                        Console.WriteLine($"{waiting.Name} waits.");
                    }

                    void Fall(string typed)
                    {
                        if (!fighters.TryGetValue(typed, out Fighter? fighter))
                        {
                            Console.WriteLine($"There's no {typed} in this fight.");
                            return;
                        }

                        if (fallen.Contains(fighter.Name))
                        {
                            Console.WriteLine($"{fighter.Name} has already fallen.");
                            return;
                        }

                        if (fallen.Count == fighters.Count - 1)
                        {
                            Console.WriteLine($"{fighter.Name} is the last one standing.");
                            return;
                        }

                        fallen.Add(fighter.Name);
                        Console.WriteLine($"{fighter.Name} falls.");
                    }

                    class FastestFirst : IComparer<(int Speed, string Name)>
                    {
                        public int Compare((int Speed, string Name) x, (int Speed, string Name) y)
                        {
                            if (x.Speed != y.Speed)
                            {
                                return y.Speed.CompareTo(x.Speed);
                            }

                            return string.Compare(x.Name, y.Name, StringComparison.Ordinal);
                        }
                    }

                    record Fighter(string Name, int Speed);
                    """,
            },
            new Exercise
            {
                Id = "3.3.8.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Step 7: skipping the fallen",
                Prompt = """
                    A fallen fighter can still be waiting in this round's queue, and a queue can't take anyone out of the middle. So leave them there, and throw them away when they reach the front. Add a local function `Settle()`: while the fighter at the front of round has fallen, Dequeue them; then, if round is empty, start the next round. Call Settle at the end of Next, in place of its own check, at the end of Wait, and at the end of Fall, once someone has fallen. Replace the test lines with these:

                    ```
                    StartRound();
                    Next();
                    Fall("ayla");
                    ShowOrder();
                    Wait();
                    Fall("bandit");
                    Next();
                    Next();
                    ```

                    It should print:

                    ```text
                    Round 1: Wren, Ayla, Grey wolf, Bandit, Bram
                    Wren acts.
                    Ayla falls.
                    Still to act: Grey wolf, Bandit, Bram
                    Grey wolf waits.
                    Bandit falls.
                    Bram acts.
                    Grey wolf acts.
                    Round 2: Wren, Grey wolf, Bram
                    ```
                    """,
                StarterCode = """
                    // The turn order
                    using System.Collections.Frozen;

                    Fighter[] lineUp =
                    [
                        new Fighter("Ayla", 7),
                        new Fighter("Bram", 4),
                        new Fighter("Wren", 9),
                        new Fighter("Grey wolf", 7),
                        new Fighter("Bandit", 5),
                    ];
                    Dictionary<string, Fighter> byName = [];
                    foreach (Fighter fighter in lineUp)
                    {
                        byName.Add(fighter.Name, fighter);
                    }

                    FrozenDictionary<string, Fighter> fighters = byName.ToFrozenDictionary(StringComparer.OrdinalIgnoreCase);

                    Queue<Fighter> round = new();
                    HashSet<string> fallen = [];
                    int roundNumber = 0;

                    StartRound();
                    Fall("bandit");
                    Fall("BANDIT");
                    Fall("saddle");
                    ShowOrder();
                    Next();
                    Wait();
                    ShowOrder();
                    Fall("wren");
                    Fall("ayla");
                    Fall("Grey Wolf");
                    Fall("bram");
                    StartRound();

                    void StartRound()
                    {
                        PriorityQueue<Fighter, (int Speed, string Name)> initiative = new(new FastestFirst());
                        foreach (Fighter fighter in fighters.Values)
                        {
                            if (!fallen.Contains(fighter.Name))
                            {
                                initiative.Enqueue(fighter, (fighter.Speed, fighter.Name));
                            }
                        }

                        round.Clear();
                        while (initiative.Count > 0)
                        {
                            round.Enqueue(initiative.Dequeue());
                        }

                        roundNumber++;
                        Console.WriteLine($"Round {roundNumber}: {Names()}");
                    }

                    string Names()
                    {
                        List<string> names = [];
                        foreach (Fighter fighter in round)
                        {
                            if (!fallen.Contains(fighter.Name))
                            {
                                names.Add(fighter.Name);
                            }
                        }

                        return string.Join(", ", names);
                    }

                    void ShowOrder()
                    {
                        Console.WriteLine($"Still to act: {Names()}");
                    }

                    void Next()
                    {
                        Fighter acting = round.Dequeue();
                        Console.WriteLine($"{acting.Name} acts.");
                        if (round.Count == 0)
                        {
                            StartRound();
                        }
                    }

                    void Wait()
                    {
                        Fighter waiting = round.Dequeue();
                        round.Enqueue(waiting);
                        Console.WriteLine($"{waiting.Name} waits.");
                    }

                    void Fall(string typed)
                    {
                        if (!fighters.TryGetValue(typed, out Fighter? fighter))
                        {
                            Console.WriteLine($"There's no {typed} in this fight.");
                            return;
                        }

                        if (fallen.Contains(fighter.Name))
                        {
                            Console.WriteLine($"{fighter.Name} has already fallen.");
                            return;
                        }

                        if (fallen.Count == fighters.Count - 1)
                        {
                            Console.WriteLine($"{fighter.Name} is the last one standing.");
                            return;
                        }

                        fallen.Add(fighter.Name);
                        Console.WriteLine($"{fighter.Name} falls.");
                    }

                    class FastestFirst : IComparer<(int Speed, string Name)>
                    {
                        public int Compare((int Speed, string Name) x, (int Speed, string Name) y)
                        {
                            if (x.Speed != y.Speed)
                            {
                                return y.Speed.CompareTo(x.Speed);
                            }

                            return string.Compare(x.Name, y.Name, StringComparison.Ordinal);
                        }
                    }

                    record Fighter(string Name, int Speed);
                    """,
                ExpectedOutput = "Round 1: Wren, Ayla, Grey wolf, Bandit, Bram\nWren acts.\nAyla falls.\nStill to act: Grey wolf, Bandit, Bram\nGrey wolf waits.\nBandit falls.\nBram acts.\nGrey wolf acts.\nRound 2: Wren, Grey wolf, Bram",
                MustContain = ["void Settle()", "TryPeek(out"],
                MustNotContain = ["Round 2: Wren, Grey", "Ayla falls"],
                Hint = "while (round.TryPeek(out Fighter? front) && fallen.Contains(front.Name)) drops fallen fighters from the front, and stops at someone standing, or when the round is empty. Next no longer needs its own check for an empty round: Settle does that.",
                Solution = """
                    // The turn order
                    using System.Collections.Frozen;

                    Fighter[] lineUp =
                    [
                        new Fighter("Ayla", 7),
                        new Fighter("Bram", 4),
                        new Fighter("Wren", 9),
                        new Fighter("Grey wolf", 7),
                        new Fighter("Bandit", 5),
                    ];
                    Dictionary<string, Fighter> byName = [];
                    foreach (Fighter fighter in lineUp)
                    {
                        byName.Add(fighter.Name, fighter);
                    }

                    FrozenDictionary<string, Fighter> fighters = byName.ToFrozenDictionary(StringComparer.OrdinalIgnoreCase);

                    Queue<Fighter> round = new();
                    HashSet<string> fallen = [];
                    int roundNumber = 0;

                    StartRound();
                    Next();
                    Fall("ayla");
                    ShowOrder();
                    Wait();
                    Fall("bandit");
                    Next();
                    Next();

                    void StartRound()
                    {
                        PriorityQueue<Fighter, (int Speed, string Name)> initiative = new(new FastestFirst());
                        foreach (Fighter fighter in fighters.Values)
                        {
                            if (!fallen.Contains(fighter.Name))
                            {
                                initiative.Enqueue(fighter, (fighter.Speed, fighter.Name));
                            }
                        }

                        round.Clear();
                        while (initiative.Count > 0)
                        {
                            round.Enqueue(initiative.Dequeue());
                        }

                        roundNumber++;
                        Console.WriteLine($"Round {roundNumber}: {Names()}");
                    }

                    string Names()
                    {
                        List<string> names = [];
                        foreach (Fighter fighter in round)
                        {
                            if (!fallen.Contains(fighter.Name))
                            {
                                names.Add(fighter.Name);
                            }
                        }

                        return string.Join(", ", names);
                    }

                    void ShowOrder()
                    {
                        Console.WriteLine($"Still to act: {Names()}");
                    }

                    void Next()
                    {
                        Fighter acting = round.Dequeue();
                        Console.WriteLine($"{acting.Name} acts.");
                        Settle();
                    }

                    void Wait()
                    {
                        Fighter waiting = round.Dequeue();
                        round.Enqueue(waiting);
                        Console.WriteLine($"{waiting.Name} waits.");
                        Settle();
                    }

                    void Fall(string typed)
                    {
                        if (!fighters.TryGetValue(typed, out Fighter? fighter))
                        {
                            Console.WriteLine($"There's no {typed} in this fight.");
                            return;
                        }

                        if (fallen.Contains(fighter.Name))
                        {
                            Console.WriteLine($"{fighter.Name} has already fallen.");
                            return;
                        }

                        if (fallen.Count == fighters.Count - 1)
                        {
                            Console.WriteLine($"{fighter.Name} is the last one standing.");
                            return;
                        }

                        fallen.Add(fighter.Name);
                        Console.WriteLine($"{fighter.Name} falls.");
                        Settle();
                    }

                    void Settle()
                    {
                        while (round.TryPeek(out Fighter? front) && fallen.Contains(front.Name))
                        {
                            round.Dequeue();
                        }

                        if (round.Count == 0)
                        {
                            StartRound();
                        }
                    }

                    class FastestFirst : IComparer<(int Speed, string Name)>
                    {
                        public int Compare((int Speed, string Name) x, (int Speed, string Name) y)
                        {
                            if (x.Speed != y.Speed)
                            {
                                return y.Speed.CompareTo(x.Speed);
                            }

                            return string.Compare(x.Name, y.Name, StringComparison.Ordinal);
                        }
                    }

                    record Fighter(string Name, int Speed);
                    """,
            },
            new Exercise
            {
                Id = "3.3.8.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Step 8: the player's commands",
                Prompt = """
                    Now the player takes over. Keep the setup and the first `StartRound();`, and replace the other test lines with a loop that asks `Command?` and reads a line:

                    - `order`, `next` and `wait`: ShowOrder, Next or Wait.
                    - `fall NAME`: Fall, with everything after `fall `.
                    - `done`: stop.
                    - anything else: print `Try order, next, wait, fall NAME or done.`

                    After the loop, print `The fight ends in round N.`, with the round's number. The sample run in the brief is the test: the same commands must give the same output.
                    """,
                StarterCode = """
                    // The turn order
                    using System.Collections.Frozen;

                    Fighter[] lineUp =
                    [
                        new Fighter("Ayla", 7),
                        new Fighter("Bram", 4),
                        new Fighter("Wren", 9),
                        new Fighter("Grey wolf", 7),
                        new Fighter("Bandit", 5),
                    ];
                    Dictionary<string, Fighter> byName = [];
                    foreach (Fighter fighter in lineUp)
                    {
                        byName.Add(fighter.Name, fighter);
                    }

                    FrozenDictionary<string, Fighter> fighters = byName.ToFrozenDictionary(StringComparer.OrdinalIgnoreCase);

                    Queue<Fighter> round = new();
                    HashSet<string> fallen = [];
                    int roundNumber = 0;

                    StartRound();
                    Next();
                    Fall("ayla");
                    ShowOrder();
                    Wait();
                    Fall("bandit");
                    Next();
                    Next();

                    void StartRound()
                    {
                        PriorityQueue<Fighter, (int Speed, string Name)> initiative = new(new FastestFirst());
                        foreach (Fighter fighter in fighters.Values)
                        {
                            if (!fallen.Contains(fighter.Name))
                            {
                                initiative.Enqueue(fighter, (fighter.Speed, fighter.Name));
                            }
                        }

                        round.Clear();
                        while (initiative.Count > 0)
                        {
                            round.Enqueue(initiative.Dequeue());
                        }

                        roundNumber++;
                        Console.WriteLine($"Round {roundNumber}: {Names()}");
                    }

                    string Names()
                    {
                        List<string> names = [];
                        foreach (Fighter fighter in round)
                        {
                            if (!fallen.Contains(fighter.Name))
                            {
                                names.Add(fighter.Name);
                            }
                        }

                        return string.Join(", ", names);
                    }

                    void ShowOrder()
                    {
                        Console.WriteLine($"Still to act: {Names()}");
                    }

                    void Next()
                    {
                        Fighter acting = round.Dequeue();
                        Console.WriteLine($"{acting.Name} acts.");
                        Settle();
                    }

                    void Wait()
                    {
                        Fighter waiting = round.Dequeue();
                        round.Enqueue(waiting);
                        Console.WriteLine($"{waiting.Name} waits.");
                        Settle();
                    }

                    void Fall(string typed)
                    {
                        if (!fighters.TryGetValue(typed, out Fighter? fighter))
                        {
                            Console.WriteLine($"There's no {typed} in this fight.");
                            return;
                        }

                        if (fallen.Contains(fighter.Name))
                        {
                            Console.WriteLine($"{fighter.Name} has already fallen.");
                            return;
                        }

                        if (fallen.Count == fighters.Count - 1)
                        {
                            Console.WriteLine($"{fighter.Name} is the last one standing.");
                            return;
                        }

                        fallen.Add(fighter.Name);
                        Console.WriteLine($"{fighter.Name} falls.");
                        Settle();
                    }

                    void Settle()
                    {
                        while (round.TryPeek(out Fighter? front) && fallen.Contains(front.Name))
                        {
                            round.Dequeue();
                        }

                        if (round.Count == 0)
                        {
                            StartRound();
                        }
                    }

                    class FastestFirst : IComparer<(int Speed, string Name)>
                    {
                        public int Compare((int Speed, string Name) x, (int Speed, string Name) y)
                        {
                            if (x.Speed != y.Speed)
                            {
                                return y.Speed.CompareTo(x.Speed);
                            }

                            return string.Compare(x.Name, y.Name, StringComparison.Ordinal);
                        }
                    }

                    record Fighter(string Name, int Speed);
                    """,
                ExpectedOutput = "Round 1: Wren, Ayla, Grey wolf, Bandit, Bram\nCommand?\nStill to act: Wren, Ayla, Grey wolf, Bandit, Bram\nCommand?\nWren acts.\nCommand?\nAyla waits.\nCommand?\nBandit falls.\nCommand?\nStill to act: Grey wolf, Bram, Ayla\nCommand?\nGrey wolf acts.\nCommand?\nBram acts.\nCommand?\nAyla acts.\nRound 2: Wren, Ayla, Grey wolf, Bram\nCommand?\nBandit has already fallen.\nCommand?\nThere's no saddle in this fight.\nCommand?\nWren acts.\nCommand?\nStill to act: Ayla, Grey wolf, Bram\nCommand?\nTry order, next, wait, fall NAME or done.\nCommand?\nThe fight ends in round 2.",
                Input = ["order", "next", "wait", "fall bandit", "order", "next", "next", "next", "fall BANDIT", "fall saddle", "next", "order", "dance", "done"],
                MustContain = ["Console.ReadLine()"],
                MustNotContain = ["The fight ends in round 2"],
                Hint = "A while (true) loop: print Command?, read a line with ?? \"done\" so the loop ends when input runs out, and break on done. Then if and else if: == for the one-word commands, and StartsWith(\"fall \") with Substring(5) for the name to fell.",
                Solution = """
                    // The turn order
                    using System.Collections.Frozen;

                    Fighter[] lineUp =
                    [
                        new Fighter("Ayla", 7),
                        new Fighter("Bram", 4),
                        new Fighter("Wren", 9),
                        new Fighter("Grey wolf", 7),
                        new Fighter("Bandit", 5),
                    ];
                    Dictionary<string, Fighter> byName = [];
                    foreach (Fighter fighter in lineUp)
                    {
                        byName.Add(fighter.Name, fighter);
                    }

                    FrozenDictionary<string, Fighter> fighters = byName.ToFrozenDictionary(StringComparer.OrdinalIgnoreCase);

                    Queue<Fighter> round = new();
                    HashSet<string> fallen = [];
                    int roundNumber = 0;

                    StartRound();

                    while (true)
                    {
                        Console.WriteLine("Command?");
                        string line = Console.ReadLine() ?? "done";
                        if (line == "done")
                        {
                            break;
                        }

                        if (line == "order")
                        {
                            ShowOrder();
                        }
                        else if (line == "next")
                        {
                            Next();
                        }
                        else if (line == "wait")
                        {
                            Wait();
                        }
                        else if (line.StartsWith("fall "))
                        {
                            Fall(line.Substring(5));
                        }
                        else
                        {
                            Console.WriteLine("Try order, next, wait, fall NAME or done.");
                        }
                    }

                    Console.WriteLine($"The fight ends in round {roundNumber}.");

                    void StartRound()
                    {
                        PriorityQueue<Fighter, (int Speed, string Name)> initiative = new(new FastestFirst());
                        foreach (Fighter fighter in fighters.Values)
                        {
                            if (!fallen.Contains(fighter.Name))
                            {
                                initiative.Enqueue(fighter, (fighter.Speed, fighter.Name));
                            }
                        }

                        round.Clear();
                        while (initiative.Count > 0)
                        {
                            round.Enqueue(initiative.Dequeue());
                        }

                        roundNumber++;
                        Console.WriteLine($"Round {roundNumber}: {Names()}");
                    }

                    string Names()
                    {
                        List<string> names = [];
                        foreach (Fighter fighter in round)
                        {
                            if (!fallen.Contains(fighter.Name))
                            {
                                names.Add(fighter.Name);
                            }
                        }

                        return string.Join(", ", names);
                    }

                    void ShowOrder()
                    {
                        Console.WriteLine($"Still to act: {Names()}");
                    }

                    void Next()
                    {
                        Fighter acting = round.Dequeue();
                        Console.WriteLine($"{acting.Name} acts.");
                        Settle();
                    }

                    void Wait()
                    {
                        Fighter waiting = round.Dequeue();
                        round.Enqueue(waiting);
                        Console.WriteLine($"{waiting.Name} waits.");
                        Settle();
                    }

                    void Fall(string typed)
                    {
                        if (!fighters.TryGetValue(typed, out Fighter? fighter))
                        {
                            Console.WriteLine($"There's no {typed} in this fight.");
                            return;
                        }

                        if (fallen.Contains(fighter.Name))
                        {
                            Console.WriteLine($"{fighter.Name} has already fallen.");
                            return;
                        }

                        if (fallen.Count == fighters.Count - 1)
                        {
                            Console.WriteLine($"{fighter.Name} is the last one standing.");
                            return;
                        }

                        fallen.Add(fighter.Name);
                        Console.WriteLine($"{fighter.Name} falls.");
                        Settle();
                    }

                    void Settle()
                    {
                        while (round.TryPeek(out Fighter? front) && fallen.Contains(front.Name))
                        {
                            round.Dequeue();
                        }

                        if (round.Count == 0)
                        {
                            StartRound();
                        }
                    }

                    class FastestFirst : IComparer<(int Speed, string Name)>
                    {
                        public int Compare((int Speed, string Name) x, (int Speed, string Name) y)
                        {
                            if (x.Speed != y.Speed)
                            {
                                return y.Speed.CompareTo(x.Speed);
                            }

                            return string.Compare(x.Name, y.Name, StringComparison.Ordinal);
                        }
                    }

                    record Fighter(string Name, int Speed);
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "3.3.8.d1",
                Prompt = """
                    Initiative should go fastest first, with names A to Z when the speeds are level, but this prints the slowest first. Fix the comparer so it prints:

                    ```text
                    Wren, Ayla, Grey wolf, Bram
                    ```
                    """,
                BrokenCode = """
                    PriorityQueue<string, (int Speed, string Name)> initiative = new(new FastestFirst());
                    initiative.Enqueue("Bram", (4, "Bram"));
                    initiative.Enqueue("Wren", (9, "Wren"));
                    initiative.Enqueue("Grey wolf", (7, "Grey wolf"));
                    initiative.Enqueue("Ayla", (7, "Ayla"));

                    List<string> order = [];
                    while (initiative.Count > 0)
                    {
                        order.Add(initiative.Dequeue());
                    }

                    Console.WriteLine(string.Join(", ", order));

                    class FastestFirst : IComparer<(int Speed, string Name)>
                    {
                        public int Compare((int Speed, string Name) x, (int Speed, string Name) y)
                        {
                            if (x.Speed != y.Speed)
                            {
                                return x.Speed.CompareTo(y.Speed);
                            }

                            return string.Compare(x.Name, y.Name, StringComparison.Ordinal);
                        }
                    }
                    """,
                ExpectedOutput = "Wren, Ayla, Grey wolf, Bram",
                Hint = "A priority queue takes out whatever Compare says comes first. x.Speed.CompareTo(y.Speed) puts the smaller speed first. Compare the other way round, so the bigger speed comes first. The names are already the right way round.",
                Solution = """
                    PriorityQueue<string, (int Speed, string Name)> initiative = new(new FastestFirst());
                    initiative.Enqueue("Bram", (4, "Bram"));
                    initiative.Enqueue("Wren", (9, "Wren"));
                    initiative.Enqueue("Grey wolf", (7, "Grey wolf"));
                    initiative.Enqueue("Ayla", (7, "Ayla"));

                    List<string> order = [];
                    while (initiative.Count > 0)
                    {
                        order.Add(initiative.Dequeue());
                    }

                    Console.WriteLine(string.Join(", ", order));

                    class FastestFirst : IComparer<(int Speed, string Name)>
                    {
                        public int Compare((int Speed, string Name) x, (int Speed, string Name) y)
                        {
                            if (x.Speed != y.Speed)
                            {
                                return y.Speed.CompareTo(x.Speed);
                            }

                            return string.Compare(x.Name, y.Name, StringComparison.Ordinal);
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Why are the fighters kept in a FrozenDictionary?",
                null,
                ["The line-up is made once, never changes during the fight, and is looked up every time the player names someone", "So the fighters come out fastest first", "Because a Dictionary can't hold records", "So fallen fighters are removed automatically"],
                0,
                "Made once and only read is exactly what a frozen collection is for. Freezing it with StringComparer.OrdinalIgnoreCase lets the player type names in any capitals."),
            new QuizQuestion(
                "Why does FastestFirst compare names when two speeds are equal?",
                null,
                ["A PriorityQueue promises no order for equal priorities, so the names make every priority different, and the order the same every run", "Because Compare must always look at both properties", "To put the fighters in alphabetical order", "Because ints can't be compared"],
                0,
                "Ayla and the Grey wolf both have speed 7. Without a tie-breaker, either could come out first, and the output could change."),
            new QuizQuestion(
                "Why doesn't Fall take the fallen fighter out of the round straight away?",
                null,
                ["A queue can only take from the front, so the fighter is marked in the set and dropped by Settle when they reach the front", "Because fallen fighters still act once more", "Because a HashSet can't hold a fighter's name", "It does: Dequeue removes them from wherever they are"],
                0,
                "Marking and skipping keeps the queue a queue. Names leaves the fallen out when it shows the order, so the player never sees them."),
            new QuizQuestion(
                "What does Wait do to the round?",
                null,
                ["Dequeues the fighter at the front and Enqueues them again, so they act last in this round", "Takes them out of the fight", "Moves them to the front", "Starts a new round"],
                0,
                "Everyone else moves up one place, and the waiting fighter's turn comes at the end of the round."),
            new QuizQuestion(
                "What does Settle make sure of after every command?",
                null,
                ["That the fighter at the front of the round can act, starting a new round if this one has run out", "That the round is sorted", "That nobody has fallen", "That the round has five fighters"],
                0,
                "It drops fallen fighters from the front, and starts the next round when the queue is empty. So Next can always Dequeue safely."),
        ],
        RecapCards =
        [
            new RecapCard("3.3.8.c1", "How does the turn order work out who acts first?", "Each fighter goes into a PriorityQueue with a (speed, name) priority, and the FastestFirst comparer puts the fastest first, names A to Z when speeds are level. The round is then filled from it."),
            new RecapCard("3.3.8.c2", "Why is the round a Queue<Fighter>?", "Fighters act in turn, oldest first, and a waiting fighter goes to the back: Dequeue and Enqueue are exactly those moves."),
            new RecapCard("3.3.8.c3", "How does the turn order deal with a fighter who falls in the middle of a round?", "It marks their name in a HashSet, leaves them in the queue, and drops them when they reach the front (Settle). Names leaves them out of the order it shows."),
            new RecapCard("3.3.8.c4", "How do you plan a program like the turn order?", "From the outside in: for each line of the sample run, ask which job prints it and what it needs. Choose each collection for its job, keep a promise true after every change, build and test a step at a time, and add the player's commands last."),
        ],
    };
}
