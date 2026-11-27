namespace Core.Events;

public sealed class GameChangedEventArgs(
    string id,
    string title,
    GameChangeKind kind,
    string details) : EventArgs
{
    public string Id { get; } = id;
    public string Title { get; } = title;
    public GameChangeKind Kind { get; } = kind;
    public string Details { get; } = details;
    public DateTimeOffset At { get; } = DateTimeOffset.Now;
}