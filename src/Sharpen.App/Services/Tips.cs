using Microsoft.Maui.Storage;

namespace Sharpen.App.Services;

/// <summary>A feature that's easy to miss, with a tip shown once, the first time it would help.</summary>
public enum Tip
{
    Breakpoints,
    NameInfo,
    RightClick,
    DataTable,
    MapMaker,
    Hierarchy,
    LessonNotes,
}

/// <summary>Shows each tip once, as a toast, and remembers which have been seen. Settings can show them again.</summary>
public sealed class Tips(Toasts toasts)
{
    private const string KeyPrefix = "tip.";

    /// <summary>Shows the first of these tips that hasn't been seen yet, if any: one tip at a time is plenty.</summary>
    public void ShowFirstUnseen(params Tip[] tips)
    {
        foreach (var tip in tips)
        {
            var key = KeyPrefix + tip;
            if (!Preferences.Default.Get(key, false))
            {
                Preferences.Default.Set(key, true);
                toasts.Show(Text(tip), ToastKind.Tip, "Got it", () => Task.CompletedTask);
                return;
            }
        }
    }

    public void ShowAgain()
    {
        foreach (var tip in Enum.GetValues<Tip>())
        {
            Preferences.Default.Remove(KeyPrefix + tip);
        }
    }

    private static string Text(Tip tip) => tip switch
    {
        Tip.Breakpoints => FormFactor.IsDesktop
            ? "Click a line number, or press F9, for a breakpoint. Run stops there, so you can step through and see every value."
            : "Tap a line number for a breakpoint. Run stops there, so you can step through and see every value.",
        Tip.NameInfo => "Put the cursor on a name and tap ⓘ to see what it is and where it's declared.",
        Tip.RightClick => "Right-click in the code for Go to definition, Rename everywhere, Tidy and breakpoints.",
        Tip.DataTable => "This file can be a table: switch to Table to edit it cell by cell.",
        Tip.MapMaker => "Paint the floor with Floor, put exits, buildings and people on with Add, and double-tap a door or exit to go through it.",
        Tip.Hierarchy => "Hierarchy shows your game's objects and their fields while it runs.",
        Tip.LessonNotes => "The bookmark and notes buttons at the top keep this lesson handy. Find them all under Learn, Notes.",
        _ => throw new ArgumentOutOfRangeException(nameof(tip), tip, null),
    };
}
