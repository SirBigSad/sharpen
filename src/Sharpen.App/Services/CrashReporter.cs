using System.Text;

namespace Sharpen.App.Services;

/// <summary>
/// Writes any crash to a file before the app closes, so the next launch can show what happened.
/// Without it, a crash on a phone leaves no trace you can see or share.
/// </summary>
public static class CrashReporter
{
    private const string FileName = "last-crash.txt";
    private static string? _path;

    public static void Install(string dataDirectory)
    {
        _path = Path.Combine(dataDirectory, FileName);

        AppDomain.CurrentDomain.UnhandledException += (_, e) =>
            Record(e.ExceptionObject as Exception, "Unhandled exception");
        TaskScheduler.UnobservedTaskException += (_, e) =>
        {
            Record(e.Exception, "Unobserved task exception");
            e.SetObserved();
        };
#if ANDROID
        Android.Runtime.AndroidEnvironment.UnhandledExceptionRaiser += (_, e) =>
            Record(e.Exception, "Unhandled Android exception");
#endif
    }

    /// <summary>Saves a description of the exception. Never throws.</summary>
    public static void Record(Exception? exception, string context)
    {
        if (_path is null || exception is null)
        {
            return;
        }

        try
        {
            var report = new StringBuilder()
                .AppendLine($"{context} at {DateTimeOffset.Now:yyyy-MM-dd HH:mm:ss zzz}")
                .AppendLine($"Sharpen {AppInfo.Current.VersionString} (build {AppInfo.Current.BuildString}), {DeviceInfo.Current.Platform} {DeviceInfo.Current.VersionString}")
                .AppendLine()
                .AppendLine(exception.ToString())
                .ToString();
            File.WriteAllText(_path, report);
        }
        catch (Exception)
        {
            // Reporting must never cause a second crash.
        }
    }

    /// <summary>The last saved crash report, or null if there isn't one.</summary>
    public static string? Read()
    {
        try
        {
            return _path is not null && File.Exists(_path) ? File.ReadAllText(_path) : null;
        }
        catch (Exception)
        {
            return null;
        }
    }

    public static void Clear()
    {
        try
        {
            if (_path is not null)
            {
                File.Delete(_path);
            }
        }
        catch (Exception)
        {
        }
    }
}
