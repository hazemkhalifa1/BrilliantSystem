namespace BrilliantSystem.Web.Services;

/// <summary>
/// Shares a status message between every <c>StatusBar</c> in the current circuit.
/// Pages render one bar at page level and another inside an open form/modal; both
/// subscribe here so the message is shown by whichever bar the user can see and
/// survives the modal closing.
/// </summary>
public sealed class StatusBarState
{
    public event Action<string, string>? ShowRequested;
    public event Action? HideRequested;

    public void Show(string kind, string message) => ShowRequested?.Invoke(kind, message);

    public void Hide() => HideRequested?.Invoke();
}
