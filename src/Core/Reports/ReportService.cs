using Core.Domain;

namespace Core.Reports;

public static class ReportService
{
    // 1) Фільтр + стабільне сортування + проєкція в DTO (класичні ігри до певного року)
    public static IReadOnlyList<GameLine> ClassicGames(IEnumerable<Game> source, int beforeYear) =>
        source
            .Where(g => g.Year < beforeYear)
            .OrderBy(g => g.Year)
            .ThenBy(g => g.Id, StringComparer.Ordinal)
            .Select(g => new GameLine(g.Id, g.Title, g.Genre, g.Year, g.Developer ?? "Невідомо"))
            .ToList();

    // 2) Топ-N найновіших ігор зі стабільним порядком (другий ключ Id)
    public static IReadOnlyList<GameLine> TopNewest(IEnumerable<Game> source, int n) =>
        source
            .OrderByDescending(g => g.Year)
            .ThenBy(g => g.Id, StringComparer.Ordinal)
            .Take(n)
            .Select(g => new GameLine(g.Id, g.Title, g.Genre, g.Year, g.Developer ?? "Невідомо"))
            .ToList();

    // HERE) Тут ми групуємо ігри за жанром.
    public static IReadOnlyList<GroupSummary> ByGenre(IEnumerable<Game> source) =>
        source
            .GroupBy(g => g.Genre, StringComparer.OrdinalIgnoreCase)
            .Select(g => new GroupSummary( // пакуємо це в готовий звіт GroupSummary
                g.Key, // це назва самої групи (тобто жанр
                g.Count(), // скільки ігор потрапило в цю конкретну групу
                g.Average(x => x.Year),
                g.Max(x => x.Year)))
            .OrderByDescending(s => s.Count)
            .ThenBy(s => s.Key, StringComparer.OrdinalIgnoreCase)
            .ToList();

    // 4) Агрегати по всьому каталогу з безпечною обробкою порожньої послідовності
    public static (int Items, int MinYear, double AverageYear, int MaxYear) Totals(IEnumerable<Game> source)
    {
        var list = source.ToList();
        return list.Count == 0 // HERE 7 QUESTION
            ? (0, 0, 0d, 0)
            : (list.Count,
               list.Min(g => g.Year),
               list.Average(g => g.Year),
               list.Max(g => g.Year));
    }

    // 5) Відкладений запит (без .ToList() — обчислюється лише при перебиранні або виклику Count())
    public static IEnumerable<GameLine> ClassicGamesDeferred(IEnumerable<Game> source, int beforeYear) =>
        source
            .Where(g => g.Year < beforeYear)
            .Select(g => new GameLine(g.Id, g.Title, g.Genre, g.Year, g.Developer ?? "Невідомо"));

            // 6) Використання власного методу-розширення TopBy<T> у двох звітах:
    public static IReadOnlyList<GroupSummary> TopGenres(IEnumerable<Game> source, int n) =>
        ByGenre(source)
            .TopBy(g => g.Count, n)
            .ToList();

    public static IReadOnlyList<GameLine> TopLongestTitles(IEnumerable<Game> source, int n) =>
        source
            .TopBy(g => g.Title.Length, n)
            .Select(g => new GameLine(g.Id, g.Title, g.Genre, g.Year, g.Developer ?? "Невідомо"))
            .ToList();

    // 7) Join двох колекцій (ігри × активність) із проєкцією у зведений DTO
    public static IReadOnlyList<GameActivityLine> JoinWithActivities(
        IEnumerable<Game> games,
        IEnumerable<GameActivity> activities) =>
        games.Join(
                activities,
                game => game.Id,
                activity => activity.GameId,
                (game, activity) => new GameActivityLine(
                    game.Id,
                    game.Title,
                    game.Genre,
                    activity.Action,
                    activity.Hours))
            .OrderByDescending(x => x.Hours)
            .ToList();

    // 8) Групування у синтаксисі запитів (from ... group ... into)
    public static IReadOnlyList<GroupSummary> ByGenreQuerySyntax(IEnumerable<Game> source)
    {
        var query =
            from game in source
            group game by game.Genre into g
            let count = g.Count()
            orderby count descending, g.Key ascending
            select new GroupSummary(
                g.Key,
                count,
                g.Average(x => x.Year),
                g.Max(x => x.Year));

        return query.ToList();
    }

    // 9) Замір швидкодії Stopwatch на 100 000 записів: потоковий ланцюжок проти проміжного ToList()
    public static (double StreamingMs, double WithIntermediateToListMs) MeasureToListImpact(int count = 100_000)
    {
        var bigData = Enumerable.Range(1, count)
            .Select(i => Game.Create(
                $"G-{i:D6}",
                i % 2 == 0 ? "RPG" : "Action",
                $"Game Title #{i}",
                2000 + (i % 25),
                "Studio"))
            .ToList();

        // Прогрів JIT
        _ = bigData.Where(g => g.Year >= 2015).Take(10).ToList();

        var sw = System.Diagnostics.Stopwatch.StartNew();
        _ = bigData
            .Where(g => g.Year >= 2015)
            .Select(g => new GameLine(g.Id, g.Title, g.Genre, g.Year, g.Developer ?? "Невідомо"))
            .Take(10)
            .ToList();
        sw.Stop();
        double streamingMs = sw.Elapsed.TotalMilliseconds;

        sw.Restart();
        _ = bigData
            .Where(g => g.Year >= 2015)
            .ToList() // зайва матеріалізація всіх ~40 000 записів перед Take(10)
            .Select(g => new GameLine(g.Id, g.Title, g.Genre, g.Year, g.Developer ?? "Невідомо"))
            .Take(10)
            .ToList();
        sw.Stop();
        double withListMs = sw.Elapsed.TotalMilliseconds;

        return (streamingMs, withListMs);
    }
}