using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace Sharpen.App.Services;

/// <summary>
/// One screen's keyboard shortcuts on the desktop. Keys are written like "F5", "Ctrl+Enter" or "Ctrl+Shift+N",
/// with the modifiers in the order Ctrl, Shift, Alt. The newest screen's shortcuts win, shortcuts pause while a
/// dialog is open, and disposing removes them.
/// </summary>
public sealed class KeyboardShortcuts : IAsyncDisposable
{
    private readonly IJSRuntime _js;
    private readonly IReadOnlyDictionary<string, EventCallback> _actions;
    private readonly DotNetObjectReference<KeyboardShortcuts> _self;
    private Task<int>? _registration;

    public KeyboardShortcuts(IJSRuntime js, IReadOnlyDictionary<string, EventCallback> actions)
    {
        ArgumentNullException.ThrowIfNull(js);
        ArgumentNullException.ThrowIfNull(actions);

        _js = js;
        _actions = actions;
        _self = DotNetObjectReference.Create(this);
    }

    /// <summary>
    /// Starts listening. Keep hold of this object before awaiting, so a screen that closes while this is still
    /// starting removes its shortcuts all the same.
    /// </summary>
    public Task StartAsync()
    {
        _registration ??= _js.InvokeAsync<int>("Sharpen.ui.addShortcuts", _self, _actions.Keys.ToArray()).AsTask();
        return _registration;
    }

    [JSInvokable]
    public Task OnShortcut(string keys) =>
        _actions.TryGetValue(keys, out var action) ? action.InvokeAsync() : Task.CompletedTask;

    public async ValueTask DisposeAsync()
    {
        try
        {
            if (_registration is not null)
            {
                await _js.InvokeVoidAsync("Sharpen.ui.removeShortcuts", await _registration);
            }
        }
        catch (Exception exception) when (exception is JSException or JSDisconnectedException or ObjectDisposedException or TaskCanceledException)
        {
            // They never started, or the web view is closing and they go with it.
        }

        _self.Dispose();
    }
}
