using System.Text;
using Core.Abstractions;
using Core.Domain;
using Core.Services;
using Core.Storage;

Console.OutputEncoding = Encoding.UTF8;

IGameStore store = StoreFactory.Create(args);
var service = new GameService(store);

Console.WriteLine($"=== Сховище: {store.GetType().Name} ===\n");

try
{
    string newId = "G-" + Random.Shared.Next(1000, 9999);

    Console.WriteLine("1. Додаємо нову гру...");
    var newGame = service.Add(newId, "RPG", "Cyberpunk 2077", 2020, "CD Projekt Red");

    Console.WriteLine($"2. Архівуємо гру {newId}...");
    service.ArchiveGame(newGame.Id);

    Console.WriteLine("\n3. Всі ігри у сховищі:");
    foreach (var game in service.All())
    {
        Console.WriteLine($" - {game.Id} | {game.Title} | Статус: {game.Status}");
    }

    Console.WriteLine("\n4. Пошук через Func<Game, bool> (лише архівні ігри):");
    var archivedGames = service.Search(g => g.Status == GameStatus.Archived);
    Console.WriteLine($" Знайдено архівних ігор: {archivedGames.Count}");

    Console.WriteLine("\n5. Сценарій відмови: спроба архівувати неіснуючу гру...");
    service.ArchiveGame("INVALID-ID");
}
catch (Exception ex)
{
    Console.WriteLine($"[ПОМИЛКА]: {ex.Message}");
}