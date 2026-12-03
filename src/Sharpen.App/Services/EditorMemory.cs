using Microsoft.Maui.Storage;

namespace Sharpen.App.Services;

/// <summary>Where you were, so the editor opens as you left it: each project's open file, and on a PC, the output panel.</summary>
public sealed class EditorMemory
{
    private const string FileKeyPrefix = "editor.file.";
    private const string PanelKey = "editor.panel";
    private const string PanelOpenKey = "editor.panelOpen";

    public string? FileIn(string projectId) => Preferences.Default.Get<string?>(FileKeyPrefix + projectId, null);

    public void RememberFile(string projectId, string fileName) => Preferences.Default.Set(FileKeyPrefix + projectId, fileName);

    /// <summary>The output panel's tab, by name, such as "Problems".</summary>
    public string? Panel
    {
        get => Preferences.Default.Get<string?>(PanelKey, null);
        set => Preferences.Default.Set(PanelKey, value);
    }

    public bool PanelOpen
    {
        get => Preferences.Default.Get(PanelOpenKey, true);
        set => Preferences.Default.Set(PanelOpenKey, value);
    }
}
