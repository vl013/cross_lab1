using System.Text;
using Cli.Notifications;
using Core.Abstractions;
using Core.Domain;
using Core.Dto;
using Core.Events;
using Core.Import;
using Core.Services;
using Core.Storage;

Console.OutputEncoding = Encoding.UTF8;

var logPath = Path.Combine(AppContext.BaseDirectory, "logs", "app.log");
Directory.CreateDirectory(Path.GetDirectoryName(logPath)!);

// 1. Ручний DI: передаємо сховище та INotificationSink (ConsoleSink або FileSink)
IGameStore store = StoreFactory.Create(args);
INotificationSink sink = args.Contains("--file-sink")
    ? new FileSink(logPath)
    : new ConsoleSink();

var service = new GameService(store, sink);

// 2. Підписка на подію (локальний метод + лямбда із замиканням)
void OnGameChanged(object? sender, GameChangedEventArgs e)
{
    var line = $"{e.At:HH:mm:ss} {e.Kind,-8} {e.Id} ({e.Title}) -> {e.Details}";
    Console.WriteLine($"[ПОДІЯ] {line}");
    File.AppendAllText(logPath, line + Environment.NewLine);
}

int changes = 0;
service.Changed += OnGameChanged;
service.Changed += (_, _) => changes++;

Console.WriteLine($"=== Сховище: {store.GetType().Name} | Sink: {sink.GetType().Name} ===\n");

string id1 = "G-" + Random.Shared.Next(1000, 9999);
var game1 = service.Add(id1, "RPG", "The Witcher 3", 2015, "CD Projekt Red");
service.AddReview(game1.Id, 10);
Console.WriteLine($"Подій отримано: {changes}\n");

// Відписка від події (-=): подія в консоль не йде, але INotificationSink продовжує працювати
Console.WriteLine("--- Відписуємо OnGameChanged (-=) ---");
service.Changed -= OnGameChanged;
service.ArchiveGame(game1.Id);
Console.WriteLine($"Подій отримано: {changes}\n");

// 3. Демонстрація Action<string> під час імпорту з пропущеними рядками
Console.WriteLine("--- Імпорт із делегатом Action<string> для пропущених рядків ---");
var sampleDtos = new List<GameDto>
{
    new("G-101", "RPG", "Baldur's Gate 3", 2023, "Larian Studios"),
    new("G-102", "Action", "", 1800, null) // невалідні дані (порожня назва / рік)
};

var imported = GameDomainImporter.ImportValidGames(
    sampleDtos,
    skippedReason => Console.WriteLine($"[ПРОПУЩЕНО ПРИ ІМПОРТІ] {skippedReason}")
);
Console.WriteLine($"Успішно імпортовано ігор: {imported.Count}");

// 4. Сценарій відмови: порушення інваріанту (оцінка 15 поза межами 1..10)
service.Changed += OnGameChanged; // повертаємо логер, щоб довести відсутність події при помилці
Console.WriteLine("\n--- Сценарій відмови (оцінка 15) ---");
try
{
    string id2 = "G-" + Random.Shared.Next(1000, 9999);
    var game2 = service.Add(id2, "Action", "Cyberpunk 2077", 2020, "CD Projekt Red");
    service.AddReview(game2.Id, 15); // Кине виняток ДО підняття події Reviewed
}
catch (Exception ex)
{
    Console.WriteLine($"[ПОМИЛКА]: {ex.Message}");
}

// 5. Делегат Func<Game, bool> для пошуку активних ігор
Console.WriteLine("\n--- Активні ігри через FindAll(Func<Game, bool>) ---");
var activeGames = service.FindAll(g => g.Status == GameStatus.Active);
foreach (var g in activeGames)
{
    Console.WriteLine($" - {g.Id} | {g.Title} ({g.Year}) | Статус: {g.Status}");
}