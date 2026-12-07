namespace Core.Reports;

public sealed record GameActivityLine(
    string GameId,
    string Title,
    string Genre,
    string Action,
    int Hours);