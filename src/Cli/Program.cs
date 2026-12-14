using System.Text;
using Core;
using Core.Abstractions;
using Core.Domain;
using Core.Reports;
using Core.Services;
using Core.Storage;

Console.OutputEncoding = Encoding.UTF8;

IGameStore store = StoreFactory.Create(args);
var service = new GameService(store);

// Наповнюємо сховище початковими даними, якщо воно порожнє
if (service.All().Count == 0)
{
    foreach (var game in SampleData.CreateGames())
    {
        store.Add(game);
    }
}

var items = service.All();
var command = args.FirstOrDefault(a => !a.StartsWith("--")) ?? "report-top";

switch (command) // report-groups показує статистику по кожному жанру,
                 //  а report-sum — загальні підсумки по всіх 16 іграх каталогу
{
    case "report-top":
        Console.WriteLine("=== Топ-5 найновіших ігор ===");
        Print(ReportService.TopNewest(items, 5)); // Here тому ігри одного року завжди впорядковані за ID
        break;

    case "report-classic":
        Console.WriteLine("=== Класичні ігри (до 2015 року) ===");
        Print(ReportService.ClassicGames(items, 2015));
        break;

    case "report-groups":
        Console.WriteLine("=== Групування за жанрами ===");
        foreach (var g in ReportService.ByGenre(items))
        {
            Console.WriteLine($" {g.Key,-10} | ігор: {g.Count,2} | середній рік: {g.AverageYear:F1} | найновіша: {g.MaxYear}");
        }
        break;

    case "report-sum":
        Console.WriteLine("=== Загальна статистика каталогу ===");
        var t = ReportService.Totals(items);
        Console.WriteLine($" Всього ігор: {t.Items}, найстаріша: {t.MinYear}, середній рік: {t.AverageYear:F2}, найновіша: {t.MaxYear}");
        break;

    case "demo-deferred":
        Console.WriteLine("=== Демонстрація відкладеного виконання LINQ ===");
        var source = service.All().ToList();
        var query = ReportService.ClassicGamesDeferred(source, 2015); // запит побудовано, але ще НЕ виконано

        Console.WriteLine($"Класичних ігор (< 2015) до змін: {query.Count()}");

        source.Add(Game.Create("G-9999", "RPG", "Gothic II", 2002, "Piranha Bytes"));
        Console.WriteLine($"Класичних ігор (< 2015) після додавання в джерело: {query.Count()}");

        var snapshot = query.ToList(); // матеріалізація результату в окремий список
        source.Clear();
        Console.WriteLine($"У зафіксованому знімку лишилось після очищення джерела: {snapshot.Count}");
        break;

        case "report-bonus":
        Console.WriteLine("=== 1. Join (ігри + активність) ===");
        var joined = ReportService.JoinWithActivities(items, SampleData.CreateActivities());
        foreach (var j in joined)
        {
            Console.WriteLine($" {j.GameId,-8} | {j.Title,-26} | {j.Action,-22} | {j.Hours,3} год");
        }

        Console.WriteLine("\n=== 2. Власний метод розширення TopBy<T> (2 звіти) ===");
        Console.WriteLine("Топ-2 жанри за кількістю ігор:");
        foreach (var g in ReportService.TopGenres(items, 2))
        {
            Console.WriteLine($" - {g.Key}: {g.Count} ігор");
        }
        Console.WriteLine("Топ-3 ігри з найдовшою назвою:");
        Print(ReportService.TopLongestTitles(items, 3));

        Console.WriteLine("\n=== 3. Синтаксис запитів (from ... group ... into) ===");
        foreach (var g in ReportService.ByGenreQuerySyntax(items))
        {
            Console.WriteLine($" {g.Key,-10} | ігор: {g.Count,2} | середній рік: {g.AverageYear:F1}");
        }

        Console.WriteLine("\n=== 4. Stopwatch на 100 000 записів ===");
        var (streamingMs, withListMs) = ReportService.MeasureToListImpact(100_000);
        Console.WriteLine($" Без проміжного ToList():  {streamingMs:F4} мс");
        Console.WriteLine($" Із проміжним ToList():   {withListMs:F4} мс");
        break;

    default:
        Console.WriteLine("Доступні команди: report-top | report-classic | report-groups | report-sum | demo-deferred");
        break;
}

static void Print(IReadOnlyList<GameLine> lines)
{
    foreach (var l in lines)
    {
        Console.WriteLine($" {l.Id,-8} | {l.Title,-26} | {l.Genre,-10} | {l.Year} | {l.Developer}");
    }
}