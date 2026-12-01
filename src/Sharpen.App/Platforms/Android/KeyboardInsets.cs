using AndroidX.Core.View;
using View = Android.Views.View;
using WebView = Android.Webkit.WebView;

namespace Sharpen.App;

/// <summary>
/// Tells the page how much of it the on-screen keyboard covers, so the code keys can ride on top of it.
/// </summary>
/// <remarks>
/// Android 15 and later draw apps edge to edge, so the keyboard no longer shrinks the window: it slides over
/// the web view instead. This works out the overlap in CSS pixels and passes it to
/// <c>Sharpen.ui.setKeyboardInset</c>, frame by frame while the keyboard animates. Where Android does shrink
/// the window (older versions), the web view already ends above the keyboard and the overlap is zero.
/// </remarks>
internal sealed class KeyboardInsets : WindowInsetsAnimationCompat.Callback, IOnApplyWindowInsetsListener
{
    private readonly WebView _webView;
    private bool _animating;
    private int _reported = -1;

    private KeyboardInsets(WebView webView)
        : base(DispatchModeContinueOnSubtree)
    {
        _webView = webView;
    }

    public static void Attach(WebView webView)
    {
        var tracker = new KeyboardInsets(webView);
        ViewCompat.SetOnApplyWindowInsetsListener(webView, tracker);
        ViewCompat.SetWindowInsetsAnimationCallback(webView, tracker);
    }

    public WindowInsetsCompat? OnApplyWindowInsets(View? view, WindowInsetsCompat? insets)
    {
        if (view is null || insets is null)
        {
            return insets;
        }

        // While the keyboard animates, Android sends its final position up front; following it would make the
        // page jump ahead of the keyboard. OnProgress follows the animation instead.
        if (!_animating)
        {
            Report(insets);
        }

        // Let the web view handle the insets as normal too (it uses them for the CSS safe-area values).
        return ViewCompat.OnApplyWindowInsets(view, insets);
    }

    public override void OnPrepare(WindowInsetsAnimationCompat? animation)
    {
        if (animation is not null && IsKeyboard(animation))
        {
            _animating = true;
        }

        base.OnPrepare(animation);
    }

    public override WindowInsetsCompat OnProgress(WindowInsetsCompat? insets, IList<WindowInsetsAnimationCompat>? runningAnimations)
    {
        ArgumentNullException.ThrowIfNull(insets);
        Report(insets);
        return insets;
    }

    public override void OnEnd(WindowInsetsAnimationCompat? animation)
    {
        if (animation is not null && IsKeyboard(animation))
        {
            _animating = false;
            if (ViewCompat.GetRootWindowInsets(_webView) is { } settled)
            {
                Report(settled);
            }
        }

        base.OnEnd(animation);
    }

    private static bool IsKeyboard(WindowInsetsAnimationCompat animation) =>
        (animation.TypeMask & WindowInsetsCompat.Type.Ime()) != 0;

    private void Report(WindowInsetsCompat insets)
    {
        var window = _webView.RootView;
        if (window is null || _webView.Height == 0)
        {
            return;
        }

        var keyboardTop = window.Height - (insets.GetInsets(WindowInsetsCompat.Type.Ime())?.Bottom ?? 0);
        var location = new int[2];
        _webView.GetLocationInWindow(location);
        var covered = Math.Max(0, location[1] + _webView.Height - keyboardTop);

        var density = _webView.Resources?.DisplayMetrics?.Density ?? 1f;
        var cssPixels = (int)Math.Round(covered / density);
        if (cssPixels == _reported)
        {
            return;
        }

        _reported = cssPixels;
        _webView.EvaluateJavascript($"window.Sharpen && window.Sharpen.ui.setKeyboardInset({cssPixels})", null);
    }
}
