# Sharpen

An Android app for writing and running C# on a phone, with a full course (1,257 lessons, about 4,524
hours) that takes a beginner to building RPG systems and, in the end, Emberfall: a big single-player text
RPG with systems as deep as a world like World of Warcraft's, made in Unity for PC. Parts 1 to 4 are plain C#;
from Part 5 the course teaches Unity, practised on the phone with Sharpen Engine and then done in the Unity
Editor. It's offline: the course teaches no online or multiplayer game development. Owner: SirBigSad.

## Layout

- `src/Sharpen.Core`: everything that isn't UI, and fully unit-tested.
  - `Compilation/`: Roslyn compiler (`CompilationFactory`, `CSharpCompiler`), reference assemblies,
    the loop guard that makes Stop work, and the code compiled into every program: `SupportSource`
    (Sharpen's console, which `ConsoleRedirectRewriter` points colours, the cursor, keys and the like
    at), `TestingSource` (built-in xUnit) and `NUnitSource` (NUnit, as Unity's tests use it), found by `TestDiscovery` and run by
    `Execution/TestHarness`, and `PagesSource` (Sharpen UI: pages
    that `Execution/ProgramUi` shows on screen in interactive runs, and text menus everywhere else).
    `EngineSource` (Sharpen Engine: Unity's game objects, MonoBehaviour scripts, coroutines, prefabs and scenes
    for text games) and `EngineUiSource` (its copy of Unity's UI: canvases, TextMeshPro, buttons, input fields,
    scroll views and layout groups, drawn through Sharpen UI's page model) are added only to programs that mention
    `Sharpen.Engine`.
    When asked, a running game sends its scene to `Execution/EngineHierarchy` for the live Hierarchy view.
    A run with breakpoints is compiled with `DebugRewriter`, which adds a stop check before every statement (on the
    same line, so line numbers never change) and `DebugSource`; `Execution/DebugSession` stops and steps.
  - `Maps/`: Sharpen Maps. `WorldMap.cs` is the map model (a world of zones, areas and rooms inside rooms, each
    with a painted floor, exits, buildings and markers) and `MapPainter`, which draws a place. It's compiled into
    Sharpen and also copied into programs that mention `Sharpen.Maps` (`Compilation/MapsSource`, with `page.Map`
    and `page.Location`), so keep it to plain .NET. `MapMaker` holds the map maker's edits.
  - `Execution/`: `ProgramRunner` runs one program at a time on its own thread, with the console
    redirected. **Never touch `Console.In`**: the getter throws on Android.
  - `Editing/CompletionEngine.cs`: suggestions for the editor.
  - `Diagnostics/`: plain-English explanations of compiler errors and exceptions.
  - `Learning/`: the course map, the lesson model (`LessonContent`, with `PcTasks` for what's done in Unity at the
    PC; `Content/CourseContent` finds the written lessons), the glossary of words the course teaches (`Glossary/`),
    exercise checking (code with tests is checked by its tests' report), progress (with `CourseEditions` for rebuilt
    Parts) and spaced review.
  - `Packages/`: NuGet packages without the .NET SDK: the nuget.org feed, versions, ranges and frameworks, and
    `PackageRestorer`, which resolves a project's packages into an offline cache. Programs load them through
    `Execution/ProgramLoadContext`. CI also downloads real packages (`OnlinePackageTests`, `SHARPEN_ONLINE_TESTS=1`).
  - `Projects/`, `Storage/`: projects (code and data files), each program's saves folder, project
    search, backups and atomic JSON storage.
  - `Publishing/`: exporting a project as a Windows game: a game window (`WindowGame`: a copy of Sharpen that
    opens straight into the game, through `PlayManifest` and the app's `Player` component) or a console game
    (`ConsoleGame`). CI's Windows job runs both for real (`ExportTests`, with `SHARPEN_WINDOWS_APP` set), so keep
    those checks passing.
- `src/Sharpen.App`: .NET MAUI Blazor Hybrid app for Android and Windows. Razor components in `Components/`,
  the code editor in `wwwroot/js/editor.js` (plain JS, no frameworks), the map maker in `Shared/MapMakerView.razor`
  with its pointer handling in `wwwroot/js/mapmaker.js`, styles in `wwwroot/css/app.css`.
  Text sizes are in rem (1rem is 10px at the normal size), never px, so the Text size setting scales them.
  The Windows build has its own layout (`FormFactor.IsDesktop`): a side bar, an IDE-style editor with the
  output beside the code, dialogs and keyboard shortcuts. Its styles are in `wwwroot/css/desktop.css`, all
  under `.desktop`; Windows-only native code is in `Platforms/Windows/`.
- `src/Sharpen.Course`: the lessons, one project and assembly per Part (`Part1/Unit_1_1.cs` and so on), because the
  compiler limits how much literal text one assembly can hold (CS8103). The app and the tests reference every Part by
  wildcard, and `Directory.Build.props` holds their shared settings.
- `tests/Sharpen.Core.Tests`: xUnit. Every lesson's programs run here.
- `docs/curriculum_generator.py`: the course plan. It writes `docs/curriculum.md` (`python3 docs/curriculum_generator.py doc docs/curriculum.md`)
  and the app's map, `Learning/Resources/curriculum.json` (`... json <path>`). Change the plan there, never by hand.
- `docs/LESSON_GUIDE.md`: how lessons are written. `docs/EMBERFALL_DESIGN.md`: the owner's design for the game
  the course builds towards, summarised from their design bible.

## Building and testing

There may be no .NET SDK where you're working. **GitHub Actions is the build**: every push to
`main` runs the tests, builds a signed APK and publishes a release that the owner installs.

Watch a run through the public API (no auth needed, the repo is public):

```
curl -s https://api.github.com/repos/SirBigSad/sharpen/actions/runs?per_page=3
curl -s https://api.github.com/repos/SirBigSad/sharpen/actions/runs/<run id>/jobs
curl -s https://api.github.com/repos/SirBigSad/sharpen/check-runs/<job id>/annotations
```

Failures are reported as annotations with the error lines (see `.github/scripts/run-and-report.sh`).
A run takes about 5 minutes. Never leave `main` red: fix forward straight away.

## Rules

- Commit straight to `main` only small, self-contained changes that CI fully checks, such as lessons.
- Never commit secrets. The APK signing key is created by CI and kept only in the Actions cache
  `sharpen-signing-key-v1`. Don't rename that key or change `ApplicationId`: either would stop
  updates installing over the owner's existing app and data.
- Code is professional and clean: small focused types, no duplication, no dead code, nullable
  enabled, names that read as English. Follow `.editorconfig`.
- Razor: inside a C# code block (an `else { }`, a `foreach` body, a `case`), control flow has no
  `@`. Inside markup it does. Use `<text>` for bare output in code context.
- Learner-facing text is plain English, short sentences, British spelling.
- Commit messages end with the attribution lines the session gives you.

## Writing lessons

Read `docs/LESSON_GUIDE.md` first, every time. In short: learning order (nothing used before it's taught, every new
word explained and in the glossary, one idea per lesson), whole units, in order inside, no gaps, all eight steps, at
least 8 self-checking exercises per lesson with most written from an empty file, a project ending each unit of Parts 1
to 5, ids never change once released, and every program must be deterministic. Use
`src/Sharpen.Course/Part1/Unit_1_1.cs` as the model.
