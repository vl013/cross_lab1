namespace Core.Reports;

public sealed record GameActivity(
    string GameId,
    string Action,
    int Hours);