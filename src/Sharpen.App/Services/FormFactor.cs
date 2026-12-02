namespace Sharpen.App.Services;

/// <summary>
/// Whether Sharpen is running as the desktop app. The Windows build gets a layout made for a mouse, a keyboard and
/// a big window: a side bar instead of the tab bar, an IDE-style editor with its output beside the code, dialogs
/// instead of bottom sheets, and keyboard shortcuts.
/// </summary>
public static class FormFactor
{
    public static bool IsDesktop { get; } = OperatingSystem.IsWindows();
}
