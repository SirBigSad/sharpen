namespace Sharpen.App.Services;

/// <summary>
/// Gives a game the whole screen: on a phone the status and navigation bars hide, and come back for a moment with a
/// swipe from the edge; on a PC the window fills the screen.
/// </summary>
public interface IFullScreen
{
    void Enter();

    void Leave();
}
