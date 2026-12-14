namespace Api.Contracts;

public sealed record SaveGameRequest(
    string Genre,
    string Title,
    int Year,
    string? Developer)
{
    public bool TryValidate(out Dictionary<string, string[]> errors)
    {
        var found = new Dictionary<string, string[]>();

        if (string.IsNullOrWhiteSpace(Genre) || Genre.Trim().Length > 50)
            found[nameof(Genre)] = ["Жанр обов'язковий, до 50 символів."];

        if (string.IsNullOrWhiteSpace(Title) || Title.Trim().Length > 200)
            found[nameof(Title)] = ["Назва гри обов'язкова, до 200 символів."];

        int maxYear = DateTime.Now.Year + 5;
        if (Year < 1950 || Year > maxYear)
            found[nameof(Year)] = [$"Рік випуску має бути в межах від 1950 до {maxYear}."];

        if (Developer is not null && Developer.Trim().Length > 100)
            found[nameof(Developer)] = ["Назва розробника не може перевищувати 100 символів."];

        errors = found;
        return found.Count == 0;
    }
}