namespace Core.Reports;

public sealed record GameLine(
    string Id,
    string Title,
    string Genre,
    int Year,
    string Developer);