using Android.Webkit;
using AndroidX.Activity;
using Microsoft.Maui.ApplicationModel;
using WebView = Android.Webkit.WebView;

namespace Sharpen.App;

/// <summary>
/// Android's back button and back gesture: they close whatever is open on top of the page first (suggestions, the
/// find bar, a menu or a sheet), as Escape does on a PC. With nothing open, they go back a screen, and from the first
/// screen, they leave Sharpen as other apps do.
/// </summary>
internal sealed class BackButton : OnBackPressedCallback
{
    private readonly ComponentActivity _activity;
    private readonly WebView _webView;

    private BackButton(ComponentActivity activity, WebView webView)
        : base(enabled: true)
    {
        _activity = activity;
        _webView = webView;
    }

    /// <summary>Takes over the back button. Added last, so it's asked before the web view's own handling.</summary>
    public static void Attach(WebView webView)
    {
        if ((Platform.CurrentActivity ?? webView.Context) is ComponentActivity activity)
        {
            activity.OnBackPressedDispatcher.AddCallback(activity, new BackButton(activity, webView));
        }
    }

    public override void HandleOnBackPressed() =>
        _webView.EvaluateJavascript("!!(window.Sharpen && Sharpen.ui.back())", new Answer(closedSomething =>
        {
            if (closedSomething)
            {
                return;
            }

            if (_webView.CanGoBack())
            {
                _webView.GoBack();
            }
            else
            {
                _activity.MoveTaskToBack(true);
            }
        }));

    private sealed class Answer(Action<bool> done) : Java.Lang.Object, IValueCallback
    {
        public void OnReceiveValue(Java.Lang.Object? value) => done(value?.ToString() == "true");
    }
}
