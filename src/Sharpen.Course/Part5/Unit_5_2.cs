namespace Sharpen.Core.Learning.Content;

/// <summary>
/// Unit 5.2, Git and version control: keeping every version of Emberfall's Unity project, for someone who has finished
/// Parts 1 to 4 and unit 5.1 and has never used a terminal. Why version control, with Git for Windows installed and
/// user.name and user.email set; a practice repository of quest notes, with git init, git status, git add and git
/// commit; git log, git diff and git restore; branches with git switch; merging, fast-forwards and merge conflicts;
/// a private GitHub repository as a remote, with git push, git pull and git clone, signed in through the Git Credential
/// Manager; Unity's meta files, its Version Control and Asset Serialization settings and a .gitignore; Git LFS for
/// pictures and sounds; and good commit messages, ending with Emberfall's own project put in Git and pushed. Every
/// lesson is practised at the PC, in Git Bash, so its practice is PC tasks, with commands and what they print in text
/// fences; only lesson 5.2.9 adds phone exercises, a commit message checker. The examples are small plain C# models of
/// each idea (a commit as a record with a parent, a history walked from the newest commit, a diff of two arrays of lines,
/// a branch as a name pointing at a commit), logged with Debug.Log, and each says it's a model: Git works on files, not
/// in C#. No password, token or key appears anywhere, and GitHub is only where the project is kept: the game never goes
/// online. Git prints a commit hash worked out from the commit's contents, author and time, so the hashes shown are
/// examples, and each task says so.
/// </summary>
internal static class Unit_5_2
{
    public static IReadOnlyList<LessonContent> Lessons { get; } =
    [
        WhyVersionControl(),
        Commits(),
        LookingBackLogAndDiff(),
        Branches(),
        MergingAndConflicts(),
        RemotesAndGitHub(),
        GitForUnity(),
        LargeFilesAndGitLfs(),
        GoodCommitMessages(),
        ProjectEmberfallInGit(),
    ];

    private static LessonContent WhyVersionControl() => new()
    {
        LessonId = "5.2.1",
        Concept = """
            Emberfall is a Unity project now: a folder on your PC (lesson 5.1.10). Every time you save a change to it, the old version is gone. Delete a script by mistake, or change a rule that worked yesterday and forget how it went, and there's nothing to go back to. Copying the whole folder now and then, as Emberfall backup and Emberfall backup 2, helps a little. But which copy has the version you want, and what's different about each one?

            **Version control** is keeping every saved version of a project, so you can see what changed, when and why, and go back to any version.

            **Why you'd want it.**

            - Nothing is ever lost. A deleted script or a broken rule is one command away from how it was.
            - You can see exactly which lines changed, and the note saying why, months later.
            - You can try an idea, such as a new way of doing combat, apart from the version that works, and throw it away if it doesn't.
            - A copy can live away from your PC, safe if the PC breaks (lesson 5.2.6).

            Think of the save points in a game. Each time you reach one, the whole game is saved, and the slot says where you were. Version control is save points for your project, with two differences: you choose when to save, with a note of what you did, and no save ever overwrites another.

            **Git** is the most widely used version control tool: free, run by typing commands in a terminal, and built into many code editors. It was made in 2005 for the programmers of Linux, and nearly every programmer uses it now. When you make a project, Unity Hub offers Unity's own version control, Unity Version Control. This course uses Git, which works for any project, Unity or not.

            A **terminal** is a window where you type commands for the computer to run, such as git status, and read what they print. **Git Bash** is the terminal that comes with Git for Windows, where you type Git's commands and a few others, such as cd and ls. PowerShell, Windows' own terminal, runs Git's commands too, but this course's steps are written for Git Bash.

            **The smallest command:**

            ```text
            git --version
            ```

            It prints which Git you have:

            ```text
            git version 2.52.0.windows.1
            ```

            **Piece by piece:**

            - `git` is the program to run: Git itself. Every Git command starts with it.
            - `--version` is an option: a word starting with two dashes that changes what a command does. This one asks Git for its version number.
            - Pressing Enter runs the command. What it prints appears underneath, and then Git Bash shows a `$` to say it's ready for the next one.

            **Telling Git who you are.** Every version Git saves records who made it, from two settings: your name and your email. You set them once:

            ```text
            git config --global user.name "Ayla Stone"
            git config --global user.email "ayla@example.com"
            ```

            - `git config` reads and changes Git's settings.
            - `--global` means for you, in every project on this PC, not just one.
            - `user.name` is the setting, and the text in double quotes is its value. The quotes keep the two words together as one value.

            Two more settings help. `git config --global init.defaultBranch main` names the main line of every new project's history main, which lesson 5.2.4 explains. `git config --global core.editor notepad` makes Notepad the editor Git opens when it wants you to write something, such as a note about a change.

            **The rules:**

            1. Type commands exactly as shown: lower case, with a space between the parts, then press Enter.
            2. Set user.name and user.email once, before you save anything with Git.
            3. Put a value with a space in it inside double quotes.
            4. Use an email you're happy to have saved with everything you do in Git: the one you'll give GitHub in lesson 5.2.6.

            **Common mistakes:**

            - A typo in a command, such as `git comit`. Git says `git: 'comit' is not a git command.` and suggests the one you meant.
            - Leaving out the quotes. `git config --global user.name Ayla Stone` saves only Ayla. Type it again, with the quotes.
            - Typing the `$` at the start of the line. It isn't part of the command: it's Git Bash's prompt.
            """,
        UnderTheHood = """
            **Where your settings go.** Global settings are kept in a plain text file called .gitconfig in your user folder, the folder Git Bash opens in. After this lesson's commands it holds:

            ```text
            [user]
                name = Ayla Stone
                email = ayla@example.com
            [init]
                defaultBranch = main
            [core]
                editor = notepad
            ```

            `git config --global --list` prints the same settings as one `name=value` line each. A project can have settings of its own as well, kept inside the project, and those win over the global ones.

            **Why learn the commands?** Visual Studio, VS Code and Rider have Git built in, with buttons, and there are apps such as GitHub Desktop. Every one of them runs the same Git underneath. Once you know the commands, you know what each button does, so you can use any of them, and you can put things right when a button doesn't.

            **Two jobs.** A version control tool keeps the history, and it joins changes made in different places: on two branches, or on two PCs. This unit does both: the history from lesson 5.2.2, and joining from lesson 5.2.5.
            """,
        Words =
        [
            new GlossaryWord("Git Bash", "The terminal that comes with Git for Windows, where you type Git's commands and a few others, such as cd and ls."),
        ],
        Examples =
        [
            new WorkedExample(
                "Save points for a project",
                """
                using Sharpen.Engine;

                List<(string Message, string Text)> versions = [];
                versions.Add(("Start the quest list", "Find the lost lantern."));
                versions.Add(("Add the wolves quest", "Find the lost lantern. Clear the wolves."));
                versions.Add(("Tidy the list", "Clear the wolves."));

                for (int i = 0; i < versions.Count; i++)
                {
                    Debug.Log($"Version {i + 1}: {versions[i].Message}");
                }

                string restored = versions[1].Text;
                Debug.Log($"Back to version 2: {restored}");
                """,
                """
                This prints:

                ```text
                Version 1: Start the quest list
                Version 2: Add the wolves quest
                Version 3: Tidy the list
                Back to version 2: Find the lost lantern. Clear the wolves.
                ```

                This is a model of the idea in C#, not Git: Git works on the files in a folder, not on lists in a program. Each version is a tuple (lesson 1.16.5) of a note saying what changed and the text as it was. Adding a version never replaces one, so when the tidy-up loses the lantern quest, version 2 still has it.

                **Try this:** go back to version 1 instead. Only the lantern quest is there.
                """),
            new WorkedExample(
                "Does Git know who you are?",
                """
                using Sharpen.Engine;

                string[] settings =
                [
                    "user.name=Ayla Stone",
                    "user.email=ayla@example.com",
                    "init.defaultbranch=main",
                ];

                foreach (string setting in settings)
                {
                    string[] parts = setting.Split('=');
                    Debug.Log($"{parts[0]} is {parts[1]}");
                }

                bool ready = settings.Any(s => s.StartsWith("user.name=")) && settings.Any(s => s.StartsWith("user.email="));
                Debug.Log(ready ? "Git knows who you are." : "Set user.name and user.email first.");
                """,
                """
                This prints:

                ```text
                user.name is Ayla Stone
                user.email is ayla@example.com
                init.defaultbranch is main
                Git knows who you are.
                ```

                The array holds lines like the ones `git config --global --list` prints. Split (lesson 1.9.5) cuts each at its equals sign into the setting and its value. Any (lesson 3.8.6) asks whether some line starts with each setting's name, and only with both is Git ready to save your work.

                **Try this:** take out the user.email line. The last line now says to set them first.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using Sharpen.Engine;

                List<string> versions = ["Find the lantern.", "Find the lantern. Clear the wolves."];
                string first = versions[0];
                versions.Add(first);

                Debug.Log(versions.Count);
                Debug.Log(versions[^1]);
                """,
                "What does this print?",
                ["3, then Find the lantern.", "2, then Find the lantern.", "3, then Find the lantern. Clear the wolves.", "1, then Find the lantern."],
                0,
                "Going back to the first version adds it again as a new version, so nothing is thrown away: there are 3, and the last one, ^1, is the first one's text. Git works the same way: going back is a change you save, not a deletion."),
            new PredictQuestion(
                """
                using Sharpen.Engine;

                string line = "user.email=ayla@example.com";
                Debug.Log(line.Split('=')[1]);
                """,
                "What does this print?",
                ["ayla@example.com", "user.email", "user.email=ayla@example.com", "ayla"],
                0,
                "Split cuts the line at the equals sign into two parts. Index 1 is the second part, the value."),
        ],
        Exercises = [],
        PcTasks =
        [
            new PcTask
            {
                Id = "5.2.1.pc1",
                Title = "Install Git for Windows",
                Steps = """
                    1. On your PC, open a web browser, go to git-scm.com, and click Downloads, then Windows.
                    2. Download the Git for Windows setup for your PC: the x64 one for most PCs, or the ARM64 one if your PC has an ARM processor.
                    3. Open the file you downloaded. Its name starts with Git- and ends .exe.
                    4. Click Next through the pages, keeping what's chosen, except on the three pages below.
                    5. On Select Components, make sure Git LFS (Large File Support) is ticked. Lesson 5.2.8 uses it.
                    6. On the page about the default editor used by Git, open the list and choose Use Notepad as Git's default editor.
                    7. On the page about the name of the initial branch, choose Override the default branch name for new repositories, and check that the box says main.
                    8. Keep Git Credential Manager on the page about credential helpers: it signs you in to GitHub in lesson 5.2.6.
                    9. Click Install, and wait. On the last page, tick Launch Git Bash, and click Finish.
                    """,
                Expected = """
                    Git Bash opens: a window whose first line ends with MINGW64 and a ~, such as `Ayla@DESKTOP-4F2K MINGW64 ~`, with a `$` on the line under it, waiting for you to type.
                    """,
                Troubleshooting = """
                    - Windows asks whether to let the app make changes to your device: say yes. It's installing.
                    - You went past the editor or branch page without changing it: carry on. The third task sets both.
                    - You unticked Git LFS: open the setup file again and tick it. The installer remembers your other choices.
                    - The page offers macOS or Linux: click Windows instead.
                    """,
            },
            new PcTask
            {
                Id = "5.2.1.pc2",
                Title = "Your first commands",
                Steps = """
                    1. Open Git Bash from the Start menu: type Git Bash, and click it.
                    2. Click inside the window, and type the commands below, pressing Enter after each one. Don't type a `$`.

                    ```text
                    pwd
                    git --version
                    ```
                    """,
                Expected = """
                    pwd, short for print working directory, prints the folder Git Bash is in: your user folder, written the way Git Bash writes paths. git --version prints Git's version: `git version 2.`, then more numbers, ending with something like `.windows.1`. For example:

                    ```text
                    /c/Users/Ayla
                    git version 2.52.0.windows.1
                    ```
                    """,
                Troubleshooting = """
                    - `bash: git: command not found`: Git Bash was open while Git installed, or the install didn't finish. Close Git Bash, open it again, and if that doesn't help, install Git again.
                    - Ctrl+V doesn't paste: Git Bash pastes with a right-click and Paste, or Shift+Insert. Typing is good practice, though.
                    - Nothing happens: press Enter. A command runs only when you do.
                    """,
            },
            new PcTask
            {
                Id = "5.2.1.pc3",
                Title = "Tell Git who you are",
                Steps = """
                    1. In Git Bash, type the commands below, one at a time, pressing Enter after each.
                    2. Put your own name and email in place of Ayla's, and keep the double quotes.

                    ```text
                    git config --global user.name "Ayla Stone"
                    git config --global user.email "ayla@example.com"
                    git config --global init.defaultBranch main
                    git config --global core.editor notepad
                    git config --global --list
                    ```
                    """,
                Expected = """
                    The first four commands print nothing: with Git, no news is good news. The last one prints your settings, and these four lines are among them, with your name and email:

                    ```text
                    user.name=Ayla Stone
                    user.email=ayla@example.com
                    init.defaultbranch=main
                    core.editor=notepad
                    ```

                    Git shows defaultBranch in lower case. It doesn't mind which you type.
                    """,
                Troubleshooting = """
                    - user.name shows only your first name: the quotes were missing. Type that command again, with them.
                    - A setting has a typo in its name, such as user.nmae: Git saves it without complaint. Remove it with `git config --global --unset user.nmae`, then set the right one.
                    - The list has more lines than these four: that's fine, as long as these four are there.
                    """,
            },
            new PcTask
            {
                Id = "5.2.1.pc4",
                Title = "Look at Git's settings file",
                Steps = """
                    1. In Git Bash, type the command below. cat prints what's in a file, and ~ is your user folder.

                    ```text
                    cat ~/.gitconfig
                    ```
                    """,
                Expected = """
                    It prints your settings as Git keeps them, in sections, with your own name and email:

                    ```text
                    [user]
                        name = Ayla Stone
                        email = ayla@example.com
                    [init]
                        defaultBranch = main
                    [core]
                        editor = notepad
                    ```
                    """,
                Troubleshooting = """
                    - `No such file or directory`: the settings weren't saved. Do the third task again, and check each command for typos.
                    - The sections are in another order: that's fine. Git keeps them in the order they were first set.
                    """,
            },
        ],
        DebugDrills = [],
        Quiz =
        [
            new QuizQuestion(
                "What is version control?",
                null,
                ["Keeping every saved version of a project, so you can see what changed, when and why, and go back to any version", "Copying a project's folder now and then", "Checking a project for compile errors", "Keeping only the newest version of each file"],
                0,
                "Every version is kept, with a note of what changed and why, and none overwrites another."),
            new QuizQuestion(
                "What does --global mean here?",
                "git config --global user.name \"Ayla Stone\"",
                ["The setting is for you, in every project on this PC", "The name is shown to everyone online", "The setting is for one project only", "The name is checked against your Windows account"],
                0,
                "--global settings are kept in your user folder and used by every project, unless a project sets its own."),
            new QuizQuestion(
                "Why does Git need your name and email?",
                null,
                ["Every version it saves records who made it", "To send you an email after each change", "To sign you in to Git", "It doesn't: they're optional decorations"],
                0,
                "Each saved version carries its author's name and email, so the history says who did what."),
            new QuizQuestion(
                "What is saved as your name after this command?",
                "git config --global user.name Ayla Stone",
                ["Ayla", "Ayla Stone", "Nothing: Git refuses it", "Stone"],
                0,
                "Without double quotes, only the first word is the value. Put a value with a space in it inside quotes."),
            new QuizQuestion(
                "What is a terminal?",
                null,
                ["A window where you type commands for the computer to run, and read what they print", "Unity's Console window", "A file Git keeps its settings in", "The last commit in a project"],
                0,
                "Git Bash is a terminal: you type a command, press Enter, and read what it prints."),
        ],
        RecapCards =
        [
            new RecapCard("5.2.1.c1", "What is version control?", "Keeping every saved version of a project, so you can see what changed, when and why, and go back to any version."),
            new RecapCard("5.2.1.c2", "What is Git?", "The most widely used version control tool: free, run by typing commands in a terminal, and built into many code editors."),
            new RecapCard("5.2.1.c3", "How do you tell Git who you are?", "git config --global user.name \"Your Name\" and git config --global user.email \"you@example.com\", once, before your first commit."),
            new RecapCard("5.2.1.c4", "What is Git Bash?", "The terminal that comes with Git for Windows, where you type Git's commands. The $ is its prompt, not part of a command."),
        ],
    };

    private static LessonContent Commits() => new()
    {
        LessonId = "5.2.2",
        Concept = """
            Git keeps a project's history in a repository. A **repository** is a project kept with Git: its files, plus the history of every commit, stored in a hidden .git folder. Any folder can become one, with one command, and from then on Git keeps track of the files in it and in every folder inside it.

            A **commit** is a saved snapshot of a project in Git, with a message saying what changed and why, linked to the commit before it. Snapshot means the whole project as it was at that moment, not only the files you changed. Each commit points back to the one before, so together they make a chain: the project's history.

            The **staging area** is Git's list of changes to go into the next commit. git add puts a change there; git commit saves everything in it. That's how you choose what goes into a commit. Fixed a typo in the quest list and half-written a new party list? Stage the fix, commit it, and leave the party list for later.

            Think of sending a parcel. You put things in the box one at a time, and look in to check (git add). Then you seal it and write the label (git commit). Everything in the box goes together, under that label, and whatever's still on the table stays behind.

            **The smallest session.** In a folder holding one file, quests.txt:

            ```text
            git init
            git add quests.txt
            git commit -m "Add the first quest"
            ```

            ```text
            Initialized empty Git repository in C:/Users/Ayla/QuestNotes/.git/
            [main (root-commit) e90aaed] Add the first quest
             1 file changed, 1 insertion(+)
             create mode 100644 quests.txt
            ```

            **Piece by piece:**

            - `git init` makes the folder a repository, by adding the .git folder to it. You do it once for each project.
            - `git add quests.txt` puts the file, as it is right now, in the staging area.
            - `git commit` saves the staging area as a commit, and `-m` gives the message that goes with it, in double quotes.
            - In Git's reply, main is the line of history the commit went on (lesson 5.2.4), root-commit means it's the first, with nothing before it, and e90aaed is the start of the commit's name (lesson 5.2.3). Yours will be different. Then it says how much changed.

            **git status: what's going on?** It's the command you'll type most. It says what has changed since the last commit, and what's staged:

            ```text
            On branch main
            Changes to be committed:
              (use "git restore --staged <file>..." to unstage)
                    modified:   quests.txt

            Untracked files:
              (use "git add <file>..." to include in what will be committed)
                    party.txt
            ```

            Each file is in one of these states:

            - Untracked: Git has never had it, so it's in no commit until you git add it.
            - Modified: changed since the last commit, but not staged.
            - Staged: in the staging area, under Changes to be committed. Git Bash shows these in green, and the rest in red.
            - Unchanged: just as it was in the last commit. git status doesn't list these.

            The **working tree** is the files in a repository's folder as they are now, which you change. When git status says `nothing to commit, working tree clean`, every file is exactly as it was in the last commit.

            **The rules:**

            1. Run git init once, in the project's top folder.
            2. Run git status before git add and before git commit, so you know what you're about to do.
            3. git add the changes that belong together, then commit them with a message saying what they do.
            4. `git add .` stages every change in the folder at once: the dot means this folder, as in a relative path (lesson 4.7.5). Check git status first, so nothing goes in by accident.

            **Common mistakes:**

            - `fatal: not a git repository (or any of the parent directories): .git`. Git Bash is in a folder that isn't a repository: go to the project's folder with cd.
            - `nothing added to commit but untracked files present`. You committed without git add.
            - Running git init in the wrong folder, such as your user folder. Check where you are with pwd first.
            - Changing a file after git add. The staging area holds the file as it was when you added it, so git add it again.
            """,
        UnderTheHood = """
            **What's in .git.** Every version of every file Git has been given, compressed; every commit; the staging area, kept in a file called index; and the repository's own settings. Your files stay where they were, in the working tree. Delete the .git folder, and the project is an ordinary folder again, with every commit gone, which is why you never touch it.

            **Snapshots stay small.** A commit is a snapshot of every file, but a file that hasn't changed isn't stored again: the new commit points to the copy Git already has. So a hundred commits that each change one line cost little more than the lines.

            **Why a staging area?** Many tools save everything that changed at once. Git's staging area lets each commit hold one idea, such as the lantern quest's fix on its own, while the half-done party list waits. A history of small commits, each doing one thing, is easy to read, and any one of them is easy to undo.
            """,
        Words =
        [
            new GlossaryWord("working tree", "The files in a repository's folder as they are now, which you change. Git compares them with the last commit."),
        ],
        Examples =
        [
            new WorkedExample(
                "A commit as a record",
                """
                using Sharpen.Engine;

                Commit first = new Commit("Add the first quest", "Find the lost lantern.", null);
                Commit second = new Commit("Add the wolves quest", "Find the lost lantern. Clear the wolves.", first);

                Debug.Log($"Newest: {second.Message}");
                Debug.Log($"Before it: {second.Parent?.Message}");
                Debug.Log($"Before that: {first.Parent?.Message ?? "nothing, it's the first commit"}");

                record Commit(string Message, string Snapshot, Commit? Parent);
                """,
                """
                This prints:

                ```text
                Newest: Add the wolves quest
                Before it: Add the first quest
                Before that: nothing, it's the first commit
                ```

                A model of a commit in C#: Git doesn't store records, but each of its commits holds the same three things. A message, a snapshot of the project (here, the text of one file), and a link to its parent, the commit before it. The first commit has no parent, so its Parent is null (lesson 2.5.6), and `?.` and `??` deal with that safely.

                **Try this:** add a third commit whose parent is second, and log its parent's parent's message.
                """),
            new WorkedExample(
                "The staging area",
                """
                using Sharpen.Engine;

                List<string> changed = ["quests.txt", "party.txt", "map.txt"];
                List<string> staged = [];

                Stage("quests.txt");
                Stage("map.txt");
                Debug.Log($"In the commit: {string.Join(", ", staged)}");
                Debug.Log($"Still changed: {string.Join(", ", changed)}");

                void Stage(string file)
                {
                    changed.Remove(file);
                    staged.Add(file);
                }
                """,
                """
                This prints:

                ```text
                In the commit: quests.txt, map.txt
                Still changed: party.txt
                ```

                Three files have changed. Stage moves a file from one list to the other, the way git add does, and the commit takes only what's staged. party.txt stays changed, waiting for a commit of its own.

                **Try this:** stage party.txt too. Nothing is left in the changed list.
                """),
            new WorkedExample(
                "git status in miniature",
                """
                using Sharpen.Engine;

                Dictionary<string, string> lastCommit = new()
                {
                    ["quests.txt"] = "Find the lost lantern.",
                    ["map.txt"] = "The mill is north of the town.",
                };
                Dictionary<string, string> folder = new()
                {
                    ["quests.txt"] = "Find the lost lantern. Clear the wolves.",
                    ["map.txt"] = "The mill is north of the town.",
                    ["party.txt"] = "Ayla - ranger",
                };

                foreach (string file in folder.Keys.OrderBy(name => name))
                {
                    string state = !lastCommit.ContainsKey(file) ? "untracked"
                        : lastCommit[file] == folder[file] ? "unchanged"
                        : "modified";
                    Debug.Log($"{file}: {state}");
                }
                """,
                """
                This prints:

                ```text
                map.txt: unchanged
                party.txt: untracked
                quests.txt: modified
                ```

                Each dictionary (lesson 3.2.1) maps a file's name to its text: one for the last commit, one for the folder now. A file the last commit doesn't have is untracked; one whose text differs is modified. That's the comparison git status makes, file by file. The names are sorted first, because a dictionary doesn't promise an order.

                **Try this:** change map.txt's text in the folder. It's modified too.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using Sharpen.Engine;

                List<string> changed = ["quests.txt", "party.txt", "map.txt"];
                List<string> staged = [];

                changed.Remove("party.txt");
                staged.Add("party.txt");

                Debug.Log($"Staged: {staged.Count}, still changed: {changed.Count}");
                """,
                "What does this print?",
                ["Staged: 1, still changed: 2", "Staged: 3, still changed: 0", "Staged: 1, still changed: 3", "Staged: 0, still changed: 2"],
                0,
                "One file moves from changed to staged. The other two stay changed, out of the next commit."),
            new PredictQuestion(
                """
                using Sharpen.Engine;

                Commit first = new Commit("Add the first quest", null);
                Commit second = new Commit("Add the wolves quest", first);
                Commit third = new Commit("Add the party list", second);

                Debug.Log(third.Parent?.Parent?.Message);

                record Commit(string Message, Commit? Parent);
                """,
                "What does this print?",
                ["Add the first quest", "Add the wolves quest", "Add the party list", "Nothing: a commit has only one parent"],
                0,
                "third's parent is second, and second's parent is first. Each commit links one step back, so two steps back from third is first."),
        ],
        Exercises = [],
        PcTasks =
        [
            new PcTask
            {
                Id = "5.2.2.pc1",
                Title = "Make a practice repository",
                Steps = """
                    1. Open Git Bash. It starts in your user folder.
                    2. Type the commands below, pressing Enter after each. mkdir makes a folder, and cd goes into it.

                    ```text
                    mkdir QuestNotes
                    cd QuestNotes
                    git init
                    git status
                    ```
                    """,
                Expected = """
                    git init says it made an empty repository, at a path ending QuestNotes/.git/, and git status says there's nothing yet. Git Bash's prompt now ends with (main):

                    ```text
                    Initialized empty Git repository in C:/Users/Ayla/QuestNotes/.git/
                    On branch main

                    No commits yet

                    nothing to commit (create/copy files and use "git add" to track)
                    ```
                    """,
                Troubleshooting = """
                    - It says `On branch master`: the init.defaultBranch setting is missing. In this same folder, type `rm -rf .git` to remove the repository you just made, then `git config --global init.defaultBranch main`, then `git init` again.
                    - `mkdir: cannot create directory 'QuestNotes': File exists`: you already have one. Use it, or choose another name.
                    - The .git folder doesn't show in File Explorer: it's hidden. That's normal, and it's best left alone.
                    """,
            },
            new PcTask
            {
                Id = "5.2.2.pc2",
                Title = "Your first commit",
                Steps = """
                    1. In Git Bash, in QuestNotes, type `notepad quests.txt` and press Enter. If Notepad asks whether to create the file, choose Yes.
                    2. Type `Find the lost lantern.` and press Enter at the end of the line. Save with Ctrl+S, and close Notepad.
                    3. Back in Git Bash, type the commands below, one at a time, and read what each one prints.

                    ```text
                    git status
                    git add quests.txt
                    git status
                    git commit -m "Add the first quest"
                    git status
                    ```
                    """,
                Expected = """
                    The first git status lists quests.txt in red, under Untracked files. After git add, it's green, under Changes to be committed, as `new file:   quests.txt`. git commit prints something like this, with seven different characters after root-commit:

                    ```text
                    [main (root-commit) e90aaed] Add the first quest
                     1 file changed, 1 insertion(+)
                     create mode 100644 quests.txt
                    ```

                    The last git status says `nothing to commit, working tree clean`.
                    """,
                Troubleshooting = """
                    - `Author identity unknown`: Git doesn't know your name and email. Do lesson 5.2.1's third task, then commit again.
                    - Notepad opened when you committed: the `-m "..."` was missing, so Git opened your editor for the message. Type the message on the first line, save, and close Notepad, and the commit is made.
                    - `fatal: not a git repository`: Git Bash isn't in QuestNotes. Type `cd ~/QuestNotes` and try again.
                    """,
            },
            new PcTask
            {
                Id = "5.2.2.pc3",
                Title = "Commit a change",
                Steps = """
                    1. Type `notepad quests.txt`. Under the first line, add `Clear the wolves from the mill.` and press Enter at its end. Save, and close Notepad.
                    2. Type the commands below, one at a time.

                    ```text
                    git status
                    git add quests.txt
                    git commit -m "Add the wolves quest"
                    ```
                    """,
                Expected = """
                    git status lists `modified:   quests.txt` in red, under Changes not staged for commit. The commit prints something like:

                    ```text
                    [main de82979] Add the wolves quest
                     1 file changed, 1 insertion(+)
                    ```

                    The file has two lines, but only one was added since the last commit, so Git counts one.
                    """,
                Troubleshooting = """
                    - git status says nothing changed: the file wasn't saved. Open it again, check the new line is there, and save with Ctrl+S.
                    - The commit says `no changes added to commit`: the git add was missed or misspelt. Run it, then commit again.
                    """,
            },
            new PcTask
            {
                Id = "5.2.2.pc4",
                Title = "Two changes, two commits",
                Steps = """
                    1. Type `notepad party.txt`, choose Yes to create it, type `Ayla - ranger`, press Enter, save and close.
                    2. Type `notepad quests.txt`, add `Deliver bread to the inn.` as a third line, press Enter, save and close.
                    3. Type the commands below, one at a time, reading what git status says each time.

                    ```text
                    git status
                    git add party.txt
                    git status
                    git commit -m "Add the party list"
                    git status
                    git add quests.txt
                    git commit -m "Add the bread delivery"
                    git status
                    ```
                    """,
                Expected = """
                    After `git add party.txt`, git status shows party.txt under Changes to be committed, and quests.txt still under Changes not staged for commit. After the first commit, quests.txt is still listed as modified: it wasn't in the box. After the second commit, git status says `nothing to commit, working tree clean`.
                    """,
                Troubleshooting = """
                    - Both files went into the first commit: you used `git add .`, which stages everything. That's fine this time; next time add the files one by one.
                    - The bread line went into party.txt by mistake: open both files again, put each line where it belongs, save, and carry on from git status.
                    """,
            },
        ],
        DebugDrills = [],
        Quiz =
        [
            new QuizQuestion(
                "What does git add do?",
                null,
                ["Puts a change in the staging area, ready for the next commit", "Saves a commit", "Makes a new repository", "Adds a new file to the folder"],
                0,
                "git add stages a change. Nothing is saved in the history until git commit."),
            new QuizQuestion(
                "git status lists party.txt under Untracked files. What does that mean?",
                null,
                ["Git has never had it, so it's in no commit until you git add it", "It's been deleted", "It's staged for the next commit", "It's the same as in the last commit"],
                0,
                "Untracked files are ones Git has never been given. git add starts tracking them."),
            new QuizQuestion(
                "You changed quests.txt and party.txt, ran git add quests.txt, then git commit. What's in the commit?",
                null,
                ["The change to quests.txt only", "Both changes", "Neither: you have to add both", "party.txt only"],
                0,
                "A commit saves what's in the staging area. party.txt's change wasn't staged, so it's still waiting."),
            new QuizQuestion(
                "What does this mean?",
                "fatal: not a git repository (or any of the parent directories): .git",
                ["Git Bash is in a folder that isn't a repository", "The repository is broken", "You haven't set your name", "Git isn't installed"],
                0,
                "Git looks for a .git folder here and in the folders above. Go to the project's folder with cd."),
            new QuizQuestion(
                "Where does Git keep a repository's history?",
                null,
                ["In the hidden .git folder inside the project's folder", "In your user folder's .gitconfig", "On GitHub", "Inside each file"],
                0,
                "Every commit, and every version of every file, is kept in .git. Your files stay in the working tree."),
        ],
        RecapCards =
        [
            new RecapCard("5.2.2.c1", "What is a repository?", "A project kept with Git: its files, plus the history of every commit, stored in a hidden .git folder. git init makes one."),
            new RecapCard("5.2.2.c2", "What is a commit?", "A saved snapshot of the whole project, with a message saying what changed and why, linked to the commit before it."),
            new RecapCard("5.2.2.c3", "What is the staging area?", "Git's list of changes to go into the next commit. git add puts a change there; git commit saves everything in it."),
            new RecapCard("5.2.2.c4", "What does working tree clean mean?", "Every file is exactly as it was in the last commit: there's nothing to commit."),
        ],
    };

    private static LessonContent LookingBackLogAndDiff() => new()
    {
        LessonId = "5.2.3",
        Concept = """
            A history is only useful if you can read it. Two commands do the looking back: git log lists the commits, newest first, and git diff shows exactly which lines changed.

            A **commit hash** is the long code of letters and digits that names a commit, worked out from its contents. Its first seven characters are usually enough. A commit's full name is something like de82979286e3db1b8783ff6be3674749d66cca19, and de82979 is plenty to point at it. Worked out from its contents means Git calculates it from everything in the commit: the snapshot, the parent's hash, the author, the time and the message. Change any of them, and the hash is different.

            A **diff** is the lines that changed between two versions of a file, with removed lines marked - and added lines marked +.

            **Why you'd want them.** Something worked on Tuesday and doesn't now: git log shows what was committed since, and a diff shows exactly what each commit did. And reading your own diff before you commit catches a debugging line left in, or a change you didn't mean to make.

            Think of a town's records office. Its ledger lists every change to the town's laws, newest first, each with a number, a date and who made it. Ask about any entry, and the clerk shows you the old wording struck out and the new wording beside it.

            **The history in one line each:**

            ```text
            git log --oneline
            ```

            ```text
            caabd6c (HEAD -> main) Add the bread delivery
            c171620 Add the party list
            de82979 Add the wolves quest
            e90aaed Add the first quest
            ```

            Each line is a commit's short hash and its message, newest at the top. `(HEAD -> main)` marks the commit you're on, which lesson 5.2.4 explains. Without `--oneline`, git log shows each commit's full hash, its author and its date as well.

            **What you've changed:**

            ```text
            git diff
            ```

            ```text
            diff --git a/quests.txt b/quests.txt
            index 997d868..e437715 100644
            --- a/quests.txt
            +++ b/quests.txt
            @@ -1,3 +1,4 @@
             Find the lost lantern.
            -Clear the wolves from the mill.
            +Clear the wolves from the old mill.
             Deliver bread to the inn.
            +Find the miller's lost ring.
            ```

            **Piece by piece:**

            - The first four lines name the file: a is the old version, and b the new.
            - `@@ -1,3 +1,4 @@` says which lines follow: from line 1, three lines of the old version and four of the new.
            - A line starting with a space didn't change. It's there so you can see where the change is.
            - A line starting with - was removed, and one starting with + was added. A changed line shows as both: the old one removed, the new one added.

            **More ways to look:**

            - `git diff` shows changes you haven't staged yet; `git diff --staged` shows what's staged, ready for the next commit.
            - `git show de82979` shows one commit: its message, then its diff.
            - `git diff e90aaed caabd6c` shows everything that changed between two commits.

            **Going back.** `git restore quests.txt` throws away the changes you haven't staged, putting the file back as it was in the last commit. `git restore --staged quests.txt` takes it out of the staging area and keeps the change. `git restore --source=e90aaed quests.txt` brings the file back as it was in that commit, as a change you can commit. You'll meet `git checkout -- quests.txt` in older guides: it's the older way to do what git restore does.

            **The rules:**

            1. git log --oneline to see the history at a glance.
            2. git diff before git add, and git diff --staged before git commit.
            3. Point at a commit with the first seven characters of its hash.
            4. git restore on changes you haven't committed is for good: they were in no commit, so Git can't bring them back.

            **Common mistakes:**

            - git log fills the window and ends with a `:`. Git shows long output a page at a time: press Space for more, and q to get back.
            - git diff prints nothing after git add. Your changes are staged: use git diff --staged.
            - `\ No newline at end of file` in a diff. The file's last line has no Enter after it. Press Enter at the end of the last line.
            """,
        UnderTheHood = """
            **How a hash is worked out.** Git runs everything it keeps through SHA-1, a hash function: a calculation that turns any amount of data into a 40-character code, the same every time for the same data, and quite different after any change, however small. A hash code (lesson 2.15.2) does a similar job for a dictionary, but it's short, so different values can share one. A SHA-1 hash is long enough that different contents don't share one by chance.

            Git names more than commits this way: each version of each file has a hash too, which is what the `index 997d868..e437715` line of a diff shows. The third example works one out.

            **Why hashes keep history honest.** A commit's contents include its parent's hash. Change an old commit, and its hash changes, so its child's hash changes too, and every hash after it. Nobody can quietly change the past. It's also why the hashes in this unit won't match yours: your commits hold your name and your times.

            **A diff is worked out, not stored.** Each commit is a snapshot. When you ask, git diff compares two snapshots line by line, and finds the fewest lines to remove and add to turn one into the other.
            """,
        Examples =
        [
            new WorkedExample(
                "Walking the history",
                """
                using Sharpen.Engine;

                Commit first = new Commit("e90aaed", "Add the first quest", null);
                Commit wolves = new Commit("de82979", "Add the wolves quest", first);
                Commit party = new Commit("c171620", "Add the party list", wolves);
                Commit bread = new Commit("caabd6c", "Add the bread delivery", party);

                Commit? commit = bread;
                while (commit is not null)
                {
                    Debug.Log($"{commit.Hash} {commit.Message}");
                    commit = commit.Parent;
                }

                record Commit(string Hash, string Message, Commit? Parent);
                """,
                """
                This prints:

                ```text
                caabd6c Add the bread delivery
                c171620 Add the party list
                de82979 Add the wolves quest
                e90aaed Add the first quest
                ```

                A model of git log --oneline. Git knows only the newest commit, and each commit knows its parent, so the loop starts at the newest and follows Parent, one step back at a time, until it reaches the first commit, whose Parent is null. That's why git log lists newest first: it's the order Git finds them in.

                **Try this:** start the loop at wolves instead. Only the two oldest commits are listed.
                """),
            new WorkedExample(
                "A diff of two versions",
                """
                using Sharpen.Engine;

                string[] before = ["Find the lost lantern.", "Clear the wolves from the mill.", "Deliver bread to the inn."];
                string[] after = ["Find the lost lantern.", "Clear the wolves from the old mill.", "Deliver bread to the inn.", "Find the miller's lost ring."];

                foreach (string line in before)
                {
                    Debug.Log(after.Contains(line) ? $" {line}" : $"-{line}");
                }

                foreach (string line in after)
                {
                    if (!before.Contains(line))
                    {
                        Debug.Log($"+{line}");
                    }
                }
                """,
                """
                This prints:

                ```text
                 Find the lost lantern.
                -Clear the wolves from the mill.
                 Deliver bread to the inn.
                +Clear the wolves from the old mill.
                +Find the miller's lost ring.
                ```

                A model of a diff, simpler than Git's. Each old line is kept, with a space, if the new version still has it, or marked - if it's gone. Then every new line the old version didn't have is marked +. Git's diff does better: it keeps the lines in order, so the new mill line comes straight after the old one it replaces.

                **Try this:** take the lantern line out of after. It's marked - too.
                """),
            new WorkedExample(
                "A name worked out from the contents",
                """
                using System.Security.Cryptography;
                using System.Text;
                using Sharpen.Engine;

                Debug.Log(Name("Find the lost lantern.\n"));
                Debug.Log(Name("Find the lost lantern.\n"));
                Debug.Log(Name("Find the lost lanterns.\n"));

                string Name(string text)
                {
                    string stored = $"blob {text.Length}\0{text}";
                    byte[] hash = SHA1.HashData(Encoding.UTF8.GetBytes(stored));
                    return Convert.ToHexString(hash).ToLower();
                }
                """,
                """
                This prints:

                ```text
                7ff86783bf436ce56bb0887027de604189fe39d2
                7ff86783bf436ce56bb0887027de604189fe39d2
                d4372830d800176a5fd7f6d027495e5295c53b7b
                ```

                This one isn't a model: it's exactly how Git names a version of a file. Git stores a file's text after the word blob, its length and a `\0`, a character with the value 0 (lesson 1.9.9's escape sequences). SHA1 is .NET's SHA-1, in System.Security.Cryptography: HashData works out the hash of some bytes (lesson 1.11.8), and Convert.ToHexString writes them as hex.

                The same text always gets the same name, and one extra letter changes all of it. A commit's hash is worked out the same way, from the commit's own text: its snapshot's hash, its parent's hash, the author, the time and the message.

                **Try this:** at your PC, the fourth task asks Git for the first name, and it prints the same 40 characters.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using Sharpen.Engine;

                Commit first = new Commit("e90aaed", "Add the first quest", null);
                Commit wolves = new Commit("de82979", "Add the wolves quest", first);
                Commit party = new Commit("c171620", "Add the party list", wolves);

                int count = 0;
                Commit? commit = wolves;
                while (commit is not null)
                {
                    count++;
                    commit = commit.Parent;
                }

                Debug.Log(count);

                record Commit(string Hash, string Message, Commit? Parent);
                """,
                "What does this print?",
                ["2", "3", "1", "0"],
                0,
                "The walk starts at wolves and follows parents back: wolves, then first, whose parent is null. party is newer, and nothing links forward to it."),
            new PredictQuestion(
                """
                using Sharpen.Engine;

                string[] before = ["Rest at the inn.", "Buy a torch."];
                string[] after = ["Rest at the inn.", "Buy a lantern."];

                foreach (string line in before)
                {
                    Debug.Log(after.Contains(line) ? $" {line}" : $"-{line}");
                }

                foreach (string line in after)
                {
                    if (!before.Contains(line))
                    {
                        Debug.Log($"+{line}");
                    }
                }
                """,
                "What are the second and third lines it prints?",
                ["-Buy a torch., then +Buy a lantern.", "+Buy a lantern., then -Buy a torch.", " Buy a torch., then +Buy a lantern.", "-Rest at the inn., then +Rest at the inn."],
                0,
                "The inn line is in both, so it's kept with a space. The torch line is gone, so it's marked -, and the lantern line is new, so it's marked +: a changed line shows as removed, then added."),
        ],
        Exercises = [],
        PcTasks =
        [
            new PcTask
            {
                Id = "5.2.3.pc1",
                Title = "Read the history",
                Steps = """
                    1. Open Git Bash and go to your practice repository with `cd ~/QuestNotes`.
                    2. Type the commands below, one at a time.

                    ```text
                    git log
                    git log --oneline
                    ```
                    """,
                Expected = """
                    git log shows your four commits, newest first, each with its full hash, `Author:` with your name and email, `Date:`, and its message. git log --oneline shows one line each, with your own hashes:

                    ```text
                    caabd6c (HEAD -> main) Add the bread delivery
                    c171620 Add the party list
                    de82979 Add the wolves quest
                    e90aaed Add the first quest
                    ```
                    """,
                Troubleshooting = """
                    - The window shows `:` or `(END)` at the bottom and won't take commands: Git is showing the output a page at a time. Press q.
                    - `fatal: not a git repository`: you're not in QuestNotes. Type `cd ~/QuestNotes`.
                    - Fewer commits than you made: check git status. A commit that said nothing added didn't happen, so make it again.
                    """,
            },
            new PcTask
            {
                Id = "5.2.3.pc2",
                Title = "See what you changed",
                Steps = """
                    1. Type `notepad quests.txt`. Change `the mill` to `the old mill`, and add `Find the miller's lost ring.` as a new last line, with Enter at its end. Save, and close Notepad.
                    2. Type the commands below, one at a time.

                    ```text
                    git diff
                    git add quests.txt
                    git diff
                    git diff --staged
                    git commit -m "Add the ring quest"
                    ```
                    """,
                Expected = """
                    The first git diff shows the change, with the old mill line in red marked -, and the two new lines in green marked +:

                    ```text
                    @@ -1,3 +1,4 @@
                     Find the lost lantern.
                    -Clear the wolves from the mill.
                    +Clear the wolves from the old mill.
                     Deliver bread to the inn.
                    +Find the miller's lost ring.
                    ```

                    After git add, git diff prints nothing, and git diff --staged shows the same diff again. The commit ends with `1 file changed, 2 insertions(+), 1 deletion(-)`: the changed line counts as one removed and one added.
                    """,
                Troubleshooting = """
                    - `\ No newline at end of file` appears, and the bread line shows as removed and added: the old last line had no Enter after it. It does no harm; commit it, and press Enter at the end of last lines from now on.
                    - The diff is long and ends with `:`: press q.
                    - git diff --staged prints nothing: the git add didn't happen. Run it, then try again.
                    """,
            },
            new PcTask
            {
                Id = "5.2.3.pc3",
                Title = "Look at one commit",
                Steps = """
                    1. Type `git log --oneline`, and find the hash of Add the wolves quest.
                    2. Type `git show`, a space, and that hash, such as the command below, with your own hash.

                    ```text
                    git show de82979
                    ```
                    """,
                Expected = """
                    git show prints the commit, its author, date and message, then its diff: the one line it added.

                    ```text
                    @@ -1 +1,2 @@
                     Find the lost lantern.
                    +Clear the wolves from the mill.
                    ```

                    Look at the line above it that starts with `index`. If you typed the first quest exactly, with Enter after it, it starts `index 7ff8678..`: the name of quests.txt's first version.
                    """,
                Troubleshooting = """
                    - `fatal: ambiguous argument` or `unknown revision`: the hash has a typo, or it's from this course rather than your own git log. Copy yours exactly.
                    - The index line starts with something else: the first line wasn't typed exactly as `Find the lost lantern.` with Enter after it. That's fine: it's still the name of your first version.
                    """,
            },
            new PcTask
            {
                Id = "5.2.3.pc4",
                Title = "Work out a name yourself",
                Steps = """
                    1. In Git Bash, type the command below. echo prints the text in quotes, with an Enter after it, and the | hands what it prints to git hash-object, which works out the name Git would give it.

                    ```text
                    echo 'Find the lost lantern.' | git hash-object --stdin
                    ```
                    """,
                Expected = """
                    The same 40 characters as the third example on your phone:

                    ```text
                    7ff86783bf436ce56bb0887027de604189fe39d2
                    ```

                    Change one letter of the text and run it again: the whole name changes.
                    """,
                Troubleshooting = """
                    - A different name: check the text inside the quotes letter by letter, with its full stop. Use Git Bash, not PowerShell, which hands text over differently.
                    - The | is on the key next to Z on many keyboards, typed with Shift.
                    """,
            },
            new PcTask
            {
                Id = "5.2.3.pc5",
                Title = "Throw away a change, and bring back an old version",
                Steps = """
                    1. Type `notepad quests.txt`, delete every line, save, and close Notepad. The quests are gone from the folder.
                    2. Type the first three commands below, and read what each prints.
                    3. Type `git log --oneline` and find the hash of Add the first quest.
                    4. Type the last four commands, with your own hash in place of e90aaed.

                    ```text
                    git status
                    git restore quests.txt
                    cat quests.txt
                    git restore --source=e90aaed quests.txt
                    cat quests.txt
                    git restore quests.txt
                    git status
                    ```
                    """,
                Expected = """
                    The first git status lists quests.txt as modified. After git restore, cat prints all four quests again: the file is back as it was in the last commit. After git restore with --source, cat prints only `Find the lost lantern.`, the file as it was in the first commit. The last git restore puts the newest version back, and git status says `nothing to commit, working tree clean`.
                    """,
                Troubleshooting = """
                    - `error: pathspec 'quests.txt' did not match any file(s) known to git`: a typo in the file name. Check it with `ls`.
                    - `fatal: could not resolve`: the hash after --source= has a typo. Copy it from git log --oneline, with no space after the =.
                    - The old version is still there after the last git restore: you staged it with git add. Type `git restore --staged quests.txt`, then `git restore quests.txt`.
                    """,
            },
        ],
        DebugDrills = [],
        Quiz =
        [
            new QuizQuestion(
                "What is a commit hash?",
                null,
                ["The code that names a commit, worked out from its contents", "A number Git counts up from 1", "The date of the commit", "A password for the repository"],
                0,
                "Git calculates it from the snapshot, the parent's hash, the author, the time and the message. The first seven characters are usually enough."),
            new QuizQuestion(
                "In a diff, what does this line mean?",
                "+Find the miller's lost ring.",
                ["The line was added", "The line was removed", "The line didn't change", "The line is a comment"],
                0,
                "+ marks an added line, - a removed one, and a space a line that didn't change."),
            new QuizQuestion(
                "You ran git add quests.txt, and now git diff prints nothing. Why?",
                null,
                ["git diff shows changes you haven't staged; staged ones need git diff --staged", "The change was lost", "git add made a commit", "git diff only works on new files"],
                0,
                "Once a change is staged, git diff --staged shows it."),
            new QuizQuestion(
                "What does git restore quests.txt do?",
                null,
                ["Throws away the unstaged changes to quests.txt, putting it back as it was in the last commit", "Saves quests.txt in a new commit", "Deletes quests.txt from the history", "Shows quests.txt's history"],
                0,
                "Those changes were in no commit, so they're gone for good. Use it with care."),
            new QuizQuestion(
                "git log stops with a : at the bottom of the window. What now?",
                null,
                ["Press q to get back, or Space for the next page", "Type git log again", "Close Git Bash: it's stuck", "Press Ctrl+S"],
                0,
                "Git shows long output a page at a time. Space goes on, and q goes back to the prompt."),
        ],
        RecapCards =
        [
            new RecapCard("5.2.3.c1", "What is a commit hash?", "The long code of letters and digits that names a commit, worked out from its contents. Its first seven characters are usually enough."),
            new RecapCard("5.2.3.c2", "What is a diff?", "The lines that changed between two versions of a file: removed lines marked -, added lines marked +, and unchanged lines with a space."),
            new RecapCard("5.2.3.c3", "git diff or git diff --staged?", "git diff shows changes you haven't staged; git diff --staged shows what's staged for the next commit."),
            new RecapCard("5.2.3.c4", "How do you undo changes you haven't committed?", "git restore and the file's name puts it back as it was in the last commit. The changes are gone for good."),
        ],
    };

    private static LessonContent Branches() => new()
    {
        LessonId = "5.2.4",
        Concept = """
            So far every commit has followed the one before, in a single line. Now say you want to try something you're not sure about, such as rewriting every quest in a new style. Commit it on that line, and the experiment is mixed into the history that works. If it fails, you have to pick it back out.

            A **branch** is a named line of commits, so you can try something apart from the main line and join it back once it works. Every repository starts with one, main, which is the main line you've been committing on. Make another, commit your experiment there, and main stays exactly as it was. If the experiment works, you join it into main (lesson 5.2.5); if not, you delete the branch, and it's as if it never happened.

            **What a branch really is.** A branch is a name pointing at a commit: its newest one. When you commit on a branch, the new commit's parent is the commit the branch pointed at, and the name moves forward to the new one. Other branches don't move.

            **HEAD** is Git's name for where you are: the branch you're on, and through it, that branch's newest commit. That's what `(HEAD -> main)` meant in git log: you're on main.

            Think of a forest road with a side path. The path leaves the road at one spot, and you can walk it as far as you like while the road stays where it was. Each branch's name is a signpost at the far end of its path, and HEAD is the "you are here" on the map.

            **The smallest session:**

            ```text
            git switch -c lantern
            ```

            ```text
            Switched to a new branch 'lantern'
            ```

            **Piece by piece:**

            - `git switch` changes which branch you're on. `-c` creates the branch first, pointing at the commit you're on now.
            - `lantern` is the new branch's name. Choose a short one saying what it's for, in lower case, with hyphens between words, such as `lantern-quest`.
            - Now every commit goes on lantern, and main doesn't move. Git Bash's prompt shows (lantern) to remind you.
            - `git switch main` goes back to main. Git changes the files in the folder to match main's newest commit, so a line you committed on lantern disappears from quests.txt. It isn't lost: it's on lantern, and comes back when you switch there.

            **Seeing branches:**

            - `git branch` lists the branches, with a `*` beside the one you're on.
            - `git log --oneline --all --graph` shows the commits of every branch, with lines drawn between them, and each branch's name beside its newest commit.

            **Throwing an experiment away.** `git branch -D storm` deletes the storm branch, and its commits with it, once you've switched to another branch. The capital D means delete it even though its commits are on no other branch. Lesson 5.2.5 uses a small d, which only deletes a branch that's been joined in, so nothing is lost.

            You'll meet `git checkout` in older guides: `git checkout -b lantern` does what `git switch -c lantern` does, and `git checkout main` what `git switch main` does. git switch is the newer, clearer way.

            **The rules:**

            1. Make a branch for any change you might not keep: `git switch -c` and its name.
            2. Commit or restore your changes before you switch, so nothing is in the way.
            3. Check which branch you're on before you commit: the prompt shows it, and so does git branch.
            4. Delete branches you've finished with, so the list stays short.

            **Common mistakes:**

            - Switching with changes that aren't committed. If the other branch has a different version of that file, Git refuses with `error: Your local changes to the following files would be overwritten by checkout` and stays where it is. Commit the change, or throw it away with git restore, then switch.
            - A typo in a branch's name. `fatal: invalid reference: lanter` means there's no branch by that name: check with git branch.
            - Using -c for a branch that exists: `fatal: a branch named 'lantern' already exists`. Leave out -c to switch to it.
            - Committing on the wrong branch, because you didn't look first.
            """,
        UnderTheHood = """
            **A branch is tiny.** Inside .git, a branch is a small file holding one commit hash. Making one copies no files and no commits, so it's instant however big the project is. Committing makes the new commit, with the branch's commit as its parent, then writes the new hash into the branch's file.

            **HEAD is a file too.** It holds the name of the branch you're on. git switch changes it, then changes the working tree to match that branch's newest commit, file by file.

            **Changes that come with you.** If you switch with a change that isn't committed, and the other branch has the same version of that file, Git simply carries the change across, since nothing would be lost. It refuses only when switching would overwrite your change. git status, before you switch, saves surprises.

            **Why main?** Git called its first branch master for years. Many projects, GitHub among them, now call it main, and Git has announced that main will be its own default from Git 3.0. You'll meet master in older projects: it's only a name.
            """,
        Words =
        [
            new GlossaryWord("HEAD", "Git's name for where you are: the branch you're on, and through it, that branch's newest commit."),
        ],
        Examples =
        [
            new WorkedExample(
                "A branch is a name pointing at a commit",
                """
                using Sharpen.Engine;

                Commit first = new Commit("e90aaed", "Add the first quest", null);
                Commit ring = new Commit("92ada22", "Add the ring quest", first);

                Dictionary<string, Commit> branches = new()
                {
                    ["main"] = ring,
                };
                string head = "main";

                branches["lantern"] = branches[head];
                head = "lantern";
                branches[head] = new Commit("f3f610b", "Say where the lantern is", branches[head]);

                foreach (string name in branches.Keys.OrderBy(branch => branch))
                {
                    string marker = name == head ? "*" : " ";
                    Debug.Log($"{marker} {name} -> {branches[name].Hash} {branches[name].Message}");
                }

                record Commit(string Hash, string Message, Commit? Parent);
                """,
                """
                This prints:

                ```text
                * lantern -> f3f610b Say where the lantern is
                  main -> 92ada22 Add the ring quest
                ```

                A model of branches: a dictionary from each branch's name to its newest commit, and head, the name of the branch you're on. Making lantern only adds a name pointing at the same commit as main, like `git switch -c lantern`. The new commit's parent is where lantern pointed, and only lantern moves on to it. main still points at the ring quest.

                **Try this:** after the loop, log `branches["lantern"].Parent?.Message`. It's main's commit: the spot where the path left the road.
                """),
            new WorkedExample(
                "Switching changes the files",
                """
                using Sharpen.Engine;

                Dictionary<string, string[]> quests = new()
                {
                    ["main"] = ["Find the lost lantern.", "Clear the wolves from the old mill."],
                    ["lantern"] = ["Find the lost lantern.", "The lantern is in the well.", "Clear the wolves from the old mill."],
                };

                Switch("lantern");
                Switch("main");

                void Switch(string branch)
                {
                    Debug.Log($"Switched to branch '{branch}'. quests.txt holds:");
                    foreach (string line in quests[branch])
                    {
                        Debug.Log($"  {line}");
                    }
                }
                """,
                """
                This prints:

                ```text
                Switched to branch 'lantern'. quests.txt holds:
                  Find the lost lantern.
                  The lantern is in the well.
                  Clear the wolves from the old mill.
                Switched to branch 'main'. quests.txt holds:
                  Find the lost lantern.
                  Clear the wolves from the old mill.
                ```

                Each branch's newest commit has its own version of quests.txt, and switching puts that version in the folder. The well line isn't deleted when you switch to main: it waits on lantern. It's a model: Git does the same with every file in the project.

                **Try this:** add a third branch, storm, with a single line of its own, and switch to it.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using Sharpen.Engine;

                Dictionary<string, string> branches = new()
                {
                    ["main"] = "92ada22",
                    ["lantern"] = "92ada22",
                };
                string head = "main";

                branches[head] = "c4d5e6f";
                Debug.Log($"main: {branches["main"]}, lantern: {branches["lantern"]}");
                """,
                "What does this print?",
                ["main: c4d5e6f, lantern: 92ada22", "main: c4d5e6f, lantern: c4d5e6f", "main: 92ada22, lantern: c4d5e6f", "main: 92ada22, lantern: 92ada22"],
                0,
                "A commit moves only the branch you're on, head, which is main. lantern still points where it did."),
            new PredictQuestion(
                """
                using Sharpen.Engine;

                string[] branchNames = ["main", "lantern", "storm"];
                string head = "lantern";

                foreach (string name in branchNames.OrderBy(branch => branch))
                {
                    Debug.Log(name == head ? $"* {name}" : $"  {name}");
                }
                """,
                "What is the first line this prints?",
                ["* lantern", "  lantern", "  main", "* main"],
                0,
                "OrderBy puts the names in alphabetical order, so lantern comes first, and it's the branch you're on, so it gets the *. git branch lists branches the same way."),
        ],
        Exercises = [],
        PcTasks =
        [
            new PcTask
            {
                Id = "5.2.4.pc1",
                Title = "Make a branch and commit on it",
                Steps = """
                    1. In Git Bash, in QuestNotes, type `git branch`, then `git switch -c lantern`, then `git branch` again.
                    2. Type `notepad quests.txt`. Under the first line, add `The lantern is in the well.` and save. Close Notepad.
                    3. Type the commands below.

                    ```text
                    git add quests.txt
                    git commit -m "Say where the lantern is"
                    git log --oneline
                    ```
                    """,
                Expected = """
                    The first git branch prints `* main`. git switch prints `Switched to a new branch 'lantern'`, the prompt shows (lantern), and git branch now lists `* lantern` above `  main`. The log shows the new commit on lantern, with main one commit behind:

                    ```text
                    f3f610b (HEAD -> lantern) Say where the lantern is
                    92ada22 (main) Add the ring quest
                    caabd6c Add the bread delivery
                    ```

                    The older commits follow, with your own hashes.
                    """,
                Troubleshooting = """
                    - `fatal: a branch named 'lantern' already exists`: you made it already. Type `git switch lantern`, without -c.
                    - The commit went on main: you committed before switching. That's fine for practice: carry on with the next task.
                    - git log ends with `:`: press q.
                    """,
            },
            new PcTask
            {
                Id = "5.2.4.pc2",
                Title = "Switch back and forth",
                Steps = """
                    1. Type the commands below, one at a time, and watch quests.txt change.

                    ```text
                    git switch main
                    cat quests.txt
                    git switch lantern
                    cat quests.txt
                    git switch main
                    git log --oneline --all --graph
                    ```
                    """,
                Expected = """
                    On main, cat shows the quests without the well line. On lantern, the well line is back. The graph shows every commit, with lantern's one ahead of main's:

                    ```text
                    * f3f610b (lantern) Say where the lantern is
                    * 92ada22 (HEAD -> main) Add the ring quest
                    * caabd6c Add the bread delivery
                    ```

                    The older commits follow underneath.
                    """,
                Troubleshooting = """
                    - `error: Your local changes to the following files would be overwritten by checkout`: quests.txt has a change that isn't committed. Commit it, or throw it away with `git restore quests.txt`, then switch.
                    - Notepad still shows the old text: close it and open the file again. Git changed the file on disk, not the copy Notepad already had open.
                    """,
            },
            new PcTask
            {
                Id = "5.2.4.pc3",
                Title = "Try something, then throw it away",
                Steps = """
                    1. On main, type `git switch -c storm`.
                    2. Type `notepad quests.txt`, delete every line, type `The storm floods the town.` with Enter after it, save, and close Notepad.
                    3. Type the commands below.

                    ```text
                    git add quests.txt
                    git commit -m "Try a storm quest"
                    git switch main
                    cat quests.txt
                    git branch -d storm
                    git branch -D storm
                    git branch
                    ```
                    """,
                Expected = """
                    On main, cat shows every quest, untouched by the storm. The small d refuses, because storm's commit is on no other branch: `error: the branch 'storm' is not fully merged`. The capital D deletes it: `Deleted branch storm (was 236fdaf).`, with your own hash. git branch lists only lantern and `* main`.
                    """,
                Troubleshooting = """
                    - `error: cannot delete branch 'storm'`: you're still on storm. Switch to main first.
                    - You deleted the wrong branch: Git printed its hash in `(was ...)`. Type `git branch`, the name, and that hash, such as `git branch lantern f3f610b`, to make it again.
                    """,
            },
            new PcTask
            {
                Id = "5.2.4.pc4",
                Title = "When Git won't switch",
                Steps = """
                    1. On main, type `notepad quests.txt`, add a line `Find a cure for the miller.` at the end, save, and close Notepad. Don't commit it.
                    2. Type the commands below.

                    ```text
                    git switch lantern
                    git status
                    git restore quests.txt
                    git switch lantern
                    git switch main
                    ```
                    """,
                Expected = """
                    The first git switch refuses, and you stay on main:

                    ```text
                    error: Your local changes to the following files would be overwritten by checkout:
                            quests.txt
                    Please commit your changes or stash them before you switch branches.
                    Aborting
                    ```

                    After git restore throws the change away, git switch works: `Switched to branch 'lantern'`, then `Switched to branch 'main'`.
                    """,
                Troubleshooting = """
                    - The first switch worked: the change was saved in a file that's the same on both branches, so Git carried it across. Switch back to main and check with git status.
                    - Stash, in Git's message, is another way to put changes aside. This course commits or restores instead.
                    """,
            },
        ],
        DebugDrills = [],
        Quiz =
        [
            new QuizQuestion(
                "What is a branch?",
                null,
                ["A named line of commits: a name pointing at its newest commit", "A copy of the whole project folder", "A commit with two parents", "A file Git won't track"],
                0,
                "A branch is just a name pointing at a commit, which moves forward as you commit on it."),
            new QuizQuestion(
                "What does this do?",
                "git switch -c combat-rework",
                ["Creates a branch called combat-rework at the commit you're on, and switches to it", "Switches to combat-rework, which must already exist", "Deletes the combat-rework branch", "Commits the changes under the name combat-rework"],
                0,
                "-c creates the branch first. Without it, git switch only moves to a branch that exists."),
            new QuizQuestion(
                "You commit on lantern. Which branch moves?",
                null,
                ["Only lantern", "lantern and main", "Only main", "None: branches never move"],
                0,
                "A commit moves only the branch you're on, HEAD's branch. Every other branch stays where it was."),
            new QuizQuestion(
                "You switch from lantern to main, and the well line vanishes from quests.txt. What happened to it?",
                null,
                ["Nothing: it's in lantern's commit, and comes back when you switch to lantern", "It was deleted for good", "Git moved it to the staging area", "It went into main's history"],
                0,
                "Switching puts the branch's version of every file in the folder. The well line waits on lantern."),
            new QuizQuestion(
                "Which older command does what git switch main does?",
                null,
                ["git checkout main", "git branch main", "git restore main", "git commit main"],
                0,
                "git checkout is the older way to switch branches. git branch main would try to make a branch."),
        ],
        RecapCards =
        [
            new RecapCard("5.2.4.c1", "What is a branch?", "A named line of commits, so you can try something apart from the main line and join it back once it works. It's a name pointing at its newest commit."),
            new RecapCard("5.2.4.c2", "What is HEAD?", "Git's name for where you are: the branch you're on, and through it, that branch's newest commit."),
            new RecapCard("5.2.4.c3", "How do you make a branch and move to it?", "git switch -c and the branch's name. git switch with just a name moves to a branch that exists."),
            new RecapCard("5.2.4.c4", "How do you throw an experiment away?", "Switch to another branch, then git branch -D and its name. The capital D deletes it even though its commits are on no other branch."),
        ],
    };

    private static LessonContent MergingAndConflicts() => new()
    {
        LessonId = "5.2.5",
        Concept = """
            The lantern branch has a commit main doesn't: the line saying the lantern is in the well. It's right, so it belongs on main. Joining it in is the other half of branching.

            To **merge** is to bring the commits from one branch into another, joining their changes. You switch to the branch that should receive them, usually main, and name the branch to bring in:

            ```text
            git switch main
            git merge lantern
            ```

            **Two kinds of merge.** The first is a **fast-forward**: a merge where the branch you're on has no commits of its own since the other branch left it, so Git just moves it forward to the other branch's newest commit. Nothing needs joining, so no new commit is made:

            ```text
            Updating 92ada22..f3f610b
            Fast-forward
             quests.txt | 1 +
             1 file changed, 1 insertion(+)
            ```

            The second is for when both branches have new commits. Then Git makes a **merge commit**: a commit with two parents, which joins two branches. Git opens Notepad with a message ready, such as `Merge branch 'companions'`. Save it and close Notepad, and the merge is done:

            ```text
            Merge made by the 'ort' strategy.
             party.txt | 1 +
             1 file changed, 1 insertion(+)
            ```

            Ort is the name of the way Git merges; you can ignore it. If the branches changed different files, or different lines of the same file, Git joins them on its own.

            **When both changed the same line.** A **merge conflict** is when two branches changed the same lines differently, so Git can't merge them on its own and asks you to choose:

            ```text
            Auto-merging quests.txt
            CONFLICT (content): Merge conflict in quests.txt
            Automatic merge failed; fix conflicts and then commit the result.
            ```

            The file now holds both versions, between three marker lines:

            ```text
            <<<<<<< HEAD
            Deliver bread to the inn. Reward: a free night.
            =======
            Deliver bread to the inn. Reward: 5 gold.
            >>>>>>> reward
            ```

            **Piece by piece:**

            - Between `<<<<<<< HEAD` and `=======` is the version on your branch, the one HEAD points at.
            - Between `=======` and `>>>>>>> reward` is the version on the branch you're bringing in.
            - To resolve it, edit the file so it says what it should: one version, the other, or a mix of both. Then delete the three marker lines.
            - `git add quests.txt` tells Git it's resolved, and `git commit` makes the merge commit, with Notepad and the message ready, as before.

            Think of two scribes, each correcting their own copy of a town's book of laws. Where they corrected different pages, the clerk copies both corrections into the master copy. Where both rewrote the same sentence, the clerk can't guess which is right, so she brings both to the mayor to choose.

            **The rules:**

            1. Commit everything first: git status should say working tree clean.
            2. Switch to the branch that receives the changes, then git merge the other one.
            3. In a conflict, find every `<<<<<<<`, choose what the lines should say, and delete all three marker lines.
            4. git add each resolved file, then git commit.
            5. `git merge --abort` backs out of a merge that has conflicts, and puts everything back as it was before you started.
            6. Once a branch is merged, delete it with `git branch -d` and its name.

            **Common mistakes:**

            - Merging the wrong way round. On lantern, `git merge main` brings main into lantern, not lantern into main. Check the prompt first.
            - Leaving a marker line in the file. In a script, it's a compile error; in a text file, it's nonsense. Look for `<<<<<<<` before you git add.
            - Committing before every conflict is resolved: `error: Committing is not possible because you have unmerged files.` Resolve and git add each file first.
            - Deleting Git's message in Notepad. Keep it, then save and close.
            """,
        UnderTheHood = """
            **How Git merges.** Git finds the commit where the two branches parted, the newest commit both have. It works out what each branch changed since then, with a diff for each. Changes to different lines are both kept. Where both branches changed the same lines, differently, Git can't know which is right: that's a conflict. Because it compares three versions, the two branches and the commit they share, it's called a three-way merge.

            **Why two parents.** A merge commit records that both lines of work went into it. git log --graph draws it as two lines joining, and walking back from it through both parents reaches every commit of both branches. A fast-forward needs no such commit, because one branch was simply behind the other.

            **Unity's files.** Scenes, prefabs and settings are text (lesson 5.1.3), so Git can merge them, but their lines are hard to read, and a conflict in one is hard to put right by hand. The simple way to stay out of trouble: change a scene on one branch at a time.
            """,
        Words =
        [
            new GlossaryWord("fast-forward", "A merge where the branch you're on has no commits of its own, so Git just moves it forward to the other branch's newest commit."),
            new GlossaryWord("merge commit", "A commit with two parents, which joins two branches. Git makes one when both branches have new commits."),
        ],
        Examples =
        [
            new WorkedExample(
                "Fast-forward or merge commit?",
                """
                using Sharpen.Engine;

                Commit first = new Commit("e90aaed", "Add the first quest", null);
                Commit ring = new Commit("92ada22", "Add the ring quest", first);
                Commit lantern = new Commit("f3f610b", "Say where the lantern is", ring);
                Commit bram = new Commit("e88b2ee", "Add Bram to the party", ring);

                Debug.Log(HowToMerge(ring, lantern));
                Debug.Log(HowToMerge(lantern, bram));

                string HowToMerge(Commit ours, Commit theirs)
                {
                    for (Commit? commit = theirs; commit is not null; commit = commit.Parent)
                    {
                        if (commit.Hash == ours.Hash)
                        {
                            return $"Fast-forward to {theirs.Hash}";
                        }
                    }

                    return "Both have new commits: make a merge commit";
                }

                record Commit(string Hash, string Message, Commit? Parent);
                """,
                """
                This prints:

                ```text
                Fast-forward to f3f610b
                Both have new commits: make a merge commit
                ```

                A model of Git's first question when you merge. Walking back from the other branch's newest commit, does it pass through ours? Merging lantern into a main that's still at the ring quest, it does: main is simply behind, so it can move forward. But lantern and bram both started from the ring quest and went different ways, so neither is behind the other, and only a merge commit can join them.

                **Try this:** log `HowToMerge(first, bram)`. first is behind bram, so it's a fast-forward.
                """),
            new WorkedExample(
                "A three-way merge, line by line",
                """
                using Sharpen.Engine;

                string[] ancestor = ["Find the lost lantern.", "Deliver bread to the inn.", "Clear the wolves."];
                string[] ours = ["Find the lost lantern.", "Deliver bread to the inn. Reward: a free night.", "Clear the wolves."];
                string[] theirs = ["Find the old lantern.", "Deliver bread to the inn. Reward: 5 gold.", "Clear the wolves."];

                for (int i = 0; i < ancestor.Length; i++)
                {
                    if (ours[i] == theirs[i] || theirs[i] == ancestor[i])
                    {
                        Debug.Log(ours[i]);
                    }
                    else if (ours[i] == ancestor[i])
                    {
                        Debug.Log(theirs[i]);
                    }
                    else
                    {
                        Debug.Log("<<<<<<< HEAD");
                        Debug.Log(ours[i]);
                        Debug.Log("=======");
                        Debug.Log(theirs[i]);
                        Debug.Log(">>>>>>> reward");
                    }
                }
                """,
                """
                This prints:

                ```text
                Find the old lantern.
                <<<<<<< HEAD
                Deliver bread to the inn. Reward: a free night.
                =======
                Deliver bread to the inn. Reward: 5 gold.
                >>>>>>> reward
                Clear the wolves.
                ```

                A model of a three-way merge, for files with the same number of lines. For each line it compares three versions: the ancestor both branches started from, ours and theirs. If only one side changed a line, that side's change wins, which is why the old lantern comes in from theirs. If both changed it differently, it's a conflict, written with Git's markers. Git's real merge works on runs of lines, so it copes with lines added and removed as well.

                **Try this:** make theirs' bread line the same as ours. The conflict goes.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using Sharpen.Engine;

                string ancestor = "Rest at the inn.";
                string ours = "Rest at the inn for 1 gold.";
                string theirs = "Rest at the inn.";

                if (ours == theirs || theirs == ancestor)
                {
                    Debug.Log(ours);
                }
                else if (ours == ancestor)
                {
                    Debug.Log(theirs);
                }
                else
                {
                    Debug.Log("Conflict");
                }
                """,
                "What does this print?",
                ["Rest at the inn for 1 gold.", "Rest at the inn.", "Conflict", "Both lines"],
                0,
                "Only ours changed the line: theirs is the same as the ancestor. So ours wins, with no conflict."),
            new PredictQuestion(
                """
                using Sharpen.Engine;

                Commit first = new Commit("e90aaed", null);
                Commit ring = new Commit("92ada22", first);
                Commit lantern = new Commit("f3f610b", ring);

                bool behind = false;
                for (Commit? commit = lantern; commit is not null; commit = commit.Parent)
                {
                    if (commit.Hash == first.Hash)
                    {
                        behind = true;
                    }
                }

                Debug.Log(behind ? "Fast-forward" : "Merge commit");

                record Commit(string Hash, Commit? Parent);
                """,
                "What does this print?",
                ["Fast-forward", "Merge commit", "Nothing: the loop never ends", "f3f610b"],
                0,
                "Walking back from lantern passes ring, then first. A branch at first is behind lantern, so Git can just move it forward."),
        ],
        Exercises = [],
        PcTasks =
        [
            new PcTask
            {
                Id = "5.2.5.pc1",
                Title = "A fast-forward",
                Steps = """
                    1. In Git Bash, in QuestNotes, type the commands below, one at a time.

                    ```text
                    git switch main
                    git merge lantern
                    git log --oneline --all --graph
                    git branch -d lantern
                    ```
                    """,
                Expected = """
                    git merge moves main forward to lantern's commit:

                    ```text
                    Updating 92ada22..f3f610b
                    Fast-forward
                     quests.txt | 1 +
                     1 file changed, 1 insertion(+)
                    ```

                    The graph shows both names on the same commit, `(HEAD -> main, lantern)`, and git branch -d prints `Deleted branch lantern (was f3f610b).`, with your own hashes.
                    """,
                Troubleshooting = """
                    - `merge: lantern - not something we can merge`: there's no branch called lantern. Check the name with git branch.
                    - `Already up to date.`: main already has lantern's commits, perhaps because you committed the well line on main in lesson 5.2.4. Carry on.
                    - `error: cannot delete branch 'lantern'`: you're on lantern. Switch to main first.
                    """,
            },
            new PcTask
            {
                Id = "5.2.5.pc2",
                Title = "A merge commit",
                Steps = """
                    1. Type `git switch -c companions`. Open party.txt with Notepad, add `Bram - guardian` as a second line, save and close. Then type `git add party.txt` and `git commit -m "Add Bram to the party"`.
                    2. Type `git switch main`. Open quests.txt with Notepad, add `Escort the merchant to the coast.` as a new last line, save and close. Then type `git add quests.txt` and `git commit -m "Add the escort quest"`.
                    3. Type `git merge companions`. Notepad opens with a message. Leave it as it is: save, and close Notepad.
                    4. Type the commands below.

                    ```text
                    git log --oneline --graph
                    git branch -d companions
                    ```
                    """,
                Expected = """
                    Notepad's first line is `Merge branch 'companions'`. Once you close it, Git prints `Merge made by the 'ort' strategy.` The graph shows the two lines of work joining, with your own hashes:

                    ```text
                    *   473827f (HEAD -> main) Merge branch 'companions'
                    |\
                    | * e88b2ee (companions) Add Bram to the party
                    * | 0f422b7 Add the escort quest
                    |/
                    * f3f610b Say where the lantern is
                    ```

                    Both files have both changes: Bram is in party.txt, and the escort is in quests.txt.
                    """,
                Troubleshooting = """
                    - Git Bash seems stuck after git merge, with `hint: Waiting for your editor to close the file...`: Notepad is open, perhaps behind another window. Save it and close it.
                    - A different editor opened, such as Vim: core.editor isn't set to notepad. Type `:q` and press Enter to leave Vim, which keeps Git's message, then set it with lesson 5.2.1's third task.
                    - The commits are in a slightly different order in the graph: Git orders them by time, so that's fine.
                    """,
            },
            new PcTask
            {
                Id = "5.2.5.pc3",
                Title = "Make a conflict, and back out of it",
                Steps = """
                    1. Type `git switch -c reward`. In quests.txt, change the bread line to `Deliver bread to the inn. Reward: 5 gold.`, save and close. Type `git add quests.txt` and `git commit -m "Pay 5 gold for the bread"`.
                    2. Type `git switch main`. In quests.txt, change the same line to `Deliver bread to the inn. Reward: a free night.`, save and close. Type `git add quests.txt` and `git commit -m "Pay for the bread with a night at the inn"`.
                    3. Type the commands below, one at a time.

                    ```text
                    git merge reward
                    git status
                    cat quests.txt
                    git merge --abort
                    git status
                    ```
                    """,
                Expected = """
                    git merge reports the conflict, the prompt changes to (main|MERGING), and git status lists `both modified:   quests.txt` under Unmerged paths. cat shows the marker lines around the two bread lines. After git merge --abort, the prompt is back to (main), and git status says `nothing to commit, working tree clean`.
                    """,
                Troubleshooting = """
                    - The merge worked with no conflict: the two bread lines weren't on the same line, or one of the commits is missing. Check both branches' quests.txt with git switch and cat.
                    - `fatal: There is no merge to abort`: the merge wasn't left with a conflict, so there's nothing to back out of.
                    """,
            },
            new PcTask
            {
                Id = "5.2.5.pc4",
                Title = "Resolve the conflict",
                Steps = """
                    1. Type `git merge reward` again. It stops with the same conflict.
                    2. Type `notepad quests.txt`. Make the bread line `Deliver bread to the inn. Reward: 5 gold and a free night.`, and delete the three marker lines: `<<<<<<< HEAD`, `=======` and `>>>>>>> reward`. Save, and close Notepad.
                    3. Type the commands below. When git commit opens Notepad, save it and close it.

                    ```text
                    git status
                    git add quests.txt
                    git commit
                    git log --oneline --graph
                    git branch -d reward
                    ```
                    """,
                Expected = """
                    Before git add, git status still lists quests.txt under Unmerged paths. After it, it says `All conflicts fixed but you are still merging.` Notepad opens with `Merge branch 'reward'` on its first line, and some lines starting with #, which Git leaves out of the message. Then:

                    ```text
                    [main 5bf7abb] Merge branch 'reward'
                    ```

                    The graph shows reward joining main, and cat quests.txt shows one bread line, with both rewards.
                    """,
                Troubleshooting = """
                    - `error: Committing is not possible because you have unmerged files.`: the git add was missed. Run it, then commit.
                    - A marker line is still in the file: open it again, delete it, save, and git add it again before committing.
                    - You deleted Notepad's message and saved: Git says `Aborting commit due to empty commit message.` Type git commit again, and keep the message this time.
                    """,
            },
        ],
        DebugDrills = [],
        Quiz =
        [
            new QuizQuestion(
                "You're on main. What does git merge lantern do?",
                null,
                ["Brings lantern's commits into main", "Brings main's commits into lantern", "Deletes lantern", "Switches to lantern"],
                0,
                "git merge brings the named branch into the branch you're on."),
            new QuizQuestion(
                "When is a merge a fast-forward?",
                null,
                ["When the branch you're on has no commits of its own since the other branch left it", "When the files are small", "When there's a conflict", "When both branches have new commits"],
                0,
                "Then your branch is just behind, so Git moves it forward, and no merge commit is needed."),
            new QuizQuestion(
                "What is a merge conflict?",
                null,
                ["Two branches changed the same lines differently, so Git asks you to choose", "Two branches have the same name", "A merge into the wrong branch", "Git can't find the branch to merge"],
                0,
                "Changes to different lines merge on their own. Only the same lines changed two ways need you."),
            new QuizQuestion(
                "In this conflict, which version is on the branch you're on?",
                "<<<<<<< HEAD\nReward: a free night.\n=======\nReward: 5 gold.\n>>>>>>> reward",
                ["Reward: a free night.", "Reward: 5 gold.", "Both", "Neither"],
                0,
                "Between <<<<<<< HEAD and ======= is your branch's version; after ======= is the incoming branch's."),
            new QuizQuestion(
                "You've edited the file and deleted the markers. What next?",
                null,
                ["git add the file, then git commit", "git merge again", "git restore the file", "Nothing: Git sees the change itself"],
                0,
                "git add tells Git the conflict is resolved, and git commit makes the merge commit."),
        ],
        RecapCards =
        [
            new RecapCard("5.2.5.c1", "What does it mean to merge?", "To bring the commits from one branch into another, joining their changes: switch to the receiving branch, then git merge the other."),
            new RecapCard("5.2.5.c2", "What is a fast-forward?", "A merge where your branch has no commits of its own since the other left it, so Git just moves it forward. No merge commit is made."),
            new RecapCard("5.2.5.c3", "What is a merge conflict?", "When two branches changed the same lines differently, so Git can't merge them on its own and asks you to choose."),
            new RecapCard("5.2.5.c4", "How do you resolve a conflict?", "Edit the file to say what it should, delete the three marker lines, git add it, then git commit. git merge --abort backs out instead."),
        ],
    };

    private static LessonContent RemotesAndGitHub() => new()
    {
        LessonId = "5.2.6",
        Concept = """
            Everything so far lives in one folder on one PC. If the drive fails, or the PC is lost, the project goes, and every commit with it. And one day you'll want the project on a second PC.

            A **remote** is a copy of a repository somewhere else, such as on GitHub, that you send commits to and get them from. **GitHub** is a website that keeps Git repositories online, as a backup and a place to share them. A free account can have private repositories, which only you can see, and Emberfall's will be one. GitHub is only where the project is kept: the game itself never goes online.

            Three commands talk to a remote:

            - **git push** is the Git command that sends your new commits to a remote.
            - **git pull** is the Git command that gets new commits from a remote and merges them into your branch.
            - To **clone** is to copy a whole repository, with all its history, from a remote onto your computer.

            Think of a castle's records, with a second copy kept at the abbey across the valley. After each day's entries, a rider carries the new pages to the abbey. If the abbey's copy has entries from somewhere else, the rider brings those back. And if the castle burns down, a new one starts with a full copy from the abbey.

            **Connecting a repository to GitHub:**

            ```text
            git remote add origin https://github.com/ayla-stone/QuestNotes.git
            git push -u origin main
            ```

            **Piece by piece:**

            - `git remote add` gives the repository a remote. **origin** is the name Git gives the remote a repository was cloned from, and the usual name for your main remote. The address is the one GitHub shows for your repository.
            - `git push -u origin main` sends main's commits to origin. `-u` remembers that your main goes to origin's main, so from then on, plain `git push` and `git pull` are enough.

            **Signing in.** The **Git Credential Manager** is the sign-in helper that comes with Git for Windows: it signs you in to GitHub through your browser and remembers it. The first time you push, it opens a window. Choose to sign in with your browser, sign in to GitHub there, and approve it. Windows keeps the sign-in safe, so you aren't asked again. You never type a password into Git Bash. And never put a password, a token (a long code that works like a password) or a key in any file in a repository: anyone who can see the repository can read it.

            The first push prints:

            ```text
            To https://github.com/ayla-stone/QuestNotes.git
             * [new branch]      main -> main
            branch 'main' set up to track 'origin/main'.
            ```

            **Getting changes.** If commits reach GitHub from somewhere else, from your other PC or an edit on GitHub's website, `git pull` fetches them and merges them into your branch, usually as a fast-forward. If you've committed too, it makes a merge commit, and Notepad opens with the message, as in lesson 5.2.5. Git can join pulled commits another way, but this course merges, so tell Git once:

            ```text
            git config --global pull.rebase false
            ```

            **A refused push.** If GitHub has commits you don't, git push refuses, so they aren't lost:

            ```text
             ! [rejected]        main -> main (fetch first)
            error: failed to push some refs to 'https://github.com/ayla-stone/QuestNotes.git'
            ```

            git pull to bring them in, then git push again.

            **A copy on another PC:** `git clone https://github.com/ayla-stone/QuestNotes.git` makes a folder called QuestNotes with every file and every commit, and origin set up already.

            **The rules:**

            1. Make repositories private unless you mean to share them.
            2. Commit before you pull. Pull when you sit down to work, and push when you stop.
            3. Never put a password, token or key in a repository.
            4. Make a GitHub repository empty, with no README, when you'll push one you already have.

            **Common mistakes:**

            - `error: remote origin already exists`: you added it before. `git remote -v` shows its address.
            - `Everything up-to-date` when you expected a push: you haven't committed the change yet.
            - Trusting git status to know about GitHub. Its `Your branch is up to date with 'origin/main'` means as of the last push or pull; only git pull asks GitHub.
            """,
        UnderTheHood = """
            **Every copy is a whole repository.** Each copy, yours and GitHub's, holds the full history. You can commit, branch, log and diff with no internet at all; only push, pull and clone talk to the remote. If GitHub vanished, your PC would still have everything, and the other way round.

            **origin/main.** Git keeps a note of where each of the remote's branches was the last time it heard from it, called origin/main. git status compares your main with that note, not with GitHub. git pull is two steps: git fetch, which downloads new commits and updates the note, then git merge, which joins them into your branch.

            **Why a push can be refused.** A push only ever moves the remote's branch forward, like a fast-forward. If the remote's branch has a commit yours doesn't, moving it to your commit would drop that commit from the branch, so Git refuses and asks you to merge it in first.

            **Why no passwords.** GitHub doesn't accept your password from Git. The Credential Manager signs in through your browser and gets a token from GitHub, a long code that proves you signed in. It keeps the token in Windows' own Credential Manager, outside every repository, and hands it to GitHub each time Git talks to it.
            """,
        Words =
        [
            new GlossaryWord("origin", "The name Git gives the remote a repository was cloned from, and the usual name for your main remote."),
            new GlossaryWord("Git Credential Manager", "The sign-in helper that comes with Git for Windows. It signs you in to GitHub through your browser and remembers it."),
        ],
        Examples =
        [
            new WorkedExample(
                "What a push sends",
                """
                using Sharpen.Engine;

                List<string> local = ["e90aaed", "de82979", "c171620", "caabd6c"];
                List<string> github = ["e90aaed", "de82979"];

                List<string> toSend = local.Except(github).ToList();
                Debug.Log($"Sending {toSend.Count} commits: {string.Join(", ", toSend)}");

                github.AddRange(toSend);
                Debug.Log($"GitHub now has {github.Count} commits.");
                """,
                """
                This prints:

                ```text
                Sending 2 commits: c171620, caabd6c
                GitHub now has 4 commits.
                ```

                A model of git push, with each commit as its hash. GitHub already has the first two, so only the commits it doesn't have travel: Except (lesson 3.9.5) finds them, in order. Commits are never sent twice, which is why pushing a big history again and again stays quick.

                **Try this:** push again after the AddRange. Nothing is left to send: Git says `Everything up-to-date`.
                """),
            new WorkedExample(
                "A refused push, then a pull",
                """
                using Sharpen.Engine;

                List<string> local = ["e90aaed", "de82979", "5a6f0dd"];
                List<string> github = ["e90aaed", "de82979", "1375966"];

                Push();

                List<string> pulled = github.Except(local).ToList();
                local.AddRange(pulled);
                local.Add("cdb7685");
                Debug.Log($"Pulled {string.Join(", ", pulled)}, and joined it in with the merge commit cdb7685.");

                Push();

                void Push()
                {
                    List<string> missing = github.Except(local).ToList();
                    if (missing.Count > 0)
                    {
                        Debug.Log($"Rejected: GitHub has {string.Join(", ", missing)}, which you don't. Pull first.");
                        return;
                    }

                    List<string> toSend = local.Except(github).ToList();
                    github.AddRange(toSend);
                    Debug.Log($"Pushed {string.Join(", ", toSend)}.");
                }
                """,
                """
                This prints:

                ```text
                Rejected: GitHub has 1375966, which you don't. Pull first.
                Pulled 1375966, and joined it in with the merge commit cdb7685.
                Pushed 5a6f0dd, cdb7685.
                ```

                Both sides committed since they last met: you committed 5a6f0dd, and GitHub got 1375966 from your other PC. Push first checks that you have every commit GitHub has, and refuses if not, so nothing on GitHub is lost. The pull brings 1375966 in and joins it with a merge commit, and then the push goes through. It's a model: Git checks the same thing by walking back through parents.

                **Try this:** take 1375966 out of github. The first push goes straight through.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using Sharpen.Engine;

                List<string> local = ["e90aaed", "de82979", "c171620"];
                List<string> github = ["e90aaed"];

                Debug.Log(local.Except(github).Count());
                """,
                "How many commits would a push send?",
                ["2", "3", "1", "0"],
                0,
                "GitHub has e90aaed already, so only the two it doesn't have are sent."),
            new PredictQuestion(
                """
                using Sharpen.Engine;

                List<string> local = ["e90aaed", "de82979"];
                List<string> github = ["e90aaed", "de82979", "1375966"];

                bool refused = github.Except(local).Any();
                Debug.Log(refused ? "Rejected: pull first" : "Pushed");
                """,
                "What does this print?",
                ["Rejected: pull first", "Pushed", "Nothing", "1375966"],
                0,
                "GitHub has a commit, 1375966, that local doesn't, so a push would lose it from GitHub's branch. Git refuses until you pull."),
        ],
        Exercises = [],
        PcTasks =
        [
            new PcTask
            {
                Id = "5.2.6.pc1",
                Title = "A private repository on GitHub",
                Steps = """
                    1. On your PC, go to github.com in your browser. Sign up for a free account, or sign in if you have one. If you can, use the email you gave Git in lesson 5.2.1.
                    2. Click the + at the top right of the page, then New repository.
                    3. Under Repository name, type QuestNotes.
                    4. Choose Private.
                    5. Leave the README, .gitignore and licence options off, so the repository starts empty.
                    6. Click Create repository.
                    """,
                Expected = """
                    GitHub shows your new repository's page, with Private beside its name and a Quick setup box holding its address: https://github.com/, your user name, then /QuestNotes.git.
                    """,
                Troubleshooting = """
                    - You don't see Private: look under the visibility choice, near the repository's name. Public means anyone can see it.
                    - You made it with a README: GitHub then has a commit your repository doesn't, and your first push is refused. Make another, empty one, called QuestNotes2, and use that.
                    - GitHub asks you to confirm your email: do that first, then carry on.
                    """,
            },
            new PcTask
            {
                Id = "5.2.6.pc2",
                Title = "Push to GitHub",
                Steps = """
                    1. On the repository's page, under Quick setup, make sure HTTPS is chosen, so the address starts https://, and click the copy button beside it.
                    2. In Git Bash, in QuestNotes, type the commands below, with your own address in place of Ayla's. To paste, right-click and choose Paste.
                    3. When the push opens a window to sign in to GitHub, choose to sign in with your browser, sign in to GitHub there if it asks, and approve the Git Credential Manager. Then go back to Git Bash.
                    4. Reload the repository's page on GitHub.

                    ```text
                    git config --global pull.rebase false
                    git remote add origin https://github.com/ayla-stone/QuestNotes.git
                    git remote -v
                    git push -u origin main
                    ```
                    """,
                Expected = """
                    git remote -v lists origin twice, for fetch and for push, with your address. The push ends:

                    ```text
                    To https://github.com/ayla-stone/QuestNotes.git
                     * [new branch]      main -> main
                    branch 'main' set up to track 'origin/main'.
                    ```

                    On GitHub, the page now lists quests.txt and party.txt, and a count of your commits.
                    """,
                Troubleshooting = """
                    - Git Bash asks for a username or password: the Credential Manager isn't being used. Press Ctrl+C, run the Git for Windows installer again, and keep Git Credential Manager on its page. Never type a password or a token into Git Bash, or put one in a file.
                    - `remote: Repository not found.`: the address has a typo, or you signed in to a different GitHub account. Check with git remote -v, and fix it with `git remote set-url origin` and the right address.
                    - `error: remote origin already exists`: it's set already. Check it with git remote -v.
                    - `! [rejected]`: the GitHub repository isn't empty. Use an empty one, as in the first task.
                    """,
            },
            new PcTask
            {
                Id = "5.2.6.pc3",
                Title = "A change from elsewhere: git pull",
                Steps = """
                    1. On GitHub, open QuestNotes, click party.txt, and click the pencil to edit it.
                    2. Add `Cass - cleric` as a new last line. Click Commit changes, keep the message GitHub suggests, and click Commit changes again.
                    3. In Git Bash, in QuestNotes, type the commands below.

                    ```text
                    git status
                    git pull
                    git log --oneline
                    cat party.txt
                    ```
                    """,
                Expected = """
                    git status still says `Your branch is up to date with 'origin/main'`: it hasn't asked GitHub. git pull brings the commit in as a fast-forward:

                    ```text
                    Updating 5bf7abb..192886b
                    Fast-forward
                     party.txt | 1 +
                     1 file changed, 1 insertion(+)
                    ```

                    The log's top line is GitHub's commit, `Update party.txt`, and cat shows Cass.
                    """,
                Troubleshooting = """
                    - `There is no tracking information for the current branch.`: the -u was missing from your first push. Type `git push -u origin main`, then git pull.
                    - `Already up to date.`: the edit on GitHub wasn't committed. Check that party.txt on GitHub shows Cass.
                    """,
            },
            new PcTask
            {
                Id = "5.2.6.pc4",
                Title = "Clone a copy",
                Steps = """
                    1. In Git Bash, type the commands below, with your own address. The last word of git clone names the new folder, so it doesn't clash with QuestNotes.

                    ```text
                    cd ~
                    git clone https://github.com/ayla-stone/QuestNotes.git QuestNotes-copy
                    cd QuestNotes-copy
                    git log --oneline
                    git remote -v
                    ```
                    """,
                Expected = """
                    git clone prints `Cloning into 'QuestNotes-copy'...` and how much it received. The copy's log is the same as QuestNotes', commit for commit, and origin is already set to your GitHub address.
                    """,
                Troubleshooting = """
                    - `fatal: destination path 'QuestNotes-copy' already exists`: choose another folder name at the end.
                    - The log is shorter than QuestNotes': some commits weren't pushed. In QuestNotes, git push, then git pull in the copy.
                    """,
            },
            new PcTask
            {
                Id = "5.2.6.pc5",
                Title = "A refused push, put right",
                Steps = """
                    1. In QuestNotes-copy, add `Find the shepherd's lost dog.` to quests.txt with Notepad, then type `git add quests.txt`, `git commit -m "Add the lost dog quest"` and `git push`.
                    2. Type `cd ~/QuestNotes`. Add `Dell - shade` to party.txt with Notepad, then type `git add party.txt` and `git commit -m "Add Dell to the party"`.
                    3. Type the commands below. When git pull opens Notepad with a merge message, save it and close it.

                    ```text
                    git push
                    git pull
                    git push
                    git log --oneline --graph
                    ```
                    """,
                Expected = """
                    The first push is refused, because GitHub has the lost dog commit and QuestNotes doesn't:

                    ```text
                     ! [rejected]        main -> main (fetch first)
                    error: failed to push some refs to 'https://github.com/ayla-stone/QuestNotes.git'
                    ```

                    Hints follow, saying to pull first. git pull merges, with a message like `Merge branch 'main' of https://github.com/ayla-stone/QuestNotes`, and the second push goes through. The graph shows the two lines of work joining.
                    """,
                Troubleshooting = """
                    - `fatal: Need to specify how to reconcile divergent branches.`: the pull.rebase setting is missing. Type `git config --global pull.rebase false`, then git pull again.
                    - The first push went through: the copy's push didn't happen. Do step 1's git push, then try again.
                    - When you've finished, you can delete the QuestNotes-copy folder in File Explorer: everything is on GitHub and in QuestNotes.
                    """,
            },
        ],
        DebugDrills = [],
        Quiz =
        [
            new QuizQuestion(
                "What is a remote?",
                null,
                ["A copy of a repository somewhere else, such as on GitHub, that you send commits to and get them from", "A branch on your PC", "Another name for a commit", "A file listing what Git leaves out"],
                0,
                "Your repository and the remote each hold the whole history. git push and git pull keep them in step."),
            new QuizQuestion(
                "What does git push do?",
                null,
                ["Sends your new commits to a remote", "Gets new commits from a remote", "Commits your changes", "Copies a repository onto your PC"],
                0,
                "Push sends; pull gets and merges; clone copies the whole repository."),
            new QuizQuestion(
                "git push says `! [rejected] main -> main (fetch first)`. What do you do?",
                null,
                ["git pull to merge in GitHub's new commits, then git push again", "Delete the repository on GitHub", "Push again until it works", "Make a new branch"],
                0,
                "GitHub has commits you don't. Pull them in, then your push can go through without losing them."),
            new QuizQuestion(
                "Where should a GitHub password or token go?",
                null,
                ["Nowhere in a repository: the Git Credential Manager signs you in and keeps it, outside every repository", "In a file called password.txt in the repository", "In the commit message", "In the .gitconfig file"],
                0,
                "Anyone who can see a repository can read every file in its history. Sign in through the Credential Manager instead."),
            new QuizQuestion(
                "What does git clone do?",
                null,
                ["Copies a whole repository, with all its history, from a remote onto your computer", "Copies one file", "Makes a branch", "Sends your commits to GitHub"],
                0,
                "A clone is a complete repository, with origin already set up."),
        ],
        RecapCards =
        [
            new RecapCard("5.2.6.c1", "What is a remote?", "A copy of a repository somewhere else, such as on GitHub, that you send commits to and get them from. Your main one is usually called origin."),
            new RecapCard("5.2.6.c2", "git push or git pull?", "git push sends your new commits to the remote; git pull gets its new commits and merges them into your branch."),
            new RecapCard("5.2.6.c3", "A push is rejected with (fetch first). Why, and what now?", "GitHub has commits you don't. git pull to merge them in, then git push again."),
            new RecapCard("5.2.6.c4", "How do you sign in to GitHub from Git?", "Through the Git Credential Manager, which opens your browser the first time. Never put a password, token or key in a repository."),
        ],
    };

    private static LessonContent GitForUnity() => new()
    {
        LessonId = "5.2.7",
        Concept = """
            A Unity project is a folder, so Git can keep it. But not everything in the folder should be kept, and one kind of file must never be left behind.

            A **meta file** is a small file Unity makes beside every asset, holding its ID and settings. It must be kept in Git along with its asset. Beside Startup.cs, Unity makes Startup.cs.meta; beside the Scenes folder, Scenes.meta. Unity's Project window hides them, but they're there. Each starts like this:

            ```text
            fileFormatVersion: 2
            guid: 3b5c8e1f9a2d4c6e8f0a1b2c3d4e5f60
            ```

            The guid is the asset's ID: 32 letters and digits, different for every asset. Scenes and prefabs point at assets by ID, not by name, which is how you can rename a script without breaking the game objects that use it. Lose a meta file, and Unity makes a new one with a new ID, and everything that pointed at the old one breaks: a game object's script shows as missing.

            A **.gitignore** is a file listing what Git should leave out of a repository, such as Unity's Library folder, which Unity rebuilds itself.

            **What to keep, and what to leave out.** Unity's manual says to keep the Assets, Packages and ProjectSettings folders, and to leave out Library, Temp and UserSettings. Logs holds Unity's log files, which are no use to anyone else, and Unity makes the .sln and .csproj files for your IDE (lesson 5.1.8) whenever it needs them. So Emberfall's .gitignore, a file in the project's top folder, is:

            ```text
            # Unity makes these itself
            /Library/
            /Temp/
            /Logs/
            /UserSettings/
            /obj/

            # Builds of the game
            /Build/
            /Builds/

            # Files Unity makes for your code editor
            .vs/
            .idea/
            *.csproj
            *.sln
            *.slnx
            *.user
            ```

            **Piece by piece:**

            - A line starting with # is a comment.
            - A / at the end matches only folders. A / at the start matches only at the top of the project, beside the .gitignore, so /Library/ is the project's Library, not a folder called Library deep inside Assets.
            - `*` is a **wildcard**, as in lesson 4.7.4: `*.csproj` matches every file whose name ends .csproj, in any folder.
            - Everything else, including every meta file, is kept.

            **Unity's settings for Git.** Two settings in Edit > Project Settings matter, and both are right in a new project: check them once.

            - Version Control: Mode should be Visible meta files, so the meta files are ordinary files that Git can see.
            - Editor: Asset Serialization's Mode should be Force Text, so scenes, prefabs and settings are saved as text, which Git can diff and merge.

            Think of packing for a long journey. The map, the journal and the letters go in the bag. The ashes of last night's fire don't: you can make a new fire wherever you stop. Library is the ashes.

            **The rules:**

            1. The repository's top folder is the Unity project's folder, the one holding Assets, and the .gitignore goes there.
            2. Add the .gitignore before the first commit, so Library is never committed.
            3. Commit every meta file with its asset. Move, rename and delete assets in Unity, which does the same to the meta file.
            4. Save your scene in Unity before you commit. Git only sees what's on the disk.

            **Common mistakes:**

            - Committing Library: thousands of files, rebuilt anyway. If git status lists Library/, the .gitignore is missing, misnamed or in the wrong folder.
            - Committing an asset without its meta file, by adding files one by one. In a Unity project, use `git add .` and read git status.
            - Moving or deleting an asset in File Explorer, which leaves its meta file behind.
            - Committing with the scene unsaved, so the commit has the old version.
            """,
        UnderTheHood = """
            **The other half of every link.** A scene doesn't say "the Startup script": it says the script whose guid is 3b5c8e1f... So a scene in one commit and its script's meta file in another must agree. That's why a meta file matters as much as the asset beside it.

            **Text assets.** With Force Text, a scene is a text file in YAML (lesson 5.1.3), so git diff can show which values changed, such as a game object's new name. Saved as binary, Git could only say that the file changed.

            **What a .gitignore can't do.** It only keeps out files Git isn't tracking yet. A file that's already been committed stays tracked even after you add it to the .gitignore, until you take it out with `git rm --cached`. That's why the .gitignore comes first.

            **A clone has no Library.** The first time Unity opens a freshly cloned project, it imports every asset and builds Library again. It takes a while, like a new project's first opening, and then everything is as it was.

            **Line endings.** Windows ends each line of a text file with two characters, and other systems with one. Git for Windows changes them as files go in and out, and may print a warning about LF and CRLF when it does. The warning is harmless.
            """,
        Examples =
        [
            new WorkedExample(
                "Which files does Git keep?",
                """
                using Sharpen.Engine;

                string[] leaveOut = ["Library/", "Temp/", "Logs/", "UserSettings/", ".csproj", ".sln"];
                string[] paths =
                [
                    "Assets/Startup.cs",
                    "Assets/Startup.cs.meta",
                    "Library/ScriptAssemblies/Assembly-CSharp.dll",
                    "Assembly-CSharp.csproj",
                    "ProjectSettings/ProjectVersion.txt",
                    "Logs/AssetImportWorker0.log",
                ];

                foreach (string path in paths)
                {
                    bool ignored = leaveOut.Any(rule => rule.EndsWith('/') ? path.StartsWith(rule) : path.EndsWith(rule));
                    Debug.Log(ignored ? $"Leave out: {path}" : $"Commit: {path}");
                }
                """,
                """
                This prints:

                ```text
                Commit: Assets/Startup.cs
                Commit: Assets/Startup.cs.meta
                Leave out: Library/ScriptAssemblies/Assembly-CSharp.dll
                Leave out: Assembly-CSharp.csproj
                Commit: ProjectSettings/ProjectVersion.txt
                Leave out: Logs/AssetImportWorker0.log
                ```

                A model of a .gitignore. A rule ending with / is a folder, so it matches any path starting with it; any other rule matches the end of a name, as `*.csproj` does. Any (lesson 3.8.6) asks whether some rule matches. A real .gitignore has more to it, such as the / at the start, but the idea is the same: everything is kept unless a rule leaves it out.

                **Try this:** add `"Assets/Library/Notes.txt"`. It's kept, because it doesn't start with Library/: the rule is only for the top folder, as /Library/ is.
                """),
            new WorkedExample(
                "Every asset has its meta file",
                """
                using Sharpen.Engine;

                string[] files =
                [
                    "Assets/Scenes.meta",
                    "Assets/Scenes/FirstScene.unity",
                    "Assets/Scenes/FirstScene.unity.meta",
                    "Assets/Startup.cs",
                    "Assets/Greeter.cs.meta",
                    "Assets/Map.png",
                    "Assets/Map.png.meta",
                ];

                foreach (string file in files.Where(name => !name.EndsWith(".meta")))
                {
                    if (!files.Contains(file + ".meta"))
                    {
                        Debug.LogWarning($"{file} has no meta file: Unity will give it a new ID.");
                    }
                }

                foreach (string meta in files.Where(name => name.EndsWith(".meta")))
                {
                    string asset = meta[..^5];
                    if (!files.Contains(asset) && !files.Any(name => name.StartsWith(asset + "/")))
                    {
                        Debug.LogWarning($"{meta} has no asset: it was moved or deleted outside Unity.");
                    }
                }
                """,
                """
                This prints:

                ```text
                Assets/Startup.cs has no meta file: Unity will give it a new ID.
                Assets/Greeter.cs.meta has no asset: it was moved or deleted outside Unity.
                ```

                The first loop checks that every asset has its meta file beside it: the asset's name with .meta on the end. The second checks every meta file has its asset: `[..^5]` (lesson 1.15.2) takes the five characters of .meta off. Scenes.meta belongs to a folder, so it counts as long as something is inside Assets/Scenes/. A project with either problem is one where links are about to break.

                **Try this:** add `"Assets/Startup.cs.meta"` to the files. The first warning goes.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using Sharpen.Engine;

                string[] leaveOut = ["Library/", ".csproj"];
                string path = "Library/ShaderCache/Text.shader";

                bool ignored = leaveOut.Any(rule => rule.EndsWith('/') ? path.StartsWith(rule) : path.EndsWith(rule));
                Debug.Log(ignored ? "Leave out" : "Commit");
                """,
                "What does this print?",
                ["Leave out", "Commit", "Library/", "False"],
                0,
                "The first rule ends with /, so it's a folder rule, and the path starts with Library/. Everything inside Library is left out."),
            new PredictQuestion(
                """
                using Sharpen.Engine;

                string meta = "Assets/Map.png.meta";
                Debug.Log(meta[..^5]);
                """,
                "What does this print?",
                ["Assets/Map.png", "Assets/Map", ".meta", "Assets/Map.png.meta"],
                0,
                "`[..^5]` keeps everything except the last five characters, .meta, leaving the asset the meta file belongs to."),
        ],
        Exercises = [],
        PcTasks =
        [
            new PcTask
            {
                Id = "5.2.7.pc1",
                Title = "Check Unity's settings for Git",
                Steps = """
                    1. Open the Practice project from Unity Hub.
                    2. Choose Edit > Project Settings, and click Version Control on the left.
                    3. Look at Mode.
                    4. Click Editor on the left, and find Asset Serialization. Look at its Mode.
                    5. Close the Project Settings window.
                    """,
                Expected = """
                    Version Control's Mode says Visible meta files, and Asset Serialization's Mode says Force Text. Both are Unity's defaults, so there's nothing to change.
                    """,
                Troubleshooting = """
                    - Mode says Hidden meta files: choose Visible meta files.
                    - Asset Serialization's Mode says Mixed or Force Binary: choose Force Text. Unity saves every asset again as text, which takes a moment.
                    - You can't find Asset Serialization: it's on the Editor page of Project Settings, not in Preferences.
                    """,
            },
            new PcTask
            {
                Id = "5.2.7.pc2",
                Title = "Find the meta files",
                Steps = """
                    1. In Unity's Project window, right-click Assets and choose Show in Explorer. File Explorer opens Practice's folder, with Assets in it.
                    2. Right-click an empty space in that folder and choose Open Git Bash here. On Windows 11, it's under Show more options.
                    3. In Git Bash, type the commands below.

                    ```text
                    pwd
                    ls
                    ls Assets
                    cat Assets/Scenes.meta
                    ```
                    """,
                Expected = """
                    pwd ends with /Practice. ls lists Assets, Library, Packages and ProjectSettings, among others such as Logs, Temp and UserSettings. ls Assets shows each asset with its meta file beside it, such as Greeter.cs and Greeter.cs.meta, Scenes and Scenes.meta. cat prints the folder's meta file, starting with `fileFormatVersion: 2` and a `guid:` line of 32 letters and digits.
                    """,
                Troubleshooting = """
                    - Open Git Bash here isn't in the menu: Windows Explorer integration was unticked when Git was installed. Click File Explorer's address bar and copy the folder's path. Open Git Bash from the Start menu, type `cd`, a space and a single quote, paste the path, type another single quote, and press Enter, such as `cd 'C:\Users\Ayla\Practice'`.
                    - pwd ends with /Assets: you opened Git Bash inside Assets. Type `cd ..` to go up to Practice's folder.
                    - ls Assets shows no .meta files: Version Control's Mode is Hidden meta files. Do the first task.
                    """,
            },
            new PcTask
            {
                Id = "5.2.7.pc3",
                Title = "Put Practice in Git, with a .gitignore",
                Steps = """
                    1. In Git Bash, in Practice's folder, type `git init`.
                    2. Type `notepad .gitignore`, choose Yes to create it, and type in the lines in the first box below. Save, and close Notepad.
                    3. Type the commands in the second box, one at a time, reading git status each time.

                    ```text
                    # Unity makes these itself
                    /Library/
                    /Temp/
                    /Logs/
                    /UserSettings/
                    /obj/

                    # Builds of the game
                    /Build/
                    /Builds/

                    # Files Unity makes for your code editor
                    .vs/
                    .idea/
                    *.csproj
                    *.sln
                    *.slnx
                    *.user
                    ```

                    ```text
                    git status
                    git add .
                    git status
                    git commit -m "Add the Practice project"
                    ```
                    """,
                Expected = """
                    The first git status lists only these as untracked: `.gitignore`, `Assets/`, `Packages/` and `ProjectSettings/`, and perhaps a small file called .vsconfig, which tells Visual Studio what Unity needs and is fine to commit. Library, Logs, Temp and UserSettings aren't there. After git add, the list of new files includes a .meta file beside every asset. The commit prints `[main (root-commit)`, a hash and your message, then how many files went in.
                    """,
                Troubleshooting = """
                    - git status lists Library/: the .gitignore isn't working. Type `ls -a`. If it's called .gitignore.txt, rename it with `mv .gitignore.txt .gitignore`. If it's missing, you're in the wrong folder: it must be beside Assets.
                    - Warnings such as `LF will be replaced by CRLF`: Git is changing line endings for Windows. They're harmless.
                    - You committed Library before adding the .gitignore: type `git rm -r --cached Library`, then `git commit -m "Stop tracking Library"`.
                    - Another folder Unity or your IDE made is listed, such as one whose name starts with a dot: add a line for it to the .gitignore, the same way, and check git status again.
                    """,
            },
            new PcTask
            {
                Id = "5.2.7.pc4",
                Title = "Rename in Unity, and the meta file follows",
                Steps = """
                    1. In Unity's Project window, open Assets, then Scenes. Rename the Woods scene to Forest: click it, press F2, type Forest, and press Enter.
                    2. In Git Bash, in Practice's folder, type the commands below.

                    ```text
                    git status
                    git add .
                    git status
                    git commit -m "Rename the Woods scene to Forest"
                    ```
                    """,
                Expected = """
                    Before git add, git status lists Woods.unity and Woods.unity.meta as deleted, and Forest.unity and Forest.unity.meta as untracked. After git add, it sees they're the same files with new names:

                    ```text
                            renamed:    Assets/Scenes/Woods.unity -> Assets/Scenes/Forest.unity
                            renamed:    Assets/Scenes/Woods.unity.meta -> Assets/Scenes/Forest.unity.meta
                    ```

                    A settings file in ProjectSettings may be listed as modified too: Unity keeps a list of scenes that names it. Commit it as well.
                    """,
                Troubleshooting = """
                    - Your scene is called something else, such as SampleScene: rename whichever scene is in Assets/Scenes.
                    - Only the scene is renamed, and its meta file is listed as deleted: it was renamed in File Explorer, not in Unity. Rename it back there, then do it in Unity.
                    """,
            },
        ],
        DebugDrills = [],
        Quiz =
        [
            new QuizQuestion(
                "What is a meta file?",
                null,
                ["A small file Unity makes beside every asset, holding its ID and settings", "A list of files Git leaves out", "Unity's log of what it imported", "A backup copy of an asset"],
                0,
                "Every asset, folders included, gets one, named after the asset with .meta on the end."),
            new QuizQuestion(
                "Why must a meta file be committed with its asset?",
                null,
                ["It holds the asset's ID, which scenes and prefabs use; without it, Unity makes a new ID and those links break", "Unity won't open a project without every meta file", "It holds the asset's only copy", "Git needs it to compress the asset"],
                0,
                "Scenes point at assets by ID. A new meta file means a new ID, and the old links point at nothing."),
            new QuizQuestion(
                "Which of these belongs in a Unity project's .gitignore?",
                null,
                ["/Library/", "/Assets/", "/ProjectSettings/", "*.meta"],
                0,
                "Library is Unity's own working files, rebuilt whenever it's needed. Assets, ProjectSettings and every meta file must be kept."),
            new QuizQuestion(
                "In a .gitignore, what does this line leave out?",
                "*.csproj",
                ["Every file whose name ends .csproj, in any folder", "A folder called csproj", "Only a file called *.csproj", "Nothing: it's a comment"],
                0,
                "The * is a wildcard standing for any characters, so it matches every project file Unity makes for your IDE."),
            new QuizQuestion(
                "Which Unity setting saves scenes as text that Git can diff and merge?",
                null,
                ["Asset Serialization's Mode: Force Text, on the Editor page of Project Settings", "Version Control's Mode: Hidden meta files", "External Script Editor in Preferences", "The scene list in Build Profiles"],
                0,
                "Force Text is Unity's default. Visible meta files, also the default, is the Version Control setting Git needs."),
        ],
        RecapCards =
        [
            new RecapCard("5.2.7.c1", "What is a meta file?", "A small file Unity makes beside every asset, holding its ID and settings. It must be committed with its asset, or links to the asset break."),
            new RecapCard("5.2.7.c2", "What is a .gitignore?", "A file listing what Git should leave out of a repository, such as Unity's Library folder. It goes in the project's top folder, before the first commit."),
            new RecapCard("5.2.7.c3", "Which folders of a Unity project are committed?", "Assets, Packages and ProjectSettings. Library, Temp, Logs and UserSettings are left out."),
            new RecapCard("5.2.7.c4", "Which two Unity settings matter for Git?", "Version Control's Mode, Visible meta files, and Asset Serialization's Mode, Force Text. Both are Unity's defaults."),
        ],
    };

    private static LessonContent LargeFilesAndGitLfs() => new()
    {
        LessonId = "5.2.8",
        Concept = """
            Git keeps every version of every file, for good, in every copy of the repository. For text, that costs little: a changed line is a small change. A picture is different. Change a few pixels of a 20 MB map, and Git keeps a whole new 20 MB file. Ten changes later, every clone carries 200 MB of old maps that nobody needs, and pushing and cloning slow to a crawl. GitHub also refuses any single file over 100 MB.

            **Git LFS** is Git Large File Storage: an add-on that keeps big files, such as pictures and sounds, out of the history, with small pointers in their place. The big files themselves are kept apart, on GitHub's LFS storage and in a corner of .git, and a clone downloads only the versions it needs.

            A **pointer file** is a small text file Git LFS puts in the history in place of a big file, holding the big file's hash and size. Every commit has the pointer; the picture is fetched when you need it. A pointer looks like this:

            ```text
            version https://git-lfs.github.com/spec/v1
            oid sha256:bb71b99a92ccee0d5c2fda0aa2899baa5b365c2669166e23e3881c54456f535b
            size 2000
            ```

            Think of a library that keeps its rare maps in a vault. The catalogue has a card for every map saying which drawer it's in, and the reading room fetches only the map you ask for. The catalogue stays light enough to carry; the vault holds the heavy things.

            **Setting it up:**

            ```text
            git lfs install
            git lfs track "*.png"
            git lfs track "*.wav"
            git add .gitattributes
            ```

            **Piece by piece:**

            - `git lfs install` sets Git LFS up for your user account. You do it once on each PC. Git LFS came with Git for Windows, when you ticked it in lesson 5.2.1.
            - `git lfs track "*.png"` tells Git LFS to look after every file whose name ends .png. The quotes keep the `*` for Git LFS: without them, Git Bash would swap `*.png` for the names of the PNG files in the folder.
            - Each rule is written to a file called .gitattributes, in the repository's top folder, as a line such as `*.png filter=lfs diff=lfs merge=lfs -text`. Commit it, so every copy of the repository follows the same rules.
            - From then on, git add, git commit and git push work exactly as before. `git lfs ls-files` lists the files Git LFS is looking after.

            **What to track in a Unity project:** pictures (`*.png`, `*.jpg`, `*.psd`) and sounds (`*.wav`, `*.mp3`, `*.ogg`). Scripts, scenes, prefabs and meta files are text, so they stay with Git, which handles text best. A meta file isn't caught by `*.png`, because Map.png.meta ends .meta.

            **The rules:**

            1. Run git lfs install once on each PC.
            2. Track a kind of file before you commit the first one: tracking doesn't change files that are already committed.
            3. Commit the .gitattributes.
            4. Put each pattern in double quotes.

            **Common mistakes:**

            - Committing pictures first and tracking them afterwards. They're already in the history as ordinary files, and stay there.
            - Leaving out the quotes, so only the PNG files already in the folder are tracked, by name, not every PNG to come.
            - Not committing .gitattributes, so another PC doesn't know which files to hand to Git LFS.
            - `git: 'lfs' is not a git command`: Git LFS isn't installed. Run the Git for Windows installer again, and tick Git LFS.
            """,
        UnderTheHood = """
            **How it works.** Git lets add-ons filter files on their way in and out. The `filter=lfs` in .gitattributes hands each matching file to Git LFS as it's staged. Git LFS keeps the real file in .git/lfs, and gives Git the pointer file to store instead. When you switch branches or clone, Git LFS swaps each pointer back for its file, downloading it first if it isn't there. `diff=lfs` and `merge=lfs` stop Git trying to diff or merge the file's insides, and `-text` stops it changing line endings, which would spoil a picture.

            **A hash of its own.** The pointer's oid is the file's SHA-256 hash, from a hash function like SHA-1 but longer. Git LFS keeps each version under that name, so two identical pictures are stored once.

            **On GitHub.** git push sends the LFS files to GitHub's LFS storage along with the commits. Every GitHub account gets a free amount of LFS storage, and a text game like Emberfall, with a handful of pictures and sounds, stays well inside it.

            **Why not track everything?** Git is very good at text: it stores the small differences between versions and squeezes them. Pictures and sounds don't shrink that way, which is exactly where LFS helps.
            """,
        Words =
        [
            new GlossaryWord("pointer file", "A small text file Git LFS puts in the history in place of a big file, holding the big file's hash and size."),
        ],
        Examples =
        [
            new WorkedExample(
                "Which files does Git LFS look after?",
                """
                using Sharpen.Engine;

                string[] gitattributes =
                [
                    "*.png filter=lfs diff=lfs merge=lfs -text",
                    "*.wav filter=lfs diff=lfs merge=lfs -text",
                ];
                string[] files = ["Assets/Art/Map.png", "Assets/Art/Map.png.meta", "Assets/Sounds/Rain.wav", "Assets/Startup.cs"];

                List<string> endings = gitattributes.Select(line => line.Split(' ')[0].TrimStart('*')).ToList();

                foreach (string file in files)
                {
                    bool lfs = endings.Any(ending => file.EndsWith(ending));
                    Debug.Log(lfs ? $"Git LFS: {file}" : $"Git: {file}");
                }
                """,
                """
                This prints:

                ```text
                Git LFS: Assets/Art/Map.png
                Git: Assets/Art/Map.png.meta
                Git LFS: Assets/Sounds/Rain.wav
                Git: Assets/Startup.cs
                ```

                A model of how .gitattributes is read. Each line's first word is its pattern, and TrimStart takes the `*` off, leaving the ending to match, such as .png. The map and the rain sound go to Git LFS; the map's meta file and the script stay with Git, because their names don't end with a tracked ending.

                **Try this:** add a line for `*.ogg` and a file `"Assets/Sounds/Theme.ogg"`.
                """),
            new WorkedExample(
                "What ten versions of a map cost",
                """
                using Sharpen.Engine;

                int mapMegabytes = 20;
                int versions = 10;

                Debug.Log($"Without Git LFS, every clone holds {mapMegabytes * versions} MB of maps.");
                Debug.Log($"With Git LFS, a clone downloads {mapMegabytes} MB: the one version it needs.");
                Debug.Log($"The history holds {versions} pointer files of about 130 bytes each.");
                """,
                """
                This prints:

                ```text
                Without Git LFS, every clone holds 200 MB of maps.
                With Git LFS, a clone downloads 20 MB: the one version it needs.
                The history holds 10 pointer files of about 130 bytes each.
                ```

                Without Git LFS, every version of the map is in the history, and every clone gets the whole history. With it, the history holds only pointers, and the clone fetches the picture for the commit it's on. Old versions stay on GitHub, ready if you ever switch back to them.

                **Try this:** make it 50 versions of a 20 MB map: a whole gigabyte without Git LFS.
                """),
            new WorkedExample(
                "A pointer file, made in C#",
                """
                using System.Security.Cryptography;
                using Sharpen.Engine;

                byte[] picture = new byte[2000];
                for (int i = 0; i < picture.Length; i++)
                {
                    picture[i] = (byte)(i % 256);
                }

                string oid = Convert.ToHexString(SHA256.HashData(picture)).ToLower();
                Debug.Log("version https://git-lfs.github.com/spec/v1");
                Debug.Log($"oid sha256:{oid}");
                Debug.Log($"size {picture.Length}");
                """,
                """
                This prints:

                ```text
                version https://git-lfs.github.com/spec/v1
                oid sha256:bb71b99a92ccee0d5c2fda0aa2899baa5b365c2669166e23e3881c54456f535b
                size 2000
                ```

                The array stands in for a picture: 2000 bytes. SHA256 works like the SHA1 of lesson 5.2.3, with a longer hash. These three lines are exactly the pointer Git LFS would put in the history for a file holding those bytes: which kind of pointer it is, the file's hash, and its size in bytes.

                **Try this:** change one byte, such as `picture[0] = 1;` after the loop. The oid changes completely, and the size doesn't.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using Sharpen.Engine;

                string line = "*.wav filter=lfs diff=lfs merge=lfs -text";
                Debug.Log(line.Split(' ')[0]);
                """,
                "What does this print?",
                ["*.wav", "filter=lfs", "*.wav filter=lfs", "wav"],
                0,
                "Split cuts the line at each space, and index 0 is the first part: the pattern."),
            new PredictQuestion(
                """
                using Sharpen.Engine;

                string[] endings = [".png", ".wav"];
                string file = "Assets/Art/Map.png.meta";

                Debug.Log(endings.Any(ending => file.EndsWith(ending)) ? "Git LFS" : "Git");
                """,
                "What does this print?",
                ["Git", "Git LFS", "Assets/Art/Map.png", ".png"],
                0,
                "The name ends .meta, not .png, so no pattern matches. Meta files are text, and stay with Git."),
        ],
        Exercises = [],
        PcTasks =
        [
            new PcTask
            {
                Id = "5.2.8.pc1",
                Title = "Set up Git LFS",
                Steps = """
                    1. Open Git Bash, and type the commands below.

                    ```text
                    git lfs version
                    git lfs install
                    ```
                    """,
                Expected = """
                    git lfs version prints Git LFS's version, starting `git-lfs/3.` and naming windows. git lfs install prints:

                    ```text
                    Git LFS initialized.
                    ```

                    Run inside a repository, it says `Updated Git hooks.` first.
                    """,
                Troubleshooting = """
                    - `git: 'lfs' is not a git command`: Git LFS wasn't installed. Run the Git for Windows setup again, tick Git LFS (Large File Support) on Select Components, and finish. Then open a new Git Bash.
                    - It says Git LFS is already set up: that's fine. Running it twice does no harm.
                    """,
            },
            new PcTask
            {
                Id = "5.2.8.pc2",
                Title = "Track pictures and sounds in Practice",
                Steps = """
                    1. Open Git Bash in Practice's folder, as in lesson 5.2.7, and check git status says working tree clean.
                    2. Type the commands below, one at a time.

                    ```text
                    git lfs track "*.png"
                    git lfs track "*.jpg"
                    git lfs track "*.psd"
                    git lfs track "*.wav"
                    git lfs track "*.mp3"
                    git lfs track "*.ogg"
                    cat .gitattributes
                    git add .gitattributes
                    git commit -m "Track pictures and sounds with Git LFS"
                    ```
                    """,
                Expected = """
                    Each git lfs track prints a line such as `Tracking "*.png"`. cat shows six lines, one for each pattern:

                    ```text
                    *.png filter=lfs diff=lfs merge=lfs -text
                    *.jpg filter=lfs diff=lfs merge=lfs -text
                    *.psd filter=lfs diff=lfs merge=lfs -text
                    *.wav filter=lfs diff=lfs merge=lfs -text
                    *.mp3 filter=lfs diff=lfs merge=lfs -text
                    *.ogg filter=lfs diff=lfs merge=lfs -text
                    ```

                    The commit ends `create mode 100644 .gitattributes`.
                    """,
                Troubleshooting = """
                    - .gitattributes names a file, such as `Map.png filter=lfs...`, not `*.png`: the quotes were missing. Open .gitattributes with Notepad and change the line to the pattern.
                    - `"*.png" already supported`: you tracked it before. That's fine.
                    """,
            },
            new PcTask
            {
                Id = "5.2.8.pc3",
                Title = "Add a picture, and find its pointer",
                Steps = """
                    1. In Unity's Project window, right-click Assets and choose Create > Folder. Name it Art.
                    2. Open Paint from the Start menu and draw a quick map. Choose File > Save as, and the PNG choice. Go to Practice's Assets/Art folder, name it Map, and save.
                    3. Switch to Unity, so it imports the picture.
                    4. In Git Bash, in Practice's folder, type the commands below.

                    ```text
                    git status
                    git add .
                    git commit -m "Add a map of the woods"
                    git lfs ls-files
                    git show HEAD:Assets/Art/Map.png
                    ```
                    """,
                Expected = """
                    git status lists Assets/Art.meta and the Art folder as untracked. The commit adds Art.meta, Map.png and Map.png.meta. git lfs ls-files lists the picture, with the start of its hash and a `*`:

                    ```text
                    3e7fe8fd58 * Assets/Art/Map.png
                    ```

                    git show prints what the commit holds for Map.png: not the picture, but its pointer file, with a `version` line, an `oid sha256:` line and a `size` line. The picture itself is still in Assets/Art, and Unity shows it as before.
                    """,
                Troubleshooting = """
                    - git lfs ls-files prints nothing: the picture went in before the second task's rules. Check .gitattributes has the `*.png` line, and that the picture's name ends .png, not .jpg or .bmp.
                    - git status doesn't list Art: Unity hasn't noticed the picture. Click into Unity's window and wait for it to import.
                    - git show prints strange characters: that's the picture itself, so Git LFS isn't tracking it. Check .gitattributes.
                    """,
            },
        ],
        DebugDrills = [],
        Quiz =
        [
            new QuizQuestion(
                "What is Git LFS?",
                null,
                ["An add-on that keeps big files such as pictures and sounds out of the history, with small pointers in their place", "A faster way to commit text files", "Git's way to leave files out of a repository", "A file listing the folders to commit"],
                0,
                "The history holds pointer files, and the big files are kept apart and downloaded when needed."),
            new QuizQuestion(
                "Why not commit pictures as ordinary files?",
                null,
                ["Every version is kept for good, in every clone, so the repository grows big and slow", "Git can't store pictures", "Pictures can't have meta files", "Unity won't import committed pictures"],
                0,
                "Git can store them, but each changed picture is a whole new copy, carried by every clone forever."),
            new QuizQuestion(
                "Where does git lfs track \"*.png\" write its rule?",
                null,
                ["In .gitattributes, in the repository's top folder, which you commit", "In .gitignore", "In each picture's meta file", "In your .gitconfig"],
                0,
                "Committing .gitattributes means every copy of the repository hands PNG files to Git LFS."),
            new QuizQuestion(
                "You committed ten pictures, then tracked *.png. What about those ten?",
                null,
                ["They stay in the history as ordinary files; only pictures added from now on go to Git LFS", "Git LFS moves them out of the history", "They're deleted", "Git refuses the track command"],
                0,
                "Tracking only affects files added afterwards. That's why you track first."),
            new QuizQuestion(
                "Should meta files go to Git LFS?",
                null,
                ["No: they're small text files, which Git handles best", "Yes, with their assets", "Only for pictures", "Only for scripts"],
                0,
                "A pattern like *.png doesn't match Map.png.meta, and that's what you want."),
        ],
        RecapCards =
        [
            new RecapCard("5.2.8.c1", "What is Git LFS?", "Git Large File Storage: an add-on that keeps big files, such as pictures and sounds, out of the history, with small pointer files in their place."),
            new RecapCard("5.2.8.c2", "How do you make Git LFS look after every PNG?", "git lfs track \"*.png\", with the quotes, then commit the .gitattributes it writes. Do it before committing the first PNG."),
            new RecapCard("5.2.8.c3", "What is a pointer file?", "A small text file in the history in place of a big file, holding its SHA-256 hash and its size."),
            new RecapCard("5.2.8.c4", "Which files in a Unity project go to Git LFS?", "Pictures and sounds, such as .png, .jpg, .psd, .wav, .mp3 and .ogg. Scripts, scenes, prefabs and meta files stay with Git."),
        ],
    };

    private static LessonContent GoodCommitMessages() => new()
    {
        LessonId = "5.2.9",
        Concept = """
            A year from now, git log --oneline is how you'll find your way around Emberfall's history. A list that says fix, stuff, more changes and wip tells you nothing. A list that says Add the ring quest, Stop the inn charging for a free night and Make wolves flee when their leader falls tells you the story of the game.

            A **commit message** is the text saved with a commit: a short summary line, then, if it helps, a blank line and why the change was made. The **summary line** is the first line of a commit message: a short sentence of 50 characters or fewer saying what the commit does. It's all that git log --oneline shows, so it's the line that matters most.

            ```text
            Let the player choose the bread reward

            Gold and a free night together was too much for an errand.
            Now the innkeeper offers one or the other.
            ```

            **Why you'd want it.** The diff already shows what changed, line by line. The message says what the change is for, in words you'll understand when you've forgotten writing it, and why, which no diff can show.

            Think of the labels on jars in a storeroom. Stuff tells you nothing. Honey, north hives, summer: keep for the winter feast tells you what's inside and why it's there, without opening the jar.

            **The summary line:**

            1. Say what the commit does, as an instruction: Add the ring quest, not Added the ring quest or Adds the ring quest. It should finish the sentence "This commit will...". Git writes its own messages this way, such as Merge branch 'reward'.
            2. Start with a capital letter, and leave off the full stop.
            3. Keep it to 50 characters or fewer.
            4. One commit, one idea. A summary that needs "and" may be two commits.

            **The body.** After a blank line, say why, in plain sentences, with lines of up to about 72 characters. Leave it out when the summary says it all, as Add the ring quest does.

            **Writing a body.** `git commit` without `-m` opens Notepad. Type the summary on the first line, leave the second blank, and write the body below. Save and close, and the commit is made. Lines starting with # are left out.

            **Putting the last message right.** To **amend** is to replace your last commit with a corrected one, with git commit --amend. Do it only before you've pushed it.

            ```text
            git commit --amend -m "Add the bridge guard quest"
            ```

            It makes a new commit, with a new hash, in place of the last one. That's fine while the commit is only on your PC. Once it's on GitHub, leave it as it is.

            **Common mistakes:**

            - Messages that say nothing: fix, update, changes, stuff.
            - Saying how instead of why: the diff shows how.
            - Amending a commit you've already pushed. GitHub keeps the old one, and your next push is refused.
            - Very long summaries. GitHub cuts them short in its list of commits.
            """,
        UnderTheHood = """
            **Where 50 and 72 come from.** Git doesn't enforce either. Summaries of about 50 characters can be read at a glance in tools that show one line per commit, such as git log --oneline and GitHub's list of commits. Body lines of about 72 stay tidy when git log indents them by four spaces in a narrow terminal.

            **Why the instruction form.** It reads as what the commit does whenever it's applied, merged or undone, and it matches the messages Git writes itself. Most projects you'll see use it.

            **Why amend changes the hash.** A commit's hash is worked out from its contents, message included (lesson 5.2.3). So a new message means a new commit, which takes the old one's place on your branch. On your own PC, nobody can tell. But a pushed commit is on GitHub too, and replacing it there would mean GitHub's branch losing a commit, which is exactly what git push refuses to do.
            """,
        Words =
        [
            new GlossaryWord("summary line", "The first line of a commit message: a short sentence of 50 characters or fewer saying what the commit does."),
            new GlossaryWord("amend", "To replace your last commit with a corrected one, with git commit --amend. Do it only before you've pushed it."),
        ],
        Examples =
        [
            new WorkedExample(
                "Checking summary lines",
                """
                using Sharpen.Engine;

                string[] summaries =
                [
                    "Add the ring quest",
                    "fixed stuff.",
                    "Give the blacksmith a shop that buys, sells and repairs weapons and armour",
                ];

                foreach (string summary in summaries)
                {
                    List<string> problems = [];
                    if (summary.Length > 50)
                    {
                        problems.Add($"{summary.Length} characters: keep it to 50");
                    }

                    if (!char.IsUpper(summary[0]))
                    {
                        problems.Add("start with a capital letter");
                    }

                    if (summary.EndsWith('.'))
                    {
                        problems.Add("no full stop at the end");
                    }

                    Debug.Log(problems.Count == 0 ? $"Good: {summary}" : $"{summary}: {string.Join("; ", problems)}");
                }
                """,
                """
                This prints:

                ```text
                Good: Add the ring quest
                fixed stuff.: start with a capital letter; no full stop at the end
                Give the blacksmith a shop that buys, sells and repairs weapons and armour: 74 characters: keep it to 50
                ```

                Three of the summary line's rules, written as checks: its length, its first character (char.IsUpper, from lesson 1.9.8) and its last. Each problem found goes in a list, so one summary can have several, and the last line prints Good or every problem, joined with semicolons. Some projects run a check like this on every commit message automatically.

                **Try this:** fix the second summary to `Fix the inn's prices`. It's good now.
                """),
            new WorkedExample(
                "Summary and body",
                """
                using Sharpen.Engine;

                string message = "Let the player choose the bread reward\n\nGold and a free night together was too much.\nNow the innkeeper offers one or the other.";
                string[] lines = message.Split('\n');

                Debug.Log($"Summary: {lines[0]}");
                Debug.Log($"Blank line after it: {lines.Length > 1 && lines[1].Length == 0}");
                Debug.Log($"Body: {lines.Length - 2} lines");
                """,
                """
                This prints:

                ```text
                Summary: Let the player choose the bread reward
                Blank line after it: True
                Body: 2 lines
                ```

                A commit message is text with line breaks, `\n` (lesson 1.9.9). Split at each one, the first line is the summary, the second should be empty, and the rest is the body. That blank line is how Git and GitHub tell the summary from the body.

                **Try this:** take out one of the two `\n` in the middle. The blank line is gone, and the body's first line runs straight under the summary.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using Sharpen.Engine;

                string summary = "Added the bread quest";
                string first = summary.Split(' ')[0];

                Debug.Log(first.EndsWith("ed") ? $"{first}: say what it does, as an instruction" : "Good");
                """,
                "What does this print?",
                ["Added: say what it does, as an instruction", "Good", "Added the bread quest", "ed: say what it does, as an instruction"],
                0,
                "The first word is Added, which ends with ed: it says what was done, not what the commit does. Add the bread quest is the instruction form."),
            new PredictQuestion(
                """
                using Sharpen.Engine;

                string summary = "Fix the inn's prices.";
                Debug.Log(summary.Length <= 50 && !summary.EndsWith('.'));
                """,
                "What does this print?",
                ["False", "True", "21", "Fix the inn's prices."],
                0,
                "It's short enough, but it ends with a full stop, so the && is false."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "5.2.9.e1",
                Tier = ExerciseTier.Core,
                Title = "Short enough?",
                Prompt = """
                    Write a program that checks this summary line against the 50-character rule:

                    ```text
                    Let the ranger's wolf companion track wounded prey across rivers
                    ```

                    Log its length, then `Too long` or `Short enough`. It should print:

                    ```text
                    Length: 64
                    Too long
                    ```
                    """,
                ExpectedOutput = """
                    Length: 64
                    Too long
                    """,
                MustContain = [".Length", "Debug.Log("],
                MustNotContain = ["64"],
                Hint = "Put the summary in a string variable. Its Length gives the count, and ?: chooses between the two words.",
                Solution = """
                    using Sharpen.Engine;

                    string summary = "Let the ranger's wolf companion track wounded prey across rivers";
                    Debug.Log($"Length: {summary.Length}");
                    Debug.Log(summary.Length <= 50 ? "Short enough" : "Too long");
                    """,
            },
            new Exercise
            {
                Id = "5.2.9.e2",
                Tier = ExerciseTier.Core,
                Title = "A capital, and no full stop",
                Prompt = """
                    Write a program that checks the summary line `added the ring quest.` for two rules: does it start with a capital letter, and does it end with a full stop? It should print:

                    ```text
                    Starts with a capital: False
                    Ends with a full stop: True
                    ```
                    """,
                ExpectedOutput = """
                    Starts with a capital: False
                    Ends with a full stop: True
                    """,
                MustContain = ["char.IsUpper(", "EndsWith("],
                Hint = "char.IsUpper takes the summary's first character, summary[0]. EndsWith takes the '.' to look for.",
                Solution = """
                    using Sharpen.Engine;

                    string summary = "added the ring quest.";
                    Debug.Log($"Starts with a capital: {char.IsUpper(summary[0])}");
                    Debug.Log($"Ends with a full stop: {summary.EndsWith('.')}");
                    """,
            },
            new Exercise
            {
                Id = "5.2.9.e3",
                Tier = ExerciseTier.Stretch,
                Title = "Three rules, from memory",
                Prompt = """
                    Without looking back at the examples, write a program that checks each of these summary lines against three rules: 50 characters or fewer, a capital letter first, and no full stop at the end.

                    ```text
                    Make wolves flee when their pack leader falls
                    removed the old map.
                    Let the ranger's wolf companion track wounded prey across rivers
                    ```

                    For a good one, log `Good:` and the summary. Otherwise log the summary, a colon, and its problems joined with `; `. It should print:

                    ```text
                    Good: Make wolves flee when their pack leader falls
                    removed the old map.: start with a capital letter; no full stop at the end
                    Let the ranger's wolf companion track wounded prey across rivers: 64 characters: keep it to 50
                    ```
                    """,
                ExpectedOutput = """
                    Good: Make wolves flee when their pack leader falls
                    removed the old map.: start with a capital letter; no full stop at the end
                    Let the ranger's wolf companion track wounded prey across rivers: 64 characters: keep it to 50
                    """,
                MustContain = ["foreach", "char.IsUpper(", ".Length"],
                MustNotContain = ["64"],
                Hint = "Loop over an array of the summaries. For each, collect its problems in a List<string>, in the order of the rules, then join them with string.Join(\"; \", ...).",
                Solution = """
                    using Sharpen.Engine;

                    string[] summaries =
                    [
                        "Make wolves flee when their pack leader falls",
                        "removed the old map.",
                        "Let the ranger's wolf companion track wounded prey across rivers",
                    ];

                    foreach (string summary in summaries)
                    {
                        List<string> problems = [];
                        if (summary.Length > 50)
                        {
                            problems.Add($"{summary.Length} characters: keep it to 50");
                        }

                        if (!char.IsUpper(summary[0]))
                        {
                            problems.Add("start with a capital letter");
                        }

                        if (summary.EndsWith('.'))
                        {
                            problems.Add("no full stop at the end");
                        }

                        Debug.Log(problems.Count == 0 ? $"Good: {summary}" : $"{summary}: {string.Join("; ", problems)}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.2.9.e4",
                Tier = ExerciseTier.Stretch,
                Title = "From past to instruction",
                Prompt = """
                    Summaries often start the wrong way, with Added or Fixes. Finish the Instruction method so that, if a summary's first word is one of these, it swaps it for the instruction form, and otherwise leaves the summary as it is:

                    - Added and Adds become Add.
                    - Fixed and Fixes become Fix.
                    - Removed and Removes become Remove.

                    The program should print:

                    ```text
                    Add the ring quest
                    Fix the inn's prices
                    Make wolves flee at low health
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    Debug.Log(Instruction("Added the ring quest"));
                    Debug.Log(Instruction("Fixes the inn's prices"));
                    Debug.Log(Instruction("Make wolves flee at low health"));

                    string Instruction(string summary)
                    {
                        // Swap the first word for its instruction form, if it's one of the six.
                        return summary;
                    }
                    """,
                ExpectedOutput = """
                    Add the ring quest
                    Fix the inn's prices
                    Make wolves flee at low health
                    """,
                MustContain = ["IndexOf(' ')"],
                Hint = "A Dictionary<string, string> can map each wrong word to its instruction form. IndexOf(' ') finds the first space: the first word is everything before it, and the rest starts there.",
                Solution = """
                    using Sharpen.Engine;

                    Debug.Log(Instruction("Added the ring quest"));
                    Debug.Log(Instruction("Fixes the inn's prices"));
                    Debug.Log(Instruction("Make wolves flee at low health"));

                    string Instruction(string summary)
                    {
                        Dictionary<string, string> better = new()
                        {
                            ["Added"] = "Add",
                            ["Adds"] = "Add",
                            ["Fixed"] = "Fix",
                            ["Fixes"] = "Fix",
                            ["Removed"] = "Remove",
                            ["Removes"] = "Remove",
                        };

                        int space = summary.IndexOf(' ');
                        string first = summary[..space];
                        return better.TryGetValue(first, out string instead) ? instead + summary[space..] : summary;
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.2.9.e5",
                Tier = ExerciseTier.Challenge,
                Title = "A commit message checker",
                Prompt = """
                    Write a checker for whole commit messages, each a string with `\n` between its lines. Check the summary line, the first line, against the three rules: 50 characters or fewer, a capital letter first and no full stop at the end. Then, if the message has more than one line, check that the second line is blank. Use these four messages:

                    ```text
                    Add the ring quest
                    Stop the inn charging for a free night\n\nThe reward includes a free night.
                    Fix the inn\nIt charged for a free night.
                    updated the map.
                    ```

                    For each, log `Good:` and the summary, or the summary, a colon and its problems joined with `; `. A summary over 50 characters gets `keep the summary to 50 characters`, and a missing blank line gets `leave a blank line after the summary`. It should print:

                    ```text
                    Good: Add the ring quest
                    Good: Stop the inn charging for a free night
                    Fix the inn: leave a blank line after the summary
                    updated the map.: start with a capital letter; no full stop at the end
                    ```
                    """,
                ExpectedOutput = """
                    Good: Add the ring quest
                    Good: Stop the inn charging for a free night
                    Fix the inn: leave a blank line after the summary
                    updated the map.: start with a capital letter; no full stop at the end
                    """,
                MustContain = ["Split('\\n')", "char.IsUpper("],
                Hint = "Split each message at '\\n'. lines[0] is the summary. The blank line rule only applies when lines.Length is more than 1, and then lines[1] should have a Length of 0.",
                Solution = """
                    using Sharpen.Engine;

                    string[] messages =
                    [
                        "Add the ring quest",
                        "Stop the inn charging for a free night\n\nThe reward includes a free night.",
                        "Fix the inn\nIt charged for a free night.",
                        "updated the map.",
                    ];

                    foreach (string message in messages)
                    {
                        string[] lines = message.Split('\n');
                        string summary = lines[0];
                        List<string> problems = [];

                        if (summary.Length > 50)
                        {
                            problems.Add("keep the summary to 50 characters");
                        }

                        if (!char.IsUpper(summary[0]))
                        {
                            problems.Add("start with a capital letter");
                        }

                        if (summary.EndsWith('.'))
                        {
                            problems.Add("no full stop at the end");
                        }

                        if (lines.Length > 1 && lines[1].Length > 0)
                        {
                            problems.Add("leave a blank line after the summary");
                        }

                        Debug.Log(problems.Count == 0 ? $"Good: {summary}" : $"{summary}: {string.Join("; ", problems)}");
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "5.2.9.d1",
                Prompt = """
                    A summary of exactly 50 characters is allowed, but this checker says it's too long. Fix it so it prints:

                    ```text
                    50 characters: short enough
                    ```
                    """,
                BrokenCode = """
                    using Sharpen.Engine;

                    string summary = "Show each companion's mood beside their health bar";
                    string verdict = summary.Length >= 50 ? "too long" : "short enough";
                    Debug.Log($"{summary.Length} characters: {verdict}");
                    """,
                ExpectedOutput = "50 characters: short enough",
                Hint = "The rule is 50 characters or fewer. Which comparison is true for 51 but false for 50?",
                Solution = """
                    using Sharpen.Engine;

                    string summary = "Show each companion's mood beside their health bar";
                    string verdict = summary.Length > 50 ? "too long" : "short enough";
                    Debug.Log($"{summary.Length} characters: {verdict}");
                    """,
            },
        ],
        PcTasks =
        [
            new PcTask
            {
                Id = "5.2.9.pc1",
                Title = "A message with a body",
                Steps = """
                    1. In Git Bash, in QuestNotes, open quests.txt with Notepad and change the bread line's reward to `Reward: 5 gold or a free night.` Save, and close Notepad.
                    2. Type `git add quests.txt`, then `git commit`, with no -m. Notepad opens.
                    3. On Notepad's first line, type the message in the first box below: the summary, a blank line, then the body. Save, and close Notepad.
                    4. Type the commands in the second box.

                    ```text
                    Let the player choose the bread reward

                    Gold and a free night together was too much for an errand.
                    Now the innkeeper offers one or the other.
                    ```

                    ```text
                    git log -1
                    git log --oneline -3
                    ```
                    """,
                Expected = """
                    git log -1 shows only the newest commit, with the summary, the blank line and the body, each indented by four spaces. git log --oneline -3 shows the last three commits, and for yours, only its summary:

                    ```text
                    b41d9e2 (HEAD -> main) Let the player choose the bread reward
                    ```
                    """,
                Troubleshooting = """
                    - Git says `Aborting commit due to empty commit message.`: Notepad was closed without saving the message. Type git commit again, and save before closing.
                    - The body is part of the summary in git log --oneline: the second line wasn't blank. Use the next task's amend to put it right.
                    """,
            },
            new PcTask
            {
                Id = "5.2.9.pc2",
                Title = "Put a bad message right with amend",
                Steps = """
                    1. Open quests.txt with Notepad, add `Guard the bridge at night.` as a new last line, save, and close Notepad.
                    2. Type the commands below, one at a time. The first commit has a poor message on purpose. `-2` asks git log for only the last two commits.

                    ```text
                    git add quests.txt
                    git commit -m "fixed stuff."
                    git log --oneline -2
                    git commit --amend -m "Add the bridge guard quest"
                    git log --oneline -2
                    ```
                    """,
                Expected = """
                    The first log shows `fixed stuff.` at the top. After the amend, the top line has the new message and a different hash, and the commit below it is unchanged. There's still only one new commit: the amended one took the old one's place.
                    """,
                Troubleshooting = """
                    - The amend changed the bread reward commit instead: you ran it before the new commit. That's only a message change, so amend again with that commit's own message.
                    - Notepad opened: the -m was missing, so Git let you edit the message. Change it there, save, and close.
                    """,
            },
            new PcTask
            {
                Id = "5.2.9.pc3",
                Title = "Read your history, then push",
                Steps = """
                    1. Type `git log --oneline`, and read every summary against the rules: an instruction, a capital first, no full stop, 50 characters or fewer.
                    2. Type `git push`.
                    3. On GitHub, open QuestNotes and click the count of commits near the top of the file list. Click your bread reward commit.
                    """,
                Expected = """
                    The push sends your new commits. GitHub's list of commits shows each summary on a line of its own, and the bread reward commit's page shows its body under the summary, then its diff.
                    """,
                Troubleshooting = """
                    - `! [rejected]`: GitHub has a commit you don't. git pull, then git push.
                    - A message you don't like is already pushed: leave it. Write the next one well.
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a commit message?",
                null,
                ["The text saved with a commit: a short summary line, then, if it helps, a blank line and why the change was made", "Git's reply after you commit", "A note Git writes about each file", "The commit's hash"],
                0,
                "The summary says what the commit does; the body, after a blank line, says why."),
            new QuizQuestion(
                "Which summary line follows the rules?",
                null,
                ["Add the ring quest", "Added the ring quest.", "adds the ring quest", "stuff"],
                0,
                "An instruction, a capital first, no full stop, and well under 50 characters."),
            new QuizQuestion(
                "What goes in a commit message's body?",
                null,
                ["Why the change was made, after a blank line", "The diff", "The list of files", "The commit's hash"],
                0,
                "Git records which lines changed. Only you can say why."),
            new QuizQuestion(
                "When is git commit --amend safe to use?",
                null,
                ["Before the commit has been pushed", "Any time", "Only after pushing", "Only on a merge commit"],
                0,
                "Amending makes a new commit with a new hash. Once the old one is on GitHub, replacing it would mean GitHub's branch losing a commit."),
            new QuizQuestion(
                "What happens when you type git commit with no -m?",
                null,
                ["Git opens your editor, Notepad, for you to write the message", "Git commits with no message", "Git refuses to commit", "Git uses the last message again"],
                0,
                "Write the summary, a blank line and the body, then save and close Notepad."),
        ],
        RecapCards =
        [
            new RecapCard("5.2.9.c1", "What is a commit message?", "The text saved with a commit: a short summary line, then, if it helps, a blank line and why the change was made."),
            new RecapCard("5.2.9.c2", "What makes a good summary line?", "It says what the commit does, as an instruction, such as Add the ring quest: a capital first, no full stop, 50 characters or fewer."),
            new RecapCard("5.2.9.c3", "How do you write a message with a body?", "git commit with no -m opens Notepad: the summary on the first line, a blank line, then the body. Save and close."),
            new RecapCard("5.2.9.c4", "What does git commit --amend do, and when should you use it?", "It replaces your last commit with a corrected one, with a new hash. Use it only before you've pushed."),
        ],
    };

    private static LessonContent ProjectEmberfallInGit() => new()
    {
        LessonId = "5.2.10",
        Concept = """
            **What you'll build:** Emberfall's Unity project, kept in Git from today. Its .gitignore and Git LFS rules go in first, then a first commit holding the whole project. A branch carries a change to the start-up script while main gets a README, the two are merged, and everything is pushed to a private repository on GitHub. Last, a fresh clone, opened in Unity, proves nothing is missing. It uses the whole unit, and it's built at your PC: there's nothing to check on your phone this time.

            **A sample run.** When you've finished, `git log --oneline --graph` in Emberfall's folder shows something like this, with your own hashes:

            ```text
            *   c3e8a10 (HEAD -> main, origin/main) Merge branch 'version-0-2'
            |\
            | * 7c41e0a Show the version as 0.2 at start-up
            * | 5d27b94 Add a README
            |/
            * 2b9f3d1 Add Emberfall's Unity project
            * 91a6c58 Track pictures and sounds with Git LFS
            * 4e0d7b2 Leave Unity's own files out of Git
            ```

            On GitHub, a private repository called Emberfall holds Assets, Packages and ProjectSettings, the .gitignore, the .gitattributes and the README, and no Library.

            **The plan:**

            1. Check Emberfall's Version Control and Asset Serialization settings.
            2. Make Emberfall's folder a repository, with the .gitignore as the first commit.
            3. Track pictures and sounds with Git LFS, and commit .gitattributes.
            4. Commit the whole project, and check what went in.
            5. On a branch, change the version the start-up script logs to 0.2, test it in Unity, and commit it.
            6. On main, add a README, then merge the branch in, with a merge commit.
            7. Make a private GitHub repository, and push.
            8. Clone it into a new folder, open the clone in Unity, and play.

            Each step is a PC task. From unit 5.3 on, every project's PC tasks end the same way: commit the work, with a good message, and push it.
            """,
        UnderTheHood = """
            **Rules before work.** A .gitignore only keeps out files Git isn't tracking yet, and Git LFS only looks after files added after the rule. So a professional's first commits in a new repository are the rules, before a single asset. Done the other way round, Library or a picture slips into the history, and getting it out again is real work.

            **Look before every commit.** git status before git add, and git diff before git commit, are the checks: is Library out, is every meta file in, is the change only what you meant? Each takes a second, and a mistake caught before the commit is one you never have to undo.

            **Test a backup by restoring it.** A copy you've never restored is only a hope. Cloning Emberfall into a fresh folder and playing it is the real test: if a meta file or a setting had been left out, the clone is where you'd find out, while the original is still there to fix it from.

            **The habit from now on.** Small commits, each with one idea and a message that says what it does. A branch for anything you might not keep. A push when you stop for the day. Emberfall will grow for hundreds of hours, and every one of them will be in its history.
            """,
        Examples =
        [
            new WorkedExample(
                "Sorting a project before its first commit",
                """
                using Sharpen.Engine;

                string[] leaveOut = ["Library/", "Temp/", "Logs/", "UserSettings/", ".csproj", ".sln"];
                string[] lfsEndings = [".png", ".jpg", ".psd", ".wav", ".mp3", ".ogg"];
                string[] paths =
                [
                    ".gitignore",
                    "Assets/Startup.cs",
                    "Assets/Startup.cs.meta",
                    "Assets/Art/Title.png",
                    "Assets/Scenes/FirstScene.unity",
                    "Library/ArtifactDB",
                    "Emberfall.sln",
                ];

                int kept = 0;
                foreach (string path in paths)
                {
                    string where = leaveOut.Any(rule => rule.EndsWith('/') ? path.StartsWith(rule) : path.EndsWith(rule)) ? "Left out"
                        : lfsEndings.Any(ending => path.EndsWith(ending)) ? "Git LFS"
                        : "Git";
                    if (where != "Left out")
                    {
                        kept++;
                    }

                    Debug.Log($"{where}: {path}");
                }

                Debug.Log($"{kept} of {paths.Length} files go in the commit.");
                """,
                """
                This prints:

                ```text
                Git: .gitignore
                Git: Assets/Startup.cs
                Git: Assets/Startup.cs.meta
                Git LFS: Assets/Art/Title.png
                Git: Assets/Scenes/FirstScene.unity
                Left out: Library/ArtifactDB
                Left out: Emberfall.sln
                5 of 7 files go in the commit.
                ```

                The models of lessons 5.2.7 and 5.2.8 together. Each path is checked against the .gitignore's rules first, since a file that's left out goes nowhere at all, then against Git LFS's endings. Everything else is ordinary Git. It's the sorting git status and git lfs ls-files let you check at your PC.

                **Try this:** add `"Assets/Art/Title.png.meta"`. It goes to Git, not Git LFS.
                """),
            new WorkedExample(
                "A history with a merge in it",
                """
                using Sharpen.Engine;

                Commit ignore = new Commit("4e0d7b2", "Leave Unity's own files out of Git", []);
                Commit lfs = new Commit("91a6c58", "Track pictures and sounds with Git LFS", [ignore]);
                Commit project = new Commit("2b9f3d1", "Add Emberfall's Unity project", [lfs]);
                Commit version = new Commit("7c41e0a", "Show the version as 0.2 at start-up", [project]);
                Commit readme = new Commit("5d27b94", "Add a README", [project]);
                Commit merge = new Commit("c3e8a10", "Merge branch 'version-0-2'", [readme, version]);

                Debug.Log($"{merge.Message} has {merge.Parents.Length} parents:");
                foreach (Commit parent in merge.Parents)
                {
                    Debug.Log($"  {parent.Hash} {parent.Message}");
                }

                Commit commit = merge;
                int steps = 0;
                while (commit.Parents.Length > 0)
                {
                    commit = commit.Parents[0];
                    steps++;
                }

                Debug.Log($"The first commit is {steps} steps back: {commit.Message}");

                record Commit(string Hash, string Message, Commit[] Parents);
                """,
                """
                This prints:

                ```text
                Merge branch 'version-0-2' has 2 parents:
                  5d27b94 Add a README
                  7c41e0a Show the version as 0.2 at start-up
                The first commit is 4 steps back: Leave Unity's own files out of Git
                ```

                A model of the history the project makes. Each commit has an array of parents: none for the first, one for most, and two for a merge commit. The merge commit's first parent is main's commit, the README, and its second is the branch's. Following first parents walks back along main: the README, the project, the LFS rules, and the .gitignore, four steps, with no parents left.

                **Try this:** follow the last parent instead, `commit.Parents[^1]`. It's still four steps, through the version commit.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using Sharpen.Engine;

                string[] leaveOut = ["Library/", ".csproj"];
                string[] lfsEndings = [".png", ".wav"];
                string path = "Assets/Art/Title.png.meta";

                string where = leaveOut.Any(rule => rule.EndsWith('/') ? path.StartsWith(rule) : path.EndsWith(rule)) ? "Left out"
                    : lfsEndings.Any(ending => path.EndsWith(ending)) ? "Git LFS"
                    : "Git";
                Debug.Log(where);
                """,
                "What does this print?",
                ["Git", "Git LFS", "Left out", "Assets/Art/Title.png"],
                0,
                "No rule leaves it out, and its name ends .meta, not .png, so it goes to ordinary Git, like every meta file."),
            new PredictQuestion(
                """
                using Sharpen.Engine;

                Commit first = new Commit("4e0d7b2", []);
                Commit readme = new Commit("5d27b94", [first]);
                Commit version = new Commit("7c41e0a", [first]);
                Commit merge = new Commit("c3e8a10", [readme, version]);

                Debug.Log(merge.Parents[1].Hash);

                record Commit(string Hash, Commit[] Parents);
                """,
                "What does this print?",
                ["7c41e0a", "5d27b94", "4e0d7b2", "c3e8a10"],
                0,
                "Index 1 is the second parent: the branch that was merged in, version."),
        ],
        Exercises = [],
        PcTasks =
        [
            new PcTask
            {
                Id = "5.2.10.pc1",
                Title = "Check Emberfall's settings",
                Steps = """
                    1. Open Emberfall from Unity Hub.
                    2. Choose Edit > Project Settings. On the Version Control page, check Mode says Visible meta files. On the Editor page, check Asset Serialization's Mode says Force Text. Close the window.
                    3. Press Ctrl+S to save the scene.
                    """,
                Expected = """
                    Visible meta files and Force Text, as in Practice, and no star beside the scene's name in the Hierarchy, so everything is saved.
                    """,
                Troubleshooting = """
                    - Either setting is different: change it, as in lesson 5.2.7's first task.
                    - Unity opened Practice: close it, and open Emberfall from the Hub.
                    """,
            },
            new PcTask
            {
                Id = "5.2.10.pc2",
                Title = "A repository, with the .gitignore first",
                Steps = """
                    1. In Unity's Project window, right-click Assets and choose Show in Explorer. In File Explorer, right-click an empty space in Emberfall's folder and choose Open Git Bash here.
                    2. Type `pwd` and check it ends with /Emberfall. Then type `git init`.
                    3. Type `notepad .gitignore`, choose Yes to create it, type in the lines in the first box below, save, and close Notepad. If Practice is in the same folder as Emberfall, `cp ../Practice/.gitignore .` copies Practice's instead.
                    4. Type the commands in the second box.

                    ```text
                    # Unity makes these itself
                    /Library/
                    /Temp/
                    /Logs/
                    /UserSettings/
                    /obj/

                    # Builds of the game
                    /Build/
                    /Builds/

                    # Files Unity makes for your code editor
                    .vs/
                    .idea/
                    *.csproj
                    *.sln
                    *.slnx
                    *.user
                    ```

                    ```text
                    git status
                    git add .gitignore
                    git commit -m "Leave Unity's own files out of Git"
                    ```
                    """,
                Expected = """
                    git status lists only `.gitignore`, `Assets/`, `Packages/` and `ProjectSettings/` as untracked, perhaps with .vsconfig. The commit is the first in the repository:

                    ```text
                    [main (root-commit) 4e0d7b2] Leave Unity's own files out of Git
                     1 file changed, 18 insertions(+)
                     create mode 100644 .gitignore
                    ```

                    The number of insertions counts the lines in your .gitignore, blank ones too, so yours may differ a little.
                    """,
                Troubleshooting = """
                    - git status lists Library/: the .gitignore is misnamed or in the wrong folder. `ls -a` shows it; it must be beside Assets, named exactly .gitignore.
                    - pwd ends with /Assets: type `cd ..`, and check again.
                    - `cp: cannot stat`: Practice isn't beside Emberfall. Type the lines instead.
                    """,
            },
            new PcTask
            {
                Id = "5.2.10.pc3",
                Title = "Git LFS for pictures and sounds",
                Steps = """
                    1. In Git Bash, in Emberfall's folder, type the commands below, one at a time.

                    ```text
                    git lfs track "*.png"
                    git lfs track "*.jpg"
                    git lfs track "*.psd"
                    git lfs track "*.wav"
                    git lfs track "*.mp3"
                    git lfs track "*.ogg"
                    git add .gitattributes
                    git commit -m "Track pictures and sounds with Git LFS"
                    ```
                    """,
                Expected = """
                    Six lines such as `Tracking "*.png"`, then a commit that ends `create mode 100644 .gitattributes`.
                    """,
                Troubleshooting = """
                    - `git: 'lfs' is not a git command`: do lesson 5.2.8's first task.
                    - The commit includes other files: you typed `git add .`. Carry on: they'd have gone in the next commit anyway.
                    """,
            },
            new PcTask
            {
                Id = "5.2.10.pc4",
                Title = "The whole project, committed",
                Steps = """
                    1. Type the commands below, one at a time. Before the commit, read the second git status: every file is listed under Changes to be committed.

                    ```text
                    git status
                    git add .
                    git status
                    git commit -m "Add Emberfall's Unity project"
                    git log --oneline
                    ```
                    """,
                Expected = """
                    The second git status lists, among many others, Assets/Startup.cs and Assets/Startup.cs.meta, Assets/Scenes/FirstScene.unity and its meta file, Packages/manifest.json and ProjectSettings/ProjectVersion.txt, and nothing in Library. The log shows three commits:

                    ```text
                    2b9f3d1 (HEAD -> main) Add Emberfall's Unity project
                    91a6c58 Track pictures and sounds with Git LFS
                    4e0d7b2 Leave Unity's own files out of Git
                    ```
                    """,
                Troubleshooting = """
                    - Warnings about LF and CRLF: harmless, as in lesson 5.2.7.
                    - A file in Library is listed: stop before committing. Type `git restore --staged .`, fix the .gitignore, and add again.
                    - git status ends with `:`: press Space to read on, and q to stop.
                    """,
            },
            new PcTask
            {
                Id = "5.2.10.pc5",
                Title = "A branch for a change",
                Steps = """
                    1. Type `git switch -c version-0-2`.
                    2. In Unity, double-click Startup in the Project window to open it in your IDE. Change the line that logs the version to the line in the first box below, and save.
                    3. Switch to Unity, press Play, check the Console window, then press Play again to stop.
                    4. In Git Bash, type the commands in the second box.

                    ```
                    Debug.Log("Version 0.2");
                    ```

                    ```text
                    git status
                    git diff
                    git add Assets/Startup.cs
                    git commit -m "Show the version as 0.2 at start-up"
                    ```
                    """,
                Expected = """
                    The Console window's second line says `Version 0.2`. git status lists only `modified:   Assets/Startup.cs`, and git diff shows the version line removed and added:

                    ```text
                    -        Debug.Log("Version 0.1");
                    +        Debug.Log("Version 0.2");
                    ```

                    The commit goes on version-0-2, and the prompt shows (version-0-2).
                    """,
                Troubleshooting = """
                    - git status lists more files, such as the scene: Unity saved something too. Look at git diff for each, and commit only Startup.cs, as above. Commit or restore the others before switching.
                    - The Console window still says 0.1: the script wasn't saved in your IDE. Save, switch to Unity, and play again.
                    """,
            },
            new PcTask
            {
                Id = "5.2.10.pc6",
                Title = "Meanwhile on main, and the merge",
                Steps = """
                    1. Type `git switch main`. Unity notices Startup.cs is back to main's version, 0.1, and compiles it again.
                    2. Type `notepad README.md`, choose Yes to create it, type in the lines in the first box below, save, and close Notepad.
                    3. Type the commands in the second box. When git merge opens Notepad with `Merge branch 'version-0-2'`, save it and close it.
                    4. Switch to Unity, press Play, and check the Console window. Press Play again to stop.

                    ```text
                    # Emberfall

                    A single-player text RPG, made in Unity for PC. It runs offline.
                    ```

                    ```text
                    git add README.md
                    git commit -m "Add a README"
                    git merge version-0-2
                    git log --oneline --graph
                    git branch -d version-0-2
                    ```
                    """,
                Expected = """
                    Git prints `Merge made by the 'ort' strategy.` and the graph shows the README and the version change joining in a merge commit, as in the sample run. git branch -d says `Deleted branch version-0-2`. In Unity, the Console window says `Version 0.2` again: main has both changes now.
                    """,
                Troubleshooting = """
                    - git switch main refuses because of local changes: commit or restore them first (lesson 5.2.4).
                    - The merge was a fast-forward, with no Notepad: the README commit was missed, so main had nothing of its own. That's fine: the version change is on main either way.
                    - Unity still shows 0.1: click into Unity's window so it notices the file changed, then play again.
                    """,
            },
            new PcTask
            {
                Id = "5.2.10.pc7",
                Title = "Push to a private GitHub repository",
                Steps = """
                    1. On GitHub, click + at the top right, then New repository. Name it Emberfall, choose Private, leave the README, .gitignore and licence options off, and click Create repository.
                    2. Under Quick setup, with HTTPS chosen, copy the address.
                    3. In Git Bash, in Emberfall's folder, type the commands below, with your own address.
                    4. Reload the repository's page on GitHub.

                    ```text
                    git remote add origin https://github.com/ayla-stone/Emberfall.git
                    git push -u origin main
                    ```
                    """,
                Expected = """
                    If the project holds any pictures or sounds, the push first uploads them as LFS objects. It ends:

                    ```text
                     * [new branch]      main -> main
                    branch 'main' set up to track 'origin/main'.
                    ```

                    GitHub shows Private beside the name; the folders Assets, Packages and ProjectSettings; the files .gitattributes, .gitignore and README.md; and the README's text under the list. There's no Library.
                    """,
                Troubleshooting = """
                    - `! [rejected]`: the GitHub repository isn't empty. Make another, empty one, and use its address with `git remote set-url origin`.
                    - Git Bash asks for a password: the Credential Manager isn't in use (lesson 5.2.6's second task). Never type a password or token into Git Bash.
                    - Library is on GitHub: it was committed. Type `git rm -r --cached Library`, commit with the message `Stop tracking Library`, and push.
                    """,
            },
            new PcTask
            {
                Id = "5.2.10.pc8",
                Title = "Clone it, and play the clone",
                Steps = """
                    1. In Git Bash, type the commands below, with your own address.
                    2. In Unity Hub, click Projects, then the arrow beside Add (or Add), and choose Add project from disk. Choose the Emberfall-check folder in your user folder, and open it. The first opening takes a while: Unity is building Library.
                    3. In the Project window, open Assets, then Scenes, and double-click FirstScene. Press Play, read the Console window, and press Play again to stop.
                    4. Close the clone. In Unity Hub, remove Emberfall-check from the list with its menu, and delete the Emberfall-check folder in File Explorer. Emberfall itself is untouched.

                    ```text
                    cd ~
                    git clone https://github.com/ayla-stone/Emberfall.git Emberfall-check
                    ```
                    """,
                Expected = """
                    The clone plays exactly like Emberfall: the Hierarchy has the Startup game object, with Startup (Script) in its Inspector, and the Console window shows the welcome and `Version 0.2`, then the start-up checks. Nothing was missing from the commits.
                    """,
                Troubleshooting = """
                    - The Startup game object's script shows as missing: Startup.cs.meta wasn't committed. In Emberfall, check git status, commit and push the meta file, then git pull in the clone.
                    - Unity Hub asks which version to open it with: choose the one Emberfall uses.
                    - The scene is empty and called Untitled: no scene was open yet. Double-click FirstScene in Assets/Scenes.
                    """,
            },
        ],
        DebugDrills = [],
        Quiz =
        [
            new QuizQuestion(
                "Why are the .gitignore and the Git LFS rules committed before anything else?",
                null,
                ["A .gitignore doesn't untrack files already committed, and Git LFS only looks after files added after its rule", "Git refuses to commit assets without them", "They make the first commit faster", "GitHub needs them before it accepts a push"],
                0,
                "Rules first means Library is never committed, and every picture goes to Git LFS from its very first version."),
            new QuizQuestion(
                "Why clone Emberfall into a new folder and play the clone?",
                null,
                ["It proves the repository holds everything the game needs, while the original is still there to fix it from", "Unity needs two copies to build Library", "Cloning makes GitHub's copy private", "It's the only way to switch branches"],
                0,
                "A backup is only proven by restoring it. A missing meta file or setting would show up in the clone."),
            new QuizQuestion(
                "In the clone, the Startup game object's script shows as missing. What's the likeliest cause?",
                null,
                ["Startup.cs.meta wasn't committed, so the clone's script has a new ID", "The clone has no Library", "Git LFS kept the script", "The README was missing"],
                0,
                "The scene points at the script by the ID in its meta file. Without it, Unity gives the script a new ID, and the link breaks."),
            new QuizQuestion(
                "Emberfall's repository on GitHub is private. What does that mean for the game?",
                null,
                ["Only you can see the project on GitHub; the game itself stays offline and never connects to anything", "The game now saves to GitHub", "Players need a GitHub account", "The game checks GitHub for updates"],
                0,
                "GitHub is only where the project's history is kept, as a backup. Emberfall is a single-player game that runs offline."),
            new QuizQuestion(
                "From unit 5.3, how does each project's work at the PC end?",
                null,
                ["With a commit, with a good message, pushed to GitHub", "With a new repository", "With a clone of the project", "With git init"],
                0,
                "The repository is made once. After that, each piece of work is a commit, pushed when you stop."),
        ],
        RecapCards =
        [
            new RecapCard("5.2.10.c1", "In what order do you put a new Unity project in Git?", "Check Unity's settings, git init, commit the .gitignore, track pictures and sounds with Git LFS and commit .gitattributes, then commit the project."),
            new RecapCard("5.2.10.c2", "How do you prove a repository holds everything?", "Clone it into a new folder, open the clone in Unity, and play it."),
            new RecapCard("5.2.10.c3", "What's the habit from now on?", "Small commits with clear messages, a branch for anything you might not keep, and a push when you stop for the day."),
        ],
    };
}
