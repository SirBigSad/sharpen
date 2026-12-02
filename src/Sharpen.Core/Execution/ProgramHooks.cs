using System.Reflection;
using Sharpen.Core.Compilation;

namespace Sharpen.Core.Execution;

/// <summary>
/// Connects the support code compiled into every program (see <see cref="SupportSource"/>) to the session running
/// it: the stop guard, so Stop can end any loop, and Sharpen's console, so colours, the cursor, clearing, key
/// presses, the title and beeps reach the app.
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

    private static void Set(Type console, string hook, Delegate handler) =>
        console.GetField(hook, SupportFields)?.SetValue(null, handler);
}
