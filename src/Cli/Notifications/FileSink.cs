using Core.Abstractions;

namespace Cli.Notifications;

public sealed class FileSink(string logPath) : INotificationSink
{
    private readonly string _logPath = Path.GetFullPath(logPath);

    public void Notify(string message)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(_logPath)!);
        File.AppendAllText(_logPath, $"[SINK-FILE] {message}{Environment.NewLine}");
    }
}