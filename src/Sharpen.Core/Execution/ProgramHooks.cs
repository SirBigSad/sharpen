using System.Reflection;
using Sharpen.Core.Compilation;

namespace Sharpen.Core.Execution;

/// <summary>
/// Connects the support code compiled into every program (see <see cref="SupportSource"/>) to the session running
/// it: the stop guard, so Stop can end any loop; Sharpen's console, so colours, the cursor, clearing, key presses,
/// the title and beeps reach the app; Sharpen UI (see <see cref="PagesSource"/>), so pages reach the screen; and Sharpen
/// Engine (see <see cref="EngineSource"/>), so games use Sharpen's console and run in real time only when someone's watching;
/// and the debugger (see <see cref="DebugSource"/>), so a program can stop at breakpoints.
/// </summary>
internal static class ProgramHooks
{
    private const BindingFlags SupportFields = BindingFlags.NonPublic | BindingFlags.Static;

    public static void Connect(Assembly program, RunSession session)
    {
        var stopField = program.GetType(SupportSource.GuardTypeName)?.GetField(SupportSource.StopFieldName, SupportFields);
        session.StopHook = () => stopField?.SetValue(null, true);
        if (session.StopToken.IsCancellationRequested)
        {
            session.StopHook();
        }

        ConnectPages(program, session);
        ConnectEngine(program, session);
        ConnectDebugger(program, session);
        if (program.GetType(SupportSource.ConsoleTypeName) is not { } console)
        {
            return;
        }

        Set(console, SupportSource.ColorsChangedHook, (Action<ConsoleColor, ConsoleColor>)session.SetColors);
        Set(console, SupportSource.ScreenClearedHook, (Action<ConsoleColor>)session.ClearScreen);
        Set(console, SupportSource.KeyReaderHook, (Func<bool, ConsoleKeyInfo>)session.ReadKey);
        Set(console, SupportSource.KeyCheckerHook, (Func<bool>)session.IsKeyAvailable);
        Set(console, SupportSource.CursorReaderHook, (Func<(int, int)>)session.GetCursor);
        Set(console, SupportSource.CursorMoverHook, (Action<int, int>)session.MoveCursor);
        Set(console, SupportSource.WindowSizeReaderHook, (Func<(int, int)>)(() => session.WindowSize));
        Set(console, SupportSource.TitleChangedHook, (Action<string>)session.SetTitle);
        Set(console, SupportSource.BeeperHook, (Action<int, int>)session.Beep);
    }

    /// <summary>Interactive runs show pages on screen. Checks and tests get them as text, which they can read back.</summary>
    private static void ConnectPages(Assembly program, RunSession session)
    {
        if (program.GetType(PagesSource.HostTypeName) is not { } host)
        {
            return;
        }

        host.GetField(PagesSource.HostedField, SupportFields)?.SetValue(null, true);
        if (session.IsInteractive && !session.IsTestRun)
        {
            Set(host, PagesSource.ShowerField, (Action<string>)session.Ui.Show);
            Set(host, PagesSource.EventReaderField, (Func<string?>)session.Ui.ReadEvent);
        }
    }

    /// <summary>
    /// Interactive runs play a game at its frame rate, show its canvases on screen and can show its live hierarchy.
    /// Checks and tests run the same frames as fast as they can, and print the canvases instead.
    /// </summary>
    private static void ConnectEngine(Assembly program, RunSession session)
    {
        if (program.GetType(EngineSource.HostTypeName) is not { } host)
        {
            return;
        }

        var shown = session.IsInteractive && !session.IsTestRun;
        host.GetField(EngineSource.HostedField, SupportFields)?.SetValue(null, true);
        host.GetField(EngineSource.PacedField, SupportFields)?.SetValue(null, shown);
        if (shown)
        {
            Set(host, EngineSource.SnapshotField, (Action<string>)session.Engine.Receive);
            Set(host, EngineSource.WantsSnapshotField, (Func<bool>)session.Engine.TakeRequest);
            Set(host, EngineSource.CanvasShowerField, (Action<string>)session.Ui.Show);
            Set(host, EngineSource.CanvasEventReaderField, (Func<string?>)session.Ui.TryReadEvent);
            session.Engine.IsAvailable = true;
        }
    }

    /// <summary>A program built for the debugger asks it before every statement whether to stop, and waits at a stop.</summary>
    private static void ConnectDebugger(Assembly program, RunSession session)
    {
        if (session.Debugger is not { } debugger || program.GetType(DebugSource.HostTypeName) is not { } host)
        {
            return;
        }

        debugger.Attach(program);
        Set(host, DebugSource.StopperField, (Func<int, bool>)debugger.ShouldStop);
        Set(host, DebugSource.StoppedField, (Action<int, object?[]>)((point, values) => debugger.Stop(point, values, session.StopToken)));
    }

    private static void Set(Type type, string hook, Delegate handler) =>
        type.GetField(hook, SupportFields)?.SetValue(null, handler);
}
