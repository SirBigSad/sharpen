using Android.App;
using Android.Content;
using AndroidX.Core.App;
using Microsoft.Maui.ApplicationModel;
using Sharpen.App.Services;

namespace Sharpen.App;

/// <summary>Practice reminders as Android notifications, set with an alarm that wakes Sharpen when it's closed.</summary>
public sealed class AndroidReminders : IReminderScheduler
{
    public bool IsSupported => true;

    public async Task<bool> RequestPermissionAsync() =>
        await Permissions.RequestAsync<Permissions.PostNotifications>() == PermissionStatus.Granted;

    public void Schedule(DateTimeOffset at, string title, string text)
    {
        var context = global::Android.App.Application.Context;
        var intent = ReminderReceiver.CreateIntent(context)
            .PutExtra(ReminderReceiver.TitleKey, title)
            .PutExtra(ReminderReceiver.TextKey, text);

        // Not to the minute: an alarm the system can fit around others needs no special permission.
        Alarms(context).SetAndAllowWhileIdle(AlarmType.RtcWakeup, at.ToUnixTimeMilliseconds(), ReminderReceiver.Pending(context, intent));
    }

    public void Cancel()
    {
        var context = global::Android.App.Application.Context;
        Alarms(context).Cancel(ReminderReceiver.Pending(context, ReminderReceiver.CreateIntent(context)));
    }

    private static AlarmManager Alarms(Context context) => (AlarmManager)context.GetSystemService(Context.AlarmService)!;
}

/// <summary>Shows the practice reminder when its alarm goes off. Tapping it opens Sharpen.</summary>
[BroadcastReceiver(Enabled = true, Exported = false)]
public sealed class ReminderReceiver : BroadcastReceiver
{
    internal const string TitleKey = "title";
    internal const string TextKey = "text";

    private const string ChannelId = "practice";
    private const int NotificationId = 1;

    internal static Intent CreateIntent(Context context) => new(context, typeof(ReminderReceiver));

    internal static PendingIntent Pending(Context context, Intent intent) =>
        PendingIntent.GetBroadcast(context, 0, intent, PendingIntentFlags.UpdateCurrent | PendingIntentFlags.Immutable)!;

    public override void OnReceive(Context? context, Intent? intent)
    {
        if (context is null || intent is null)
        {
            return;
        }

        var notifications = NotificationManagerCompat.From(context);
        if (!notifications.AreNotificationsEnabled())
        {
            return;
        }

        notifications.CreateNotificationChannel(
            new NotificationChannelCompat.Builder(ChannelId, NotificationManagerCompat.ImportanceDefault).SetName("Practice reminders").Build());

        var builder = new NotificationCompat.Builder(context, ChannelId)
            .SetSmallIcon(Resource.Mipmap.appicon)
            .SetContentTitle(intent.GetStringExtra(TitleKey))
            .SetContentText(intent.GetStringExtra(TextKey))
            .SetAutoCancel(true);
        if (context.PackageManager?.GetLaunchIntentForPackage(context.PackageName!) is { } open)
        {
            builder.SetContentIntent(PendingIntent.GetActivity(context, 0, open, PendingIntentFlags.Immutable));
        }

        notifications.Notify(NotificationId, builder.Build());
    }
}
