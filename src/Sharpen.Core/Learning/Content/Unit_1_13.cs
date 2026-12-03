namespace Sharpen.Core.Learning.Content;

/// <summary>Unit 1.13, Dates and times: moments, lengths of time, offsets and zones, text, testable clocks and the classic bugs.</summary>
internal static class Unit_1_13
{
    public static IReadOnlyList<LessonContent> Lessons { get; } =
    [
        DateTimeBasics(),
        DateOnlyAndTimeOnly(),
        TimeSpans(),
        DateTimeOffsets(),
        TimeZones(),
        ParsingAndFormattingDates(),
        TestableTime(),
        CommonDateBugs(),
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

    private static LessonContent TimeSpans() => new()
    {
        LessonId = "1.13.3",
        Concept = """
            A **TimeSpan** is a length of time: ninety minutes, three days, twelve seconds. A DateTime says *when*; a TimeSpan says *how long*. Cooldowns, potion timers, travel times, how long a fight took and how long until the festival are all TimeSpans.

            Think of a road with milestones. Each milestone is a DateTime: a fixed place on the road. The distance between two milestones is a TimeSpan. It isn't anywhere in particular, and you can measure it out from any milestone you like.

            **Making one:**

            - `TimeSpan.FromMinutes(90)`, `TimeSpan.FromHours(1.5)`, `TimeSpan.FromSeconds(12)` and `TimeSpan.FromDays(3)` put the unit in the name, so they're the clearest way.
            - `new TimeSpan(1, 30, 0)` takes hours, minutes and seconds. With four numbers, `new TimeSpan(2, 6, 0, 0)`, the first one is days. Mixing those two up is a classic bug, which is another reason to prefer the `From` methods.
            - `TimeSpan.Zero` is no time at all.

            **From two moments.** Taking one DateTime from another gives the TimeSpan between them: `TimeSpan journey = arrives - departs;`. Two TimeOnly values do the same, measuring forwards round the clock (lesson 1.13.2).

            **Moments and lengths together:**

            - `DateTime + TimeSpan` is a later DateTime: `lastCast + cooldown` is when a spell is ready again. `DateTime - TimeSpan` is an earlier one. `date.Add(span)` does the same as `+`.
            - `TimeSpan + TimeSpan` adds two lengths, and `*` and `/` with a number scale one: `watch / 2` is half a watch, and `travel * 0.75` is three-quarters of the travel time.
            - Two DateTimes can't be added. "Tuesday plus Friday" means nothing, so the compiler refuses.
            - `<`, `>`, `==` and the rest compare lengths: `if (left > TimeSpan.Zero)` means "there's still time left".

            **Parts and totals.** This is where most TimeSpan bugs live.

            - `Days`, `Hours`, `Minutes` and `Seconds` are the **parts**, as you'd read them off a clock. For 90 minutes, `Hours` is 1 and `Minutes` is 30. `Hours` never goes past 23, and `Minutes` never past 59.
            - `TotalDays`, `TotalHours`, `TotalMinutes` and `TotalSeconds` are the **whole length** in one unit, as a double. For 90 minutes, `TotalMinutes` is 90 and `TotalHours` is 1.5.

            Before you read one, ask yourself: "do I want the minutes on the clock, or all the minutes?"

            **Printing.** On its own, a TimeSpan prints as hours, minutes and seconds, with the days in front when there are any: 90 minutes is `01:30:00`, and 26 hours is `1.02:00:00`. For your own layout, the custom formats are `d` for days, `hh` for hours, `mm` for minutes and `ss` for seconds. Unlike date formats, a TimeSpan format treats every other character as a mistake, so a colon has to go in single quotes: `{span:hh':'mm}` prints `01:30`.

            **Negative spans.** An earlier moment minus a later one is negative: `-02:30:00`. `span.Duration()` gives the same length without the sign.

            **Common errors:**

            - **CS0019** from `departs + arrives`: two DateTimes can't be added. You almost always meant a DateTime plus a TimeSpan.
            - **CS0029**: Cannot implicitly convert type 'System.TimeSpan' to 'int', from `int daysLeft = fair - today;`. The answer is a TimeSpan; read the part you want with `(fair - today).Days`.
            - A **FormatException** from `{span:hh:mm}`: the colon isn't quoted. Write `{span:hh':'mm}`.
            - Wrong numbers with no error: `Minutes` where you meant `TotalMinutes`, or `new TimeSpan(3, 0, 0)`, which is three hours, where you meant three days.
            """,
        UnderTheHood = """
            **One number again.** Like a DateTime, a TimeSpan is a single 64-bit count of **ticks**, the same 100-nanosecond ticks (lesson 1.13.1). `span.Ticks` shows it. Ninety minutes is 54,000,000,000 ticks. A TimeSpan can be negative, and it can reach about 29,000 years either way: `TimeSpan.MaxValue` is `10675199.02:48:05.4775807`.

            **Parts are divisions, totals are doubles.** The parts are worked out with whole-number division and remainders, as in lesson 1.4.2: `Hours` is the number of whole hours, remainder 24. That's why it can never pass 23. The totals turn the ticks into a double in the unit you asked for, so `TotalHours` for 90 minutes is exactly 1.5, while for 50 minutes it's 0.8333 and so on, with the usual floating-point limits (lesson 1.5.6). A negative span has negative parts: minus 90 minutes has `Hours` of -1 and `Minutes` of -30.

            **Subtracting moments subtracts ticks.** `arrives - departs` takes one tick count from the other and wraps the answer in a TimeSpan. Adding a TimeSpan to a DateTime adds the ticks back on. As lesson 1.13.1 warned, this ignores the DateTime's Kind completely: subtracting a UTC time from a local one gives a confident, wrong answer. Lesson 1.13.4 fixes that with DateTimeOffset.

            **Scaling rounds to the nearest tick.** `span * 0.75` multiplies the tick count and rounds to a whole number of ticks, so the answer is always a real TimeSpan, accurate to a ten-millionth of a second. `span / span` gives a plain double, the ratio between them: two hours divided by 30 minutes is 4.

            **Why the colon needs quotes.** Date formats and TimeSpan formats are different systems. In a date format, `:` means "the culture's time separator", and letters that mean nothing are copied as they are. TimeSpan formats were designed later, more strictly: only the letters `d`, `h`, `m`, `s`, `f` and `F` mean anything, and any other character must be quoted with `'...'` or escaped with a backslash. A backslash in a normal string has to be doubled, as in `{span:hh\\:mm}`, which is why the quotes are easier to read.

            **A value, like an int.** TimeSpan is a struct (unit 2.9), and it never changes: `+` and `*` make new TimeSpans. Lesson 1.13.6 shows how to read one back from text with `TimeSpan.Parse`.
            """,
        Examples =
        [
            new WorkedExample(
                "Parts and totals",
                """
                TimeSpan brew = TimeSpan.FromMinutes(90);

                Console.WriteLine(brew);
                Console.WriteLine($"Parts: {brew.Hours} hour and {brew.Minutes} minutes");
                Console.WriteLine($"Totals: {brew.TotalHours} hours, or {brew.TotalMinutes} minutes");
                """,
                """
                One length, read two ways.

                - Printed on its own, it's hours, minutes and seconds: `01:30:00`.
                - The parts are what a clock would show: `Parts: 1 hour and 30 minutes`.
                - The totals measure the whole length in one unit: `Totals: 1.5 hours, or 90 minutes`.

                Change 90 to 150. The parts become 2 and 30, and the totals 2.5 and 150.
                """),
            new WorkedExample(
                "The length of a journey",
                """
                DateTime departs = new DateTime(2026, 11, 28, 6, 30, 0);
                DateTime arrives = new DateTime(2026, 11, 30, 11, 15, 0);

                TimeSpan journey = arrives - departs;
                Console.WriteLine(journey);
                Console.WriteLine($"{journey.Days} days, {journey.Hours} hours and {journey.Minutes} minutes");
                Console.WriteLine($"{journey.TotalHours} hours on the road");
                """,
                """
                The caravan from lesson 1.13.1, measured.

                - The later moment minus the earlier one is a TimeSpan. With days in it, it prints as `2.04:45:00`: 2 days, then hours, minutes and seconds.
                - The parts make a sentence: `2 days, 4 hours and 45 minutes`.
                - `TotalHours` counts every hour: 48 + 4.75, so `52.75 hours on the road`.

                Swap the two moments in the subtraction. Everything comes out negative: `-2.04:45:00`.
                """),
            new WorkedExample(
                "Moments plus lengths",
                """
                DateTime watchStarts = new DateTime(2026, 6, 5, 22, 0, 0);
                TimeSpan watch = TimeSpan.FromHours(8);
                TimeSpan briefing = TimeSpan.FromMinutes(15);

                DateTime watchEnds = watchStarts + watch;
                DateTime changeOfGuard = watchStarts + watch / 2;
                DateTime briefingStarts = watchStarts - briefing;

                Console.WriteLine($"The watch ends {watchEnds:ddd HH:mm}");
                Console.WriteLine($"The guard changes at {changeOfGuard:HH:mm}");
                Console.WriteLine($"The briefing starts at {briefingStarts:HH:mm}");
                Console.WriteLine($"A double watch lasts {watch * 2}");
                """,
                """
                DateTimes and TimeSpans mix with ordinary operators.

                - 22:00 on Friday plus 8 hours: `The watch ends Sat 06:00`.
                - `/` comes before `+`, as in lesson 1.4.3, so `watch / 2` is worked out first: 4 hours after 22:00 is `02:00`.
                - A DateTime minus a TimeSpan goes back: `21:45`.
                - A TimeSpan times a number is a longer TimeSpan: `16:00:00`.

                Try `watchStarts + watchEnds`. Two moments can't be added, and the compiler says so with CS0019.
                """),
            new WorkedExample(
                "Cooldowns",
                """
                TimeSpan cooldown = TimeSpan.FromSeconds(12);
                DateTime lastCast = new DateTime(2026, 3, 1, 20, 0, 0);
                DateTime readyAt = lastCast + cooldown;

                DateTime[] checks = [lastCast.AddSeconds(5), lastCast.AddSeconds(12), lastCast.AddSeconds(20)];
                foreach (DateTime now in checks)
                {
                    TimeSpan left = readyAt - now;
                    if (left > TimeSpan.Zero)
                    {
                        Console.WriteLine($"{now:HH:mm:ss}: Fireball ready in {left.TotalSeconds} s");
                    }
                    else
                    {
                        Console.WriteLine($"{now:HH:mm:ss}: Fireball ready");
                    }
                }
                """,
                """
                Every ability with a cooldown in Emberfall works like this: remember when it was used, add the cooldown, and compare.

                - At `20:00:05`, 7 seconds are left: `Fireball ready in 7 s`.
                - At `20:00:12`, `left` is exactly `TimeSpan.Zero`, which isn't greater than zero: `Fireball ready`.
                - At `20:00:20`, `left` is minus 8 seconds. Still not greater than zero, so it's ready.

                Change the cooldown to `TimeSpan.FromSeconds(30)` and all three checks are still waiting.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                TimeSpan rest = TimeSpan.FromMinutes(150);
                Console.WriteLine(rest.Minutes);
                """,
                "What does this print?",
                ["30", "150", "2", "2.5"],
                0,
                "150 minutes is 2 hours and 30 minutes. Minutes is the minutes part, so it's 30. TotalMinutes would be 150."),
            new PredictQuestion(
                """
                TimeSpan siege = new TimeSpan(2, 30, 0);
                Console.WriteLine(siege.TotalHours);
                """,
                "What does this print?",
                ["2.5", "2.3", "150", "78"],
                0,
                "Three numbers are hours, minutes and seconds, so this is 2 hours 30 minutes: 2.5 hours in total."),
            new PredictQuestion(
                """
                DateTime start = new DateTime(2026, 5, 1, 12, 0, 0);
                DateTime end = new DateTime(2026, 5, 1, 9, 30, 0);
                Console.WriteLine(end - start);
                """,
                "What does this print?",
                ["-02:30:00", "02:30:00", "21:30:00", "Nothing: it throws, because the end is before the start"],
                0,
                "The end is earlier than the start, so the TimeSpan is negative. Duration() would drop the sign."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.13.3.e1",
                Tier = ExerciseTier.Core,
                Title = "The brewing draught",
                Prompt = "A healing draught brews for 150 minutes. Make the TimeSpan with `TimeSpan.FromMinutes` and print its parts, so the program prints `Brewing: 2 h 30 min`.",
                StarterCode = """
                    // Make the brewing time, then print its hours and minutes.
                    """,
                ExpectedOutput = "Brewing: 2 h 30 min",
                MustContain = ["TimeSpan.FromMinutes(150)", ".Hours", ".Minutes"],
                MustNotContain = ["2 h", "30 min"],
                Hint = "Hours and Minutes are the parts you'd read off a clock. Put each in its own hole.",
                Solution = """
                    TimeSpan brew = TimeSpan.FromMinutes(150);
                    Console.WriteLine($"Brewing: {brew.Hours} h {brew.Minutes} min");
                    """,
            },
            new Exercise
            {
                Id = "1.13.3.e2",
                Tier = ExerciseTier.Core,
                Title = "How long was the siege?",
                Prompt = "Subtract one moment from the other to get the siege's length, and print its days and hours, so the program prints `The siege lasted 3 days and 12 hours`.",
                StarterCode = """
                    DateTime began = new DateTime(2026, 9, 12, 6, 0, 0);
                    DateTime ended = new DateTime(2026, 9, 15, 18, 0, 0);

                    // Work out how long the siege lasted, and print it.
                    """,
                ExpectedOutput = "The siege lasted 3 days and 12 hours",
                MustContain = ["ended - began", ".Days", ".Hours"],
                MustNotContain = ["3 days", "12 hours"],
                Hint = "TimeSpan siege = ended - began; then siege.Days and siege.Hours are the two numbers.",
                Solution = """
                    DateTime began = new DateTime(2026, 9, 12, 6, 0, 0);
                    DateTime ended = new DateTime(2026, 9, 15, 18, 0, 0);

                    TimeSpan siege = ended - began;
                    Console.WriteLine($"The siege lasted {siege.Days} days and {siege.Hours} hours");
                    """,
            },
            new Exercise
            {
                Id = "1.13.3.e3",
                Tier = ExerciseTier.Core,
                Title = "All the minutes",
                Prompt = "The bard plays for 2 hours and 15 minutes, but this prints `Set length: 15 minutes`. Print the whole length in minutes instead, so the program prints `Set length: 135 minutes`.",
                StarterCode = """
                    TimeSpan performance = new TimeSpan(2, 15, 0);
                    Console.WriteLine($"Set length: {performance.Minutes} minutes");
                    """,
                ExpectedOutput = "Set length: 135 minutes",
                MustContain = [".TotalMinutes"],
                MustNotContain = ["135"],
                Hint = "Minutes is only the minutes part. Which property measures the whole length in minutes?",
                Solution = """
                    TimeSpan performance = new TimeSpan(2, 15, 0);
                    Console.WriteLine($"Set length: {performance.TotalMinutes} minutes");
                    """,
            },
            new Exercise
            {
                Id = "1.13.3.e4",
                Tier = ExerciseTier.Core,
                Title = "When is the bread ready?",
                Prompt = "The bread goes in at `start` and bakes for `bake`. Add the TimeSpan to the DateTime with `+`, so the program prints `Ready at 07:05`.",
                StarterCode = """
                    DateTime start = new DateTime(2026, 2, 10, 6, 20, 0);
                    TimeSpan bake = TimeSpan.FromMinutes(45);

                    // Work out when the bread is ready, and print it.
                    """,
                ExpectedOutput = "Ready at 07:05",
                MustContain = ["start + bake"],
                MustNotContain = ["07:05", "AddMinutes"],
                Hint = "DateTime ready = start + bake; then print it with the format HH:mm.",
                Solution = """
                    DateTime start = new DateTime(2026, 2, 10, 6, 20, 0);
                    TimeSpan bake = TimeSpan.FromMinutes(45);

                    DateTime ready = start + bake;
                    Console.WriteLine($"Ready at {ready:HH:mm}");
                    """,
            },
            new Exercise
            {
                Id = "1.13.3.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Is the shield ready?",
                Prompt = """
                    Write `string Status(DateTime now, DateTime readyAt)`. When there's still time left, it returns `ready in N s`, where N is the total seconds left; otherwise it returns `ready`. The program should print:

                    ```
                    12:00:03 Shield Wall: ready in 7 s
                    12:00:10 Shield Wall: ready
                    12:00:15 Shield Wall: ready
                    ```
                    """,
                StarterCode = """
                    DateTime used = new DateTime(2026, 7, 1, 12, 0, 0);
                    DateTime readyAt = used + TimeSpan.FromSeconds(10);
                    DateTime[] checks = [used.AddSeconds(3), used.AddSeconds(10), used.AddSeconds(15)];

                    foreach (DateTime now in checks)
                    {
                        Console.WriteLine($"{now:HH:mm:ss} Shield Wall: {Status(now, readyAt)}");
                    }

                    // Write Status here.
                    """,
                ExpectedOutput = "12:00:03 Shield Wall: ready in 7 s\n12:00:10 Shield Wall: ready\n12:00:15 Shield Wall: ready",
                MustContain = ["string Status(DateTime now, DateTime readyAt)", "readyAt - now", "TimeSpan.Zero"],
                MustNotContain = ["7 s"],
                Hint = "TimeSpan left = readyAt - now; then compare it with TimeSpan.Zero. Exactly zero counts as ready.",
                Solution = """
                    DateTime used = new DateTime(2026, 7, 1, 12, 0, 0);
                    DateTime readyAt = used + TimeSpan.FromSeconds(10);
                    DateTime[] checks = [used.AddSeconds(3), used.AddSeconds(10), used.AddSeconds(15)];

                    foreach (DateTime now in checks)
                    {
                        Console.WriteLine($"{now:HH:mm:ss} Shield Wall: {Status(now, readyAt)}");
                    }

                    string Status(DateTime now, DateTime readyAt)
                    {
                        TimeSpan left = readyAt - now;
                        if (left > TimeSpan.Zero)
                        {
                            return $"ready in {left.TotalSeconds} s";
                        }
                        return "ready";
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.13.3.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Whichever came first",
                Prompt = "Write `TimeSpan Gap(DateTime a, DateTime b)`, which returns the time between two moments whichever comes first, using `Duration()`. The program should print `Gap: 00:45:00` twice.",
                StarterCode = """
                    DateTime raven = new DateTime(2026, 8, 3, 14, 15, 0);
                    DateTime rider = new DateTime(2026, 8, 3, 15, 0, 0);

                    Console.WriteLine($"Gap: {Gap(raven, rider)}");
                    Console.WriteLine($"Gap: {Gap(rider, raven)}");

                    // Write Gap here.
                    """,
                ExpectedOutput = "Gap: 00:45:00\nGap: 00:45:00",
                MustContain = ["TimeSpan Gap(DateTime a, DateTime b)", ".Duration()"],
                Hint = "b - a is negative when b is earlier. Duration() drops the sign. An expression body (lesson 1.9.8) fits it on one line.",
                Solution = """
                    DateTime raven = new DateTime(2026, 8, 3, 14, 15, 0);
                    DateTime rider = new DateTime(2026, 8, 3, 15, 0, 0);

                    Console.WriteLine($"Gap: {Gap(raven, rider)}");
                    Console.WriteLine($"Gap: {Gap(rider, raven)}");

                    TimeSpan Gap(DateTime a, DateTime b) => (b - a).Duration();
                    """,
            },
            new Exercise
            {
                Id = "1.13.3.e7",
                Tier = ExerciseTier.Stretch,
                Title = "A potion of haste",
                Prompt = """
                    A potion of haste makes every leg of a journey take three-quarters of the time. For each leg, print its normal time and its hasted time, worked out with `* 0.75`, then the total hasted time. The program should print:

                    ```
                    04:00:00 becomes 03:00:00
                    02:40:00 becomes 02:00:00
                    01:20:00 becomes 01:00:00
                    With haste: 06:00:00
                    ```
                    """,
                StarterCode = """
                    TimeSpan[] legs = [TimeSpan.FromHours(4), new TimeSpan(2, 40, 0), new TimeSpan(1, 20, 0)];

                    // Print each leg with and without haste, then the hasted total.
                    """,
                ExpectedOutput = "04:00:00 becomes 03:00:00\n02:40:00 becomes 02:00:00\n01:20:00 becomes 01:00:00\nWith haste: 06:00:00",
                MustContain = ["* 0.75", "TimeSpan.Zero"],
                MustNotContain = ["03:00", "06:00"],
                Hint = "Start a total at TimeSpan.Zero. For each leg, work out leg * 0.75, print both, and add the hasted time to the total with +=.",
                Solution = """
                    TimeSpan[] legs = [TimeSpan.FromHours(4), new TimeSpan(2, 40, 0), new TimeSpan(1, 20, 0)];

                    TimeSpan total = TimeSpan.Zero;
                    foreach (TimeSpan leg in legs)
                    {
                        TimeSpan hasted = leg * 0.75;
                        Console.WriteLine($"{leg} becomes {hasted}");
                        total += hasted;
                    }
                    Console.WriteLine($"With haste: {total}");
                    """,
            },
            new Exercise
            {
                Id = "1.13.3.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The fight log",
                Prompt = """
                    Emberfall's balance passes measure time to kill from fight logs. Each fight starts at `starts[i]` and ends at `ends[i]`. Print each fight's length, then the total, the longest and the average (the total divided by the number of fights), all with the format `mm':'ss`. The program should print:

                    ```
                    Fight 1: 01:20
                    Fight 2: 02:05
                    Fight 3: 00:50
                    Total: 04:15
                    Longest: 02:05
                    Average: 01:25
                    ```
                    """,
                StarterCode = """
                    DateTime[] starts =
                    [
                        new DateTime(2026, 4, 2, 10, 0, 0),
                        new DateTime(2026, 4, 2, 10, 5, 30),
                        new DateTime(2026, 4, 2, 10, 12, 0),
                    ];
                    DateTime[] ends =
                    [
                        new DateTime(2026, 4, 2, 10, 1, 20),
                        new DateTime(2026, 4, 2, 10, 7, 35),
                        new DateTime(2026, 4, 2, 10, 12, 50),
                    ];

                    // Print each fight's length, then the total, the longest and the average.
                    """,
                ExpectedOutput = "Fight 1: 01:20\nFight 2: 02:05\nFight 3: 00:50\nTotal: 04:15\nLongest: 02:05\nAverage: 01:25",
                MustContain = ["ends[i] - starts[i]", "mm':'ss"],
                MustNotContain = ["04:15", "02:05", "01:25"],
                Hint = "Keep a total and a longest, both starting at TimeSpan.Zero. In the loop, work out the fight's length, print it, add it to the total, and keep it if it's longer than the longest. A TimeSpan divided by a number is a TimeSpan, so total / starts.Length is the average.",
                Solution = """
                    DateTime[] starts =
                    [
                        new DateTime(2026, 4, 2, 10, 0, 0),
                        new DateTime(2026, 4, 2, 10, 5, 30),
                        new DateTime(2026, 4, 2, 10, 12, 0),
                    ];
                    DateTime[] ends =
                    [
                        new DateTime(2026, 4, 2, 10, 1, 20),
                        new DateTime(2026, 4, 2, 10, 7, 35),
                        new DateTime(2026, 4, 2, 10, 12, 50),
                    ];

                    TimeSpan total = TimeSpan.Zero;
                    TimeSpan longest = TimeSpan.Zero;
                    for (int i = 0; i < starts.Length; i++)
                    {
                        TimeSpan fight = ends[i] - starts[i];
                        Console.WriteLine($"Fight {i + 1}: {fight:mm':'ss}");
                        total += fight;
                        if (fight > longest)
                        {
                            longest = fight;
                        }
                    }

                    TimeSpan average = total / starts.Length;
                    Console.WriteLine($"Total: {total:mm':'ss}");
                    Console.WriteLine($"Longest: {longest:mm':'ss}");
                    Console.WriteLine($"Average: {average:mm':'ss}");
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.13.3.d1",
                Prompt = "Should print `The ferry leaves in 01:35`. It crashes with a **FormatException**.",
                BrokenCode = """
                    TimeSpan wait = TimeSpan.FromMinutes(95);
                    Console.WriteLine($"The ferry leaves in {wait:hh:mm}");
                    """,
                ExpectedOutput = "The ferry leaves in 01:35",
                Hint = "In a TimeSpan format, only d, h, m, s and f mean anything. Every other character, colons included, must be quoted.",
                Solution = """
                    TimeSpan wait = TimeSpan.FromMinutes(95);
                    Console.WriteLine($"The ferry leaves in {wait:hh':'mm}");
                    """,
            },
            new DebugDrill
            {
                Id = "1.13.3.d2",
                Prompt = "Should print `20 days until the fair`. The compiler says **CS0029**: Cannot implicitly convert type 'System.TimeSpan' to 'int'.",
                BrokenCode = """
                    DateTime today = new DateTime(2026, 12, 1);
                    DateTime fair = new DateTime(2026, 12, 21);

                    int daysLeft = fair - today;
                    Console.WriteLine($"{daysLeft} days until the fair");
                    """,
                ExpectedOutput = "20 days until the fair",
                Hint = "Subtracting two DateTimes gives a TimeSpan, not a number. Which of its properties is the number of days?",
                Solution = """
                    DateTime today = new DateTime(2026, 12, 1);
                    DateTime fair = new DateTime(2026, 12, 21);

                    int daysLeft = (fair - today).Days;
                    Console.WriteLine($"{daysLeft} days until the fair");
                    """,
            },
            new DebugDrill
            {
                Id = "1.13.3.d3",
                Prompt = "The march takes a day and six hours, so this should print `The march takes 30 hours`. It prints `The march takes 6 hours`, with no error.",
                BrokenCode = """
                    TimeSpan march = new TimeSpan(1, 6, 0, 0);
                    Console.WriteLine($"The march takes {march.Hours} hours");
                    """,
                ExpectedOutput = "The march takes 30 hours",
                Hint = "Hours is the hours part, after the whole days are taken out. Which property counts every hour?",
                Solution = """
                    TimeSpan march = new TimeSpan(1, 6, 0, 0);
                    Console.WriteLine($"The march takes {march.TotalHours} hours");
                    """,
            },
            new DebugDrill
            {
                Id = "1.13.3.d4",
                Prompt = "The journey takes three days, so this should print `Arrives Thu 7 May`. It prints `Arrives Mon 4 May`, with no error.",
                BrokenCode = """
                    TimeSpan journey = new TimeSpan(3, 0, 0);
                    DateTime leaves = new DateTime(2026, 5, 4, 8, 0, 0);
                    Console.WriteLine($"Arrives {leaves + journey:ddd d MMM}");
                    """,
                ExpectedOutput = "Arrives Thu 7 May",
                Hint = "With three numbers, the TimeSpan constructor takes hours, minutes and seconds. Say the unit in the method's name instead.",
                Solution = """
                    TimeSpan journey = TimeSpan.FromDays(3);
                    DateTime leaves = new DateTime(2026, 5, 4, 8, 0, 0);
                    Console.WriteLine($"Arrives {leaves + journey:ddd d MMM}");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "For a TimeSpan of 90 minutes, what are `Minutes` and `TotalMinutes`?",
                null,
                ["30 and 90", "90 and 90", "30 and 1.5", "1 and 90"],
                0,
                "Minutes is the minutes part after the whole hour. TotalMinutes is the whole length in minutes."),
            new QuizQuestion(
                "What does `arrives - departs` give, when both are DateTimes?",
                null,
                ["A TimeSpan: the time between them", "A DateTime", "An int number of days", "A compile error: DateTimes can't be subtracted"],
                0,
                "One moment minus another is a length of time. Read the part you need, such as .Days."),
            new QuizQuestion(
                "Why does `{span:hh:mm}` throw a FormatException?",
                null,
                ["A TimeSpan format needs the colon quoted, as in hh':'mm", "hh isn't allowed in a TimeSpan format", "TimeSpans can't be formatted", "An interpolated string can't hold two colons"],
                0,
                "Only d, h, m, s, f and F mean anything in a TimeSpan format. Everything else must be quoted or escaped."),
            new QuizQuestion(
                "What is `new TimeSpan(3, 0, 0)`?",
                null,
                ["Three hours", "Three days", "Three minutes", "Three seconds"],
                0,
                "Three numbers are hours, minutes and seconds. TimeSpan.FromDays(3) says what it means."),
            new QuizQuestion(
                "How do you get a negative TimeSpan's length without the minus sign?",
                null,
                ["span.Duration()", "Math.Abs(span)", "span.TotalHours", "-span.Ticks"],
                0,
                "Duration() returns the same length, always positive. Math.Abs has no version for TimeSpan, so it doesn't compile."),
        ],
        RecapCards =
        [
            new RecapCard("1.13.3.c1", "What's the difference between Minutes and TotalMinutes?", "Minutes is the minutes part, from 0 to 59. TotalMinutes is the whole length in minutes, as a double: 90 minutes has Minutes 30 and TotalMinutes 90."),
            new RecapCard("1.13.3.c2", "What do DateTime - DateTime and DateTime + TimeSpan give?", "The first gives a TimeSpan, the time between them. The second gives a new DateTime, that much later."),
            new RecapCard("1.13.3.c3", "How do you put a colon in a TimeSpan format?", "Quote it: {span:hh':'mm}. An unquoted colon throws a FormatException."),
            new RecapCard("1.13.3.c4", "What does new TimeSpan(1, 30, 0) mean?", "1 hour, 30 minutes and 0 seconds. With four numbers, the first is days, so TimeSpan.FromHours(1.5) is clearer."),
        ],
    };

    private static LessonContent DateTimeOffsets() => new()
    {
        LessonId = "1.13.4",
        Concept = """
            A DateTime records a clock reading, but not *whose* clock. "21:00 on 31 October" happens at different real moments in different places. A **DateTimeOffset** adds the missing piece: its **offset** from **UTC**, Coordinated Universal Time, the shared world clock that every other clock is measured against. `2026-10-31 21:00 +01:00` means "the clock read 21:00, and that clock runs one hour ahead of UTC". That pins down one exact moment, wherever you are.

            Picture two travellers writing in their journals at the very same instant, one in a town whose clocks say 21:00 and one in a town whose clocks say 15:00. The entries look six hours apart. But each traveller adds a note in the margin, "our clocks run 1 hour ahead of the capital's" and "ours run 5 hours behind", and now anyone can line the entries up. The margin note is the offset, and the capital's clock is UTC.

            **Making one.** The usual six numbers, then the offset as a TimeSpan (lesson 1.13.3):

            ```
            DateTimeOffset signal = new DateTimeOffset(2026, 10, 31, 21, 0, 0, TimeSpan.FromHours(1));
            ```

            `TimeSpan.Zero` is UTC itself. `DateTimeOffset.UtcNow` is now in UTC, and `DateTimeOffset.Now` is now with the phone's own offset; both change every run, so checked output never uses them.

            **Reading it:**

            - `Year`, `Day`, `Hour` and the other parts are the clock reading, in the value's own offset.
            - `Offset` is the TimeSpan from UTC.
            - `UtcDateTime` is the same moment as a UTC DateTime, and `DateTime` is the clock reading as a plain DateTime.

            **The same moment on another clock.** `ToUniversalTime()` gives the moment at offset +00:00, and `ToOffset(TimeSpan.FromHours(-5))` gives it on a clock five hours behind UTC. The moment never changes; only the reading does.

            **Comparing compares moments.** `==`, `<`, `>` and the rest look at the real instant, so 12:00 +02:00 and 10:00 +00:00 on the same day are equal. Subtracting two DateTimeOffsets gives the real time between them, whatever their offsets. To ask whether two values match in clock reading and offset as well, use `a.EqualsExact(b)`.

            **Printing.** The format `zzz` prints the offset: `{signal:yyyy-MM-dd HH:mm zzz}` gives `2026-10-31 21:00 +01:00`.

            **Unix time.** Many file formats store a moment as the number of seconds since midnight at the start of 1970, UTC. `DateTimeOffset.FromUnixTimeSeconds(seconds)` and `moment.ToUnixTimeSeconds()` convert both ways.

            **When to use it.** Use a DateTimeOffset whenever you record when something really happened: a save was made, an achievement was earned, a line was written to a log. A save that says "saved at 23:30" is useless once the phone has crossed into another time zone; "saved at 23:30 +01:00" can never be misread. DateOnly is still the right type for calendar things, such as the day of a festival.

            **An offset isn't a time zone.** An offset is one number for one moment. A **time zone** is a set of rules that decides the offset for each moment, such as +00:00 in winter and +01:00 in summer. That's lesson 1.13.5.

            **Common errors:**

            - **CS0029**: Cannot implicitly convert type 'System.DateTimeOffset' to 'System.DateTime'. Say which DateTime you mean: `moment.UtcDateTime` for UTC, or `moment.DateTime` for the clock reading.
            - An **ArgumentException** when the offset isn't a whole number of minutes, such as `new TimeSpan(0, 5, 30)`, which is 5 minutes and 30 seconds, not five and a half hours. An offset more than 14 hours either way throws its relative, **ArgumentOutOfRangeException**.
            - Reading `Hour` and expecting UTC. `Hour` is the clock reading in the value's own offset; `UtcDateTime.Hour` is the hour in UTC.
            - Comparing `.DateTime` values from different offsets. That compares clock readings, not moments. Compare the DateTimeOffsets themselves.
            """,
        UnderTheHood = """
            **Two pieces.** A DateTimeOffset stores the moment as a UTC DateTime, plus the offset as a whole number of minutes. Every part you read, such as `Hour`, is worked out by adding the offset to the UTC moment. That's why offsets must be whole minutes, and why the limit is 14 hours either way: real offsets on Earth run from 12 hours behind UTC to 14 hours ahead.

            **Comparing uses UTC.** `==`, `<`, subtraction and sorting all work on the stored UTC moment, so they're always right, whatever the offsets. `EqualsExact` compares the clock reading and the offset too. `Ticks` counts ticks for the clock reading, and `UtcTicks` for the moment in UTC.

            **The quiet conversion.** A DateTime converts to a DateTimeOffset without a cast, as in `DateTimeOffset moment = someDateTime;`. The offset it gets depends on the DateTime's Kind (lesson 1.13.1): a Utc DateTime gets +00:00, but a Local or Unspecified one gets the phone's offset at that moment. So `new DateTime(2026, 1, 1)` becomes a different moment on phones in different countries. Make DateTimeOffsets with an explicit offset instead. The opposite direction has no automatic conversion at all, which is the CS0029 above: turning a DateTimeOffset into a DateTime throws information away, so C# makes you choose which DateTime you want.

            **Unix time.** `DateTimeOffset.UnixEpoch` is midnight at the start of 1 January 1970, UTC, and Unix time counts seconds from there. `ToUnixTimeSeconds()` works out how many seconds the moment is after that, and `FromUnixTimeSeconds` adds them back on and gives an offset of +00:00. `ToUnixTimeMilliseconds` and `FromUnixTimeMilliseconds` do the same in thousandths of a second.

            **Why not just a UTC DateTime?** A DateTime with Kind Utc can record a moment too, and plenty of code does it that way. But the Kind isn't printed with the value, so it's easily lost, for example when a DateTime is written out as text and read back in. The offset is part of a DateTimeOffset's value and part of its text, so it can't quietly go missing.

            **A value, like an int.** DateTimeOffset is a struct (unit 2.9) that never changes: `AddHours`, `ToOffset` and the rest all return new values, just like DateTime's methods.
            """,
        Examples =
        [
            new WorkedExample(
                "One moment, four clocks",
                """
                DateTimeOffset signal = new DateTimeOffset(2026, 10, 31, 21, 0, 0, TimeSpan.FromHours(1));

                Console.WriteLine($"Lit at:       {signal:yyyy-MM-dd HH:mm zzz}");
                Console.WriteLine($"In UTC:       {signal.ToUniversalTime():yyyy-MM-dd HH:mm zzz}");
                Console.WriteLine($"5 h behind:   {signal.ToOffset(TimeSpan.FromHours(-5)):yyyy-MM-dd HH:mm zzz}");
                Console.WriteLine($"9 h ahead:    {signal.ToOffset(TimeSpan.FromHours(9)):yyyy-MM-dd HH:mm zzz}");
                """,
                """
                A signal fire is lit once, and four clocks read that same moment differently.

                - Its own clock: `2026-10-31 21:00 +01:00`.
                - One hour ahead of UTC means UTC is an hour behind it: `2026-10-31 20:00 +00:00`.
                - Five hours behind UTC: `2026-10-31 15:00 -05:00`.
                - Nine hours ahead of UTC, it's already the next morning: `2026-11-01 05:00 +09:00`.

                Every line is the same moment. Add `Console.WriteLine(signal == signal.ToOffset(TimeSpan.FromHours(9)));` and it prints `True`.
                """),
            new WorkedExample(
                "Equal moments, different readings",
                """
                DateTimeOffset a = new DateTimeOffset(2026, 3, 1, 12, 0, 0, TimeSpan.FromHours(2));
                DateTimeOffset b = new DateTimeOffset(2026, 3, 1, 10, 0, 0, TimeSpan.Zero);

                Console.WriteLine($"Same moment: {a == b}");
                Console.WriteLine($"Identical: {a.EqualsExact(b)}");
                Console.WriteLine($"a's clock says {a.Hour}:00, which is {a.UtcDateTime.Hour}:00 in UTC");
                """,
                """
                12:00 on a clock two hours ahead of UTC is 10:00 UTC.

                - `==` compares moments: `Same moment: True`.
                - `EqualsExact` also wants the same clock reading and offset: `Identical: False`.
                - `Hour` is the clock reading and `UtcDateTime.Hour` the hour in UTC: `a's clock says 12:00, which is 10:00 in UTC`.

                Change b's hour to 11 and both comparisons say `False`.
                """),
            new WorkedExample(
                "Which save is newer?",
                """
                DateTimeOffset savedAtHome = new DateTimeOffset(2026, 7, 10, 23, 30, 0, TimeSpan.FromHours(1));
                DateTimeOffset savedAbroad = new DateTimeOffset(2026, 7, 11, 0, 15, 0, TimeSpan.FromHours(3));

                Console.WriteLine($"Home:   {savedAtHome.UtcDateTime:yyyy-MM-dd HH:mm} UTC");
                Console.WriteLine($"Abroad: {savedAbroad.UtcDateTime:yyyy-MM-dd HH:mm} UTC");

                string newer = savedAbroad > savedAtHome ? "abroad" : "at home";
                Console.WriteLine($"The newer save was made {newer}, {(savedAtHome - savedAbroad).TotalMinutes} minutes later");
                """,
                """
                A player saves at home, then on holiday, where clocks run two hours further ahead. Or did it happen the other way round?

                - At home, 23:30 at +01:00 is `2026-07-10 22:30 UTC`.
                - Abroad, 00:15 the next day at +03:00 is `2026-07-10 21:15 UTC`, earlier than the save at home.
                - `>` compares moments, so it gets it right: `The newer save was made at home, 75 minutes later`.

                Compare `savedAbroad.DateTime > savedAtHome.DateTime` instead and the answer flips, because 00:15 on the 11th looks later than 23:30 on the 10th. That's the bug DateTimeOffset prevents.
                """),
            new WorkedExample(
                "Unix time",
                """
                long savedAt = 1_800_000_000;
                DateTimeOffset saved = DateTimeOffset.FromUnixTimeSeconds(savedAt);
                Console.WriteLine($"Saved: {saved:yyyy-MM-dd HH:mm zzz}");

                DateTimeOffset festival = new DateTimeOffset(2026, 12, 21, 18, 0, 0, TimeSpan.Zero);
                Console.WriteLine($"The festival in Unix time: {festival.ToUnixTimeSeconds()}");
                Console.WriteLine($"Unix time starts: {DateTimeOffset.UnixEpoch:yyyy-MM-dd HH:mm zzz}");
                """,
                """
                Unix time is a plain count of seconds, which makes it easy to store in a file.

                - 1,800,000,000 seconds after the start of 1970 is `2027-01-15 08:00 +00:00`.
                - The festival is `1797876000` seconds after it.
                - `UnixEpoch` is where the counting starts: `1970-01-01 00:00 +00:00`.

                Try `DateTimeOffset.FromUnixTimeSeconds(0)`: it's the epoch itself.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                DateTimeOffset a = new DateTimeOffset(2026, 3, 1, 12, 0, 0, TimeSpan.FromHours(2));
                DateTimeOffset b = new DateTimeOffset(2026, 3, 1, 10, 0, 0, TimeSpan.Zero);
                Console.WriteLine(a == b);
                """,
                "What does this print?",
                ["True", "False", "12:00", "Nothing: values with different offsets can't be compared"],
                0,
                "== compares moments. 12:00 at +02:00 is 10:00 UTC, the same moment as b."),
            new PredictQuestion(
                """
                DateTimeOffset late = new DateTimeOffset(2026, 1, 1, 23, 0, 0, TimeSpan.FromHours(-2));
                Console.WriteLine(late.UtcDateTime.Day);
                """,
                "What does this print?",
                ["2", "1", "31", "23"],
                0,
                "The clock runs 2 hours behind UTC, so UTC is 2 hours ahead of it: 01:00 on 2 January."),
            new PredictQuestion(
                """
                DateTimeOffset dawn = new DateTimeOffset(2026, 6, 1, 6, 0, 0, TimeSpan.FromHours(3));
                Console.WriteLine($"{dawn.ToUniversalTime():HH:mm}");
                """,
                "What does this print?",
                ["03:00", "09:00", "06:00", "06:00 +03:00"],
                0,
                "A clock 3 hours ahead of UTC reads 06:00 when UTC reads 03:00."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.13.4.e1",
                Tier = ExerciseTier.Core,
                Title = "The ferry's timetable",
                Prompt = "The ferry leaves Saltmere at 07:15 on 14 August 2026, where clocks run 2 hours ahead of UTC. Make a DateTimeOffset with that offset and print it with the format `yyyy-MM-dd HH:mm zzz`, so the program prints `Ferry leaves: 2026-08-14 07:15 +02:00`.",
                StarterCode = """
                    // Make the sailing time with its offset, then print it.
                    """,
                ExpectedOutput = "Ferry leaves: 2026-08-14 07:15 +02:00",
                MustContain = ["new DateTimeOffset(", "zzz"],
                MustNotContain = ["+02:00", "07:15"],
                Hint = "new DateTimeOffset(year, month, day, hour, minute, second, offset), with TimeSpan.FromHours(2) as the offset.",
                Solution = """
                    DateTimeOffset ferry = new DateTimeOffset(2026, 8, 14, 7, 15, 0, TimeSpan.FromHours(2));
                    Console.WriteLine($"Ferry leaves: {ferry:yyyy-MM-dd HH:mm zzz}");
                    """,
            },
            new Exercise
            {
                Id = "1.13.4.e2",
                Tier = ExerciseTier.Core,
                Title = "The bell in world time",
                Prompt = "The temple bell rings at 00:30 on 24 December, on a clock 5 hours ahead of UTC. Print the same moment in UTC with `ToUniversalTime()` and the format `yyyy-MM-dd HH:mm zzz`, so the program prints `UTC: 2026-12-23 19:30 +00:00`.",
                StarterCode = """
                    DateTimeOffset bell = new DateTimeOffset(2026, 12, 24, 0, 30, 0, TimeSpan.FromHours(5));

                    // Print the same moment in UTC.
                    """,
                ExpectedOutput = "UTC: 2026-12-23 19:30 +00:00",
                MustContain = ["ToUniversalTime()"],
                MustNotContain = ["19:30", "12-23"],
                Hint = "bell.ToUniversalTime() is the same moment at offset +00:00. Format it in a hole.",
                Solution = """
                    DateTimeOffset bell = new DateTimeOffset(2026, 12, 24, 0, 30, 0, TimeSpan.FromHours(5));

                    Console.WriteLine($"UTC: {bell.ToUniversalTime():yyyy-MM-dd HH:mm zzz}");
                    """,
            },
            new Exercise
            {
                Id = "1.13.4.e3",
                Tier = ExerciseTier.Core,
                Title = "Two letters, one moment",
                Prompt = "Two letters were stamped in towns with different clocks. Print whether they were stamped at the same moment, with `==` on the DateTimeOffsets, and whether their clock readings match, by comparing their `.DateTime`s. The program should print `Same moment: True` and `Same clock reading: False`.",
                StarterCode = """
                    DateTimeOffset letterA = new DateTimeOffset(2026, 5, 9, 18, 0, 0, TimeSpan.FromHours(1));
                    DateTimeOffset letterB = new DateTimeOffset(2026, 5, 9, 14, 0, 0, TimeSpan.FromHours(-3));

                    // Compare the moments, then the clock readings.
                    """,
                ExpectedOutput = "Same moment: True\nSame clock reading: False",
                MustContain = ["letterA == letterB", "letterA.DateTime == letterB.DateTime"],
                MustNotContain = ["True", "False"],
                Hint = "Put each comparison in a hole: {letterA == letterB} prints True or False.",
                Solution = """
                    DateTimeOffset letterA = new DateTimeOffset(2026, 5, 9, 18, 0, 0, TimeSpan.FromHours(1));
                    DateTimeOffset letterB = new DateTimeOffset(2026, 5, 9, 14, 0, 0, TimeSpan.FromHours(-3));

                    Console.WriteLine($"Same moment: {letterA == letterB}");
                    Console.WriteLine($"Same clock reading: {letterA.DateTime == letterB.DateTime}");
                    """,
            },
            new Exercise
            {
                Id = "1.13.4.e4",
                Tier = ExerciseTier.Core,
                Title = "The comet on another clock",
                Prompt = "The comet passes at 18:00 UTC on 12 August 2026. Print the moment on a clock 4 hours behind UTC, using `ToOffset`, with the format `ddd d MMM HH:mm zzz`, so the program prints `Comet: Wed 12 Aug 14:00 -04:00`.",
                StarterCode = """
                    DateTimeOffset comet = new DateTimeOffset(2026, 8, 12, 18, 0, 0, TimeSpan.Zero);

                    // Print the same moment on a clock 4 hours behind UTC.
                    """,
                ExpectedOutput = "Comet: Wed 12 Aug 14:00 -04:00",
                MustContain = ["ToOffset("],
                MustNotContain = ["14:00", "Wed", "-04:00"],
                Hint = "Four hours behind UTC is TimeSpan.FromHours(-4).",
                Solution = """
                    DateTimeOffset comet = new DateTimeOffset(2026, 8, 12, 18, 0, 0, TimeSpan.Zero);

                    DateTimeOffset local = comet.ToOffset(TimeSpan.FromHours(-4));
                    Console.WriteLine($"Comet: {local:ddd d MMM HH:mm zzz}");
                    """,
            },
            new Exercise
            {
                Id = "1.13.4.e5",
                Tier = ExerciseTier.Stretch,
                Title = "The newest save",
                Prompt = "The player saved in three places, each with its own clock. Find the newest save by comparing the DateTimeOffsets with `>`, and print its name and its moment in UTC with the format `yyyy-MM-dd HH:mm zzz`, so the program prints `Newest save: Greyhollow Camp at 2026-07-10 23:00 +00:00`. (Going by the clock readings alone, Saltmere Docks would look newest.)",
                StarterCode = """
                    string[] names = ["Ember Inn", "Saltmere Docks", "Greyhollow Camp"];
                    DateTimeOffset[] saved =
                    [
                        new DateTimeOffset(2026, 7, 10, 23, 30, 0, TimeSpan.FromHours(1)),
                        new DateTimeOffset(2026, 7, 11, 0, 15, 0, TimeSpan.FromHours(3)),
                        new DateTimeOffset(2026, 7, 10, 19, 0, 0, TimeSpan.FromHours(-4)),
                    ];

                    // Find the newest save, and print its name and its moment in UTC.
                    """,
                ExpectedOutput = "Newest save: Greyhollow Camp at 2026-07-10 23:00 +00:00",
                MustContain = ["ToUniversalTime()", " > "],
                MustNotContain = ["23:00", ".DateTime", "names[2]"],
                Hint = "Keep the index of the newest so far, starting at 0. Loop from 1, and when saved[i] > saved[newest], remember i.",
                Solution = """
                    string[] names = ["Ember Inn", "Saltmere Docks", "Greyhollow Camp"];
                    DateTimeOffset[] saved =
                    [
                        new DateTimeOffset(2026, 7, 10, 23, 30, 0, TimeSpan.FromHours(1)),
                        new DateTimeOffset(2026, 7, 11, 0, 15, 0, TimeSpan.FromHours(3)),
                        new DateTimeOffset(2026, 7, 10, 19, 0, 0, TimeSpan.FromHours(-4)),
                    ];

                    int newest = 0;
                    for (int i = 1; i < saved.Length; i++)
                    {
                        if (saved[i] > saved[newest])
                        {
                            newest = i;
                        }
                    }

                    Console.WriteLine($"Newest save: {names[newest]} at {saved[newest].ToUniversalTime():yyyy-MM-dd HH:mm zzz}");
                    """,
            },
            new Exercise
            {
                Id = "1.13.4.e6",
                Tier = ExerciseTier.Stretch,
                Title = "An old save's timestamp",
                Prompt = "An old save file stores its time as Unix seconds after `savedAt=`. Split the line at `=`, read the number with `long.Parse`, turn it into a moment with `DateTimeOffset.FromUnixTimeSeconds`, and print it, so the program prints `Saved at 2026-12-21 18:00 +00:00`.",
                StarterCode = """
                    string line = "savedAt=1797876000";

                    // Read the number and print the moment it stands for.
                    """,
                ExpectedOutput = "Saved at 2026-12-21 18:00 +00:00",
                MustContain = ["long.Parse(", "DateTimeOffset.FromUnixTimeSeconds("],
                MustNotContain = ["18:00", "12-21"],
                Hint = "line.Split('=')[1] is the number's text (lesson 1.12.4). Format the moment with yyyy-MM-dd HH:mm zzz.",
                Solution = """
                    string line = "savedAt=1797876000";

                    long seconds = long.Parse(line.Split('=')[1]);
                    DateTimeOffset saved = DateTimeOffset.FromUnixTimeSeconds(seconds);
                    Console.WriteLine($"Saved at {saved:yyyy-MM-dd HH:mm zzz}");
                    """,
            },
            new Exercise
            {
                Id = "1.13.4.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Away from the game",
                Prompt = "The player last played on a phone set 5 hours behind UTC, then flew somewhere 1 hour ahead of UTC and opened the game again. Subtract the DateTimeOffsets to get the real time away, so the program prints `You were away for 10 h 30 min.` (Subtracting the clock readings would wrongly give 16 hours and 30 minutes.)",
                StarterCode = """
                    DateTimeOffset lastPlayed = new DateTimeOffset(2026, 11, 20, 22, 45, 0, TimeSpan.FromHours(-5));
                    DateTimeOffset now = new DateTimeOffset(2026, 11, 21, 15, 15, 0, TimeSpan.FromHours(1));

                    // Work out the real time away, and print its hours and minutes.
                    """,
                ExpectedOutput = "You were away for 10 h 30 min.",
                MustContain = ["now - lastPlayed"],
                MustNotContain = ["10 h", "30 min", ".DateTime"],
                Hint = "TimeSpan away = now - lastPlayed; then away.Hours and away.Minutes are the parts.",
                Solution = """
                    DateTimeOffset lastPlayed = new DateTimeOffset(2026, 11, 20, 22, 45, 0, TimeSpan.FromHours(-5));
                    DateTimeOffset now = new DateTimeOffset(2026, 11, 21, 15, 15, 0, TimeSpan.FromHours(1));

                    TimeSpan away = now - lastPlayed;
                    Console.WriteLine($"You were away for {away.Hours} h {away.Minutes} min.");
                    """,
            },
            new Exercise
            {
                Id = "1.13.4.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The courier's relay",
                Prompt = """
                    Long ago, every town set its clocks by its own noon, and Emberfall's towns still do. A courier leaves Ashford at `departure`. Each leg takes the hours in `legHours`, and after each stop except the last the courier rests for 1 hour. Print each arrival on that town's own clock (its offset is in `offsets`), then the whole time on the road. The program should print:

                    ```
                    Leaves Ashford: Sat 28 Nov 06:30 +00:00
                    Millbrook: Sat 28 Nov 13:00 +01:00
                    Greyhollow: Sun 29 Nov 12:00 +03:00
                    Emberfall: Mon 30 Nov 16:45 +05:30
                    On the road: 2.04:45:00
                    ```
                    """,
                StarterCode = """
                    DateTimeOffset departure = new DateTimeOffset(2026, 11, 28, 6, 30, 0, TimeSpan.Zero);
                    string[] stops = ["Millbrook", "Greyhollow", "Emberfall"];
                    double[] legHours = [5.5, 20, 25.25];
                    TimeSpan[] offsets = [TimeSpan.FromHours(1), TimeSpan.FromHours(3), new TimeSpan(5, 30, 0)];

                    // Print the departure, each arrival on that town's clock, and the time on the road.
                    """,
                ExpectedOutput = "Leaves Ashford: Sat 28 Nov 06:30 +00:00\nMillbrook: Sat 28 Nov 13:00 +01:00\nGreyhollow: Sun 29 Nov 12:00 +03:00\nEmberfall: Mon 30 Nov 16:45 +05:30\nOn the road: 2.04:45:00",
                MustContain = ["ToOffset(offsets[i])", "AddHours(legHours[i])", "- departure"],
                MustNotContain = ["13:00", "16:45", "Sun", "Mon"],
                Hint = "Move one DateTimeOffset along, starting at departure: add the leg's hours, then ToOffset the town's offset, and print it. Rest with AddHours(1) when i < stops.Length - 1. The offset never changes the moment, so the time on the road is the last arrival minus departure.",
                Solution = """
                    DateTimeOffset departure = new DateTimeOffset(2026, 11, 28, 6, 30, 0, TimeSpan.Zero);
                    string[] stops = ["Millbrook", "Greyhollow", "Emberfall"];
                    double[] legHours = [5.5, 20, 25.25];
                    TimeSpan[] offsets = [TimeSpan.FromHours(1), TimeSpan.FromHours(3), new TimeSpan(5, 30, 0)];

                    DateTimeOffset time = departure;
                    Console.WriteLine($"Leaves Ashford: {time:ddd d MMM HH:mm zzz}");
                    for (int i = 0; i < stops.Length; i++)
                    {
                        time = time.AddHours(legHours[i]).ToOffset(offsets[i]);
                        Console.WriteLine($"{stops[i]}: {time:ddd d MMM HH:mm zzz}");
                        if (i < stops.Length - 1)
                        {
                            time = time.AddHours(1);
                        }
                    }

                    Console.WriteLine($"On the road: {time - departure}");
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.13.4.d1",
                Prompt = "Should print `Saved at 22:30 UTC`. The compiler says **CS0029**: Cannot implicitly convert type 'System.DateTimeOffset' to 'System.DateTime'.",
                BrokenCode = """
                    DateTimeOffset saved = new DateTimeOffset(2026, 7, 10, 23, 30, 0, TimeSpan.FromHours(1));
                    DateTime savedUtc = saved;
                    Console.WriteLine($"Saved at {savedUtc:HH:mm} UTC");
                    """,
                ExpectedOutput = "Saved at 22:30 UTC",
                Hint = "A DateTimeOffset holds two DateTimes you could mean: the clock reading and the moment in UTC. Ask for the UTC one by name.",
                Solution = """
                    DateTimeOffset saved = new DateTimeOffset(2026, 7, 10, 23, 30, 0, TimeSpan.FromHours(1));
                    DateTime savedUtc = saved.UtcDateTime;
                    Console.WriteLine($"Saved at {savedUtc:HH:mm} UTC");
                    """,
            },
            new DebugDrill
            {
                Id = "1.13.4.d2",
                Prompt = "Should print `Dawn in UTC is at hour 3`. It prints `Dawn in UTC is at hour 6`, with no error.",
                BrokenCode = """
                    DateTimeOffset dawn = new DateTimeOffset(2026, 6, 1, 6, 0, 0, TimeSpan.FromHours(3));
                    Console.WriteLine($"Dawn in UTC is at hour {dawn.Hour}");
                    """,
                ExpectedOutput = "Dawn in UTC is at hour 3",
                Hint = "Hour is the clock reading in the value's own offset. Which property is the moment in UTC?",
                Solution = """
                    DateTimeOffset dawn = new DateTimeOffset(2026, 6, 1, 6, 0, 0, TimeSpan.FromHours(3));
                    Console.WriteLine($"Dawn in UTC is at hour {dawn.UtcDateTime.Hour}");
                    """,
            },
            new DebugDrill
            {
                Id = "1.13.4.d3",
                Prompt = "The save at home was made later, so this should print `The newer save is the one from home`. It prints `abroad`, with no error.",
                BrokenCode = """
                    DateTimeOffset home = new DateTimeOffset(2026, 7, 10, 23, 30, 0, TimeSpan.FromHours(1));
                    DateTimeOffset abroad = new DateTimeOffset(2026, 7, 11, 0, 15, 0, TimeSpan.FromHours(3));

                    string newer = abroad.DateTime > home.DateTime ? "abroad" : "home";
                    Console.WriteLine($"The newer save is the one from {newer}");
                    """,
                ExpectedOutput = "The newer save is the one from home",
                Hint = ".DateTime is only the clock reading, so this compares two clocks that run at different offsets. Compare the moments.",
                Solution = """
                    DateTimeOffset home = new DateTimeOffset(2026, 7, 10, 23, 30, 0, TimeSpan.FromHours(1));
                    DateTimeOffset abroad = new DateTimeOffset(2026, 7, 11, 0, 15, 0, TimeSpan.FromHours(3));

                    string newer = abroad > home ? "abroad" : "home";
                    Console.WriteLine($"The newer save is the one from {newer}");
                    """,
            },
            new DebugDrill
            {
                Id = "1.13.4.d4",
                Prompt = "Emberfall's clocks run five and a half hours ahead of UTC, so this should print `Emberfall: 16:45 +05:30`. It crashes with an **ArgumentException**: the offset must be a whole number of minutes.",
                BrokenCode = """
                    DateTimeOffset arrival = new DateTimeOffset(2026, 11, 30, 11, 15, 0, TimeSpan.Zero);
                    TimeSpan emberfallOffset = new TimeSpan(0, 5, 30);
                    Console.WriteLine($"Emberfall: {arrival.ToOffset(emberfallOffset):HH:mm zzz}");
                    """,
                ExpectedOutput = "Emberfall: 16:45 +05:30",
                Hint = "With three numbers, the TimeSpan constructor takes hours, minutes and seconds. What is new TimeSpan(0, 5, 30)?",
                Solution = """
                    DateTimeOffset arrival = new DateTimeOffset(2026, 11, 30, 11, 15, 0, TimeSpan.Zero);
                    TimeSpan emberfallOffset = new TimeSpan(5, 30, 0);
                    Console.WriteLine($"Emberfall: {arrival.ToOffset(emberfallOffset):HH:mm zzz}");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does `2026-10-31 21:00 +01:00` mean?",
                null,
                ["The clock read 21:00, on a clock 1 hour ahead of UTC, so it's 20:00 UTC", "It's 22:00 UTC", "It's 1 hour until 21:00", "Daylight saving time is on"],
                0,
                "The offset says how far the clock is from UTC. A clock 1 hour ahead reads 21:00 when UTC reads 20:00."),
            new QuizQuestion(
                "Are `12:00 +02:00` and `10:00 +00:00`, on the same day, equal with `==`?",
                null,
                ["Yes: == compares moments, and they're the same moment", "No: the clock readings differ", "No: the offsets differ", "It doesn't compile"],
                0,
                "== looks at the real instant. EqualsExact is the one that also compares the reading and the offset."),
            new QuizQuestion(
                "Which gives a DateTimeOffset's moment as a UTC DateTime?",
                null,
                ["moment.UtcDateTime", "moment.DateTime", "moment.Offset", "moment.Hour"],
                0,
                "DateTime is the clock reading, Offset is a TimeSpan, and Hour is part of the clock reading."),
            new QuizQuestion(
                "Why store the time of a save as a DateTimeOffset rather than a DateTime?",
                null,
                ["It pins down the exact moment, even if the phone later changes time zone", "It takes less memory", "A DateTime can't hold seconds", "A DateTimeOffset never needs formatting"],
                0,
                "A clock reading alone can be misread. With its offset, it's one exact moment everywhere."),
            new QuizQuestion(
                "What is `DateTimeOffset.FromUnixTimeSeconds(0)`?",
                null,
                ["Midnight at the start of 1 January 1970, UTC", "Midnight at the start of 1 January in the year 1", "The moment the program started", "It throws"],
                0,
                "Unix time counts seconds from the start of 1970, UTC, so 0 is that moment: DateTimeOffset.UnixEpoch."),
        ],
        RecapCards =
        [
            new RecapCard("1.13.4.c1", "What does a DateTimeOffset hold that a DateTime doesn't?", "Its offset from UTC, so it pins down one exact moment: 2026-10-31 21:00 +01:00 is 20:00 UTC."),
            new RecapCard("1.13.4.c2", "What does == compare on two DateTimeOffsets?", "Their moments: 12:00 +02:00 equals 10:00 +00:00. EqualsExact also compares the clock reading and the offset."),
            new RecapCard("1.13.4.c3", "How do you see a moment on another clock?", "ToUniversalTime() for UTC, or ToOffset(offset) for any other. The moment stays the same; only the reading changes."),
            new RecapCard("1.13.4.c4", "What does the format zzz print?", "The offset from UTC, such as +01:00 or -05:00."),
        ],
    };

    private static LessonContent TimeZones() => new()
    {
        LessonId = "1.13.5",
        Concept = """
            A **time zone** is a region's rules for its clocks: how far they run from UTC, and when, if ever, they change for **daylight saving time**, the summer months when clocks go forward an hour, coming back in autumn. London's clocks read UTC in winter, +00:00, and run an hour ahead in summer, +01:00. Tokyo's run 9 hours ahead all year. An offset (lesson 1.13.4) is one reading of those rules; the zone is the whole rule book.

            Think of a harbour's tide table. "High water at 06:12" is true for one day only, like an offset. The tide table is the whole year's rules, and it can answer for any day you ask, like a zone.

            Even an offline game meets time zones. Saves are stamped in UTC but shown to the player on their own clock, and a festival that should start at 18:00 for the player has to mean 18:00 wherever the phone happens to be.

            **Finding a zone.** A zone is a **TimeZoneInfo**:

            - `TimeZoneInfo.FindSystemTimeZoneById("Europe/London")` finds a zone by its **IANA id**, the standard names shaped like Area/City: `America/New_York`, `Asia/Tokyo`, `Australia/Sydney`. An id that doesn't exist throws.
            - `TimeZoneInfo.TryFindSystemTimeZoneById(id, out TimeZoneInfo? zone)` returns false instead of throwing, with the `out` parameter of lesson 1.9.11.
            - `TimeZoneInfo.Utc` is UTC, and `TimeZoneInfo.Local` is the phone's own zone. Local is different on every phone, so checked output never depends on it.

            **Converting:**

            - `TimeZoneInfo.ConvertTime(moment, zone)` takes a DateTimeOffset and gives the same moment on that zone's clock, with the right offset for that date. This is the one to reach for.
            - `TimeZoneInfo.ConvertTimeToUtc(reading, zone)` goes the other way. It takes a DateTime read off that zone's clock, such as 18:00 on 21 December in Sydney, and gives the moment as a UTC DateTime.
            - `TimeZoneInfo.ConvertTimeFromUtc(utcDateTime, zone)` turns a UTC DateTime into the zone's clock reading.

            **Asking the zone:**

            - `zone.GetUtcOffset(date)` is the offset on that date, and `zone.BaseUtcOffset` is the offset outside summer time.
            - `zone.IsDaylightSavingTime(date)` says whether summer time is on.
            - When clocks go forward, an hour is skipped: in London, 01:30 on 29 March 2026 never happens. `zone.IsInvalidTime(date)` is true for those times.
            - When clocks go back, an hour happens twice: in London, 01:30 on 25 October 2026 comes once at +01:00 and again an hour later at +00:00. `zone.IsAmbiguousTime(date)` is true for those.

            **The golden rule.** Store moments in UTC, or as DateTimeOffsets, and do your calculations with them. Convert to a zone only to show a time to a person, or to read a time a person gave you. UTC never skips or repeats an hour.

            **Common errors:**

            - A **TimeZoneNotFoundException** from a misspelt id, such as `"Europe/Londen"`. Ids must be exact.
            - An **ArgumentException** from `ConvertTimeToUtc` when the clock reading falls in the skipped hour: that time never happened. Check it with `IsInvalidTime` first.
            - A fixed offset where a zone belongs. London is +01:00 in summer and +00:00 in winter, so `ToOffset(TimeSpan.FromHours(1))` is right for half the year. Let the zone decide.
            - Output that depends on the phone: `TimeZoneInfo.Local`, `DateTime.Now` and `DateTimeOffset.Now`.
            """,
        UnderTheHood = """
            **The tz database.** Every region's clock rules, and their history, are kept in a public list called the **IANA time zone database** (also called tz or zoneinfo). Volunteers maintain it, and it's updated several times a year as governments change their laws. Android and Linux carry a copy; on Linux, it's the files under `/usr/share/zoneinfo`. Windows keeps its own list, with ids such as `GMT Standard Time`. Since .NET 6, `FindSystemTimeZoneById` accepts IANA ids on Windows too, wherever the ICU library is available, and `TimeZoneInfo.TryConvertIanaIdToWindowsId` translates between the two, so IANA ids are the portable choice.

            **Adjustment rules.** A TimeZoneInfo holds a base offset and a list of **adjustment rules**, each covering a range of dates and saying when the clocks change and by how much. `zone.GetAdjustmentRules()` returns them. Converting a moment *to* a zone is always simple: find the rule in force at that moment and add the offset. Converting a clock reading *from* a zone is harder, because a reading in the skipped hour matches no moment at all, and a reading in the repeated hour matches two. .NET throws for the first, and for the second assumes the reading is in standard time, the later of the two.

            **Rules change.** The offset for a date years ahead is a prediction made with today's rules. If a country stops changing its clocks, the database is updated, and a moment stored in UTC is simply shown on the new clock. A stored clock reading, with no moment behind it, can't be corrected like that. That's one more reason for the golden rule.

            **Local.** `TimeZoneInfo.Local` comes from the device's settings and is read once, then cached; `TimeZoneInfo.ClearCachedData()` makes .NET read it again, for example after the player changes zone.

            **Zones of your own.** `TimeZoneInfo.CreateCustomTimeZone(id, offset, displayName, standardName)` makes a zone with a fixed offset and no summer time. It can stand in for a real zone in tests, or give an invented world a clock of its own.

            **Names.** A zone's `DisplayName` and `StandardName` depend on the platform and the phone's language, so show them to people but never compare them in code. `Id` is the stable name.
            """,
        Examples =
        [
            new WorkedExample(
                "One moment, three cities",
                """
                DateTimeOffset festival = new DateTimeOffset(2026, 12, 21, 18, 0, 0, TimeSpan.Zero);
                string[] ids = ["Europe/London", "America/New_York", "Asia/Tokyo"];

                foreach (string id in ids)
                {
                    TimeZoneInfo zone = TimeZoneInfo.FindSystemTimeZoneById(id);
                    DateTimeOffset local = TimeZoneInfo.ConvertTime(festival, zone);
                    Console.WriteLine($"{id}: {local:ddd d MMM HH:mm zzz}");
                }
                """,
                """
                The Midwinter Fair opens at 18:00 UTC, and each player sees it on their own clock.

                - In December, London's clocks are on UTC: `Europe/London: Mon 21 Dec 18:00 +00:00`.
                - New York is 5 hours behind in winter: `America/New_York: Mon 21 Dec 13:00 -05:00`.
                - Tokyo is 9 hours ahead, so it's already the next morning: `Asia/Tokyo: Tue 22 Dec 03:00 +09:00`.

                Move the festival to 21 June. London and New York switch to their summer offsets, +01:00 and -04:00, and Tokyo stays at +09:00.
                """),
            new WorkedExample(
                "Summer and winter",
                """
                TimeZoneInfo london = TimeZoneInfo.FindSystemTimeZoneById("Europe/London");
                DateTime winter = new DateTime(2026, 1, 15, 12, 0, 0);
                DateTime summer = new DateTime(2026, 7, 15, 12, 0, 0);

                Console.WriteLine($"Base offset: {london.BaseUtcOffset}");
                Console.WriteLine($"January: {london.GetUtcOffset(winter)}, summer time: {london.IsDaylightSavingTime(winter)}");
                Console.WriteLine($"July: {london.GetUtcOffset(summer)}, summer time: {london.IsDaylightSavingTime(summer)}");
                """,
                """
                One zone, two offsets.

                - Outside summer time, London is on UTC: `Base offset: 00:00:00`.
                - `January: 00:00:00, summer time: False`.
                - `July: 01:00:00, summer time: True`.

                A DateTime made with `new` has Kind Unspecified (lesson 1.13.1), so the zone's methods read it as a time on that zone's own clock. Try `Australia/Sydney`: its summer is in January, so the answers swap round.
                """),
            new WorkedExample(
                "The skipped hour and the repeated hour",
                """
                TimeZoneInfo london = TimeZoneInfo.FindSystemTimeZoneById("Europe/London");
                DateTime spring = new DateTime(2026, 3, 29, 1, 30, 0);
                DateTime autumn = new DateTime(2026, 10, 25, 1, 30, 0);
                DateTime noon = new DateTime(2026, 10, 25, 12, 0, 0);

                Console.WriteLine($"{spring:d MMM HH:mm} never happens: {london.IsInvalidTime(spring)}");
                Console.WriteLine($"{autumn:d MMM HH:mm} happens twice: {london.IsAmbiguousTime(autumn)}");
                Console.WriteLine($"{noon:d MMM HH:mm} happens twice: {london.IsAmbiguousTime(noon)}");
                """,
                """
                The two nights a year when local clocks misbehave.

                - On 29 March 2026, London's clocks jump from 01:00 straight to 02:00: `29 Mar 01:30 never happens: True`.
                - On 25 October 2026, they fall back from 02:00 to 01:00, so the hour from 01:00 comes round twice: `25 Oct 01:30 happens twice: True`.
                - The rest of that day is ordinary: `25 Oct 12:00 happens twice: False`.

                A UTC clock has neither problem. Every UTC reading happens exactly once.
                """),
            new WorkedExample(
                "Stored in UTC, shown on the player's clock",
                """
                DateTimeOffset[] saves =
                [
                    new DateTimeOffset(2026, 3, 7, 23, 0, 0, TimeSpan.Zero),
                    new DateTimeOffset(2026, 3, 8, 23, 0, 0, TimeSpan.Zero),
                ];
                TimeZoneInfo player = TimeZoneInfo.FindSystemTimeZoneById("America/New_York");

                foreach (DateTimeOffset save in saves)
                {
                    DateTimeOffset shown = TimeZoneInfo.ConvertTime(save, player);
                    Console.WriteLine($"Saved {shown:ddd d MMM HH:mm zzz}");
                }
                """,
                """
                Both saves were made at 23:00 UTC, a day apart. In between, New York's clocks went forward.

                - `Saved Sat 7 Mar 18:00 -05:00`.
                - `Saved Sun 8 Mar 19:00 -04:00`.

                The saves store the truth, and the zone works out what the player's clock said. Neither the game nor the player ever had to know when summer time started.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                TimeZoneInfo london = TimeZoneInfo.FindSystemTimeZoneById("Europe/London");
                Console.WriteLine(london.GetUtcOffset(new DateTime(2026, 7, 1, 12, 0, 0)));
                """,
                "What does this print?",
                ["01:00:00", "00:00:00", "-01:00:00", "It depends on the phone's own time zone"],
                0,
                "In July, London is on summer time, an hour ahead of UTC. The phone's zone doesn't matter: the question is about London."),
            new PredictQuestion(
                """
                DateTimeOffset noon = new DateTimeOffset(2026, 4, 1, 12, 0, 0, TimeSpan.Zero);
                TimeZoneInfo tokyo = TimeZoneInfo.FindSystemTimeZoneById("Asia/Tokyo");
                Console.WriteLine($"{TimeZoneInfo.ConvertTime(noon, tokyo):HH:mm}");
                """,
                "What does this print?",
                ["21:00", "03:00", "12:00", "09:00"],
                0,
                "Tokyo runs 9 hours ahead of UTC all year, so noon UTC is 21:00 there."),
            new PredictQuestion(
                """
                TimeZoneInfo sydney = TimeZoneInfo.FindSystemTimeZoneById("Australia/Sydney");
                Console.WriteLine(sydney.IsDaylightSavingTime(new DateTime(2026, 1, 15, 12, 0, 0)));
                """,
                "What does this print?",
                ["True", "False", "Nothing: Australia has no summer time", "It depends on the phone"],
                0,
                "January is summer in the southern hemisphere, and Sydney's clocks are an hour forward."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.13.5.e1",
                Tier = ExerciseTier.Core,
                Title = "The fair, seen from Tokyo",
                Prompt = "Find the `Asia/Tokyo` zone and convert `festival` to it with `TimeZoneInfo.ConvertTime`, so the program prints `In Tokyo: Tue 22 Dec 03:00 +09:00`.",
                StarterCode = """
                    DateTimeOffset festival = new DateTimeOffset(2026, 12, 21, 18, 0, 0, TimeSpan.Zero);

                    // Find Tokyo's zone and print the festival on its clock.
                    """,
                ExpectedOutput = "In Tokyo: Tue 22 Dec 03:00 +09:00",
                MustContain = ["FindSystemTimeZoneById(\"Asia/Tokyo\")", "TimeZoneInfo.ConvertTime("],
                MustNotContain = ["03:00", "+09:00", "ToOffset", "AddHours"],
                Hint = "TimeZoneInfo tokyo = TimeZoneInfo.FindSystemTimeZoneById(\"Asia/Tokyo\"); then ConvertTime(festival, tokyo), formatted with ddd d MMM HH:mm zzz.",
                Solution = """
                    DateTimeOffset festival = new DateTimeOffset(2026, 12, 21, 18, 0, 0, TimeSpan.Zero);

                    TimeZoneInfo tokyo = TimeZoneInfo.FindSystemTimeZoneById("Asia/Tokyo");
                    DateTimeOffset local = TimeZoneInfo.ConvertTime(festival, tokyo);
                    Console.WriteLine($"In Tokyo: {local:ddd d MMM HH:mm zzz}");
                    """,
            },
            new Exercise
            {
                Id = "1.13.5.e2",
                Tier = ExerciseTier.Core,
                Title = "New York's two offsets",
                Prompt = "Find the `America/New_York` zone and print its offset on each date with `GetUtcOffset`, so the program prints `January: -05:00:00` and `July: -04:00:00`.",
                StarterCode = """
                    DateTime winter = new DateTime(2026, 1, 15, 12, 0, 0);
                    DateTime summer = new DateTime(2026, 7, 15, 12, 0, 0);

                    // Find the zone and print its offset on each date.
                    """,
                ExpectedOutput = "January: -05:00:00\nJuly: -04:00:00",
                MustContain = ["FindSystemTimeZoneById(\"America/New_York\")", ".GetUtcOffset("],
                MustNotContain = ["-05", "-04"],
                Hint = "Find the zone once, then call newYork.GetUtcOffset(winter) and newYork.GetUtcOffset(summer).",
                Solution = """
                    DateTime winter = new DateTime(2026, 1, 15, 12, 0, 0);
                    DateTime summer = new DateTime(2026, 7, 15, 12, 0, 0);

                    TimeZoneInfo newYork = TimeZoneInfo.FindSystemTimeZoneById("America/New_York");
                    Console.WriteLine($"January: {newYork.GetUtcOffset(winter)}");
                    Console.WriteLine($"July: {newYork.GetUtcOffset(summer)}");
                    """,
            },
            new Exercise
            {
                Id = "1.13.5.e3",
                Tier = ExerciseTier.Core,
                Title = "Summer in the south",
                Prompt = "Find the `Australia/Sydney` zone and ask `IsDaylightSavingTime` about each date, so the program prints `Summer time in January: True` and `Summer time in July: False`.",
                StarterCode = """
                    DateTime january = new DateTime(2026, 1, 15, 12, 0, 0);
                    DateTime july = new DateTime(2026, 7, 15, 12, 0, 0);

                    // Find the zone and ask about each date.
                    """,
                ExpectedOutput = "Summer time in January: True\nSummer time in July: False",
                MustContain = ["FindSystemTimeZoneById(\"Australia/Sydney\")", ".IsDaylightSavingTime("],
                MustNotContain = ["True", "False"],
                Hint = "Put sydney.IsDaylightSavingTime(january) in a hole: a bool prints as True or False.",
                Solution = """
                    DateTime january = new DateTime(2026, 1, 15, 12, 0, 0);
                    DateTime july = new DateTime(2026, 7, 15, 12, 0, 0);

                    TimeZoneInfo sydney = TimeZoneInfo.FindSystemTimeZoneById("Australia/Sydney");
                    Console.WriteLine($"Summer time in January: {sydney.IsDaylightSavingTime(january)}");
                    Console.WriteLine($"Summer time in July: {sydney.IsDaylightSavingTime(july)}");
                    """,
            },
            new Exercise
            {
                Id = "1.13.5.e4",
                Tier = ExerciseTier.Core,
                Title = "A zone that might not exist",
                Prompt = "The player typed two zone ids, and this crashes with a **TimeZoneNotFoundException** on the second. Use `TimeZoneInfo.TryFindSystemTimeZoneById` instead, so the program prints `Europe/Paris: found, base offset 01:00:00` and `Mars/Olympus: no such zone`.",
                StarterCode = """
                    string[] ids = ["Europe/Paris", "Mars/Olympus"];

                    foreach (string id in ids)
                    {
                        TimeZoneInfo zone = TimeZoneInfo.FindSystemTimeZoneById(id);
                        Console.WriteLine($"{id}: found, base offset {zone.BaseUtcOffset}");
                    }
                    """,
                ExpectedOutput = "Europe/Paris: found, base offset 01:00:00\nMars/Olympus: no such zone",
                MustContain = ["TimeZoneInfo.TryFindSystemTimeZoneById(id, out "],
                MustNotContain = ["FindSystemTimeZoneById(id)"],
                Hint = "if (TimeZoneInfo.TryFindSystemTimeZoneById(id, out TimeZoneInfo? zone)) { ... } else { ... }. Inside the if, zone has been found.",
                Solution = """
                    string[] ids = ["Europe/Paris", "Mars/Olympus"];

                    foreach (string id in ids)
                    {
                        if (TimeZoneInfo.TryFindSystemTimeZoneById(id, out TimeZoneInfo? zone))
                        {
                            Console.WriteLine($"{id}: found, base offset {zone.BaseUtcOffset}");
                        }
                        else
                        {
                            Console.WriteLine($"{id}: no such zone");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.13.5.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Opening time, in UTC",
                Prompt = "A player in Sydney sets the in-game Midsummer Fair to open at 18:00 on 21 December, on their own clock. The game stores times in UTC, so convert the reading with `TimeZoneInfo.ConvertTimeToUtc`, and print it, so the program prints `Stored as 2026-12-21 07:00 UTC`.",
                StarterCode = """
                    DateTime opening = new DateTime(2026, 12, 21, 18, 0, 0);

                    // Find Sydney's zone, convert the opening time to UTC, and print it.
                    """,
                ExpectedOutput = "Stored as 2026-12-21 07:00 UTC",
                MustContain = ["TimeZoneInfo.ConvertTimeToUtc(opening, "],
                MustNotContain = ["07:00", "AddHours", "-11"],
                Hint = "ConvertTimeToUtc takes the clock reading and the zone it was read from, and returns a UTC DateTime.",
                Solution = """
                    DateTime opening = new DateTime(2026, 12, 21, 18, 0, 0);

                    TimeZoneInfo sydney = TimeZoneInfo.FindSystemTimeZoneById("Australia/Sydney");
                    DateTime utc = TimeZoneInfo.ConvertTimeToUtc(opening, sydney);
                    Console.WriteLine($"Stored as {utc:yyyy-MM-dd HH:mm} UTC");
                    """,
            },
            new Exercise
            {
                Id = "1.13.5.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Alarms on the night the clocks go forward",
                Prompt = """
                    On 8 March 2026, New York's clocks jump from 02:00 to 03:00. This crashes with an **ArgumentException** at 02:30, which never happens. Check each alarm with `IsInvalidTime` first, and print `never happens` for those. The program should print:

                    ```
                    01:30 is 06:30 UTC
                    02:30 never happens
                    03:30 is 07:30 UTC
                    ```
                    """,
                StarterCode = """
                    TimeZoneInfo newYork = TimeZoneInfo.FindSystemTimeZoneById("America/New_York");
                    DateTime[] alarms =
                    [
                        new DateTime(2026, 3, 8, 1, 30, 0),
                        new DateTime(2026, 3, 8, 2, 30, 0),
                        new DateTime(2026, 3, 8, 3, 30, 0),
                    ];

                    foreach (DateTime alarm in alarms)
                    {
                        DateTime utc = TimeZoneInfo.ConvertTimeToUtc(alarm, newYork);
                        Console.WriteLine($"{alarm:HH:mm} is {utc:HH:mm} UTC");
                    }
                    """,
                ExpectedOutput = "01:30 is 06:30 UTC\n02:30 never happens\n03:30 is 07:30 UTC",
                MustContain = ["newYork.IsInvalidTime(alarm)", "ConvertTimeToUtc("],
                MustNotContain = ["06:30", "07:30"],
                Hint = "Inside the loop, if newYork.IsInvalidTime(alarm), print the never-happens line; otherwise convert and print as before.",
                Solution = """
                    TimeZoneInfo newYork = TimeZoneInfo.FindSystemTimeZoneById("America/New_York");
                    DateTime[] alarms =
                    [
                        new DateTime(2026, 3, 8, 1, 30, 0),
                        new DateTime(2026, 3, 8, 2, 30, 0),
                        new DateTime(2026, 3, 8, 3, 30, 0),
                    ];

                    foreach (DateTime alarm in alarms)
                    {
                        if (newYork.IsInvalidTime(alarm))
                        {
                            Console.WriteLine($"{alarm:HH:mm} never happens");
                        }
                        else
                        {
                            DateTime utc = TimeZoneInfo.ConvertTimeToUtc(alarm, newYork);
                            Console.WriteLine($"{alarm:HH:mm} is {utc:HH:mm} UTC");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.13.5.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The dawn bell around the world",
                Prompt = """
                    The dawn bell rings at 05:00 UTC on 21 June 2026. For each zone, print the bell on that zone's clock with the format `HH:mm zzz`, and whether the zone is on summer time then, from `IsDaylightSavingTime`. The program should print:

                    ```
                    Europe/London: 06:00 +01:00 (summer time)
                    America/New_York: 01:00 -04:00 (summer time)
                    Australia/Sydney: 15:00 +10:00 (standard time)
                    ```
                    """,
                StarterCode = """
                    DateTimeOffset bell = new DateTimeOffset(2026, 6, 21, 5, 0, 0, TimeSpan.Zero);
                    string[] ids = ["Europe/London", "America/New_York", "Australia/Sydney"];

                    // Print the bell on each zone's clock, and whether it's summer time there.
                    """,
                ExpectedOutput = "Europe/London: 06:00 +01:00 (summer time)\nAmerica/New_York: 01:00 -04:00 (summer time)\nAustralia/Sydney: 15:00 +10:00 (standard time)",
                MustContain = ["TimeZoneInfo.ConvertTime(", ".IsDaylightSavingTime("],
                MustNotContain = ["06:00", "+10:00", "ToOffset"],
                Hint = "In the loop: find the zone, convert the bell, then pick \"summer time\" or \"standard time\" with zone.IsDaylightSavingTime(bell) and ?: (lesson 1.7.4).",
                Solution = """
                    DateTimeOffset bell = new DateTimeOffset(2026, 6, 21, 5, 0, 0, TimeSpan.Zero);
                    string[] ids = ["Europe/London", "America/New_York", "Australia/Sydney"];

                    foreach (string id in ids)
                    {
                        TimeZoneInfo zone = TimeZoneInfo.FindSystemTimeZoneById(id);
                        DateTimeOffset local = TimeZoneInfo.ConvertTime(bell, zone);
                        string season = zone.IsDaylightSavingTime(bell) ? "summer time" : "standard time";
                        Console.WriteLine($"{id}: {local:HH:mm zzz} ({season})");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.13.5.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The night the clocks went back",
                Prompt = """
                    A player in New York saved four times on the night the clocks went back. The saves are stored in UTC. Show each on the player's clock with the format `ddd d MMM HH:mm zzz`. After the first, add how many minutes after the previous save it was, worked out from the stored moments. Then count the saves whose clock reading falls in the repeated hour, with `IsAmbiguousTime` on the shown reading's `.DateTime`. The program should print:

                    ```
                    Sun 1 Nov 00:00 -04:00
                    Sun 1 Nov 01:30 -04:00, 90 min after the last
                    Sun 1 Nov 01:30 -05:00, 60 min after the last
                    Sun 1 Nov 03:00 -05:00, 90 min after the last
                    Saves in the repeated hour: 2
                    ```
                    """,
                StarterCode = """
                    DateTimeOffset[] saves =
                    [
                        new DateTimeOffset(2026, 11, 1, 4, 0, 0, TimeSpan.Zero),
                        new DateTimeOffset(2026, 11, 1, 5, 30, 0, TimeSpan.Zero),
                        new DateTimeOffset(2026, 11, 1, 6, 30, 0, TimeSpan.Zero),
                        new DateTimeOffset(2026, 11, 1, 8, 0, 0, TimeSpan.Zero),
                    ];
                    TimeZoneInfo player = TimeZoneInfo.FindSystemTimeZoneById("America/New_York");

                    // Show each save on the player's clock, with the gap since the last, then count the repeated hour.
                    """,
                ExpectedOutput = "Sun 1 Nov 00:00 -04:00\nSun 1 Nov 01:30 -04:00, 90 min after the last\nSun 1 Nov 01:30 -05:00, 60 min after the last\nSun 1 Nov 03:00 -05:00, 90 min after the last\nSaves in the repeated hour: 2",
                MustContain = ["TimeZoneInfo.ConvertTime(", ".IsAmbiguousTime(", "saves[i] - saves[i - 1]"],
                MustNotContain = ["01:30", "-04:00", "-05:00"],
                Hint = "Loop with an index. Convert saves[i] to the player's zone and print it; for i above 0, the gap is saves[i] - saves[i - 1], and its TotalMinutes is the number. Count with player.IsAmbiguousTime(shown.DateTime).",
                Solution = """
                    DateTimeOffset[] saves =
                    [
                        new DateTimeOffset(2026, 11, 1, 4, 0, 0, TimeSpan.Zero),
                        new DateTimeOffset(2026, 11, 1, 5, 30, 0, TimeSpan.Zero),
                        new DateTimeOffset(2026, 11, 1, 6, 30, 0, TimeSpan.Zero),
                        new DateTimeOffset(2026, 11, 1, 8, 0, 0, TimeSpan.Zero),
                    ];
                    TimeZoneInfo player = TimeZoneInfo.FindSystemTimeZoneById("America/New_York");

                    int repeated = 0;
                    for (int i = 0; i < saves.Length; i++)
                    {
                        DateTimeOffset shown = TimeZoneInfo.ConvertTime(saves[i], player);
                        if (player.IsAmbiguousTime(shown.DateTime))
                        {
                            repeated++;
                        }

                        if (i == 0)
                        {
                            Console.WriteLine($"{shown:ddd d MMM HH:mm zzz}");
                        }
                        else
                        {
                            TimeSpan gap = saves[i] - saves[i - 1];
                            Console.WriteLine($"{shown:ddd d MMM HH:mm zzz}, {gap.TotalMinutes} min after the last");
                        }
                    }

                    Console.WriteLine($"Saves in the repeated hour: {repeated}");
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.13.5.d1",
                Prompt = "Should print `In London: 19:00`. It crashes with a **TimeZoneNotFoundException**.",
                BrokenCode = """
                    TimeZoneInfo london = TimeZoneInfo.FindSystemTimeZoneById("Europe/Londen");
                    DateTimeOffset festival = new DateTimeOffset(2026, 7, 1, 18, 0, 0, TimeSpan.Zero);
                    Console.WriteLine($"In London: {TimeZoneInfo.ConvertTime(festival, london):HH:mm}");
                    """,
                ExpectedOutput = "In London: 19:00",
                Hint = "Zone ids must match exactly. Read the id letter by letter.",
                Solution = """
                    TimeZoneInfo london = TimeZoneInfo.FindSystemTimeZoneById("Europe/London");
                    DateTimeOffset festival = new DateTimeOffset(2026, 7, 1, 18, 0, 0, TimeSpan.Zero);
                    Console.WriteLine($"In London: {TimeZoneInfo.ConvertTime(festival, london):HH:mm}");
                    """,
            },
            new DebugDrill
            {
                Id = "1.13.5.d2",
                Prompt = "In December, London's clocks are on UTC, so this should print `In London: 18:00 +00:00`. It prints `In London: 19:00 +01:00`, with no error.",
                BrokenCode = """
                    DateTimeOffset festival = new DateTimeOffset(2026, 12, 21, 18, 0, 0, TimeSpan.Zero);
                    DateTimeOffset inLondon = festival.ToOffset(TimeSpan.FromHours(1));
                    Console.WriteLine($"In London: {inLondon:HH:mm zzz}");
                    """,
                ExpectedOutput = "In London: 18:00 +00:00",
                Hint = "London is an hour ahead of UTC only in summer. Let the Europe/London zone pick the offset for the date.",
                Solution = """
                    DateTimeOffset festival = new DateTimeOffset(2026, 12, 21, 18, 0, 0, TimeSpan.Zero);
                    TimeZoneInfo london = TimeZoneInfo.FindSystemTimeZoneById("Europe/London");
                    DateTimeOffset inLondon = TimeZoneInfo.ConvertTime(festival, london);
                    Console.WriteLine($"In London: {inLondon:HH:mm zzz}");
                    """,
            },
            new DebugDrill
            {
                Id = "1.13.5.d3",
                Prompt = "New York's clocks jump from 02:00 to 03:00 on 8 March 2026, so an alarm at 02:30 never happens, and this crashes with an **ArgumentException**. When the alarm falls in the skipped hour, move it an hour later, so the program prints `Alarm at 07:30 UTC`.",
                BrokenCode = """
                    TimeZoneInfo newYork = TimeZoneInfo.FindSystemTimeZoneById("America/New_York");
                    DateTime alarm = new DateTime(2026, 3, 8, 2, 30, 0);

                    DateTime utc = TimeZoneInfo.ConvertTimeToUtc(alarm, newYork);
                    Console.WriteLine($"Alarm at {utc:HH:mm} UTC");
                    """,
                ExpectedOutput = "Alarm at 07:30 UTC",
                Hint = "Ask newYork.IsInvalidTime(alarm) before converting, and add an hour when it's true.",
                Solution = """
                    TimeZoneInfo newYork = TimeZoneInfo.FindSystemTimeZoneById("America/New_York");
                    DateTime alarm = new DateTime(2026, 3, 8, 2, 30, 0);

                    if (newYork.IsInvalidTime(alarm))
                    {
                        alarm = alarm.AddHours(1);
                    }

                    DateTime utc = TimeZoneInfo.ConvertTimeToUtc(alarm, newYork);
                    Console.WriteLine($"Alarm at {utc:HH:mm} UTC");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What's the difference between an offset and a time zone?",
                null,
                ["An offset is one distance from UTC; a zone is the rules that pick the offset for every date", "None: they're two names for the same thing", "A zone is always a whole number of hours", "An offset includes summer time and a zone doesn't"],
                0,
                "London's zone gives +00:00 in winter and +01:00 in summer. Each of those is an offset."),
            new QuizQuestion(
                "Which kind of zone id is the portable choice?",
                null,
                ["IANA ids such as Europe/London", "Windows ids such as GMT Standard Time", "Offsets such as +01:00", "Abbreviations such as BST"],
                0,
                "IANA ids work on Android and Linux, and on Windows too since .NET 6. An offset isn't a zone, and abbreviations are ambiguous."),
            new QuizQuestion(
                "Why store moments in UTC and convert only to show them?",
                null,
                ["UTC never skips or repeats an hour, so calculations stay right", "UTC takes less memory", "Converting is too slow to do often", "Time zones can't be saved to a file"],
                0,
                "Local clocks jump forward and back. UTC moments can be compared and subtracted safely."),
            new QuizQuestion(
                "What is special about 01:30 in London on the night the clocks go back?",
                null,
                ["It happens twice, so IsAmbiguousTime is true", "It never happens, so IsInvalidTime is true", "Nothing", "The clock shows 25:30"],
                0,
                "Clocks fall back from 02:00 to 01:00, so the hour from 01:00 is lived twice. The skipped hour is in spring."),
            new QuizQuestion(
                "What does `TimeZoneInfo.FindSystemTimeZoneById(\"Europe/Londen\")` do?",
                null,
                ["Throws a TimeZoneNotFoundException", "Returns null", "Returns UTC", "It doesn't compile"],
                0,
                "The compiler can't check the text of an id, so the mistake shows up when the program runs. TryFindSystemTimeZoneById returns false instead."),
        ],
        RecapCards =
        [
            new RecapCard("1.13.5.c1", "How do you show a stored moment on a zone's clock?", "TimeZoneInfo.ConvertTime(moment, zone), with a DateTimeOffset. The zone picks the right offset for that date."),
            new RecapCard("1.13.5.c2", "What is the golden rule for times?", "Store and calculate in UTC, or with DateTimeOffsets. Convert to a zone only to show a time to a person, or to read one they gave you."),
            new RecapCard("1.13.5.c3", "What do IsInvalidTime and IsAmbiguousTime tell you?", "IsInvalidTime: the reading is in the hour skipped when clocks go forward. IsAmbiguousTime: it's in the hour repeated when they go back."),
            new RecapCard("1.13.5.c4", "How do you find a zone without risking an exception?", "TimeZoneInfo.TryFindSystemTimeZoneById(id, out TimeZoneInfo? zone). It returns false instead of throwing."),
        ],
    };

    private static LessonContent ParsingAndFormattingDates() => new()
    {
        LessonId = "1.13.6",
        Concept = """
            Dates arrive as text and leave as text. A player types the day of a duel, a save file holds the moment it was written, a page shows when the festival starts. **Formatting** turns a date into text, and **parsing** turns text back into a date. Lesson 1.6.4 introduced the format letters; this lesson finishes the job and adds the way back.

            A written date is like a coded message: `03/04/2026`. Sender and reader need the same codebook. A British reader decodes 3 April; an American decodes 4 March. Parsing well means agreeing on the codebook before you read.

            **Formatting:**

            - The custom letters from lesson 1.6.4: `yyyy`, `MM`, `MMM`, `dd`, `ddd`, `HH`, `mm`, `ss`, plus `zzz` for an offset (lesson 1.13.4). Case matters.
            - `date.ToString("yyyy-MM-dd")` does the same as `{date:yyyy-MM-dd}`, and `date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)` uses the fixed culture of lesson 1.12.7.
            - Single letters are **standard formats**. Some follow the culture: `d` is the short date, `12/21/2026` in US English and `21/12/2026` in British English, and `D` is the long date, `Monday, December 21, 2026`. Others are the same everywhere: `s` is sortable, `2026-12-21T18:00:00`, and `o` is the **round-trip** format, `2026-12-21T18:00:00.0000000`, which keeps every digit, and the offset for a DateTimeOffset, so the value can be read back exactly.

            **ISO 8601** is the international standard order, biggest unit first: `2026-12-21`, or `2026-12-21T18:00:00+01:00` with a time and offset. It reads the same in every country, and sorting the text sorts the dates. Use it whenever you choose the layout.

            **Parsing:**

            - `DateTime.Parse(text)` reads text using the current culture's rules, and accepts many layouts. It throws a **FormatException** when it can't make sense of the text.
            - `DateTime.TryParse(text, out DateTime date)` returns false instead, like `int.TryParse` in lesson 1.5.3.
            - `DateTime.ParseExact(text, "dd/MM/yyyy", CultureInfo.InvariantCulture)` accepts one layout only, and every character must match.
            - `DateTime.TryParseExact(text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date)` is the safe choice for text you didn't write. `DateTimeStyles.None` means "no special rules".
            - The same family exists on the other types: `DateOnly.ParseExact`, `TimeOnly.TryParseExact`, `DateTimeOffset.Parse` and `TimeSpan.Parse("01:30:00")`.

            `CultureInfo` and `DateTimeStyles` need `using System.Globalization;`.

            **Which one?** For text a person typed, use `TryParseExact` with the layout you asked them for, so a typo is a message, not a crash. For text your program wrote, write it with a fixed format and the invariant culture, and read it back the same way.

            **Common errors:**

            - A **FormatException** from `DateTime.Parse("31/12/2026")` in US English, which reads the first number as the month, and there's no 31st month. Use `ParseExact` with `dd/MM/yyyy`.
            - A **FormatException** from `ParseExact` when the text doesn't match the format exactly. `MM` and `dd` need two digits, so `2026-1-5` fails against `yyyy-MM-dd`; `yyyy-M-d` accepts one or two.
            - Wrong text with no error: `mm` (minutes) where you meant `MM` (months), or `hh` (12-hour clock) where you meant `HH`.
            - `YYYY-MM-DD` prints `YYYY-12-DD`. Uppercase `Y` and `D` aren't format letters, so they're copied as they are.
            - Reading a file with the phone's culture: the same text can mean a different date, or nothing at all, on another phone.
            """,
        UnderTheHood = """
            **Where the words come from.** Formatting and parsing both consult a `DateTimeFormatInfo`, which a culture supplies: the names of the months and days, the date and time separators, and the patterns behind the standard formats. A single-letter format is first swapped for the culture's pattern: `d` becomes `M/d/yyyy` in US English and `dd/MM/yyyy` in British English. Then the pattern is walked letter by letter.

            **Separators are culture too.** In a custom format, `/` and `:` mean "the culture's date separator" and "the culture's time separator". In a culture that writes dates with dots, `dd/MM/yyyy` prints dots. With the invariant culture they're always `/` and `:`, which is one more reason to use it for files.

            **Two kinds of parser.** `Parse` breaks the text into numbers, words and separators, then tries to fit them to the culture's patterns. That makes it forgiving with people and unpredictable with files. `ParseExact` walks the format and the text side by side, and fails at the first character that doesn't fit. It also checks the date is real, so `2026-02-30` fails even though it fits the layout.

            **The round trip.** `o` writes all seven digits of the fraction, down to the tick, so nothing is lost. For a DateTime, it adds `Z` when the Kind is Utc, the phone's offset when it's Local, and nothing when it's Unspecified. Parsing with `DateTimeStyles.RoundtripKind` sets the Kind back. For a DateTimeOffset the offset is always written, and `DateTimeOffset.Parse` with the invariant culture restores it. One trap: parse text with no offset into a DateTimeOffset and it gets the phone's offset, so the moment depends on the phone.

            **Why ISO 8601 sorts.** With the biggest unit first and every number padded to a fixed width, comparing the text character by character compares the dates. `2026-12-01` sorts before `2026-12-21`, while `1/12/2026` and `21/12/2026` sort by day before month. JSON files (unit 4.8) write dates in ISO 8601 for this reason.

            **TimeSpan text.** `TimeSpan.Parse` reads the same layout a TimeSpan prints: `[days.]hours:minutes[:seconds]`, so `"1:30"` is 1 hour 30 minutes, and `"2.04:45:00"` is 2 days, 4 hours and 45 minutes.
            """,
        Examples =
        [
            new WorkedExample(
                "Standard formats",
                """
                using System.Globalization;

                DateTime festival = new DateTime(2026, 12, 21, 18, 0, 0);
                CultureInfo british = CultureInfo.GetCultureInfo("en-GB");

                Console.WriteLine(festival.ToString("d"));
                Console.WriteLine(festival.ToString("d", british));
                Console.WriteLine(festival.ToString("D"));
                Console.WriteLine(festival.ToString("s"));
                Console.WriteLine(festival.ToString("o"));
                """,
                """
                One letter each, and two of them depend on the culture.

                - `d` in US English, Sharpen's culture: `12/21/2026`.
                - `d` in British English: `21/12/2026`.
                - `D`, the long date: `Monday, December 21, 2026`.
                - `s`, the same everywhere: `2026-12-21T18:00:00`.
                - `o`, the round trip, down to the last tick: `2026-12-21T18:00:00.0000000`.

                Try `CultureInfo.GetCultureInfo("de-DE")` with `d`: German dates use dots, `21.12.2026`.
                """),
            new WorkedExample(
                "One text, two dates",
                """
                using System.Globalization;

                string letter = "03/04/2026";

                DateTime monthFirst = DateTime.ParseExact(letter, "MM/dd/yyyy", CultureInfo.InvariantCulture);
                DateTime dayFirst = DateTime.ParseExact(letter, "dd/MM/yyyy", CultureInfo.InvariantCulture);

                Console.WriteLine($"Read month first: {monthFirst:d MMMM yyyy}");
                Console.WriteLine($"Read day first: {dayFirst:d MMMM yyyy}");
                """,
                """
                The text is the same; the codebook decides the date.

                - `MM/dd/yyyy` reads 03 as the month: `Read month first: 4 March 2026`.
                - `dd/MM/yyyy` reads 03 as the day: `Read day first: 3 April 2026`.

                Change the letter to `"21/12/2026"`. Day first reads it fine, but month first throws a FormatException, because there's no 21st month.
                """),
            new WorkedExample(
                "Trying text you didn't write",
                """
                using System.Globalization;

                string[] typed = ["2026-12-21", "2026-02-30", "next Tuesday", "2026-1-5"];

                foreach (string text in typed)
                {
                    if (DateOnly.TryParseExact(text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateOnly date))
                    {
                        Console.WriteLine($"{text}: a {date.DayOfWeek}");
                    }
                    else
                    {
                        Console.WriteLine($"{text}: not a date I can read");
                    }
                }
                """,
                """
                `TryParseExact` never throws, so every answer is a line, not a crash.

                - `2026-12-21: a Monday`.
                - `2026-02-30` fits the layout, but there's no 30 February: not a date.
                - `next Tuesday` doesn't fit at all.
                - `2026-1-5` has one-digit numbers where `MM` and `dd` want two.

                Change the format to `yyyy-M-d`. Now the last line reads as 5 January, a Monday, and the first still works, because `M` and `d` accept one or two digits.
                """),
            new WorkedExample(
                "Saving a moment and loading it back",
                """
                using System.Globalization;

                DateTimeOffset saved = new DateTimeOffset(2026, 11, 2, 8, 10, 0, TimeSpan.FromHours(1));

                string text = saved.ToString("o", CultureInfo.InvariantCulture);
                Console.WriteLine(text);

                DateTimeOffset loaded = DateTimeOffset.Parse(text, CultureInfo.InvariantCulture);
                Console.WriteLine($"Same moment: {loaded == saved}");
                Console.WriteLine($"Same offset: {loaded.Offset == saved.Offset}");
                """,
                """
                This is how a save file should store when it was written.

                - The round-trip format writes everything: `2026-11-02T08:10:00.0000000+01:00`.
                - Parsing it with the same culture gives back the same moment, `Same moment: True`, and the same offset, `Same offset: True`.

                Change the format to `"g"`, the culture's short date and time. The text loses the seconds and the offset, so the round trip can no longer be exact.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                DateTime duel = new DateTime(2026, 7, 4, 9, 5, 0);
                Console.WriteLine(duel.ToString("yyyy-mm-dd"));
                """,
                "What does this print?",
                ["2026-05-04", "2026-07-04", "2026-07-04 09:05", "2026-mm-04"],
                0,
                "Lowercase mm is minutes, and the minute is 5. Months are MM."),
            new PredictQuestion(
                """
                using System.Globalization;

                DateTime dated = DateTime.ParseExact("03/04/2026", "dd/MM/yyyy", CultureInfo.InvariantCulture);
                Console.WriteLine(dated.Month);
                """,
                "What does this print?",
                ["4", "3", "2026", "Nothing: it throws, because the culture is US English"],
                0,
                "The format says day first, so 03 is the day and 04 the month. ParseExact follows the format, not the culture's usual order."),
            new PredictQuestion(
                """
                using System.Globalization;

                bool ok = DateOnly.TryParseExact("2026-02-30", "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateOnly day);
                Console.WriteLine(ok);
                """,
                "What does this print?",
                ["False", "True", "Nothing: it throws a FormatException", "2026-03-02"],
                0,
                "The text fits the layout, but 30 February doesn't exist. TryParseExact returns false instead of throwing."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.13.6.e1",
                Tier = ExerciseTier.Core,
                Title = "Read the festival's date",
                Prompt = "Read `text` with `DateOnly.ParseExact`, the format `yyyy-MM-dd` and the invariant culture, and print the day of the week, so the program prints `The fair is on a Monday`.",
                StarterCode = """
                    using System.Globalization;

                    string text = "2026-12-21";

                    // Read the date, then print the day of the week it falls on.
                    """,
                ExpectedOutput = "The fair is on a Monday",
                MustContain = ["DateOnly.ParseExact(text, \"yyyy-MM-dd\", CultureInfo.InvariantCulture)"],
                MustNotContain = ["Monday", "new DateOnly"],
                Hint = "DateOnly fair = DateOnly.ParseExact(text, \"yyyy-MM-dd\", CultureInfo.InvariantCulture); then fair.DayOfWeek is the day.",
                Solution = """
                    using System.Globalization;

                    string text = "2026-12-21";

                    DateOnly fair = DateOnly.ParseExact(text, "yyyy-MM-dd", CultureInfo.InvariantCulture);
                    Console.WriteLine($"The fair is on a {fair.DayOfWeek}");
                    """,
            },
            new Exercise
            {
                Id = "1.13.6.e2",
                Tier = ExerciseTier.Core,
                Title = "Months, minutes and hours",
                Prompt = "This prints `Duel: 2026-05-04 09:07`: two letters in the format have the wrong case. Fix them, so the program prints `Duel: 2026-07-04 09:05`.",
                StarterCode = """
                    DateTime duel = new DateTime(2026, 7, 4, 9, 5, 0);
                    Console.WriteLine($"Duel: {duel:yyyy-mm-dd HH:MM}");
                    """,
                ExpectedOutput = "Duel: 2026-07-04 09:05",
                MustContain = ["yyyy-MM-dd HH:mm"],
                Hint = "Uppercase MM is the month; lowercase mm is minutes.",
                Solution = """
                    DateTime duel = new DateTime(2026, 7, 4, 9, 5, 0);
                    Console.WriteLine($"Duel: {duel:yyyy-MM-dd HH:mm}");
                    """,
            },
            new Exercise
            {
                Id = "1.13.6.e3",
                Tier = ExerciseTier.Core,
                Title = "A letter from the Isles",
                Prompt = "A letter is dated `21/12/2026`, day first. Read it with `DateTime.ParseExact`, the format `dd/MM/yyyy` and the invariant culture, then print it in ISO order, so the program prints `Letter dated 2026-12-21`.",
                StarterCode = """
                    using System.Globalization;

                    string dated = "21/12/2026";

                    // Read the date exactly, then print it as yyyy-MM-dd.
                    """,
                ExpectedOutput = "Letter dated 2026-12-21",
                MustContain = ["DateTime.ParseExact(", "\"dd/MM/yyyy\"", "CultureInfo.InvariantCulture"],
                MustNotContain = ["2026-12-21", "Split", "Substring"],
                Hint = "DateTime date = DateTime.ParseExact(dated, \"dd/MM/yyyy\", CultureInfo.InvariantCulture); then format it with yyyy-MM-dd.",
                Solution = """
                    using System.Globalization;

                    string dated = "21/12/2026";

                    DateTime date = DateTime.ParseExact(dated, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                    Console.WriteLine($"Letter dated {date:yyyy-MM-dd}");
                    """,
            },
            new Exercise
            {
                Id = "1.13.6.e4",
                Tier = ExerciseTier.Core,
                Title = "Save and load the moment",
                Prompt = """
                    Write `saved` as text with the round-trip format `o` and the invariant culture, print it, then read it back with `DateTimeOffset.Parse` and the invariant culture, and print what was loaded. The program should print:

                    ```
                    Saved as 2026-11-02T08:10:00.0000000+01:00
                    Loaded: 2026-11-02 08:10 +01:00
                    ```
                    """,
                StarterCode = """
                    using System.Globalization;

                    DateTimeOffset saved = new DateTimeOffset(2026, 11, 2, 8, 10, 0, TimeSpan.FromHours(1));

                    // Write it as text, print it, then read it back and print that.
                    """,
                ExpectedOutput = "Saved as 2026-11-02T08:10:00.0000000+01:00\nLoaded: 2026-11-02 08:10 +01:00",
                MustContain = ["ToString(\"o\", CultureInfo.InvariantCulture)", "DateTimeOffset.Parse("],
                MustNotContain = ["2026-11-02T", "08:10"],
                Hint = "string text = saved.ToString(\"o\", CultureInfo.InvariantCulture); then DateTimeOffset.Parse(text, CultureInfo.InvariantCulture). Print the loaded value with yyyy-MM-dd HH:mm zzz.",
                Solution = """
                    using System.Globalization;

                    DateTimeOffset saved = new DateTimeOffset(2026, 11, 2, 8, 10, 0, TimeSpan.FromHours(1));

                    string text = saved.ToString("o", CultureInfo.InvariantCulture);
                    Console.WriteLine($"Saved as {text}");

                    DateTimeOffset loaded = DateTimeOffset.Parse(text, CultureInfo.InvariantCulture);
                    Console.WriteLine($"Loaded: {loaded:yyyy-MM-dd HH:mm zzz}");
                    """,
            },
            new Exercise
            {
                Id = "1.13.6.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Keep asking",
                Prompt = """
                    Ask when the duel is, and keep asking until the answer reads with `DateTime.TryParseExact` and the format `yyyy-MM-dd`. After each answer that doesn't, print `Please type a date like 2026-12-21.` Then print the duel's day with the format `dddd d MMMM`. The check types `21/12/2026`, then `2026-12-21`, so the program should print:

                    ```
                    When is the duel? (yyyy-MM-dd)
                    Please type a date like 2026-12-21.
                    The duel is on Monday 21 December.
                    ```
                    """,
                StarterCode = """
                    using System.Globalization;

                    Console.WriteLine("When is the duel? (yyyy-MM-dd)");

                    // Keep reading until a date reads, then print the day.
                    """,
                ExpectedOutput = "When is the duel? (yyyy-MM-dd)\nPlease type a date like 2026-12-21.\nThe duel is on Monday 21 December.",
                Input = ["21/12/2026", "2026-12-21"],
                MustContain = ["DateTime.TryParseExact(Console.ReadLine()", "while"],
                MustNotContain = ["Monday", "December."],
                Hint = "Declare DateTime duel; before the loop. while (!DateTime.TryParseExact(Console.ReadLine(), \"yyyy-MM-dd\", CultureInfo.InvariantCulture, DateTimeStyles.None, out duel)) runs its body only for a bad answer.",
                Solution = """
                    using System.Globalization;

                    Console.WriteLine("When is the duel? (yyyy-MM-dd)");

                    DateTime duel;
                    while (!DateTime.TryParseExact(Console.ReadLine(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out duel))
                    {
                        Console.WriteLine("Please type a date like 2026-12-21.");
                    }

                    Console.WriteLine($"The duel is on {duel:dddd d MMMM}.");
                    """,
            },
            new Exercise
            {
                Id = "1.13.6.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Two layouts are fine",
                Prompt = """
                    The quest journal accepts dates written as `yyyy-MM-dd` or as `d MMM yyyy`. Read each entry with `DateTime.TryParseExact` and the array `formats`, which takes a `string[]` in place of one format, and print the date with the format `dddd d MMMM yyyy`, or `can't read it`. The program should print:

                    ```
                    2026-12-21: Monday 21 December 2026
                    21 Dec 2026: Monday 21 December 2026
                    Dec 21: can't read it
                    ```
                    """,
                StarterCode = """
                    using System.Globalization;

                    string[] entries = ["2026-12-21", "21 Dec 2026", "Dec 21"];
                    string[] formats = ["yyyy-MM-dd", "d MMM yyyy"];

                    // Read each entry with either format, and print the date or "can't read it".
                    """,
                ExpectedOutput = "2026-12-21: Monday 21 December 2026\n21 Dec 2026: Monday 21 December 2026\nDec 21: can't read it",
                MustContain = ["TryParseExact(entry, formats, CultureInfo.InvariantCulture"],
                MustNotContain = ["Monday"],
                Hint = "foreach over entries. DateTime.TryParseExact(entry, formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date) tries each format in turn.",
                Solution = """
                    using System.Globalization;

                    string[] entries = ["2026-12-21", "21 Dec 2026", "Dec 21"];
                    string[] formats = ["yyyy-MM-dd", "d MMM yyyy"];

                    foreach (string entry in entries)
                    {
                        if (DateTime.TryParseExact(entry, formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date))
                        {
                            Console.WriteLine($"{entry}: {date:dddd d MMMM yyyy}");
                        }
                        else
                        {
                            Console.WriteLine($"{entry}: can't read it");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.13.6.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Cooldowns from a data file",
                Prompt = """
                    Each line of the ability table holds a name and a cooldown, separated by `=`. Read each cooldown with `TimeSpan.Parse` and the invariant culture, and print it in whole seconds. The program should print:

                    ```
                    Fireball: 12 s
                    Shield Wall: 90 s
                    Second Wind: 1200 s
                    ```
                    """,
                StarterCode = """
                    using System.Globalization;

                    string[] lines = ["Fireball=00:00:12", "Shield Wall=00:01:30", "Second Wind=00:20:00"];

                    // Split each line, read the cooldown, and print it in seconds.
                    """,
                ExpectedOutput = "Fireball: 12 s\nShield Wall: 90 s\nSecond Wind: 1200 s",
                MustContain = ["TimeSpan.Parse(", "CultureInfo.InvariantCulture", ".TotalSeconds"],
                MustNotContain = ["90 s", "1200"],
                Hint = "string[] parts = line.Split('='); then TimeSpan.Parse(parts[1], CultureInfo.InvariantCulture). TotalSeconds counts every second.",
                Solution = """
                    using System.Globalization;

                    string[] lines = ["Fireball=00:00:12", "Shield Wall=00:01:30", "Second Wind=00:20:00"];

                    foreach (string line in lines)
                    {
                        string[] parts = line.Split('=');
                        TimeSpan cooldown = TimeSpan.Parse(parts[1], CultureInfo.InvariantCulture);
                        Console.WriteLine($"{parts[0]}: {cooldown.TotalSeconds} s");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.13.6.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The save log",
                Prompt = """
                    Each line of the save log is a moment in ISO 8601 with its offset, then `|`, then a note. One line was damaged. For each line, read the moment with `DateTimeOffset.TryParseExact`, the format `yyyy-MM-dd'T'HH:mm:sszzz` and the invariant culture. Print readable lines in UTC, and for the damaged one print its line number and text. Finally print the note of the latest save, compared as moments. The program should print:

                    ```
                    2026-11-02 07:10 UTC: Saved at the Ember Inn
                    2026-11-03 00:45 UTC: Saved at Saltmere Docks
                    Line 3 isn't a date: yesterday
                    2026-11-02 21:30 UTC: Saved at Greyhollow Camp
                    Latest: Saved at Saltmere Docks
                    ```
                    """,
                StarterCode = """
                    using System.Globalization;

                    string[] lines =
                    [
                        "2026-11-02T08:10:00+01:00|Saved at the Ember Inn",
                        "2026-11-02T19:45:00-05:00|Saved at Saltmere Docks",
                        "yesterday|Saved at the old mill",
                        "2026-11-03T00:30:00+03:00|Saved at Greyhollow Camp",
                    ];

                    // Read each line, print it in UTC or report it, then print the latest save's note.
                    """,
                ExpectedOutput = "2026-11-02 07:10 UTC: Saved at the Ember Inn\n2026-11-03 00:45 UTC: Saved at Saltmere Docks\nLine 3 isn't a date: yesterday\n2026-11-02 21:30 UTC: Saved at Greyhollow Camp\nLatest: Saved at Saltmere Docks",
                MustContain = ["DateTimeOffset.TryParseExact(", "\"yyyy-MM-dd'T'HH:mm:sszzz\"", "CultureInfo.InvariantCulture"],
                MustNotContain = ["07:10", "00:45", "21:30"],
                Hint = "Split each line at '|'. Keep the latest moment so far, starting from DateTimeOffset.MinValue, and its note. When a line reads and its moment is later, keep both. A for loop gives you i + 1 for the line number.",
                Solution = """
                    using System.Globalization;

                    string[] lines =
                    [
                        "2026-11-02T08:10:00+01:00|Saved at the Ember Inn",
                        "2026-11-02T19:45:00-05:00|Saved at Saltmere Docks",
                        "yesterday|Saved at the old mill",
                        "2026-11-03T00:30:00+03:00|Saved at Greyhollow Camp",
                    ];

                    DateTimeOffset latest = DateTimeOffset.MinValue;
                    string latestNote = "";
                    for (int i = 0; i < lines.Length; i++)
                    {
                        string[] parts = lines[i].Split('|');
                        if (DateTimeOffset.TryParseExact(parts[0], "yyyy-MM-dd'T'HH:mm:sszzz", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTimeOffset moment))
                        {
                            Console.WriteLine($"{moment.UtcDateTime:yyyy-MM-dd HH:mm} UTC: {parts[1]}");
                            if (moment > latest)
                            {
                                latest = moment;
                                latestNote = parts[1];
                            }
                        }
                        else
                        {
                            Console.WriteLine($"Line {i + 1} isn't a date: {parts[0]}");
                        }
                    }

                    Console.WriteLine($"Latest: {latestNote}");
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.13.6.d1",
                Prompt = "Should print `Saved 2026-07-04`. It prints `Saved 2026-05-04`, with no error.",
                BrokenCode = """
                    DateTime saved = new DateTime(2026, 7, 4, 9, 5, 0);
                    Console.WriteLine($"Saved {saved:yyyy-mm-dd}");
                    """,
                ExpectedOutput = "Saved 2026-07-04",
                Hint = "Where does the 05 come from? Look at the time, and at the case of each letter.",
                Solution = """
                    DateTime saved = new DateTime(2026, 7, 4, 9, 5, 0);
                    Console.WriteLine($"Saved {saved:yyyy-MM-dd}");
                    """,
            },
            new DebugDrill
            {
                Id = "1.13.6.d2",
                Prompt = "Should print `Fair: 2026-12-21`. It prints `Fair: YYYY-12-DD`, with no error.",
                BrokenCode = """
                    DateTime fair = new DateTime(2026, 12, 21);
                    Console.WriteLine($"Fair: {fair:YYYY-MM-DD}");
                    """,
                ExpectedOutput = "Fair: 2026-12-21",
                Hint = "Letters that aren't format letters are copied as they are. Which case are the year and day letters?",
                Solution = """
                    DateTime fair = new DateTime(2026, 12, 21);
                    Console.WriteLine($"Fair: {fair:yyyy-MM-dd}");
                    """,
            },
            new DebugDrill
            {
                Id = "1.13.6.d3",
                Prompt = "The letter is dated day first, so this should print `Dated 2026-12-31`. It crashes with a **FormatException**.",
                BrokenCode = """
                    string letter = "31/12/2026";
                    DateTime dated = DateTime.Parse(letter);
                    Console.WriteLine($"Dated {dated:yyyy-MM-dd}");
                    """,
                ExpectedOutput = "Dated 2026-12-31",
                Hint = "Parse uses US English rules here, month first, and there's no month 31. Say the layout yourself with ParseExact and the invariant culture (add using System.Globalization;).",
                Solution = """
                    using System.Globalization;

                    string letter = "31/12/2026";
                    DateTime dated = DateTime.ParseExact(letter, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                    Console.WriteLine($"Dated {dated:yyyy-MM-dd}");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Which format gives a date like `2026-12-21`?",
                null,
                ["yyyy-MM-dd", "yyyy-mm-dd", "YYYY-MM-DD", "yy-M-d"],
                0,
                "mm is minutes, YYYY and DD aren't format letters at all, and yy-M-d gives 26-12-21."),
            new QuizQuestion(
                "Why should a save file be read with a fixed format and the invariant culture?",
                null,
                ["So the text means the same date on every phone", "It's faster", "DateTime.Parse can't read numbers", "The invariant culture puts the day first"],
                0,
                "Parse with the phone's culture can read 03/04/2026 as different dates on different phones, or fail."),
            new QuizQuestion(
                "What does `TryParseExact` do when the text doesn't fit the format?",
                null,
                ["Returns false, and the out variable gets a default value", "Throws a FormatException", "Guesses the nearest date", "Returns today's date"],
                0,
                "That's the point of the Try methods: a bad input is an ordinary result you can handle."),
            new QuizQuestion(
                "What does the round-trip format `o` give for a DateTimeOffset?",
                null,
                ["Every digit and the offset, such as 2026-11-02T08:10:00.0000000+01:00", "The culture's short date", "Only the date", "The Unix time"],
                0,
                "It's made to be read back exactly, so nothing is left out."),
            new QuizQuestion(
                "How does `DateTime.Parse` read `03/04/2026` in US English?",
                null,
                ["As 4 March 2026", "As 3 April 2026", "It throws", "It depends on the year"],
                0,
                "US English puts the month first. A British phone would read 3 April."),
        ],
        RecapCards =
        [
            new RecapCard("1.13.6.c1", "How do you read a date someone typed, safely?", "TryParseExact with the layout you asked for: DateTime.TryParseExact(text, \"yyyy-MM-dd\", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date)."),
            new RecapCard("1.13.6.c2", "How should a program save a moment as text?", "With the round-trip format o and the invariant culture, then read it back with Parse and the invariant culture."),
            new RecapCard("1.13.6.c3", "Why is 03/04/2026 risky?", "It's 4 March in US English and 3 April in British English. Write yyyy-MM-dd, or parse with an exact format."),
            new RecapCard("1.13.6.c4", "What do YYYY and DD print in a date format?", "Themselves. Only lowercase yyyy and dd are format letters; other letters are copied as they are."),
        ],
    };

    private static LessonContent TestableTime() => new()
    {
        LessonId = "1.13.7",
        Concept = """
            Code that reads the clock is hard to check. `if (DateTime.Now.Hour >= 22)` gives a different answer depending on when it runs: you can't try the night-time branch without staying up late, and a check that passes at noon fails at midnight. **Testable time** means the code doesn't decide what time it is. It's told.

            Think of a play set at midnight. The actors don't wait for real night to fall: the stage manager dims the lights and announces "midnight", and everyone acts on that. The stage manager is the clock you hand in. On the opening night, it's the real clock; at rehearsal, it's whatever time the scene needs.

            **Step one: pass the time in.** Write `bool IsInnOpen(TimeOnly time)` instead of reading the clock inside the method. The real program passes the real time, and a check passes 09:00 and 23:30 and sees both answers. Most game logic should look like this: plain methods that are given the moment they're about.

            **Step two: pass a clock in.** Some code has to ask the time itself, perhaps several times: a cooldown, a buff that wears off, rested XP that builds while the player is away. Give that code a clock to ask: a **TimeProvider**, .NET's own clock type, in the System namespace.

            - `TimeProvider.System` is the real clock.
            - `clock.GetUtcNow()` asks it for now, as a DateTimeOffset in UTC (lesson 1.13.4).
            - `clock.GetLocalNow()` asks for now on the clock's local time zone.
            - `clock.GetTimestamp()` and `clock.GetElapsedTime(start)` measure how long something takes.

            A method with a `TimeProvider clock` parameter works with any clock. The real game makes one at the start, `TimeProvider clock = TimeProvider.System;`, and passes it to everything that needs the time. A check passes a fake one instead.

            **A fake clock.** The class at the bottom of this lesson's programs is a TimeProvider that says whatever time you give it, and moves only when you call `Advance`. You'll write classes like it from unit 2.1, and unit 2.6 explains `: TimeProvider` and `override`; for now, use it as it is. Real test projects use a ready-made one, `FakeTimeProvider`, from the Microsoft.Extensions.TimeProvider.Testing package, which unit 4.5 uses.

            **Rules of thumb:**

            - Never read `DateTime.Now`, `DateTime.UtcNow` or `DateTimeOffset.Now` inside game logic. Ask the clock you were given, or take the time as a parameter.
            - Ask once per decision. Read `clock.GetUtcNow()` into a variable and use it everywhere in that decision, so the time can't change halfway through.
            - Work in UTC, and convert to the player's zone only to show a time (lesson 1.13.5).

            **Common errors:**

            - A forgotten `DateTime.Now` inside a method. The check runs with the real time, and passes or fails depending on the hour.
            - **CS0144**: Cannot create an instance of the abstract type or interface, from `new TimeProvider()`. TimeProvider is only the idea of a clock. Use `TimeProvider.System`, or a fake.
            - **CS1503** from passing a DateTime where a TimeProvider is wanted. Pass a clock, or change the method to take the time.
            - Expecting a fake clock to move by itself. It stays put until you `Advance` it, which is the whole point.
            """,
        UnderTheHood = """
            **An abstract class.** TimeProvider was added in .NET 8. It's an **abstract class** (unit 2.6): a type that describes what a clock can do, but can't be created by itself. Most of its methods are **virtual**, which means a class built on it can replace them. `TimeProvider.System` keeps the standard versions, so its `GetUtcNow` returns `DateTimeOffset.UtcNow`; the fake clock replaces `GetUtcNow` to return the moment it holds.

            **Local time follows.** `GetLocalNow` can't be replaced. It calls `GetUtcNow()` and converts the answer with the clock's `LocalTimeZone`, so a fake that changes `GetUtcNow` changes local time too. `LocalTimeZone` is the phone's zone unless a class replaces it, which is why this lesson's checks stay in UTC.

            **Timestamps measure, dates tell.** `GetTimestamp()` returns a count from a high-resolution counter, the same one `Stopwatch` uses, ticking `TimestampFrequency` times a second from no particular starting point. A single timestamp means nothing; the difference between two does, and `GetElapsedTime(start)` turns it into a TimeSpan. Unlike `UtcNow`, the counter never jumps when someone changes the phone's clock, which is what you want when measuring how long something took.

            **Waiting with a clock.** Timers and waits accept a clock as well: `clock.CreateTimer(...)`, and `Task.Delay(time, clock)` in unit 8.2. With `FakeTimeProvider` in a test, a one-hour wait finishes as soon as the test advances the clock by an hour. (This lesson's small fake only replaces `GetUtcNow`, so it can't do that.)

            **Why an object, and not just a time?** One clock carries every time question together: now, the local zone, timestamps and timers. Handing code the things it depends on, instead of letting it reach out and grab them, is called **dependency injection**. It's how professional code stays testable, and units 2.17 and 10.6 build on it.

            **Why it matters for Emberfall.** A game with a world clock (unit 7.8), cooldowns, buffs and rested XP is full of time rules. With a clock passed in, a check can jump a week ahead in a line of code and confirm that rested XP stops at its cap.
            """,
        Examples =
        [
            new WorkedExample(
                "Pass the time in",
                """
                TimeOnly[] times = [new TimeOnly(9, 0), new TimeOnly(21, 59), new TimeOnly(23, 30)];

                foreach (TimeOnly time in times)
                {
                    Console.WriteLine($"{time:HH:mm}: the inn is {(IsInnOpen(time) ? "open" : "closed")}");
                }

                bool IsInnOpen(TimeOnly time) => time.IsBetween(new TimeOnly(8, 0), new TimeOnly(22, 0));
                """,
                """
                `IsInnOpen` never looks at a clock, so it gives the same answer every run.

                - `09:00: the inn is open`.
                - `21:59: the inn is open`, one minute before closing.
                - `23:30: the inn is closed`.

                The real game would call `IsInnOpen(TimeOnly.FromDateTime(DateTime.Now))` once, at the edge of the program, and the rule itself would stay testable.
                """),
            new WorkedExample(
                "Asking a clock",
                """
                FakeClock clock = new FakeClock(new DateTimeOffset(2026, 10, 31, 21, 0, 0, TimeSpan.Zero));

                Console.WriteLine($"{clock.GetUtcNow():HH:mm} UTC: {Greeting(clock)}");
                clock.Advance(TimeSpan.FromHours(10));
                Console.WriteLine($"{clock.GetUtcNow():HH:mm} UTC: {Greeting(clock)}");

                string Greeting(TimeProvider clock)
                {
                    int hour = clock.GetUtcNow().Hour;
                    return hour < 12 ? "Good morning, traveller." : "Good evening, traveller.";
                }

                // A clock for checks: it says the time you give it, and moves only when you call Advance.
                class FakeClock(DateTimeOffset start) : TimeProvider
                {
                    private DateTimeOffset _now = start;

                    public override DateTimeOffset GetUtcNow() => _now;

                    public void Advance(TimeSpan time) => _now += time;
                }
                """,
                """
                `Greeting` takes any TimeProvider, and here it's given the fake.

                - The fake starts at 21:00: `21:00 UTC: Good evening, traveller.`
                - `Advance` moves it ten hours, into the next morning: `07:00 UTC: Good morning, traveller.`

                In the real game, the same method would be called as `Greeting(TimeProvider.System)`. Nothing inside it changes.
                """),
            new WorkedExample(
                "Measuring with the real clock",
                """
                TimeProvider clock = TimeProvider.System;

                long start = clock.GetTimestamp();
                long total = 0;
                for (int i = 1; i <= 1_000_000; i++)
                {
                    total += i;
                }
                TimeSpan took = clock.GetElapsedTime(start);

                Console.WriteLine($"Total: {total}");
                Console.WriteLine($"Measured a time: {took >= TimeSpan.Zero}");
                Console.WriteLine($"The real clock answers in UTC: {clock.GetUtcNow().Offset == TimeSpan.Zero}");
                """,
                """
                `TimeProvider.System` is the real clock, and timestamps measure how long code takes.

                - The loop adds up the numbers from 1 to a million: `Total: 500000500000`.
                - `GetElapsedTime(start)` is the time since the first timestamp: `Measured a time: True`.
                - `GetUtcNow()` always answers with offset +00:00: `The real clock answers in UTC: True`.

                Print `took.TotalMilliseconds` to see the time itself. It's different every run, which is exactly why checks never print it.
                """),
            new WorkedExample(
                "A cooldown with a clock",
                """
                FakeClock clock = new FakeClock(new DateTimeOffset(2026, 3, 1, 20, 0, 0, TimeSpan.Zero));
                TimeSpan cooldown = TimeSpan.FromSeconds(12);
                DateTimeOffset lastCast = clock.GetUtcNow();

                for (int i = 0; i < 4; i++)
                {
                    string state = IsReady(lastCast, cooldown, clock) ? "ready" : "cooling down";
                    Console.WriteLine($"After {i * 5} s: {state}");
                    clock.Advance(TimeSpan.FromSeconds(5));
                }

                bool IsReady(DateTimeOffset lastUsed, TimeSpan cooldown, TimeProvider clock) =>
                    clock.GetUtcNow() - lastUsed >= cooldown;

                // A clock for checks: it says the time you give it, and moves only when you call Advance.
                class FakeClock(DateTimeOffset start) : TimeProvider
                {
                    private DateTimeOffset _now = start;

                    public override DateTimeOffset GetUtcNow() => _now;

                    public void Advance(TimeSpan time) => _now += time;
                }
                """,
                """
                The cooldown from lesson 1.13.3, now asking a clock instead of being handed moments.

                - `After 0 s`, `After 5 s` and `After 10 s`: `cooling down`.
                - `After 15 s: ready`, because 15 seconds is at least 12.

                A check of the real game would take 12 seconds of waiting; this one takes none, and gives the same answer every time.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                FakeClock clock = new FakeClock(new DateTimeOffset(2026, 5, 1, 12, 0, 0, TimeSpan.Zero));
                DateTimeOffset first = clock.GetUtcNow();
                DateTimeOffset second = clock.GetUtcNow();
                Console.WriteLine(second - first);

                class FakeClock(DateTimeOffset start) : TimeProvider
                {
                    private DateTimeOffset _now = start;

                    public override DateTimeOffset GetUtcNow() => _now;

                    public void Advance(TimeSpan time) => _now += time;
                }
                """,
                "What does this print?",
                ["00:00:00", "A tiny time that's different every run", "12:00:00", "Nothing: it throws"],
                0,
                "The fake clock only moves when Advance is called, so both reads give exactly the same moment."),
            new PredictQuestion(
                """
                FakeClock clock = new FakeClock(new DateTimeOffset(2026, 5, 1, 23, 0, 0, TimeSpan.Zero));
                clock.Advance(TimeSpan.FromHours(2));
                Console.WriteLine(clock.GetUtcNow().Day);

                class FakeClock(DateTimeOffset start) : TimeProvider
                {
                    private DateTimeOffset _now = start;

                    public override DateTimeOffset GetUtcNow() => _now;

                    public void Advance(TimeSpan time) => _now += time;
                }
                """,
                "What does this print?",
                ["2", "1", "25", "3"],
                0,
                "Two hours after 23:00 on 1 May is 01:00 on 2 May."),
            new PredictQuestion(
                """
                Console.WriteLine(IsNight(new TimeOnly(23, 0)));

                bool IsNight(TimeOnly time) => time.Hour >= 22 || time.Hour < 6;
                """,
                "What does this print?",
                ["True", "It depends on when you run it", "False", "23"],
                0,
                "The method is given 23:00 and never reads a clock, so the answer is the same at any time of day."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.13.7.e1",
                Tier = ExerciseTier.Core,
                Title = "Pass the time in",
                Prompt = "`ShopStatus` reads the real clock, so its answer changes through the day. Give it a `TimeOnly time` parameter instead, and pass 09:00 and 20:30, so the program prints `09:00: open` and `20:30: closed`.",
                StarterCode = """
                    Console.WriteLine($"09:00: {ShopStatus()}");
                    Console.WriteLine($"20:30: {ShopStatus()}");

                    string ShopStatus()
                    {
                        TimeOnly now = TimeOnly.FromDateTime(DateTime.Now);
                        return now.IsBetween(new TimeOnly(8, 0), new TimeOnly(20, 0)) ? "open" : "closed";
                    }
                    """,
                ExpectedOutput = "09:00: open\n20:30: closed",
                MustContain = ["string ShopStatus(TimeOnly time)", "ShopStatus(new TimeOnly("],
                MustNotContain = ["DateTime.Now"],
                Hint = "Delete the line that reads the clock, and use the parameter in its place. Call it as ShopStatus(new TimeOnly(9, 0)).",
                Solution = """
                    Console.WriteLine($"09:00: {ShopStatus(new TimeOnly(9, 0))}");
                    Console.WriteLine($"20:30: {ShopStatus(new TimeOnly(20, 30))}");

                    string ShopStatus(TimeOnly time) =>
                        time.IsBetween(new TimeOnly(8, 0), new TimeOnly(20, 0)) ? "open" : "closed";
                    """,
            },
            new Exercise
            {
                Id = "1.13.7.e2",
                Tier = ExerciseTier.Core,
                Title = "Ask the clock",
                Prompt = "Write `string Greeting(TimeProvider clock)`, which asks the clock for the time with `GetUtcNow()` and returns `Good morning, traveller.` before 12:00 UTC and `Good evening, traveller.` from then on. The program should print the evening greeting, then the morning one.",
                StarterCode = """
                    FakeClock clock = new FakeClock(new DateTimeOffset(2026, 10, 31, 21, 0, 0, TimeSpan.Zero));
                    Console.WriteLine(Greeting(clock));
                    clock.Advance(TimeSpan.FromHours(10));
                    Console.WriteLine(Greeting(clock));

                    // Write Greeting here.

                    // A clock for checks: it says the time you give it, and moves only when you call Advance.
                    class FakeClock(DateTimeOffset start) : TimeProvider
                    {
                        private DateTimeOffset _now = start;

                        public override DateTimeOffset GetUtcNow() => _now;

                        public void Advance(TimeSpan time) => _now += time;
                    }
                    """,
                ExpectedOutput = "Good evening, traveller.\nGood morning, traveller.",
                MustContain = ["string Greeting(TimeProvider clock)", "clock.GetUtcNow()"],
                MustNotContain = ["DateTime.Now", "DateTime.UtcNow", "DateTimeOffset.Now", "DateTimeOffset.UtcNow"],
                Hint = "clock.GetUtcNow().Hour is the hour in UTC. Compare it with 12 and return one greeting or the other.",
                Solution = """
                    FakeClock clock = new FakeClock(new DateTimeOffset(2026, 10, 31, 21, 0, 0, TimeSpan.Zero));
                    Console.WriteLine(Greeting(clock));
                    clock.Advance(TimeSpan.FromHours(10));
                    Console.WriteLine(Greeting(clock));

                    string Greeting(TimeProvider clock) =>
                        clock.GetUtcNow().Hour < 12 ? "Good morning, traveller." : "Good evening, traveller.";

                    // A clock for checks: it says the time you give it, and moves only when you call Advance.
                    class FakeClock(DateTimeOffset start) : TimeProvider
                    {
                        private DateTimeOffset _now = start;

                        public override DateTimeOffset GetUtcNow() => _now;

                        public void Advance(TimeSpan time) => _now += time;
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.13.7.e3",
                Tier = ExerciseTier.Core,
                Title = "Watch the draught brew",
                Prompt = """
                    The healing draught takes 90 minutes. `Report` already prints how long it has brewed and whether it's ready. Move the fake clock on with `Advance` between reports, so the program prints:

                    ```
                    After 0 min: still brewing
                    After 60 min: still brewing
                    After 90 min: ready
                    ```
                    """,
                StarterCode = """
                    FakeClock clock = new FakeClock(new DateTimeOffset(2026, 2, 10, 6, 0, 0, TimeSpan.Zero));
                    DateTimeOffset started = clock.GetUtcNow();

                    Report();
                    // Move the clock on 60 minutes and report, then 30 more and report again.

                    void Report()
                    {
                        TimeSpan brewed = clock.GetUtcNow() - started;
                        string state = brewed >= TimeSpan.FromMinutes(90) ? "ready" : "still brewing";
                        Console.WriteLine($"After {brewed.TotalMinutes} min: {state}");
                    }

                    // A clock for checks: it says the time you give it, and moves only when you call Advance.
                    class FakeClock(DateTimeOffset start) : TimeProvider
                    {
                        private DateTimeOffset _now = start;

                        public override DateTimeOffset GetUtcNow() => _now;

                        public void Advance(TimeSpan time) => _now += time;
                    }
                    """,
                ExpectedOutput = "After 0 min: still brewing\nAfter 60 min: still brewing\nAfter 90 min: ready",
                MustContain = ["clock.Advance("],
                MustNotContain = ["After 60", "After 90"],
                Hint = "clock.Advance(TimeSpan.FromMinutes(60)); then Report(); and the same again with 30.",
                Solution = """
                    FakeClock clock = new FakeClock(new DateTimeOffset(2026, 2, 10, 6, 0, 0, TimeSpan.Zero));
                    DateTimeOffset started = clock.GetUtcNow();

                    Report();
                    clock.Advance(TimeSpan.FromMinutes(60));
                    Report();
                    clock.Advance(TimeSpan.FromMinutes(30));
                    Report();

                    void Report()
                    {
                        TimeSpan brewed = clock.GetUtcNow() - started;
                        string state = brewed >= TimeSpan.FromMinutes(90) ? "ready" : "still brewing";
                        Console.WriteLine($"After {brewed.TotalMinutes} min: {state}");
                    }

                    // A clock for checks: it says the time you give it, and moves only when you call Advance.
                    class FakeClock(DateTimeOffset start) : TimeProvider
                    {
                        private DateTimeOffset _now = start;

                        public override DateTimeOffset GetUtcNow() => _now;

                        public void Advance(TimeSpan time) => _now += time;
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.13.7.e4",
                Tier = ExerciseTier.Core,
                Title = "Is the fireball ready?",
                Prompt = "Write `bool IsReady(DateTimeOffset lastUsed, TimeSpan cooldown, TimeProvider clock)`, which is true once at least `cooldown` has passed since `lastUsed`, by the clock. The program should print `Fireball ready: False` twice, then `Fireball ready: True`.",
                StarterCode = """
                    FakeClock clock = new FakeClock(new DateTimeOffset(2026, 3, 1, 20, 0, 0, TimeSpan.Zero));
                    DateTimeOffset lastCast = clock.GetUtcNow();
                    TimeSpan cooldown = TimeSpan.FromSeconds(12);

                    for (int i = 0; i < 3; i++)
                    {
                        Console.WriteLine($"Fireball ready: {IsReady(lastCast, cooldown, clock)}");
                        clock.Advance(TimeSpan.FromSeconds(6));
                    }

                    // Write IsReady here.

                    // A clock for checks: it says the time you give it, and moves only when you call Advance.
                    class FakeClock(DateTimeOffset start) : TimeProvider
                    {
                        private DateTimeOffset _now = start;

                        public override DateTimeOffset GetUtcNow() => _now;

                        public void Advance(TimeSpan time) => _now += time;
                    }
                    """,
                ExpectedOutput = "Fireball ready: False\nFireball ready: False\nFireball ready: True",
                MustContain = ["bool IsReady(DateTimeOffset lastUsed, TimeSpan cooldown, TimeProvider clock)", "clock.GetUtcNow()"],
                MustNotContain = ["True", "False"],
                Hint = "clock.GetUtcNow() - lastUsed is the time since the cast. Compare it with cooldown using >=.",
                Solution = """
                    FakeClock clock = new FakeClock(new DateTimeOffset(2026, 3, 1, 20, 0, 0, TimeSpan.Zero));
                    DateTimeOffset lastCast = clock.GetUtcNow();
                    TimeSpan cooldown = TimeSpan.FromSeconds(12);

                    for (int i = 0; i < 3; i++)
                    {
                        Console.WriteLine($"Fireball ready: {IsReady(lastCast, cooldown, clock)}");
                        clock.Advance(TimeSpan.FromSeconds(6));
                    }

                    bool IsReady(DateTimeOffset lastUsed, TimeSpan cooldown, TimeProvider clock) =>
                        clock.GetUtcNow() - lastUsed >= cooldown;

                    // A clock for checks: it says the time you give it, and moves only when you call Advance.
                    class FakeClock(DateTimeOffset start) : TimeProvider
                    {
                        private DateTimeOffset _now = start;

                        public override DateTimeOffset GetUtcNow() => _now;

                        public void Advance(TimeSpan time) => _now += time;
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.13.7.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Stoneskin wears off",
                Prompt = """
                    Write `string BuffStatus(DateTimeOffset expires, TimeProvider clock)`. While time is left, it returns `Stoneskin: N min left`, with N the total minutes left; after that, `Stoneskin has worn off`. The program should print:

                    ```
                    Stoneskin: 12 min left
                    Stoneskin: 4 min left
                    Stoneskin has worn off
                    ```
                    """,
                StarterCode = """
                    FakeClock clock = new FakeClock(new DateTimeOffset(2026, 6, 1, 9, 0, 0, TimeSpan.Zero));
                    DateTimeOffset expires = clock.GetUtcNow() + TimeSpan.FromMinutes(12);

                    Console.WriteLine(BuffStatus(expires, clock));
                    clock.Advance(TimeSpan.FromMinutes(8));
                    Console.WriteLine(BuffStatus(expires, clock));
                    clock.Advance(TimeSpan.FromMinutes(4));
                    Console.WriteLine(BuffStatus(expires, clock));

                    // Write BuffStatus here.

                    // A clock for checks: it says the time you give it, and moves only when you call Advance.
                    class FakeClock(DateTimeOffset start) : TimeProvider
                    {
                        private DateTimeOffset _now = start;

                        public override DateTimeOffset GetUtcNow() => _now;

                        public void Advance(TimeSpan time) => _now += time;
                    }
                    """,
                ExpectedOutput = "Stoneskin: 12 min left\nStoneskin: 4 min left\nStoneskin has worn off",
                MustContain = ["string BuffStatus(DateTimeOffset expires, TimeProvider clock)", "expires - clock.GetUtcNow()"],
                MustNotContain = ["12 min", "4 min"],
                Hint = "TimeSpan left = expires - clock.GetUtcNow(); is positive while the buff lasts. Exactly zero means it has just worn off.",
                Solution = """
                    FakeClock clock = new FakeClock(new DateTimeOffset(2026, 6, 1, 9, 0, 0, TimeSpan.Zero));
                    DateTimeOffset expires = clock.GetUtcNow() + TimeSpan.FromMinutes(12);

                    Console.WriteLine(BuffStatus(expires, clock));
                    clock.Advance(TimeSpan.FromMinutes(8));
                    Console.WriteLine(BuffStatus(expires, clock));
                    clock.Advance(TimeSpan.FromMinutes(4));
                    Console.WriteLine(BuffStatus(expires, clock));

                    string BuffStatus(DateTimeOffset expires, TimeProvider clock)
                    {
                        TimeSpan left = expires - clock.GetUtcNow();
                        return left > TimeSpan.Zero ? $"Stoneskin: {left.TotalMinutes} min left" : "Stoneskin has worn off";
                    }

                    // A clock for checks: it says the time you give it, and moves only when you call Advance.
                    class FakeClock(DateTimeOffset start) : TimeProvider
                    {
                        private DateTimeOffset _now = start;

                        public override DateTimeOffset GetUtcNow() => _now;

                        public void Advance(TimeSpan time) => _now += time;
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.13.7.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Lamps on the player's clock",
                Prompt = """
                    The town's lamps are lit from 20:00 to 06:00 on the player's own clock. Write `string TownState(TimeProvider clock, TimeZoneInfo zone)`: ask the clock for now, convert it to the zone with `TimeZoneInfo.ConvertTime` (lesson 1.13.5), and return the local time with the format `HH:mm`, then `: the lamps are lit` or `: the market is busy`. The player is in New York, and the program should print:

                    ```
                    19:30: the market is busy
                    20:30: the lamps are lit
                    06:30: the market is busy
                    ```
                    """,
                StarterCode = """
                    FakeClock clock = new FakeClock(new DateTimeOffset(2026, 12, 6, 0, 30, 0, TimeSpan.Zero));
                    TimeZoneInfo zone = TimeZoneInfo.FindSystemTimeZoneById("America/New_York");

                    Console.WriteLine(TownState(clock, zone));
                    clock.Advance(TimeSpan.FromHours(1));
                    Console.WriteLine(TownState(clock, zone));
                    clock.Advance(TimeSpan.FromHours(10));
                    Console.WriteLine(TownState(clock, zone));

                    // Write TownState here.

                    // A clock for checks: it says the time you give it, and moves only when you call Advance.
                    class FakeClock(DateTimeOffset start) : TimeProvider
                    {
                        private DateTimeOffset _now = start;

                        public override DateTimeOffset GetUtcNow() => _now;

                        public void Advance(TimeSpan time) => _now += time;
                    }
                    """,
                ExpectedOutput = "19:30: the market is busy\n20:30: the lamps are lit\n06:30: the market is busy",
                MustContain = ["string TownState(TimeProvider clock, TimeZoneInfo zone)", "TimeZoneInfo.ConvertTime(clock.GetUtcNow(), zone)", ".IsBetween("],
                MustNotContain = ["19:30", "20:30", "06:30", "FromHours(-5)"],
                Hint = "DateTimeOffset local = TimeZoneInfo.ConvertTime(clock.GetUtcNow(), zone); TimeOnly.FromDateTime(local.DateTime) is the time on the player's clock, and IsBetween (lesson 1.13.2) handles the night crossing midnight.",
                Solution = """
                    FakeClock clock = new FakeClock(new DateTimeOffset(2026, 12, 6, 0, 30, 0, TimeSpan.Zero));
                    TimeZoneInfo zone = TimeZoneInfo.FindSystemTimeZoneById("America/New_York");

                    Console.WriteLine(TownState(clock, zone));
                    clock.Advance(TimeSpan.FromHours(1));
                    Console.WriteLine(TownState(clock, zone));
                    clock.Advance(TimeSpan.FromHours(10));
                    Console.WriteLine(TownState(clock, zone));

                    string TownState(TimeProvider clock, TimeZoneInfo zone)
                    {
                        DateTimeOffset local = TimeZoneInfo.ConvertTime(clock.GetUtcNow(), zone);
                        TimeOnly time = TimeOnly.FromDateTime(local.DateTime);
                        string state = time.IsBetween(new TimeOnly(20, 0), new TimeOnly(6, 0)) ? "the lamps are lit" : "the market is busy";
                        return $"{local:HH:mm}: {state}";
                    }

                    // A clock for checks: it says the time you give it, and moves only when you call Advance.
                    class FakeClock(DateTimeOffset start) : TimeProvider
                    {
                        private DateTimeOffset _now = start;

                        public override DateTimeOffset GetUtcNow() => _now;

                        public void Advance(TimeSpan time) => _now += time;
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.13.7.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Welcome back",
                Prompt = "Write `string WelcomeBack(DateTimeOffset lastPlayed, TimeProvider clock)`. When the player was away less than an hour, it returns `Welcome back!`; otherwise `Welcome back! You were away for N hours.`, with N the whole hours away. The program should print `Welcome back!`, then `Welcome back! You were away for 27 hours.`",
                StarterCode = """
                    FakeClock clock = new FakeClock(new DateTimeOffset(2026, 11, 20, 22, 0, 0, TimeSpan.Zero));
                    DateTimeOffset lastPlayed = clock.GetUtcNow();

                    clock.Advance(TimeSpan.FromMinutes(30));
                    Console.WriteLine(WelcomeBack(lastPlayed, clock));
                    clock.Advance(TimeSpan.FromHours(26.5));
                    Console.WriteLine(WelcomeBack(lastPlayed, clock));

                    // Write WelcomeBack here.

                    // A clock for checks: it says the time you give it, and moves only when you call Advance.
                    class FakeClock(DateTimeOffset start) : TimeProvider
                    {
                        private DateTimeOffset _now = start;

                        public override DateTimeOffset GetUtcNow() => _now;

                        public void Advance(TimeSpan time) => _now += time;
                    }
                    """,
                ExpectedOutput = "Welcome back!\nWelcome back! You were away for 27 hours.",
                MustContain = ["string WelcomeBack(DateTimeOffset lastPlayed, TimeProvider clock)", "clock.GetUtcNow() - lastPlayed"],
                MustNotContain = ["27"],
                Hint = "TimeSpan away = clock.GetUtcNow() - lastPlayed; compare it with TimeSpan.FromHours(1). (int)away.TotalHours is the whole hours.",
                Solution = """
                    FakeClock clock = new FakeClock(new DateTimeOffset(2026, 11, 20, 22, 0, 0, TimeSpan.Zero));
                    DateTimeOffset lastPlayed = clock.GetUtcNow();

                    clock.Advance(TimeSpan.FromMinutes(30));
                    Console.WriteLine(WelcomeBack(lastPlayed, clock));
                    clock.Advance(TimeSpan.FromHours(26.5));
                    Console.WriteLine(WelcomeBack(lastPlayed, clock));

                    string WelcomeBack(DateTimeOffset lastPlayed, TimeProvider clock)
                    {
                        TimeSpan away = clock.GetUtcNow() - lastPlayed;
                        if (away < TimeSpan.FromHours(1))
                        {
                            return "Welcome back!";
                        }
                        return $"Welcome back! You were away for {(int)away.TotalHours} hours.";
                    }

                    // A clock for checks: it says the time you give it, and moves only when you call Advance.
                    class FakeClock(DateTimeOffset start) : TimeProvider
                    {
                        private DateTimeOffset _now = start;

                        public override DateTimeOffset GetUtcNow() => _now;

                        public void Advance(TimeSpan time) => _now += time;
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.13.7.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Rested XP",
                Prompt = """
                    While the player is away, Emberfall fills a rested pool: 5% of a level's XP for every full 8 hours away, up to one whole level. Write `int RestedPool(DateTimeOffset loggedOut, int levelXp, TimeProvider clock)`; dividing one TimeSpan by another (lesson 1.13.3) counts the full 8-hour blocks. Then the player kills three bears worth 80 XP each. Each kill earns a rested bonus of half its XP, taken from the pool, but never more than the pool has left. The program should print:

                    ```
                    After 7 h away: 0 rested XP
                    After 16 h away: 10 rested XP
                    After 30 days away: 100 rested XP
                    Bear: 80 XP + 40 rested
                    Bear: 80 XP + 40 rested
                    Bear: 80 XP + 20 rested
                    ```
                    """,
                StarterCode = """
                    FakeClock clock = new FakeClock(new DateTimeOffset(2026, 11, 20, 22, 0, 0, TimeSpan.Zero));
                    DateTimeOffset loggedOut = clock.GetUtcNow();
                    int levelXp = 100;
                    int bearXp = 80;

                    clock.Advance(TimeSpan.FromHours(7));
                    Console.WriteLine($"After 7 h away: {RestedPool(loggedOut, levelXp, clock)} rested XP");
                    clock.Advance(TimeSpan.FromHours(9));
                    Console.WriteLine($"After 16 h away: {RestedPool(loggedOut, levelXp, clock)} rested XP");
                    clock.Advance(TimeSpan.FromDays(30) - TimeSpan.FromHours(16));
                    int pool = RestedPool(loggedOut, levelXp, clock);
                    Console.WriteLine($"After 30 days away: {pool} rested XP");

                    // Kill three bears, spending the pool on rested bonuses.

                    // Write RestedPool here.

                    // A clock for checks: it says the time you give it, and moves only when you call Advance.
                    class FakeClock(DateTimeOffset start) : TimeProvider
                    {
                        private DateTimeOffset _now = start;

                        public override DateTimeOffset GetUtcNow() => _now;

                        public void Advance(TimeSpan time) => _now += time;
                    }
                    """,
                ExpectedOutput = "After 7 h away: 0 rested XP\nAfter 16 h away: 10 rested XP\nAfter 30 days away: 100 rested XP\nBear: 80 XP + 40 rested\nBear: 80 XP + 40 rested\nBear: 80 XP + 20 rested",
                MustContain = ["int RestedPool(DateTimeOffset loggedOut, int levelXp, TimeProvider clock)", "clock.GetUtcNow() - loggedOut", "Math.Min("],
                MustNotContain = ["+ 40", "+ 20", "DateTime.Now", "DateTimeOffset.UtcNow"],
                Hint = "In RestedPool: TimeSpan away = clock.GetUtcNow() - loggedOut; int blocks = (int)(away / TimeSpan.FromHours(8)); each block is levelXp * 5 / 100, and Math.Min keeps the total at most levelXp. For each bear, the bonus is Math.Min(bearXp / 2, pool); take it off the pool before printing.",
                Solution = """
                    FakeClock clock = new FakeClock(new DateTimeOffset(2026, 11, 20, 22, 0, 0, TimeSpan.Zero));
                    DateTimeOffset loggedOut = clock.GetUtcNow();
                    int levelXp = 100;
                    int bearXp = 80;

                    clock.Advance(TimeSpan.FromHours(7));
                    Console.WriteLine($"After 7 h away: {RestedPool(loggedOut, levelXp, clock)} rested XP");
                    clock.Advance(TimeSpan.FromHours(9));
                    Console.WriteLine($"After 16 h away: {RestedPool(loggedOut, levelXp, clock)} rested XP");
                    clock.Advance(TimeSpan.FromDays(30) - TimeSpan.FromHours(16));
                    int pool = RestedPool(loggedOut, levelXp, clock);
                    Console.WriteLine($"After 30 days away: {pool} rested XP");

                    for (int i = 0; i < 3; i++)
                    {
                        int bonus = Math.Min(bearXp / 2, pool);
                        pool -= bonus;
                        Console.WriteLine($"Bear: {bearXp} XP + {bonus} rested");
                    }

                    int RestedPool(DateTimeOffset loggedOut, int levelXp, TimeProvider clock)
                    {
                        TimeSpan away = clock.GetUtcNow() - loggedOut;
                        int blocks = (int)(away / TimeSpan.FromHours(8));
                        return Math.Min(blocks * levelXp * 5 / 100, levelXp);
                    }

                    // A clock for checks: it says the time you give it, and moves only when you call Advance.
                    class FakeClock(DateTimeOffset start) : TimeProvider
                    {
                        private DateTimeOffset _now = start;

                        public override DateTimeOffset GetUtcNow() => _now;

                        public void Advance(TimeSpan time) => _now += time;
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.13.7.d1",
                Prompt = "The fake clock is set to 21:00 on 31 October 2026, so this should print `Saved 2026-10-31 21:00`. It prints the real date and time instead, with no error.",
                BrokenCode = """
                    FakeClock clock = new FakeClock(new DateTimeOffset(2026, 10, 31, 21, 0, 0, TimeSpan.Zero));
                    Console.WriteLine(SaveStamp(clock));

                    string SaveStamp(TimeProvider clock) => $"Saved {DateTimeOffset.UtcNow:yyyy-MM-dd HH:mm}";

                    // A clock for checks: it says the time you give it, and moves only when you call Advance.
                    class FakeClock(DateTimeOffset start) : TimeProvider
                    {
                        private DateTimeOffset _now = start;

                        public override DateTimeOffset GetUtcNow() => _now;

                        public void Advance(TimeSpan time) => _now += time;
                    }
                    """,
                ExpectedOutput = "Saved 2026-10-31 21:00",
                Hint = "SaveStamp is handed a clock, then ignores it and reads the real one. Ask the clock it was given.",
                Solution = """
                    FakeClock clock = new FakeClock(new DateTimeOffset(2026, 10, 31, 21, 0, 0, TimeSpan.Zero));
                    Console.WriteLine(SaveStamp(clock));

                    string SaveStamp(TimeProvider clock) => $"Saved {clock.GetUtcNow():yyyy-MM-dd HH:mm}";

                    // A clock for checks: it says the time you give it, and moves only when you call Advance.
                    class FakeClock(DateTimeOffset start) : TimeProvider
                    {
                        private DateTimeOffset _now = start;

                        public override DateTimeOffset GetUtcNow() => _now;

                        public void Advance(TimeSpan time) => _now += time;
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "1.13.7.d2",
                Prompt = "This clock moves on a second every time it's asked, as a real clock does between two reads. The stamp should be `2026-12-31 23:59:59`, but it prints `2026-12-31 00:00:00`: the date from one moment and the time from the next.",
                BrokenCode = """
                    TickingClock clock = new TickingClock(new DateTimeOffset(2026, 12, 31, 23, 59, 59, TimeSpan.Zero));
                    Console.WriteLine(Stamp(clock));

                    string Stamp(TimeProvider clock)
                    {
                        string date = clock.GetUtcNow().ToString("yyyy-MM-dd");
                        string time = clock.GetUtcNow().ToString("HH:mm:ss");
                        return $"{date} {time}";
                    }

                    // A clock that moves on one second every time it's asked.
                    class TickingClock(DateTimeOffset start) : TimeProvider
                    {
                        private DateTimeOffset _now = start;

                        public override DateTimeOffset GetUtcNow()
                        {
                            DateTimeOffset now = _now;
                            _now = _now.AddSeconds(1);
                            return now;
                        }
                    }
                    """,
                ExpectedOutput = "2026-12-31 23:59:59",
                Hint = "Each GetUtcNow() is a new question with a new answer. Ask once, keep the answer in a variable, and format that.",
                Solution = """
                    TickingClock clock = new TickingClock(new DateTimeOffset(2026, 12, 31, 23, 59, 59, TimeSpan.Zero));
                    Console.WriteLine(Stamp(clock));

                    string Stamp(TimeProvider clock)
                    {
                        DateTimeOffset now = clock.GetUtcNow();
                        return $"{now:yyyy-MM-dd} {now:HH:mm:ss}";
                    }

                    // A clock that moves on one second every time it's asked.
                    class TickingClock(DateTimeOffset start) : TimeProvider
                    {
                        private DateTimeOffset _now = start;

                        public override DateTimeOffset GetUtcNow()
                        {
                            DateTimeOffset now = _now;
                            _now = _now.AddSeconds(1);
                            return now;
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "1.13.7.d3",
                Prompt = "The real clock always answers in UTC, so this should print `Offset: 00:00:00`. The compiler says **CS0144**: Cannot create an instance of the abstract type or interface.",
                BrokenCode = """
                    TimeProvider clock = new TimeProvider();
                    Console.WriteLine($"Offset: {clock.GetUtcNow().Offset}");
                    """,
                ExpectedOutput = "Offset: 00:00:00",
                Hint = "TimeProvider is only the idea of a clock. The real clock is already made for you, as a static property of TimeProvider.",
                Solution = """
                    TimeProvider clock = TimeProvider.System;
                    Console.WriteLine($"Offset: {clock.GetUtcNow().Offset}");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Why is `if (DateTime.Now.Hour >= 22)` inside game logic hard to check?",
                null,
                ["The answer depends on when the check runs", "DateTime.Now is too slow", "Hour can't be compared with 22", "It doesn't compile in a method"],
                0,
                "A check must give the same answer every run. Pass the time in, or pass a clock."),
            new QuizQuestion(
                "What is `TimeProvider.System`?",
                null,
                ["The real clock, as a TimeProvider", "A fake clock for checks", "The phone's time zone", "A TimeSpan since the program started"],
                0,
                "Pass it where the game really runs, and a fake clock in checks."),
            new QuizQuestion(
                "What does `clock.GetUtcNow()` return?",
                null,
                ["A DateTimeOffset for now, in UTC", "A DateTime for now, in the phone's zone", "A TimeSpan since midnight", "The number of ticks since 1970"],
                0,
                "It's now with offset +00:00. GetLocalNow converts it with the clock's local zone."),
            new QuizQuestion(
                "Why read `clock.GetUtcNow()` once per decision?",
                null,
                ["A real clock moves between reads, so two reads can disagree", "Each read costs a lot of memory", "The second read always throws", "TimeProvider only answers once"],
                0,
                "Read it into a variable and use that, so the date and time in one decision belong to the same moment."),
        ],
        RecapCards =
        [
            new RecapCard("1.13.7.c1", "How do you make time-based code testable?", "Pass the time in as a parameter, or pass a TimeProvider clock and ask it with GetUtcNow(). Never read DateTime.Now inside the logic."),
            new RecapCard("1.13.7.c2", "Which TimeProvider is the real clock?", "TimeProvider.System. The game passes it in; checks pass a fake clock instead."),
            new RecapCard("1.13.7.c3", "What can a fake clock do that the real one can't?", "Say any time you choose, stay still between reads, and jump ahead with Advance, so hours of waiting take no time."),
            new RecapCard("1.13.7.c4", "How do you measure how long code takes?", "long start = clock.GetTimestamp(); then clock.GetElapsedTime(start) gives a TimeSpan."),
        ],
    };

    private static LessonContent CommonDateBugs() => new()
    {
        LessonId = "1.13.8",
        Concept = """
            Date bugs are sneaky. Most of them compile without a murmur and give an answer that looks right, until the last day of a month, a leap year, the night the clocks change, or a phone in another country. This lesson gathers the classics in one place, so you can spot them on sight.

            Think of a pilot's checklist. Nobody thinks the items on it are hard; each one is there because somebody, once, forgot it. Run through this list whenever your code touches dates.

            **The checklist:**

            1. **Throwing the answer away.** `date.AddDays(1);` on a line of its own changes nothing, because dates never change. Keep the result (lesson 1.13.1).
            2. **Parts for totals.** `span.Minutes` runs from 0 to 59; `span.TotalMinutes` counts them all (lesson 1.13.3).
            3. **Wrong letters.** `mm` is minutes and `MM` months, `hh` is the 12-hour clock and `HH` the 24-hour one, and `YYYY` isn't a format at all (lesson 1.13.6).
            4. **The inclusive end day.** A festival "from 1 to 3 December" lasts until the *end* of the 3rd, but `new DateTime(2026, 12, 3)` is the *start* of the 3rd, at midnight. `moment <= lastDay` misses everything on the last day after midnight. Compare with the start of the next day instead: `moment < lastDay.AddDays(1)`.
            5. **Elapsed days and calendar days.** `(fair - now).Days` counts whole 24-hour stretches, so from 23:00 tonight to 01:00 tomorrow it's 0. To count calendar days, subtract the dates: `(fair.Date - now.Date).Days`, or `DayNumber` with DateOnly.
            6. **Ages and anniversaries.** `today.Year - born.Year` is one too many until this year's birthday comes round. Take one off when `born.AddYears(age) > today`.
            7. **Leap days.** `new DateOnly(year, 2, 29)` throws in three years out of four. `AddYears` moves 29 February to the 28th when it has to.
            8. **Chained months.** `day.AddMonths(1).AddMonths(1)` can lose the 31st in a short month and never get it back. Add from the original date: `first.AddMonths(i)`.
            9. **A day isn't always 24 hours.** On a local clock, the day the clocks go forward has 23 hours, and the day they go back has 25. "Same time tomorrow" means `AddDays(1)` on the local reading; "how long did it really take" means subtracting UTC moments (lesson 1.13.5).
            10. **Reading the clock twice.** Two reads can land either side of midnight. Read once per decision (lesson 1.13.7).
            11. **Clock readings from different places.** Comparing DateTimes from different zones compares readings, not moments. Use DateTimeOffset (lesson 1.13.4).

            **The exceptions you'll meet:**

            - **ArgumentOutOfRangeException**: a date that doesn't exist, such as 29 February 2026 or month 13.
            - **FormatException**: text that doesn't match the layout, or an unquoted colon in a TimeSpan format.
            - **ArgumentException**: converting a clock reading from the hour that's skipped when clocks go forward.

            The rest of the list throws nothing at all, which is what makes it dangerous.
            """,
        UnderTheHood = """
            **Why dates are hard.** Ticks are perfectly regular, but the calendar on top of them isn't. Months have 28 to 31 days, leap years follow the Gregorian rule (lesson 1.13.1), and summer time follows the law of each country (lesson 1.13.5). Almost every bug in the checklist is a place where code assumed something regular: that months are the same length, that days have 24 hours, that a year always has a 29 February, that everyone's clock reads the same.

            **Calendar maths and time maths.** `AddDays(1)` on a DateTime adds exactly 24 hours of ticks; the DateTime knows nothing about zones. On a local clock reading, that's what people mean by "tomorrow, same time", and converting to UTC afterwards gives the right moment even across a change of clocks. Adding 24 hours to a UTC moment is a different question: it's 24 real hours later, which a local clock might show as an hour earlier or later on a change night. Both are correct; decide which question you're asking.

            **Half-open ranges.** The safest way to describe a stretch of time is **half-open**: the start is included and the end isn't. `TimeOnly.IsBetween` works that way (lesson 1.13.2), and so does `moment < lastDay.AddDays(1)`. Half-open ranges fit together with no gaps and no overlaps: one day ends exactly where the next begins, and a moment at midnight belongs to exactly one of them.

            **How AddYears and AddMonths decide.** They change the year or month, keep the day of the month, and if that day doesn't exist in the new month, use the month's last day instead. That's the whole rule, and it explains both 29 February becoming 28 February and 31 January becoming 28 February.

            **"Never" isn't a date.** An unset DateTime field holds midnight at the start of 1 January in the year 1, `DateTime.MinValue`. Code that uses it to mean "never" ends up printing the year 1 to players. Unit 2.13 shows nullable types, which can say "no date" honestly.

            **Test the edges.** When you check date code, try the 31st of a month, 28 and 29 February, 31 December into 1 January, midnight, the last moment of a range, and the two nights a year the clocks change. A fake clock (lesson 1.13.7) makes every one of those a single line.
            """,
        Examples =
        [
            new WorkedExample(
                "The inclusive end day",
                """
                DateTime first = new DateTime(2026, 12, 1);
                DateTime last = new DateTime(2026, 12, 3);
                DateTime[] visits =
                [
                    new DateTime(2026, 12, 3, 0, 0, 0),
                    new DateTime(2026, 12, 3, 18, 30, 0),
                    new DateTime(2026, 12, 4, 9, 0, 0),
                ];

                foreach (DateTime visit in visits)
                {
                    bool wrong = visit >= first && visit <= last;
                    bool right = visit >= first && visit < last.AddDays(1);
                    Console.WriteLine($"{visit:d MMM HH:mm}: wrong check {wrong}, right check {right}");
                }
                """,
                """
                The festival runs from 1 to 3 December, all day on the 3rd.

                - At midnight on the 3rd, both checks say `True`.
                - At 18:30 on the 3rd, `visit <= last` says `False`, because `last` is midnight at the start of the day. The half-open check says `True`.
                - On the 4th, both say `False`.

                The wrong check only fails for times after midnight on the last day, which is why it can survive for a long time unnoticed.
                """),
            new WorkedExample(
                "How old is the companion?",
                """
                DateOnly born = new DateOnly(2001, 9, 15);
                DateOnly[] days = [new DateOnly(2026, 9, 14), new DateOnly(2026, 9, 15)];

                foreach (DateOnly today in days)
                {
                    int naive = today.Year - born.Year;

                    int age = today.Year - born.Year;
                    if (born.AddYears(age) > today)
                    {
                        age--;
                    }

                    Console.WriteLine($"{today:d MMM yyyy}: naive {naive}, real {age}");
                }
                """,
                """
                Subtracting years counts the birthday before it has happened.

                - The day before the birthday: `14 Sep 2026: naive 25, real 24`. `born.AddYears(25)` is 15 September 2026, still to come, so one comes off.
                - On the birthday itself: `15 Sep 2026: naive 25, real 25`.

                Try a companion born on 29 February. `AddYears` lands on 28 February in ordinary years, so their age goes up on the 28th.
                """),
            new WorkedExample(
                "Leap-day anniversaries",
                """
                DateOnly founded = new DateOnly(2028, 2, 29);

                for (int years = 1; years <= 4; years++)
                {
                    DateOnly feast = founded.AddYears(years);
                    Console.WriteLine($"Feast {years}: {feast:ddd d MMM yyyy}");
                }
                """,
                """
                The Leap Guild was founded on 29 February 2028, and feasts every year.

                - `Feast 1: Wed 28 Feb 2029`, `Feast 2: Thu 28 Feb 2030` and `Feast 3: Fri 28 Feb 2031`: no 29th, so `AddYears` uses the last day of February.
                - `Feast 4: Sun 29 Feb 2032`, a leap year again.

                Write `new DateOnly(2028 + years, 2, 29)` instead and the program crashes on the first feast with an ArgumentOutOfRangeException.
                """),
            new WorkedExample(
                "Days that aren't 24 hours",
                """
                TimeZoneInfo london = TimeZoneInfo.FindSystemTimeZoneById("Europe/London");
                DateTime[] days = [new DateTime(2026, 3, 28), new DateTime(2026, 3, 29), new DateTime(2026, 10, 25)];

                foreach (DateTime day in days)
                {
                    DateTime start = TimeZoneInfo.ConvertTimeToUtc(day, london);
                    DateTime end = TimeZoneInfo.ConvertTimeToUtc(day.AddDays(1), london);
                    Console.WriteLine($"{day:d MMM}: {(end - start).TotalHours} hours");
                }
                """,
                """
                From one local midnight to the next, measured in real time.

                - An ordinary day: `28 Mar: 24 hours`.
                - The clocks go forward: `29 Mar: 23 hours`.
                - The clocks go back: `25 Oct: 25 hours`.

                Subtract `day.AddDays(1) - day` without converting and every answer is 24, because the clock readings know nothing about the zone.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                DateTime lastDay = new DateTime(2026, 12, 3);
                DateTime visit = new DateTime(2026, 12, 3, 10, 0, 0);
                Console.WriteLine(visit <= lastDay);
                """,
                "What does this print?",
                ["False", "True", "It depends on the phone's time zone", "Nothing: it doesn't compile"],
                0,
                "lastDay is midnight at the start of 3 December, and 10:00 is later than that."),
            new PredictQuestion(
                """
                DateOnly born = new DateOnly(2000, 12, 31);
                DateOnly today = new DateOnly(2026, 1, 1);
                Console.WriteLine(today.Year - born.Year);
                """,
                "What does this print?",
                ["26", "25", "27", "1"],
                0,
                "It prints 26, but the real age is 25: the birthday in 2026 hasn't come yet. That's why the age needs the AddYears check."),
            new PredictQuestion(
                """
                DateOnly day = new DateOnly(2026, 1, 31);
                Console.WriteLine(day.AddMonths(1).AddMonths(1).Day);
                """,
                "What does this print?",
                ["28", "31", "30", "29"],
                0,
                "The first step lands on 28 February, and the second keeps the 28th: 28 March. day.AddMonths(2) would give 31 March."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.13.8.e1",
                Tier = ExerciseTier.Core,
                Title = "The festival's last day",
                Prompt = "The festival runs from 1 to 3 December, all day on the 3rd, but this check misses the evening of the 3rd. Compare with the start of the next day instead, so the program prints `30 Nov 23:00: no festival`, `3 Dec 18:30: festival` and `4 Dec 00:00: no festival`.",
                StarterCode = """
                    DateTime first = new DateTime(2026, 12, 1);
                    DateTime last = new DateTime(2026, 12, 3);
                    DateTime[] visits = [new DateTime(2026, 11, 30, 23, 0, 0), new DateTime(2026, 12, 3, 18, 30, 0), new DateTime(2026, 12, 4, 0, 0, 0)];

                    foreach (DateTime visit in visits)
                    {
                        bool during = visit >= first && visit <= last;
                        Console.WriteLine($"{visit:d MMM HH:mm}: {(during ? "festival" : "no festival")}");
                    }
                    """,
                ExpectedOutput = "30 Nov 23:00: no festival\n3 Dec 18:30: festival\n4 Dec 00:00: no festival",
                MustContain = ["last.AddDays(1)"],
                MustNotContain = ["<= last"],
                Hint = "last is midnight at the start of the 3rd. The festival ends where the 4th begins, so the end check is visit < last.AddDays(1).",
                Solution = """
                    DateTime first = new DateTime(2026, 12, 1);
                    DateTime last = new DateTime(2026, 12, 3);
                    DateTime[] visits = [new DateTime(2026, 11, 30, 23, 0, 0), new DateTime(2026, 12, 3, 18, 30, 0), new DateTime(2026, 12, 4, 0, 0, 0)];

                    foreach (DateTime visit in visits)
                    {
                        bool during = visit >= first && visit < last.AddDays(1);
                        Console.WriteLine($"{visit:d MMM HH:mm}: {(during ? "festival" : "no festival")}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.13.8.e2",
                Tier = ExerciseTier.Core,
                Title = "How old is Bram?",
                Prompt = "Write `int Age(DateOnly born, DateOnly today)`, which subtracts the years and takes one off when this year's birthday is still to come, using `AddYears`. The program should print `On 19 Jun 2026, Bram is 27` and `On 20 Jun 2026, Bram is 28`.",
                StarterCode = """
                    DateOnly born = new DateOnly(1998, 6, 20);
                    DateOnly[] days = [new DateOnly(2026, 6, 19), new DateOnly(2026, 6, 20)];

                    foreach (DateOnly today in days)
                    {
                        Console.WriteLine($"On {today:d MMM yyyy}, Bram is {Age(born, today)}");
                    }

                    // Write Age here.
                    """,
                ExpectedOutput = "On 19 Jun 2026, Bram is 27\nOn 20 Jun 2026, Bram is 28",
                MustContain = ["int Age(DateOnly born, DateOnly today)", "born.AddYears("],
                MustNotContain = ["27", "28"],
                Hint = "int age = today.Year - born.Year; then if born.AddYears(age) > today, the birthday hasn't happened yet this year, so age--.",
                Solution = """
                    DateOnly born = new DateOnly(1998, 6, 20);
                    DateOnly[] days = [new DateOnly(2026, 6, 19), new DateOnly(2026, 6, 20)];

                    foreach (DateOnly today in days)
                    {
                        Console.WriteLine($"On {today:d MMM yyyy}, Bram is {Age(born, today)}");
                    }

                    int Age(DateOnly born, DateOnly today)
                    {
                        int age = today.Year - born.Year;
                        if (born.AddYears(age) > today)
                        {
                            age--;
                        }
                        return age;
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.13.8.e3",
                Tier = ExerciseTier.Core,
                Title = "The guild's paydays",
                Prompt = "The guild pays on the 31st, or on the month's last day when it's shorter. Chaining `AddMonths` loses the 31st after February. Work out each payday from `first` with `first.AddMonths(i)`, so the program prints `Payday: 31 Jan`, `Payday: 28 Feb`, `Payday: 31 Mar` and `Payday: 30 Apr`.",
                StarterCode = """
                    DateOnly first = new DateOnly(2026, 1, 31);
                    DateOnly payday = first;

                    for (int i = 0; i < 4; i++)
                    {
                        Console.WriteLine($"Payday: {payday:d MMM}");
                        payday = payday.AddMonths(1);
                    }
                    """,
                ExpectedOutput = "Payday: 31 Jan\nPayday: 28 Feb\nPayday: 31 Mar\nPayday: 30 Apr",
                MustContain = ["first.AddMonths(i)"],
                MustNotContain = ["payday.AddMonths("],
                Hint = "Inside the loop, DateOnly payday = first.AddMonths(i); each payday starts again from 31 January.",
                Solution = """
                    DateOnly first = new DateOnly(2026, 1, 31);

                    for (int i = 0; i < 4; i++)
                    {
                        DateOnly payday = first.AddMonths(i);
                        Console.WriteLine($"Payday: {payday:d MMM}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.13.8.e4",
                Tier = ExerciseTier.Core,
                Title = "The founding feast",
                Prompt = "The guild was founded on 29 February 2028, and this crashes with an **ArgumentOutOfRangeException** in 2029, which has no 29 February. Work out each feast with `founded.AddYears`, so the program prints `Founding feast: 28 Feb 2029`, `28 Feb 2030`, `28 Feb 2031` and `29 Feb 2032`, each after `Founding feast: `.",
                StarterCode = """
                    DateOnly founded = new DateOnly(2028, 2, 29);

                    for (int year = 2029; year <= 2032; year++)
                    {
                        DateOnly feast = new DateOnly(year, 2, 29);
                        Console.WriteLine($"Founding feast: {feast:d MMM yyyy}");
                    }
                    """,
                ExpectedOutput = "Founding feast: 28 Feb 2029\nFounding feast: 28 Feb 2030\nFounding feast: 28 Feb 2031\nFounding feast: 29 Feb 2032",
                MustContain = ["founded.AddYears("],
                MustNotContain = ["new DateOnly(year"],
                Hint = "The feast in a given year is founded.AddYears(year - founded.Year).",
                Solution = """
                    DateOnly founded = new DateOnly(2028, 2, 29);

                    for (int year = 2029; year <= 2032; year++)
                    {
                        DateOnly feast = founded.AddYears(year - founded.Year);
                        Console.WriteLine($"Founding feast: {feast:d MMM yyyy}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.13.8.e5",
                Tier = ExerciseTier.Stretch,
                Title = "The morning bell",
                Prompt = """
                    The inn's bell rings at 09:00 every morning on the player's clock in London. This adds 24 hours to a UTC moment, so after the clocks go forward on 29 March it rings at 10:00 local time. Instead, add days to the local reading with `AddDays`, then convert each ring with `TimeZoneInfo.ConvertTimeToUtc`. The program should print:

                    ```
                    2026-03-28 09:00 UTC
                    2026-03-29 08:00 UTC
                    2026-03-30 08:00 UTC
                    ```
                    """,
                StarterCode = """
                    TimeZoneInfo london = TimeZoneInfo.FindSystemTimeZoneById("Europe/London");
                    DateTime ring = TimeZoneInfo.ConvertTimeToUtc(new DateTime(2026, 3, 28, 9, 0, 0), london);

                    for (int i = 0; i < 3; i++)
                    {
                        Console.WriteLine($"{ring:yyyy-MM-dd HH:mm} UTC");
                        ring = ring.AddHours(24);
                    }
                    """,
                ExpectedOutput = "2026-03-28 09:00 UTC\n2026-03-29 08:00 UTC\n2026-03-30 08:00 UTC",
                MustContain = [".AddDays(i)", "TimeZoneInfo.ConvertTimeToUtc("],
                MustNotContain = ["AddHours(24)", "08:00"],
                Hint = "Keep the first ring as a local reading, new DateTime(2026, 3, 28, 9, 0, 0). In the loop, add i days to it, then convert that to UTC with the London zone.",
                Solution = """
                    TimeZoneInfo london = TimeZoneInfo.FindSystemTimeZoneById("Europe/London");
                    DateTime firstRing = new DateTime(2026, 3, 28, 9, 0, 0);

                    for (int i = 0; i < 3; i++)
                    {
                        DateTime local = firstRing.AddDays(i);
                        DateTime utc = TimeZoneInfo.ConvertTimeToUtc(local, london);
                        Console.WriteLine($"{utc:yyyy-MM-dd HH:mm} UTC");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.13.8.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Today, tomorrow or later",
                Prompt = """
                    Write `string Countdown(DateTime now, DateTime fair)`, which counts calendar days by subtracting the `.Date` parts, and returns `today` for 0, `tomorrow` for 1, and `in N days` otherwise. Subtracting the moments themselves would count whole 24-hour stretches, and say 0 for the first line. The program should print:

                    ```
                    20 Dec 18:00: tomorrow
                    21 Dec 08:00: today
                    18 Dec 23:00: in 3 days
                    ```
                    """,
                StarterCode = """
                    DateTime fair = new DateTime(2026, 12, 21, 9, 0, 0);
                    DateTime[] moments = [new DateTime(2026, 12, 20, 18, 0, 0), new DateTime(2026, 12, 21, 8, 0, 0), new DateTime(2026, 12, 18, 23, 0, 0)];

                    foreach (DateTime now in moments)
                    {
                        Console.WriteLine($"{now:d MMM HH:mm}: {Countdown(now, fair)}");
                    }

                    // Write Countdown here.
                    """,
                ExpectedOutput = "20 Dec 18:00: tomorrow\n21 Dec 08:00: today\n18 Dec 23:00: in 3 days",
                MustContain = ["string Countdown(DateTime now, DateTime fair)", "fair.Date - now.Date"],
                MustNotContain = ["in 3 days"],
                Hint = "int days = (fair.Date - now.Date).Days; then a switch expression (lesson 1.7.6) with arms for 0, 1 and _.",
                Solution = """
                    DateTime fair = new DateTime(2026, 12, 21, 9, 0, 0);
                    DateTime[] moments = [new DateTime(2026, 12, 20, 18, 0, 0), new DateTime(2026, 12, 21, 8, 0, 0), new DateTime(2026, 12, 18, 23, 0, 0)];

                    foreach (DateTime now in moments)
                    {
                        Console.WriteLine($"{now:d MMM HH:mm}: {Countdown(now, fair)}");
                    }

                    string Countdown(DateTime now, DateTime fair)
                    {
                        int days = (fair.Date - now.Date).Days;
                        return days switch
                        {
                            0 => "today",
                            1 => "tomorrow",
                            _ => $"in {days} days",
                        };
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.13.8.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Paying the night watch",
                Prompt = """
                    Guards are paid 2 gold for every real hour of a night watch, from 22:00 to 06:00 on London's clocks. Subtracting the clock readings says every watch is 8 hours, but two of these nights include a change of clocks. Convert the start and end of each watch with `TimeZoneInfo.ConvertTimeToUtc` before subtracting. The program should print:

                    ```
                    Night of 28 Mar: 7 hours, 14 gold
                    Night of 24 Oct: 9 hours, 18 gold
                    Night of 1 Dec: 8 hours, 16 gold
                    ```
                    """,
                StarterCode = """
                    TimeZoneInfo london = TimeZoneInfo.FindSystemTimeZoneById("Europe/London");
                    DateTime[] nights = [new DateTime(2026, 3, 28), new DateTime(2026, 10, 24), new DateTime(2026, 12, 1)];
                    int goldPerHour = 2;

                    foreach (DateTime night in nights)
                    {
                        DateTime start = night.AddHours(22);
                        DateTime end = night.AddDays(1).AddHours(6);
                        double hours = (end - start).TotalHours;
                        Console.WriteLine($"Night of {night:d MMM}: {hours} hours, {hours * goldPerHour} gold");
                    }
                    """,
                ExpectedOutput = "Night of 28 Mar: 7 hours, 14 gold\nNight of 24 Oct: 9 hours, 18 gold\nNight of 1 Dec: 8 hours, 16 gold",
                MustContain = ["TimeZoneInfo.ConvertTimeToUtc(night.AddHours(22), london)"],
                MustNotContain = ["7 hours", "14 gold", "18 gold"],
                Hint = "Wrap both readings: DateTime start = TimeZoneInfo.ConvertTimeToUtc(night.AddHours(22), london); and the same for the end. UTC moments subtract to real hours.",
                Solution = """
                    TimeZoneInfo london = TimeZoneInfo.FindSystemTimeZoneById("Europe/London");
                    DateTime[] nights = [new DateTime(2026, 3, 28), new DateTime(2026, 10, 24), new DateTime(2026, 12, 1)];
                    int goldPerHour = 2;

                    foreach (DateTime night in nights)
                    {
                        DateTime start = TimeZoneInfo.ConvertTimeToUtc(night.AddHours(22), london);
                        DateTime end = TimeZoneInfo.ConvertTimeToUtc(night.AddDays(1).AddHours(6), london);
                        double hours = (end - start).TotalHours;
                        Console.WriteLine($"Night of {night:d MMM}: {hours} hours, {hours * goldPerHour} gold");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.13.8.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Bug hunt on the quest board",
                Prompt = """
                    The quest board has four date bugs from this lesson's checklist: a wrong format letter, a result thrown away, an inclusive end day, and elapsed days where calendar days are wanted. A quest is open from the start of its first day to the end of its last day, and "opens in N days" counts calendar days. Fix all four, so the program prints:

                    ```
                    Board read at 2026-07-12 15:45
                    Wolves at the mill: 10 Jul to 12 Jul, open
                    The drowned bell: 12 Jul to 12 Jul, open
                    Smugglers' cove: 14 Jul to 18 Jul, opens in 2 days
                    ```
                    """,
                StarterCode = """
                    DateTime now = new DateTime(2026, 7, 12, 15, 45, 0);
                    string[] quests = ["Wolves at the mill", "The drowned bell", "Smugglers' cove"];
                    DateTime[] starts = [new DateTime(2026, 7, 10), new DateTime(2026, 7, 12), new DateTime(2026, 7, 14)];
                    int[] lengths = [3, 1, 5];

                    Console.WriteLine($"Board read at {now:yyyy-mm-dd HH:mm}");
                    for (int i = 0; i < quests.Length; i++)
                    {
                        DateTime lastDay = starts[i];
                        lastDay.AddDays(lengths[i] - 1);

                        string state;
                        if (now >= starts[i] && now <= lastDay)
                        {
                            state = "open";
                        }
                        else if (now < starts[i])
                        {
                            state = $"opens in {(starts[i] - now).Days} days";
                        }
                        else
                        {
                            state = "closed";
                        }

                        Console.WriteLine($"{quests[i]}: {starts[i]:d MMM} to {lastDay:d MMM}, {state}");
                    }
                    """,
                ExpectedOutput = "Board read at 2026-07-12 15:45\nWolves at the mill: 10 Jul to 12 Jul, open\nThe drowned bell: 12 Jul to 12 Jul, open\nSmugglers' cove: 14 Jul to 18 Jul, opens in 2 days",
                MustContain = ["yyyy-MM-dd HH:mm", "lastDay = starts[i].AddDays(", "lastDay.AddDays(1)", "now.Date"],
                MustNotContain = ["<= lastDay"],
                Hint = "Check each line against the checklist: MM or mm? Is AddDays's answer kept? Does <= lastDay cover the afternoon of the last day? And does (starts[i] - now).Days count calendar days?",
                Solution = """
                    DateTime now = new DateTime(2026, 7, 12, 15, 45, 0);
                    string[] quests = ["Wolves at the mill", "The drowned bell", "Smugglers' cove"];
                    DateTime[] starts = [new DateTime(2026, 7, 10), new DateTime(2026, 7, 12), new DateTime(2026, 7, 14)];
                    int[] lengths = [3, 1, 5];

                    Console.WriteLine($"Board read at {now:yyyy-MM-dd HH:mm}");
                    for (int i = 0; i < quests.Length; i++)
                    {
                        DateTime lastDay = starts[i].AddDays(lengths[i] - 1);

                        string state;
                        if (now >= starts[i] && now < lastDay.AddDays(1))
                        {
                            state = "open";
                        }
                        else if (now < starts[i])
                        {
                            state = $"opens in {(starts[i] - now.Date).Days} days";
                        }
                        else
                        {
                            state = "closed";
                        }

                        Console.WriteLine($"{quests[i]}: {starts[i]:d MMM} to {lastDay:d MMM}, {state}");
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.13.8.d1",
                Prompt = "The ferry pass is valid until the end of 5 May, so boarding that afternoon should print `Pass accepted`. It prints `Pass expired`, with no error.",
                BrokenCode = """
                    DateTime validUntil = new DateTime(2026, 5, 5);
                    DateTime boarding = new DateTime(2026, 5, 5, 14, 0, 0);
                    Console.WriteLine(boarding <= validUntil ? "Pass accepted" : "Pass expired");
                    """,
                ExpectedOutput = "Pass accepted",
                Hint = "validUntil is midnight at the start of 5 May. The pass really runs until the start of the next day.",
                Solution = """
                    DateTime validUntil = new DateTime(2026, 5, 5);
                    DateTime boarding = new DateTime(2026, 5, 5, 14, 0, 0);
                    Console.WriteLine(boarding < validUntil.AddDays(1) ? "Pass accepted" : "Pass expired");
                    """,
            },
            new DebugDrill
            {
                Id = "1.13.8.d2",
                Prompt = "Ayla's birthday is tomorrow, so this should print `Ayla is 21`. It prints `Ayla is 22`, with no error.",
                BrokenCode = """
                    DateOnly born = new DateOnly(2004, 11, 30);
                    DateOnly today = new DateOnly(2026, 11, 29);

                    int age = today.Year - born.Year;
                    Console.WriteLine($"Ayla is {age}");
                    """,
                ExpectedOutput = "Ayla is 21",
                Hint = "Subtracting years counts this year's birthday even before it has happened. Check born.AddYears(age) against today.",
                Solution = """
                    DateOnly born = new DateOnly(2004, 11, 30);
                    DateOnly today = new DateOnly(2026, 11, 29);

                    int age = today.Year - born.Year;
                    if (born.AddYears(age) > today)
                    {
                        age--;
                    }
                    Console.WriteLine($"Ayla is {age}");
                    """,
            },
            new DebugDrill
            {
                Id = "1.13.8.d3",
                Prompt = "Should print `First birthday: 28 Feb 2029`. It crashes with an **ArgumentOutOfRangeException**.",
                BrokenCode = """
                    DateOnly born = new DateOnly(2028, 2, 29);
                    DateOnly firstBirthday = new DateOnly(born.Year + 1, born.Month, born.Day);
                    Console.WriteLine($"First birthday: {firstBirthday:d MMM yyyy}");
                    """,
                ExpectedOutput = "First birthday: 28 Feb 2029",
                Hint = "2029 has no 29 February. Which method moves a date on by whole years and copes with that?",
                Solution = """
                    DateOnly born = new DateOnly(2028, 2, 29);
                    DateOnly firstBirthday = born.AddYears(1);
                    Console.WriteLine($"First birthday: {firstBirthday:d MMM yyyy}");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "A festival runs until the end of 3 December. Which check is right for a moment `t`?",
                null,
                ["t < new DateTime(2026, 12, 4)", "t <= new DateTime(2026, 12, 3)", "t.Day <= 3", "t < new DateTime(2026, 12, 3)"],
                0,
                "new DateTime(2026, 12, 3) is midnight at the start of the 3rd. The festival ends where the 4th begins."),
            new QuizQuestion(
                "How do you work out an age correctly?",
                null,
                ["Subtract the years, then take one off if this year's birthday is still to come", "Subtract the years", "Divide the days lived by 365", "Divide the days lived by 365.25"],
                0,
                "Dividing days drifts with leap years, and subtracting years alone counts birthdays early."),
            new QuizQuestion(
                "On the day London's clocks go forward, how long is the day on the local clock?",
                null,
                ["23 hours", "24 hours", "25 hours", "It depends on the phone"],
                0,
                "An hour is skipped. The day the clocks go back has 25."),
            new QuizQuestion(
                "Why add months from the first date, `first.AddMonths(i)`, rather than chaining?",
                null,
                ["A short month turns the 31st into the 28th, and chaining keeps it there", "Chaining is slower", "AddMonths can't be chained", "Chaining skips leap years"],
                0,
                "Each AddMonths only sees the date it's given. Starting from the original keeps the 31st whenever a month has one."),
            new QuizQuestion(
                "What's wrong with `new DateOnly(year, 2, 29)` for a yearly feast?",
                null,
                ["It throws in years that aren't leap years", "Nothing", "It gives 1 March in ordinary years", "It doesn't compile"],
                0,
                "Only leap years have 29 February. AddYears from the original date moves it to the 28th."),
        ],
        RecapCards =
        [
            new RecapCard("1.13.8.c1", "How do you check a moment is on or before an inclusive last day?", "Compare with the start of the next day: moment < lastDay.AddDays(1). Ranges that include the start and leave out the end never overlap."),
            new RecapCard("1.13.8.c2", "How do you calculate an age?", "int age = today.Year - born.Year; then if born.AddYears(age) > today, take one off."),
            new RecapCard("1.13.8.c3", "Same time tomorrow, or 24 hours later?", "AddDays(1) on a local reading keeps the clock time. Adding 24 hours to a UTC moment is 24 real hours, which a local clock can show an hour off on a change night."),
            new RecapCard("1.13.8.c4", "How do you count calendar days between two moments?", "Subtract the dates, (later.Date - earlier.Date).Days, or DayNumbers. (later - earlier).Days counts whole 24-hour stretches."),
        ],
    };
}
