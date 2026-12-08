using System.Collections.Concurrent;
using System.Globalization;

namespace Sharpen.Core.Execution;

/// <summary>
/// The pages a running program shows with Sharpen UI, or a Sharpen Engine game's canvases, and the presses and typing
/// that go back to it. Only interactive runs show pages; elsewhere they're printed in the program's console.
/// </summary>
public sealed class ProgramUi
{
    /// <summary>Presses waiting beyond this are dropped, so tapping a frozen page can't pile up input.</summary>
    public const int MaxQueuedEvents = 32;

    private readonly BlockingCollection<string> _events = new(new ConcurrentQueue<string>(), MaxQueuedEvents);
    private readonly CancellationToken _stop;
    private UiPage? _page;

    internal ProgramUi(CancellationToken stop)
    {
        _stop = stop;
    }

    /// <summary>Raised on the program's thread when it shows a page.</summary>
    public event Action? Changed;

    /// <summary>The page on screen, or <see langword="null"/> if the program hasn't shown one.</summary>
    public UiPage? Page => Volatile.Read(ref _page);

    /// <summary>Presses a button on the page it was shown on. Presses on a page that has since changed are ignored.</summary>
    public void Press(UiPage page, UiButton button)
    {
        ArgumentNullException.ThrowIfNull(page);
        ArgumentNullException.ThrowIfNull(button);
        Send(string.Create(CultureInfo.InvariantCulture, $"{page.Version} {button.Id}"));
    }

    /// <summary>Sends the text typed into a text box on the page it was shown on.</summary>
    public void Submit(UiPage page, UiTextBox box, string text)
    {
        ArgumentNullException.ThrowIfNull(page);
        ArgumentNullException.ThrowIfNull(box);
        ArgumentNullException.ThrowIfNull(text);
        Send(string.Create(CultureInfo.InvariantCulture, $"{page.Version} {box.Id} {text}"));
    }

    internal void Show(string json)
    {
        Volatile.Write(ref _page, UiPage.Parse(json));
        Changed?.Invoke();
    }

    /// <summary>The player's next press or typing if there's one waiting, for a game that can't stop to wait.</summary>
    internal string? TryReadEvent() => _events.TryTake(out var message) ? message : null;

    /// <summary>Blocks until the player presses or types something, returning <see langword="null"/> once the run is over.</summary>
    internal string? ReadEvent()
    {
        try
        {
            return _events.TryTake(out var message, Timeout.Infinite, _stop) ? message : null;
        }
        catch (OperationCanceledException)
        {
            throw new OperationCanceledException("The program was stopped.");
        }
    }

    internal void Complete() => _events.CompleteAdding();

    private void Send(string message)
    {
        try
        {
            _events.TryAdd(message);
        }
        catch (InvalidOperationException)
        {
            // The program has already finished; nothing to deliver.
        }
    }
}
