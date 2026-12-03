using Microsoft.JSInterop;
using Microsoft.Maui.Storage;

namespace Sharpen.App.Services;

/// <summary>Small personal settings, kept in the platform's preferences store.</summary>
public sealed class AppSettings
{
    public const int MinTextSize = 80;
    public const int MaxTextSize = 150;
    public const int DefaultTextSize = 100;
    public const int TextSizeStep = 10;

    public const int MinEditorFontSize = 11;
    public const int MaxEditorFontSize = 20;
    public const int DefaultEditorFontSize = 13;

    public const int MinDailyGoal = 1;
    public const int MaxDailyGoal = 30;
    public const int DefaultDailyGoal = 5;

    /// <summary>How far the reminder time moves with each tap: half an hour.</summary>
    public const int ReminderStepMinutes = 30;

    private const string TextSizeKey = "app.textSize";
    private const string EditorFontSizeKey = "editor.fontSize";
    private const string VibrationKey = "app.vibration";
    private const string DailyGoalKey = "learn.dailyGoal";
    private const string RemindersKey = "learn.reminders";
    private const string ReminderTimeKey = "learn.reminderMinutes";
    private const int DefaultReminderMinutes = 19 * 60;

    /// <summary>The size of all the app's text, code included, as a percentage of the normal size.</summary>
    public int TextSize
    {
        get => Math.Clamp(Preferences.Default.Get(TextSizeKey, DefaultTextSize), MinTextSize, MaxTextSize);
        set => Preferences.Default.Set(TextSizeKey, Math.Clamp(value, MinTextSize, MaxTextSize));
    }

    /// <summary>The code editor's text size in pixels at the normal <see cref="TextSize"/>.</summary>
    public int EditorFontSize
    {
        get => Math.Clamp(Preferences.Default.Get(EditorFontSizeKey, DefaultEditorFontSize), MinEditorFontSize, MaxEditorFontSize);
        set => Preferences.Default.Set(EditorFontSizeKey, Math.Clamp(value, MinEditorFontSize, MaxEditorFontSize));
    }

    /// <summary>Whether code keys and breakpoints are felt as a light tap on a phone.</summary>
    public bool Vibration
    {
        get => Preferences.Default.Get(VibrationKey, true);
        set => Preferences.Default.Set(VibrationKey, value);
    }

    /// <summary>How much practice a day the learner aims for: exercises passed and review cards rated both count.</summary>
    public int DailyGoal
    {
        get => Math.Clamp(Preferences.Default.Get(DailyGoalKey, DefaultDailyGoal), MinDailyGoal, MaxDailyGoal);
        set => Preferences.Default.Set(DailyGoalKey, Math.Clamp(value, MinDailyGoal, MaxDailyGoal));
    }

    /// <summary>Whether a notification reminds the learner to practise each day.</summary>
    public bool Reminders
    {
        get => Preferences.Default.Get(RemindersKey, false);
        set => Preferences.Default.Set(RemindersKey, value);
    }

    /// <summary>The time of day the reminder comes, in the phone's own time zone.</summary>
    public TimeOnly ReminderTime
    {
        get => TimeOnly.FromTimeSpan(TimeSpan.FromMinutes(Math.Clamp(Preferences.Default.Get(ReminderTimeKey, DefaultReminderMinutes), 0, (24 * 60) - 1)));
        set => Preferences.Default.Set(ReminderTimeKey, (value.Hour * 60) + value.Minute);
    }

    /// <summary>Pushes the settings into the page's CSS. Safe to call on every layout render.</summary>
    public async ValueTask ApplyAsync(IJSRuntime js)
    {
        try
        {
            await js.InvokeVoidAsync("Sharpen.ui.setTextSizes", TextSize, EditorFontSize);
        }
        catch (JSException)
        {
            // The script hasn't loaded yet; the CSS default applies until the next render.
        }
    }
}
