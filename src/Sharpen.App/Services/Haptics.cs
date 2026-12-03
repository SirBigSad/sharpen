using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Devices;

namespace Sharpen.App.Services;

/// <summary>
/// A light tap felt through the phone for presses that do something on screen without moving your finger: the
/// code keys, and putting a breakpoint on a line. It follows the phone's own touch feedback, and Settings can turn
/// it off. A PC has none.
/// </summary>
public sealed class Haptics(AppSettings settings)
{
    public static bool IsSupported => HapticFeedback.Default.IsSupported;

    public void Tap()
    {
        if (!settings.Vibration || !IsSupported)
        {
            return;
        }

        try
        {
            HapticFeedback.Default.Perform(HapticFeedbackType.Click);
        }
        catch (Exception exception) when (exception is FeatureNotSupportedException or PermissionException)
        {
            // A tap that can't be felt is no reason to stop typing.
        }
    }
}
