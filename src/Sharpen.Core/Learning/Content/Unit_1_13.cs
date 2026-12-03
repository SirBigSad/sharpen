namespace Sharpen.Core.Learning.Content;

/// <summary>Unit 1.13, Dates and times: DateTime, then DateOnly and TimeOnly.</summary>
internal static class Unit_1_13
{
    public static IReadOnlyList<LessonContent> Lessons { get; } =
    [
        DateTimeBasics(),
        DateOnlyAndTimeOnly(),
    ];

    private static LessonContent DateTimeBasics() => new()
    {
        LessonId = "1.13.1",
        Concept = """
            A **DateTime** holds a date and a time of day together: the year, month, day, hour, minute and second, and fractions of a second too. Games need dates more often than you'd think: festival days, quest deadlines, when a save was made, and in the end Emberfall's own world clock (unit 7.8).

            Think of the stamp a courier presses into the wax on a letter: day, month, year and hour. Once pressed, the stamp never changes. If the letter is held up for three days, the courier doesn't re-carve the old stamp; he presses a new one.

            **Making one:**

            - `new DateTime(2026, 10, 31)` is midnight at the start of 31 October 2026.
            - `new DateTime(2026, 10, 31, 21, 5, 0)` adds the hour, minute and second, as in lesson 1.6.4.
            - `DateTime.Now` is the date and time right now, on the phone's clock. `DateTime.Today` is today at midnight, and `DateTime.UtcNow` is now in UTC, the world's shared time (lessons 1.13.4 and 1.13.5).

            The last three change every time the program runs, so checked output never uses them: exercises use fixed dates.

            **Reading the parts.** `Year`, `Month`, `Day`, `Hour`, `Minute` and `Second` are numbers. `DayOfWeek` is the day's name, such as `Saturday`. `DayOfYear` runs from 1 to 366. `Date` is the same day at midnight.

            **Adding makes a new DateTime.** Like a string, a DateTime never changes. `AddDays`, `AddHours`, `AddMinutes`, `AddSeconds`, `AddMonths` and `AddYears` each return a new one, so keep the answer: `deadline = deadline.AddDays(3);`. Negative numbers go back in time, as in `AddHours(-2)`, and days and hours can have fractions: `AddHours(1.5)` is an hour and a half.

            **Months are uneven.** `AddMonths` keeps the day of the month when it can. When the new month is too short, it uses that month's last day: 31 January plus one month is 28 February in 2026. `DateTime.DaysInMonth(2026, 2)` is 28, and `DateTime.IsLeapYear(2028)` is true.

            **Comparing.** `==`, `!=`, `<`, `>`, `<=` and `>=` all work. Earlier counts as smaller: `if (arrival <= deadline)` means "arrived in time".

            **Printing.** Use the formats from lesson 1.6.4: `{date:yyyy-MM-dd HH:mm}` or `{date:dddd d MMMM}`. Without a format, a DateTime prints in the culture's general pattern, which differs from phone to phone. Lesson 1.13.6 covers formatting and parsing in depth.

            **Taking one from another** gives a length of time, a **TimeSpan**, such as `(fair - today).Days`. That's lesson 1.13.3.

            **Common errors:**

            - An **ArgumentOutOfRangeException** from a date that doesn't exist: `new DateTime(2026, 2, 29)` (2026 isn't a leap year), or month 13.
            - The silent bug: `deadline.AddDays(3);` on its own line, which throws the new date away.
            - **CS0200**: Property or indexer 'DateTime.Day' cannot be assigned to -- it is read only, from `deadline.Day = 15;`.
            - `new DateTime(2026)` compiles, but it isn't the year 2026. A single number means **ticks** (see Under the hood), so it's a moment just after midnight on 1 January in the year 1.
            - Output that changes every run, from printing `DateTime.Now`.
            """,
        UnderTheHood = """
            **Ticks.** Inside, a DateTime is one 64-bit number: the count of **ticks** since midnight at the start of 1 January in the year 1. A tick is 100 nanoseconds, a ten-millionth of a second, so one second is 10,000,000 ticks. `date.Ticks` shows the number. `Year`, `Month`, `DayOfWeek` and the rest are all worked out from it, using the Gregorian calendar.

            **Range.** A DateTime can hold any moment from 1 January 0001 to the last tick of 31 December 9999: `DateTime.MinValue` and `DateTime.MaxValue`. Adding past either end throws an ArgumentOutOfRangeException.

            **Adding is just adding.** `AddDays(1)` adds 864,000,000,000 ticks: 24 × 60 × 60 × 10,000,000. `AddMonths` and `AddYears` do more work, because months and years vary in length, and that's where the last-day-of-the-month rule comes in.

            **Leap years.** The Gregorian rule: every fourth year is a leap year, except whole centuries, which are leap years only when they divide by 400. So 2028 is a leap year, 2100 won't be, and 2000 was. `DateTime.IsLeapYear` knows the rule, so you never need to write it.

            **Kind.** Two of the 64 bits hold the DateTime's **Kind**: `Unspecified`, `Local` or `Utc`. `new DateTime(...)` is Unspecified, `DateTime.Now` is Local, and `DateTime.UtcNow` is Utc. Comparing and subtracting ignore the Kind completely and just compare ticks, so comparing a local time with a UTC one gives a wrong answer with no error at all. `DateTimeOffset` (lesson 1.13.4) fixes that.

            **A value, like an int.** A DateTime is a **struct** (unit 2.9): the variable holds the value itself, not a reference to it, so `DateTime copy = deadline;` makes an independent copy. Nothing you do to one can show through the other.

            **Where Now comes from.** `DateTime.UtcNow` asks the operating system's clock, and `DateTime.Now` converts that to the phone's time zone (lesson 1.13.5). Code that reads the clock directly is hard to test, because the answer is different every time; `TimeProvider` (lesson 1.13.7) solves that.
            """,
        Examples =
        [
            new WorkedExample(
                "Making a date and reading its parts",
                """
                DateTime festival = new DateTime(2026, 10, 31, 21, 5, 0);

                Console.WriteLine($"Year {festival.Year}, month {festival.Month}, day {festival.Day}");
                Console.WriteLine($"At {festival.Hour}:{festival.Minute:D2}");
                Console.WriteLine($"A {festival.DayOfWeek}, day {festival.DayOfYear} of the year");
                Console.WriteLine($"Midnight before: {festival.Date:yyyy-MM-dd HH:mm}");
                """,
                """
                One value, read in pieces.

                - `Year`, `Month` and `Day` are plain ints: `Year 2026, month 10, day 31`.
                - `Minute` is 5, so `D2` (lesson 1.6.4) pads it to `05`: `At 21:05`.
                - `DayOfWeek` prints as a name: `A Saturday, day 304 of the year`.
                - `Date` keeps the day and drops the time to midnight: `2026-10-31 00:00`.

                Change the year to 2027 and run it again: the festival moves to a Sunday.
                """),
            new WorkedExample(
                "Adding time makes a new date",
                """
                DateTime start = new DateTime(2026, 3, 14, 9, 0, 0);
                DateTime deadline = start.AddDays(3);

                start.AddHours(5);
                Console.WriteLine($"Start: {start:ddd d MMM HH:mm}");
                Console.WriteLine($"Deadline: {deadline:ddd d MMM HH:mm}");
                Console.WriteLine($"Two hours earlier: {start.AddHours(-2):HH:mm}");
                Console.WriteLine($"Ninety minutes later: {start.AddMinutes(90):HH:mm}");
                """,
                """
                Every `Add` method returns a new DateTime and leaves the old one alone.

                - `deadline` keeps the answer of `AddDays(3)`: `Tue 17 Mar 09:00`.
                - `start.AddHours(5);` throws its answer away, so `start` is still `Sat 14 Mar 09:00`.
                - A negative number goes back: `07:00`.
                - `AddMinutes(90)` rolls the hour over for you: `10:30`.

                Change the deadline to `start.AddDays(18)` and watch it cross into April.
                """),
            new WorkedExample(
                "Months are uneven",
                """
                DateTime payday = new DateTime(2026, 1, 31);

                Console.WriteLine(payday.AddMonths(1).ToString("yyyy-MM-dd"));
                Console.WriteLine(payday.AddMonths(2).ToString("yyyy-MM-dd"));
                Console.WriteLine(DateTime.DaysInMonth(2026, 2));
                Console.WriteLine(DateTime.DaysInMonth(2028, 2));
                Console.WriteLine(DateTime.IsLeapYear(2028));
                """,
                """
                Adding months can't always keep the day of the month.

                - February 2026 has no 31st, so one month on is its last day: `2026-02-28`.
                - Two months on is March, which does have a 31st: `2026-03-31`. Each `AddMonths` starts from `payday` itself.
                - February has `28` days in 2026 and `29` in 2028, a leap year: `True`.

                Try `payday.AddMonths(1).AddMonths(1)`: one month at a time, you land on 28 March instead, because the 31st was lost on the way through February.
                """),
            new WorkedExample(
                "In time for the deadline?",
                """
                DateTime deadline = new DateTime(2026, 11, 5, 18, 0, 0);
                DateTime[] arrivals =
                [
                    new DateTime(2026, 11, 5, 17, 30, 0),
                    new DateTime(2026, 11, 5, 18, 0, 0),
                    new DateTime(2026, 11, 6, 9, 0, 0),
                ];

                foreach (DateTime arrival in arrivals)
                {
                    string verdict = arrival <= deadline ? "in time" : "too late";
                    Console.WriteLine($"{arrival:d MMM HH:mm}: {verdict}");
                }
                """,
                """
                Comparison operators work on DateTimes: earlier is smaller.

                - `5 Nov 17:30: in time`.
                - `5 Nov 18:00: in time`, because `<=` lets the exact deadline count.
                - `6 Nov 09:00: too late`. The next morning is later, even though 09:00 is earlier in the day than 18:00, because the whole moment is compared, date and time together.

                Change `<=` to `<` and the second courier is late too.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                DateTime day = new DateTime(2026, 12, 31);
                day.AddDays(1);
                Console.WriteLine(day.Year);
                """,
                "What does this print?",
                ["2026", "2027", "1", "Nothing: AddDays can't cross into a new year"],
                0,
                "AddDays returns a new DateTime, and this code throws it away. day is still 31 December 2026."),
            new PredictQuestion(
                """
                DateTime start = new DateTime(2026, 1, 31);
                Console.WriteLine(start.AddMonths(1).Day);
                """,
                "What does this print?",
                ["28", "31", "3", "Nothing: it throws, because there's no 31 February"],
                0,
                "When the new month is too short, AddMonths uses its last day, and February 2026 has 28 days."),
            new PredictQuestion(
                """
                DateTime watch = new DateTime(2026, 5, 1, 23, 30, 0);
                Console.WriteLine($"{watch.AddHours(1):MMM d HH:mm}");
                """,
                "What does this print?",
                ["May 2 00:30", "May 1 24:30", "May 1 00:30", "May 2 12:30"],
                0,
                "An hour after 23:30 is 00:30, and the date rolls over to the next day."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.13.1.e1",
                Tier = ExerciseTier.Core,
                Title = "The Midwinter Fair",
                Prompt = "Make a DateTime for 6 pm on 21 December 2026, and print it with a format, so the program prints `Midwinter Fair: 2026-12-21 18:00`.",
                StarterCode = """
                    // Make the fair's date and time, then print it.
                    """,
                ExpectedOutput = "Midwinter Fair: 2026-12-21 18:00",
                MustContain = ["new DateTime("],
                MustNotContain = ["2026-12-21", "18:00"],
                Hint = "new DateTime(year, month, day, hour, minute, second), with the hour on the 24-hour clock. The format yyyy-MM-dd HH:mm gives the layout.",
                Solution = """
                    DateTime fair = new DateTime(2026, 12, 21, 18, 0, 0);
                    Console.WriteLine($"Midwinter Fair: {fair:yyyy-MM-dd HH:mm}");
                    """,
            },
            new Exercise
            {
                Id = "1.13.1.e2",
                Tier = ExerciseTier.Core,
                Title = "Read the quest's date",
                Prompt = "Print the parts of `quest` with its properties, so the program prints `Day 4 of month 7, 2026`, `Time 15:45` and `A Saturday`. Let the DateTime supply every number and the day's name.",
                StarterCode = """
                    DateTime quest = new DateTime(2026, 7, 4, 15, 45, 0);

                    // Print the three lines.
                    """,
                ExpectedOutput = "Day 4 of month 7, 2026\nTime 15:45\nA Saturday",
                MustContain = [".Day}", ".Month}", ".Year}", ".DayOfWeek}"],
                MustNotContain = ["Saturday", "15:45"],
                Hint = "$\"Day {quest.Day} of month {quest.Month}, {quest.Year}\" is the first line. Hour and Minute make the second, and DayOfWeek the third.",
                Solution = """
                    DateTime quest = new DateTime(2026, 7, 4, 15, 45, 0);

                    Console.WriteLine($"Day {quest.Day} of month {quest.Month}, {quest.Year}");
                    Console.WriteLine($"Time {quest.Hour}:{quest.Minute}");
                    Console.WriteLine($"A {quest.DayOfWeek}");
                    """,
            },
            new Exercise
            {
                Id = "1.13.1.e3",
                Tier = ExerciseTier.Core,
                Title = "Keep the new deadline",
                Prompt = "The deadline should move a week later, but `AddDays(7)` is called and its answer thrown away. Keep it, so the program prints `Deadline: 2026-04-08`.",
                StarterCode = """
                    DateTime deadline = new DateTime(2026, 4, 1);
                    deadline.AddDays(7);
                    Console.WriteLine($"Deadline: {deadline:yyyy-MM-dd}");
                    """,
                ExpectedOutput = "Deadline: 2026-04-08",
                MustContain = ["AddDays(7)"],
                MustNotContain = ["2026, 4, 8", "04-08"],
                Hint = "Like ToUpper on a string, AddDays returns a new value. Assign it back to deadline.",
                Solution = """
                    DateTime deadline = new DateTime(2026, 4, 1);
                    deadline = deadline.AddDays(7);
                    Console.WriteLine($"Deadline: {deadline:yyyy-MM-dd}");
                    """,
            },
            new Exercise
            {
                Id = "1.13.1.e4",
                Tier = ExerciseTier.Core,
                Title = "Three days of travel",
                Prompt = "Print the first day and the two after it, using a loop and `AddDays`, with the format `ddd d MMM`. The program should print `Fri 30 Oct`, `Sat 31 Oct` and `Sun 1 Nov`.",
                StarterCode = """
                    DateTime first = new DateTime(2026, 10, 30);

                    // Print three days, starting with first.
                    """,
                ExpectedOutput = "Fri 30 Oct\nSat 31 Oct\nSun 1 Nov",
                MustContain = ["AddDays("],
                MustNotContain = ["Sat", "Sun", "Nov"],
                Hint = "for (int i = 0; i < 3; i++) and first.AddDays(i): adding 0 days gives the first day itself.",
                Solution = """
                    DateTime first = new DateTime(2026, 10, 30);

                    for (int i = 0; i < 3; i++)
                    {
                        Console.WriteLine($"{first.AddDays(i):ddd d MMM}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.13.1.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Early, on time or late",
                Prompt = "Write `string Verdict(DateTime arrival, DateTime deadline)`, which returns `early` when the arrival comes before the deadline, `just in time` when it's exactly the deadline, and `too late` otherwise. The program should print `17:59 early`, `18:00 just in time` and `18:01 too late`.",
                StarterCode = """
                    DateTime deadline = new DateTime(2026, 11, 5, 18, 0, 0);
                    DateTime[] arrivals = [deadline.AddMinutes(-1), deadline, deadline.AddMinutes(1)];

                    foreach (DateTime arrival in arrivals)
                    {
                        Console.WriteLine($"{arrival:HH:mm} {Verdict(arrival, deadline)}");
                    }

                    // Write Verdict here.
                    """,
                ExpectedOutput = "17:59 early\n18:00 just in time\n18:01 too late",
                MustContain = ["string Verdict(DateTime arrival, DateTime deadline)", "arrival < deadline"],
                Hint = "Compare with < first and return early; then ==; anything left is too late.",
                Solution = """
                    DateTime deadline = new DateTime(2026, 11, 5, 18, 0, 0);
                    DateTime[] arrivals = [deadline.AddMinutes(-1), deadline, deadline.AddMinutes(1)];

                    foreach (DateTime arrival in arrivals)
                    {
                        Console.WriteLine($"{arrival:HH:mm} {Verdict(arrival, deadline)}");
                    }

                    string Verdict(DateTime arrival, DateTime deadline)
                    {
                        if (arrival < deadline)
                        {
                            return "early";
                        }
                        if (arrival == deadline)
                        {
                            return "just in time";
                        }
                        return "too late";
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.13.1.e6",
                Tier = ExerciseTier.Stretch,
                Title = "The length of each month",
                Prompt = "For the first three months of 2028, print the month and year with the format `MMM yyyy` (from a DateTime for the 1st of the month) and its number of days from `DateTime.DaysInMonth`. The program should print `Jan 2028 has 31 days`, `Feb 2028 has 29 days` and `Mar 2028 has 31 days`.",
                StarterCode = """
                    // Print the length of each of the first three months of 2028.
                    """,
                ExpectedOutput = "Jan 2028 has 31 days\nFeb 2028 has 29 days\nMar 2028 has 31 days",
                MustContain = ["DateTime.DaysInMonth(", "MMM yyyy"],
                MustNotContain = ["29 days", "31 days", "Jan", "Feb"],
                Hint = "Loop month from 1 to 3. new DateTime(2028, month, 1) gives the month's name to format, and DateTime.DaysInMonth(2028, month) its length.",
                Solution = """
                    for (int month = 1; month <= 3; month++)
                    {
                        DateTime first = new DateTime(2028, month, 1);
                        Console.WriteLine($"{first:MMM yyyy} has {DateTime.DaysInMonth(2028, month)} days");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.13.1.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The Leap Feast",
                Prompt = "The Leap Feast is held on 29 February, so only in leap years. Starting from 2026, find the next three years that have one with `DateTime.IsLeapYear`, and print the day of the week the feast falls on. The program should print `Leap Feast 2028: Tuesday`, `Leap Feast 2032: Sunday` and `Leap Feast 2036: Friday`.",
                StarterCode = """
                    // Find the next three Leap Feasts from 2026, and the day each falls on.
                    """,
                ExpectedOutput = "Leap Feast 2028: Tuesday\nLeap Feast 2032: Sunday\nLeap Feast 2036: Friday",
                MustContain = ["DateTime.IsLeapYear(", "DayOfWeek"],
                MustNotContain = ["% 4", "Tuesday", "Sunday", "Friday"],
                Hint = "Keep a count of feasts found and a year, starting at 2026. While the count is under 3, check the year; for a leap year, new DateTime(year, 2, 29) is the feast. Then move to the next year.",
                Solution = """
                    int found = 0;
                    int year = 2026;
                    while (found < 3)
                    {
                        if (DateTime.IsLeapYear(year))
                        {
                            DateTime feast = new DateTime(year, 2, 29);
                            Console.WriteLine($"Leap Feast {year}: {feast.DayOfWeek}");
                            found++;
                        }
                        year++;
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.13.1.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The caravan to Emberfall",
                Prompt = """
                    A caravan leaves Ashford at 06:30 on 28 November 2026. Each leg takes the hours in `legHours`, and after each stop except the last it rests for 1 hour before setting off again. Print when it leaves, then when it reaches each stop, all with the format `ddd d MMM HH:mm`. Finally, compare its arrival in Emberfall with the festival, and print `Arrives in time for the festival.` or `Misses the festival.` The program should print:

                    ```
                    Leaves Ashford: Sat 28 Nov 06:30
                    Millbrook: Sat 28 Nov 12:00
                    Greyhollow: Sun 29 Nov 09:00
                    Emberfall: Mon 30 Nov 11:15
                    Arrives in time for the festival.
                    ```
                    """,
                StarterCode = """
                    DateTime time = new DateTime(2026, 11, 28, 6, 30, 0);
                    DateTime festival = new DateTime(2026, 11, 30, 12, 0, 0);
                    string[] stops = ["Millbrook", "Greyhollow", "Emberfall"];
                    double[] legHours = [5.5, 20, 25.25];

                    // Print the journey, then whether it makes the festival.
                    """,
                ExpectedOutput = "Leaves Ashford: Sat 28 Nov 06:30\nMillbrook: Sat 28 Nov 12:00\nGreyhollow: Sun 29 Nov 09:00\nEmberfall: Mon 30 Nov 11:15\nArrives in time for the festival.",
                MustContain = ["AddHours(legHours[i])", "festival"],
                MustNotContain = ["Sat", "Sun", "Mon", "11:15"],
                Hint = "Keep moving one variable along: time = time.AddHours(legHours[i]) for each leg, then print the stop. Rest with time = time.AddHours(1) only when i < stops.Length - 1. After the loop, time is the arrival in Emberfall.",
                Solution = """
                    DateTime time = new DateTime(2026, 11, 28, 6, 30, 0);
                    DateTime festival = new DateTime(2026, 11, 30, 12, 0, 0);
                    string[] stops = ["Millbrook", "Greyhollow", "Emberfall"];
                    double[] legHours = [5.5, 20, 25.25];

                    Console.WriteLine($"Leaves Ashford: {time:ddd d MMM HH:mm}");
                    for (int i = 0; i < stops.Length; i++)
                    {
                        time = time.AddHours(legHours[i]);
                        Console.WriteLine($"{stops[i]}: {time:ddd d MMM HH:mm}");
                        if (i < stops.Length - 1)
                        {
                            time = time.AddHours(1);
                        }
                    }

                    Console.WriteLine(time <= festival ? "Arrives in time for the festival." : "Misses the festival.");
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.13.1.d1",
                Prompt = "Should print `Last day of February: 2026-02-28`. It crashes with an **ArgumentOutOfRangeException**.",
                BrokenCode = """
                    DateTime lastDay = new DateTime(2026, 2, 29);
                    Console.WriteLine($"Last day of February: {lastDay:yyyy-MM-dd}");
                    """,
                ExpectedOutput = "Last day of February: 2026-02-28",
                Hint = "2026 isn't a leap year, so 29 February 2026 doesn't exist. Let DateTime.DaysInMonth tell you the last day instead of guessing.",
                Solution = """
                    DateTime lastDay = new DateTime(2026, 2, DateTime.DaysInMonth(2026, 2));
                    Console.WriteLine($"Last day of February: {lastDay:yyyy-MM-dd}");
                    """,
            },
            new DebugDrill
            {
                Id = "1.13.1.d2",
                Prompt = "The deadline moves five days later, so this should print `Deadline: 2026-06-15`. The compiler says **CS0200**: Property or indexer 'DateTime.Day' cannot be assigned to -- it is read only.",
                BrokenCode = """
                    DateTime deadline = new DateTime(2026, 6, 10);
                    deadline.Day = 15;
                    Console.WriteLine($"Deadline: {deadline:yyyy-MM-dd}");
                    """,
                ExpectedOutput = "Deadline: 2026-06-15",
                Hint = "A DateTime's parts can't be changed. Make a new DateTime five days later and store that.",
                Solution = """
                    DateTime deadline = new DateTime(2026, 6, 10);
                    deadline = deadline.AddDays(5);
                    Console.WriteLine($"Deadline: {deadline:yyyy-MM-dd}");
                    """,
            },
            new DebugDrill
            {
                Id = "1.13.1.d3",
                Prompt = "Should print `The inn opens at 08:00`. It prints `The inn opens at 00:00`, with no error.",
                BrokenCode = """
                    DateTime opening = new DateTime(2026, 6, 1);
                    opening.AddHours(8);
                    Console.WriteLine($"The inn opens at {opening:HH:mm}");
                    """,
                ExpectedOutput = "The inn opens at 08:00",
                Hint = "AddHours hands back a new DateTime. Where does it go?",
                Solution = """
                    DateTime opening = new DateTime(2026, 6, 1);
                    opening = opening.AddHours(8);
                    Console.WriteLine($"The inn opens at {opening:HH:mm}");
                    """,
            },
            new DebugDrill
            {
                Id = "1.13.1.d4",
                Prompt = "Should print `Founded in 2026`. It prints `Founded in 1`, with no error.",
                BrokenCode = """
                    DateTime founding = new DateTime(2026);
                    Console.WriteLine($"Founded in {founding.Year}");
                    """,
                ExpectedOutput = "Founded in 2026",
                Hint = "A single number is a count of ticks, a ten-millionth of a second each, from the year 1. Give the year, month and day.",
                Solution = """
                    DateTime founding = new DateTime(2026, 1, 1);
                    Console.WriteLine($"Founded in {founding.Year}");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does `date.AddDays(1)` do to `date`?",
                null,
                ["Nothing: it returns a new DateTime a day later", "It moves date one day on", "It sets date's Day to 1", "It throws if date is the last day of a month"],
                0,
                "A DateTime never changes. Keep the answer: date = date.AddDays(1);"),
            new QuizQuestion(
                "What happens with `new DateTime(2026, 2, 30)`?",
                null,
                ["It throws an ArgumentOutOfRangeException", "It gives 2 March 2026", "It gives 28 February 2026", "It doesn't compile"],
                0,
                "There's no 30 February. The compiler can't know that, so the error comes when the program runs."),
            new QuizQuestion(
                "What is 31 January 2026 plus one month, with `AddMonths(1)`?",
                null,
                ["28 February 2026", "3 March 2026", "31 February 2026", "It throws"],
                0,
                "When the new month is too short, AddMonths uses its last day."),
            new QuizQuestion(
                "Why do exercises never print `DateTime.Now`?",
                null,
                ["It's different every time the program runs, so the output can't be checked", "It's always midnight", "It only works on computers, not phones", "It's slower than new DateTime"],
                0,
                "Checked output must be the same every run, so exercises use fixed dates."),
            new QuizQuestion(
                "What is `new DateTime(2026)`?",
                null,
                ["2,026 ticks after midnight on 1 January in the year 1", "1 January 2026", "A compile error", "The year 2026 with no month or day"],
                0,
                "The constructor with one number takes ticks. Give the year, month and day to mean a date."),
        ],
        RecapCards =
        [
            new RecapCard("1.13.1.c1", "How do you make a DateTime for a fixed moment?", "new DateTime(year, month, day), or with hour, minute and second added: new DateTime(2026, 10, 31, 21, 5, 0)."),
            new RecapCard("1.13.1.c2", "Does AddDays change the DateTime?", "No. It returns a new one, so keep it: deadline = deadline.AddDays(3);"),
            new RecapCard("1.13.1.c3", "What does AddMonths do on the 31st?", "If the new month is shorter, it uses that month's last day: 31 January plus a month is 28 February in 2026."),
            new RecapCard("1.13.1.c4", "Can you compare DateTimes with < and ==?", "Yes. Earlier is smaller, and the whole moment, date and time, is compared."),
        ],
    };

    private static LessonContent DateOnlyAndTimeOnly() => new()
    {
        LessonId = "1.13.2",
        Concept = """
            A DateTime always carries both a date and a time. Often you only mean one of them: a festival falls on a **day**, whatever the hour, and the inn opens at 08:00 on **every** day. Storing those in a DateTime means inventing the missing half, and an invented midnight or an invented date can leak into calculations. **DateOnly** holds just a date, and **TimeOnly** just a time of day.

            Think of a wall calendar and a clock face. The calendar page tells you the day, and the clock tells you the time; neither knows anything about the other. A DateTime is the two stapled together. DateOnly is the calendar page on its own, and TimeOnly is the clock.

            **DateOnly:**

            - `new DateOnly(2026, 12, 21)` makes a date.
            - `Year`, `Month`, `Day`, `DayOfWeek` and `DayOfYear` work as they do on a DateTime.
            - `AddDays`, `AddMonths` and `AddYears` return a new DateOnly, with the same last-day-of-the-month rule as DateTime.
            - `DayNumber` counts days since 1 January in the year 1, so `fair.DayNumber - today.DayNumber` is the number of days between two dates.
            - `==`, `<`, `>` and the rest compare dates.

            **TimeOnly:**

            - `new TimeOnly(21, 30)` is half past nine in the evening; add a third number for seconds.
            - `Hour`, `Minute` and `Second` read the parts.
            - `AddHours` and `AddMinutes` **wrap round** the clock: 22:00 plus 4 hours is 02:00.
            - `time.IsBetween(start, end)` asks whether a time falls in a range. It includes the start, leaves out the end, and copes with ranges that cross midnight, such as a night watch from 22:00 to 06:00.
            - `<` and `>` compare times within one day: 08:00 is less than 22:00.

            **Moving between them:**

            - `date.ToDateTime(time)` joins a DateOnly and a TimeOnly into a DateTime.
            - `DateOnly.FromDateTime(moment)` and `TimeOnly.FromDateTime(moment)` take a DateTime apart.

            **Printing** uses the same formats as DateTime (lesson 1.6.4): `{fair:dddd d MMMM yyyy}` and `{opens:HH:mm}`.

            **Which one?** A birthday, a festival or the day a quest is due: DateOnly. Opening hours, a schedule, the time a guard changes shift: TimeOnly. A particular moment, such as when a save was made: DateTime, or DateTimeOffset (lesson 1.13.4).

            **Common errors:**

            - **CS0019**: Operator '+' cannot be applied to operands of type 'DateOnly' and 'TimeOnly'. Join them with `date.ToDateTime(time)`.
            - An **ArgumentOutOfRangeException** from `new TimeOnly(24, 0)`: hours run from 0 to 23, and midnight is `new TimeOnly(0, 0)`.
            - Checking a range that crosses midnight with `time >= start && time < end`, which is never true when the start is later than the end. Use `IsBetween`.
            - Counting days with `later.Day - earlier.Day`, which goes wrong as soon as the dates are in different months. Subtract `DayNumber`.
            """,
        UnderTheHood = """
            **Small and simple.** A DateOnly stores a single int, its `DayNumber`: the count of days since 1 January in the year 1. A TimeOnly stores the number of ticks since midnight. Neither has a Kind or a time zone, because a calendar day and a clock reading don't need one.

            **Wrapping.** TimeOnly's `AddHours` and `AddMinutes` add ticks and keep what's left over after whole days, so the answer is always between 00:00 and the last tick before midnight. An overload, `AddHours(hours, out int wrappedDays)`, also reports how many midnights were crossed, using an `out` parameter (lesson 1.9.11).

            **IsBetween** includes the start and leaves out the end, so a watch from 22:00 to 06:00 covers 22:00 but not 06:00, which belongs to the next shift. When the start is later than the end, it treats the range as crossing midnight.

            **Subtracting times.** Taking one TimeOnly from another gives a TimeSpan (lesson 1.13.3), measured forwards round the clock, so 01:00 minus 23:00 is 2 hours.

            **Comparing.** Two DateOnly values compare by their day numbers, and two TimeOnly values by their ticks. That's why a TimeOnly comparison knows nothing about days: 02:00 is less than 22:00, even when you mean 2 am the following night.

            **Why they were added.** Before .NET 6, a date was a DateTime with its time left at midnight, and a time of day was a TimeSpan. Both worked, but nothing stopped a stray time, or a time zone conversion, creeping into a date. Databases have separate date and time columns too, and DateOnly and TimeOnly match them exactly (unit 9).
            """,
        Examples =
        [
            new WorkedExample(
                "A day and a time, kept apart",
                """
                DateOnly fair = new DateOnly(2026, 12, 21);
                TimeOnly opens = new TimeOnly(8, 0);
                TimeOnly closes = new TimeOnly(22, 30);

                Console.WriteLine($"Midwinter Fair: {fair:dddd d MMMM yyyy}");
                Console.WriteLine($"Gates open {opens:HH:mm} to {closes:HH:mm}");
                Console.WriteLine($"Day {fair.DayOfYear} of the year, a {fair.DayOfWeek}");
                """,
                """
                The fair is a day, and the opening hours are times, so each gets the type that fits.

                - `Midwinter Fair: Monday 21 December 2026`, with the date formats from lesson 1.6.4.
                - `Gates open 08:00 to 22:30`: the time formats work on TimeOnly.
                - `Day 355 of the year, a Monday`: the same properties as a DateTime.

                Nothing here mentions midnight, because nothing needs it.
                """),
            new WorkedExample(
                "Counting days with DayNumber",
                """
                DateOnly today = new DateOnly(2026, 11, 20);
                DateOnly fair = new DateOnly(2026, 12, 21);

                int daysLeft = fair.DayNumber - today.DayNumber;
                Console.WriteLine($"{daysLeft} days until the fair");
                Console.WriteLine($"A week before: {fair.AddDays(-7):ddd d MMM}");
                Console.WriteLine($"Same day next year: {fair.AddYears(1):ddd d MMM yyyy}");
                Console.WriteLine($"Still to come: {today < fair}");
                """,
                """
                `DayNumber` turns each date into a plain count of days, so taking one from the other counts the days between them.

                - 10 days left in November and 21 in December: `31 days until the fair`.
                - `AddDays(-7)` goes back a week: `Mon 14 Dec`.
                - `AddYears(1)` keeps the 21st, which falls on a Tuesday in 2027: `Tue 21 Dec 2027`.
                - `<` compares dates: `True`.

                Try `fair.Day - today.Day`: it gives 1, because it only looks at the day of the month.
                """),
            new WorkedExample(
                "Times wrap round the clock",
                """
                TimeOnly watchStarts = new TimeOnly(22, 0);
                TimeOnly watchEnds = watchStarts.AddHours(8);
                Console.WriteLine($"The night watch runs {watchStarts:HH:mm} to {watchEnds:HH:mm}");

                TimeOnly[] checks = [new TimeOnly(23, 15), new TimeOnly(3, 0), new TimeOnly(6, 0), new TimeOnly(12, 0)];
                foreach (TimeOnly time in checks)
                {
                    bool onWatch = time.IsBetween(watchStarts, watchEnds);
                    Console.WriteLine($"{time:HH:mm}: {(onWatch ? "guards on the wall" : "the day shift")}");
                }
                """,
                """
                Emberfall's towns change at night, and a TimeOnly schedule is how a game knows which state they're in.

                - 22:00 plus 8 hours wraps past midnight to `06:00`.
                - `23:15` and `03:00` are on watch: `IsBetween` sees that the range crosses midnight.
                - `06:00` belongs to the day shift, because the end isn't included.
                - `12:00` is the day shift too.

                Swap in `time >= watchStarts && time < watchEnds`: no time can be both after 22:00 and before 06:00 on one clock, so every line says `the day shift`.
                """),
            new WorkedExample(
                "Joining and taking apart",
                """
                DateOnly day = new DateOnly(2026, 10, 31);
                TimeOnly time = new TimeOnly(21, 5);

                DateTime festival = day.ToDateTime(time);
                Console.WriteLine($"{festival:yyyy-MM-dd HH:mm}");

                DateTime arrived = new DateTime(2026, 11, 2, 7, 45, 0);
                DateOnly arrivalDay = DateOnly.FromDateTime(arrived);
                TimeOnly arrivalTime = TimeOnly.FromDateTime(arrived);
                Console.WriteLine($"Arrived on {arrivalDay:yyyy-MM-dd} at {arrivalTime:HH:mm}");
                """,
                """
                The three types fit together.

                - `ToDateTime` staples a time onto a date: `2026-10-31 21:05`.
                - `FromDateTime` splits a moment into its day and its time: `Arrived on 2026-11-02 at 07:45`.

                Use whichever type says exactly what you mean, and convert at the edges, where one part of the program hands over to another.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                TimeOnly late = new TimeOnly(23, 0);
                Console.WriteLine($"{late.AddHours(2):HH:mm}");
                """,
                "What does this print?",
                ["01:00", "25:00", "23:00", "Nothing: it throws, because the time passes midnight"],
                0,
                "TimeOnly wraps round the clock, so two hours after 23:00 is 01:00."),
            new PredictQuestion(
                """
                TimeOnly start = new TimeOnly(22, 0);
                TimeOnly end = new TimeOnly(6, 0);
                Console.WriteLine(new TimeOnly(3, 0).IsBetween(start, end));
                """,
                "What does this print?",
                ["True", "False", "03:00", "Nothing: the start must come before the end"],
                0,
                "IsBetween sees that 22:00 is later than 06:00, so it treats the range as crossing midnight, and 03:00 is inside it."),
            new PredictQuestion(
                """
                DateOnly last = new DateOnly(2026, 12, 31);
                DateOnly first = new DateOnly(2027, 1, 1);
                Console.WriteLine(first.DayNumber - last.DayNumber);
                """,
                "What does this print?",
                ["1", "-30", "364", "0"],
                0,
                "DayNumber counts days from one fixed start, so the next day is always exactly one more, even across a new year."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.13.2.e1",
                Tier = ExerciseTier.Core,
                Title = "Spring Tide",
                Prompt = "Spring Tide falls on 20 March 2027. Make a DateOnly for it and print it with the format `dddd d MMMM yyyy`, so the program prints `Spring Tide: Saturday 20 March 2027`.",
                StarterCode = """
                    // Make the festival's date and print it.
                    """,
                ExpectedOutput = "Spring Tide: Saturday 20 March 2027",
                MustContain = ["new DateOnly("],
                MustNotContain = ["Saturday", "March"],
                Hint = "new DateOnly(year, month, day), then put it in a hole with the format after a colon.",
                Solution = """
                    DateOnly springTide = new DateOnly(2027, 3, 20);
                    Console.WriteLine($"Spring Tide: {springTide:dddd d MMMM yyyy}");
                    """,
            },
            new Exercise
            {
                Id = "1.13.2.e2",
                Tier = ExerciseTier.Core,
                Title = "The forge's hours",
                Prompt = "The forge opens at half past seven in the morning and closes at seven in the evening. Make two TimeOnly values and print them with the format `HH:mm`, so the program prints `The forge is open 07:30-19:00`.",
                StarterCode = """
                    // Make the opening and closing times, then print them.
                    """,
                ExpectedOutput = "The forge is open 07:30-19:00",
                MustContain = ["new TimeOnly(", "HH:mm"],
                MustNotContain = ["07:30", "19:00"],
                Hint = "new TimeOnly(hour, minute), with the hour on the 24-hour clock.",
                Solution = """
                    TimeOnly opens = new TimeOnly(7, 30);
                    TimeOnly closes = new TimeOnly(19, 0);
                    Console.WriteLine($"The forge is open {opens:HH:mm}-{closes:HH:mm}");
                    """,
            },
            new Exercise
            {
                Id = "1.13.2.e3",
                Tier = ExerciseTier.Core,
                Title = "Days to the Longest Night",
                Prompt = "Count the days from `today` to the Longest Night by subtracting their `DayNumber`s, so the program prints `20 days until the Longest Night`.",
                StarterCode = """
                    DateOnly today = new DateOnly(2026, 12, 1);
                    DateOnly longestNight = new DateOnly(2026, 12, 21);

                    // Work out the days left and print them.
                    """,
                ExpectedOutput = "20 days until the Longest Night",
                MustContain = [".DayNumber"],
                MustNotContain = ["20 days"],
                Hint = "longestNight.DayNumber - today.DayNumber is the number of days between them.",
                Solution = """
                    DateOnly today = new DateOnly(2026, 12, 1);
                    DateOnly longestNight = new DateOnly(2026, 12, 21);

                    int daysLeft = longestNight.DayNumber - today.DayNumber;
                    Console.WriteLine($"{daysLeft} days until the Longest Night");
                    """,
            },
            new Exercise
            {
                Id = "1.13.2.e4",
                Tier = ExerciseTier.Core,
                Title = "When the ferry sails",
                Prompt = "The ferry sails on `day` at `time`. Join them into a DateTime with `ToDateTime` and print it with the format `ddd d MMM yyyy, HH:mm`, so the program prints `The ferry sails Sat 14 Nov 2026, 05:30`.",
                StarterCode = """
                    DateOnly day = new DateOnly(2026, 11, 14);
                    TimeOnly time = new TimeOnly(5, 30);

                    // Join them and print the sailing.
                    """,
                ExpectedOutput = "The ferry sails Sat 14 Nov 2026, 05:30",
                MustContain = [".ToDateTime("],
                MustNotContain = ["Sat", "05:30"],
                Hint = "DateTime sailing = day.ToDateTime(time); then format it in a hole.",
                Solution = """
                    DateOnly day = new DateOnly(2026, 11, 14);
                    TimeOnly time = new TimeOnly(5, 30);

                    DateTime sailing = day.ToDateTime(time);
                    Console.WriteLine($"The ferry sails {sailing:ddd d MMM yyyy, HH:mm}");
                    """,
            },
            new Exercise
            {
                Id = "1.13.2.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Lamps through the night",
                Prompt = "The street lamps are lit from 22:00 to 06:00, but this check says they're never lit, because no time is both at least 22:00 and before 06:00. Use `IsBetween` instead, so the program prints `21:59: lamps out`, `22:00: lamps lit`, `02:30: lamps lit` and `06:00: lamps out`.",
                StarterCode = """
                    TimeOnly start = new TimeOnly(22, 0);
                    TimeOnly end = new TimeOnly(6, 0);
                    TimeOnly[] times = [new TimeOnly(21, 59), new TimeOnly(22, 0), new TimeOnly(2, 30), new TimeOnly(6, 0)];

                    foreach (TimeOnly time in times)
                    {
                        bool lit = time >= start && time < end;
                        Console.WriteLine($"{time:HH:mm}: {(lit ? "lamps lit" : "lamps out")}");
                    }
                    """,
                ExpectedOutput = "21:59: lamps out\n22:00: lamps lit\n02:30: lamps lit\n06:00: lamps out",
                MustContain = [".IsBetween(start, end)"],
                Hint = "time.IsBetween(start, end) includes 22:00, leaves out 06:00, and copes with the range crossing midnight.",
                Solution = """
                    TimeOnly start = new TimeOnly(22, 0);
                    TimeOnly end = new TimeOnly(6, 0);
                    TimeOnly[] times = [new TimeOnly(21, 59), new TimeOnly(22, 0), new TimeOnly(2, 30), new TimeOnly(6, 0)];

                    foreach (TimeOnly time in times)
                    {
                        bool lit = time.IsBetween(start, end);
                        Console.WriteLine($"{time:HH:mm}: {(lit ? "lamps lit" : "lamps out")}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.13.2.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Kills per day",
                Prompt = """
                    The hunter's log holds the moment of each kill, in order. Group them by day: turn each moment into a DateOnly with `DateOnly.FromDateTime`, and print a line for each day when the day changes, and once more at the end. The program should print:

                    ```
                    2026-11-02: 3 kills
                    2026-11-03: 2 kills
                    2026-11-05: 2 kills
                    ```
                    """,
                StarterCode = """
                    DateTime[] kills =
                    [
                        new DateTime(2026, 11, 2, 8, 10, 0),
                        new DateTime(2026, 11, 2, 14, 55, 0),
                        new DateTime(2026, 11, 2, 23, 59, 0),
                        new DateTime(2026, 11, 3, 0, 1, 0),
                        new DateTime(2026, 11, 3, 19, 30, 0),
                        new DateTime(2026, 11, 5, 12, 0, 0),
                        new DateTime(2026, 11, 5, 12, 5, 0),
                    ];

                    // Print how many kills there were on each day.
                    """,
                ExpectedOutput = "2026-11-02: 3 kills\n2026-11-03: 2 kills\n2026-11-05: 2 kills",
                MustContain = ["DateOnly.FromDateTime("],
                MustNotContain = ["11-02", "11-03", "11-05"],
                Hint = "Keep the current day, starting with the first kill's, and a count. For each kill, if its day differs from the current one, print the current day's line, then switch days and reset the count. Add 1 for every kill. After the loop, print the last day.",
                Solution = """
                    DateTime[] kills =
                    [
                        new DateTime(2026, 11, 2, 8, 10, 0),
                        new DateTime(2026, 11, 2, 14, 55, 0),
                        new DateTime(2026, 11, 2, 23, 59, 0),
                        new DateTime(2026, 11, 3, 0, 1, 0),
                        new DateTime(2026, 11, 3, 19, 30, 0),
                        new DateTime(2026, 11, 5, 12, 0, 0),
                        new DateTime(2026, 11, 5, 12, 5, 0),
                    ];

                    DateOnly current = DateOnly.FromDateTime(kills[0]);
                    int count = 0;
                    foreach (DateTime kill in kills)
                    {
                        DateOnly day = DateOnly.FromDateTime(kill);
                        if (day != current)
                        {
                            Console.WriteLine($"{current:yyyy-MM-dd}: {count} kills");
                            current = day;
                            count = 0;
                        }
                        count++;
                    }
                    Console.WriteLine($"{current:yyyy-MM-dd}: {count} kills");
                    """,
            },
            new Exercise
            {
                Id = "1.13.2.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The shop's week",
                Prompt = """
                    The general store closes on Sundays. Print the seven days starting from `first`, each with the format `ddd d MMM`, followed by `open` or `closed`. Check the day with `DayOfWeek.Sunday`, one of the seven named days of the week (unit 1.14 explains named values like these). The program should print:

                    ```
                    Thu 26 Nov: open
                    Fri 27 Nov: open
                    Sat 28 Nov: open
                    Sun 29 Nov: closed
                    Mon 30 Nov: open
                    Tue 1 Dec: open
                    Wed 2 Dec: open
                    ```
                    """,
                StarterCode = """
                    DateOnly first = new DateOnly(2026, 11, 26);

                    // Print the week, marking Sunday closed.
                    """,
                ExpectedOutput = "Thu 26 Nov: open\nFri 27 Nov: open\nSat 28 Nov: open\nSun 29 Nov: closed\nMon 30 Nov: open\nTue 1 Dec: open\nWed 2 Dec: open",
                MustContain = ["DayOfWeek.Sunday", "AddDays("],
                MustNotContain = ["Sun 29", "Dec:"],
                Hint = "Loop i from 0 to 6, with DateOnly day = first.AddDays(i). day.DayOfWeek == DayOfWeek.Sunday picks out the closed day.",
                Solution = """
                    DateOnly first = new DateOnly(2026, 11, 26);

                    for (int i = 0; i < 7; i++)
                    {
                        DateOnly day = first.AddDays(i);
                        string status = day.DayOfWeek == DayOfWeek.Sunday ? "closed" : "open";
                        Console.WriteLine($"{day:ddd d MMM}: {status}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.13.2.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The inn's ledger",
                Prompt = """
                    Each guest arrives on a day in `arrivals` and stays for a number of `nights`. A night costs `pricePerNight` gold, the bard plays on Friday and Saturday nights, and guests leave at `checkOut` on the morning after their last night. For each guest, count the nights the bard plays (night `n` is the night of `arrivals[i].AddDays(n)`), work out when they leave as a DateTime with `ToDateTime`, and print a line. The program should print:

                    ```
                    Ayla: 3 nights, 3 gold, 2 bard nights, leaves Sun 29 Nov 10:00
                    Bram: 4 nights, 4 gold, 2 bard nights, leaves Tue 8 Dec 10:00
                    ```
                    """,
                StarterCode = """
                    string[] guests = ["Ayla", "Bram"];
                    DateOnly[] arrivals = [new DateOnly(2026, 11, 26), new DateOnly(2026, 12, 4)];
                    int[] nights = [3, 4];
                    int pricePerNight = 1;
                    TimeOnly checkOut = new TimeOnly(10, 0);

                    // For each guest, count the bard nights, work out when they leave, and print the line.
                    """,
                ExpectedOutput = "Ayla: 3 nights, 3 gold, 2 bard nights, leaves Sun 29 Nov 10:00\nBram: 4 nights, 4 gold, 2 bard nights, leaves Tue 8 Dec 10:00",
                MustContain = ["ToDateTime(checkOut)", "DayOfWeek.Friday", "DayOfWeek.Saturday"],
                MustNotContain = ["Sun 29", "Tue 8", "10:00"],
                Hint = "An inner loop over n from 0 to nights[i] - 1 checks each night's DayOfWeek. The guest leaves on arrivals[i].AddDays(nights[i]), at checkOut.",
                Solution = """
                    string[] guests = ["Ayla", "Bram"];
                    DateOnly[] arrivals = [new DateOnly(2026, 11, 26), new DateOnly(2026, 12, 4)];
                    int[] nights = [3, 4];
                    int pricePerNight = 1;
                    TimeOnly checkOut = new TimeOnly(10, 0);

                    for (int i = 0; i < guests.Length; i++)
                    {
                        int bardNights = 0;
                        for (int n = 0; n < nights[i]; n++)
                        {
                            DayOfWeek night = arrivals[i].AddDays(n).DayOfWeek;
                            if (night == DayOfWeek.Friday || night == DayOfWeek.Saturday)
                            {
                                bardNights++;
                            }
                        }

                        int gold = nights[i] * pricePerNight;
                        DateTime leaves = arrivals[i].AddDays(nights[i]).ToDateTime(checkOut);
                        Console.WriteLine($"{guests[i]}: {nights[i]} nights, {gold} gold, {bardNights} bard nights, leaves {leaves:ddd d MMM HH:mm}");
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.13.2.d1",
                Prompt = "Should print `Duel at dawn: 2026-11-14 05:30`. The compiler says **CS0019**: Operator '+' cannot be applied to operands of type 'DateOnly' and 'TimeOnly'.",
                BrokenCode = """
                    DateOnly day = new DateOnly(2026, 11, 14);
                    TimeOnly dawn = new TimeOnly(5, 30);

                    DateTime duel = day + dawn;
                    Console.WriteLine($"Duel at dawn: {duel:yyyy-MM-dd HH:mm}");
                    """,
                ExpectedOutput = "Duel at dawn: 2026-11-14 05:30",
                Hint = "A date and a time don't add up with +. DateOnly has a method that joins a time onto it.",
                Solution = """
                    DateOnly day = new DateOnly(2026, 11, 14);
                    TimeOnly dawn = new TimeOnly(5, 30);

                    DateTime duel = day.ToDateTime(dawn);
                    Console.WriteLine($"Duel at dawn: {duel:yyyy-MM-dd HH:mm}");
                    """,
            },
            new DebugDrill
            {
                Id = "1.13.2.d2",
                Prompt = "The town gates close at midnight. This should print `The gates close at 00:00`, but it crashes with an **ArgumentOutOfRangeException**.",
                BrokenCode = """
                    TimeOnly closing = new TimeOnly(24, 0);
                    Console.WriteLine($"The gates close at {closing:HH:mm}");
                    """,
                ExpectedOutput = "The gates close at 00:00",
                Hint = "Hours run from 0 to 23. On a clock, midnight is the start of a day.",
                Solution = """
                    TimeOnly closing = new TimeOnly(0, 0);
                    Console.WriteLine($"The gates close at {closing:HH:mm}");
                    """,
            },
            new DebugDrill
            {
                Id = "1.13.2.d3",
                Prompt = "Should print `31 days until the fair`. It prints `1 days until the fair`, with no error.",
                BrokenCode = """
                    DateOnly today = new DateOnly(2026, 11, 20);
                    DateOnly fair = new DateOnly(2026, 12, 21);

                    int daysLeft = fair.Day - today.Day;
                    Console.WriteLine($"{daysLeft} days until the fair");
                    """,
                ExpectedOutput = "31 days until the fair",
                Hint = "Day is only the day of the month, 21 and 20 here. Which property counts days from a fixed start, whatever the month?",
                Solution = """
                    DateOnly today = new DateOnly(2026, 11, 20);
                    DateOnly fair = new DateOnly(2026, 12, 21);

                    int daysLeft = fair.DayNumber - today.DayNumber;
                    Console.WriteLine($"{daysLeft} days until the fair");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Which type fits the day a festival falls on, whatever the time?",
                null,
                ["DateOnly", "TimeOnly", "DateTime", "string"],
                0,
                "A DateOnly is a calendar day with no time, so no invented midnight can creep into it."),
            new QuizQuestion(
                "What is `new TimeOnly(22, 0).AddHours(4)`?",
                null,
                ["02:00", "26:00", "22:04", "It throws"],
                0,
                "TimeOnly wraps round the clock past midnight."),
            new QuizQuestion(
                "How do you count the days between two DateOnly values?",
                null,
                ["Subtract their DayNumbers", "Subtract their Days", "Compare them with <", "Add their DayOfYears"],
                0,
                "Day is only the day of the month. DayNumber counts from one fixed start, so the difference is exact."),
            new QuizQuestion(
                "How do you join a DateOnly and a TimeOnly into a DateTime?",
                null,
                ["date.ToDateTime(time)", "date + time", "new DateTime(date, time, 0)", "time.ToDateOnly(date)"],
                0,
                "date + time is CS0019: the two types have no + between them."),
            new QuizQuestion(
                "Is 23:30 between 22:00 and 06:00, by `IsBetween`?",
                null,
                ["Yes: the range crosses midnight, and IsBetween handles that", "No: 23:30 is after 06:00", "No: IsBetween throws when the start is later than the end", "Only on a leap year"],
                0,
                "When the start is later than the end, IsBetween treats the range as running through midnight."),
        ],
        RecapCards =
        [
            new RecapCard("1.13.2.c1", "When should you use DateOnly and TimeOnly?", "DateOnly for a day with no time, like a festival. TimeOnly for a time of day with no date, like opening hours."),
            new RecapCard("1.13.2.c2", "How do you count days between two DateOnly values?", "later.DayNumber - earlier.DayNumber. DayNumber counts days since 1 January in the year 1."),
            new RecapCard("1.13.2.c3", "How do you check a time range that crosses midnight?", "time.IsBetween(start, end). It includes the start, leaves out the end, and handles 22:00 to 06:00."),
            new RecapCard("1.13.2.c4", "How do you join or split a date and a time?", "date.ToDateTime(time) joins them. DateOnly.FromDateTime and TimeOnly.FromDateTime split a DateTime."),
        ],
    };
}
