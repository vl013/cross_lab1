using Core.Storage;
using Core.Services;
using Core.Abstractions;
// За потреби додайте using Core.Domain; якщо компілятор попросить

Console.OutputEncoding = System.Text.Encoding.UTF8;

// --- COMPOSITION ROOT (Єдине місце, де створюються конкретні об'єкти) 

bool useFile = args.Contains("--file"); // Перевіряємо, чи передали прапорець --file
string dataPath = Path.Combine(AppContext.BaseDirectory, "data", "games.json"); // Шлях до файлу[cite: 5]
// Ручне впровадження залежностей (Manual DI): вибираємо реалізацію
IGameStore store = useFile 
    ? new FileGameStore(dataPath) 
    : new InMemoryGameStore();

// Передаємо інтерфейс у сервіс
var service = new GameService(store);

Console.WriteLine($"=== Сховище: {store.GetType().Name} ===\n");

// --- СЦЕНАРІЙ РОБОТИ СЕРВІСУ ---
try
{
    // Генеруємо випадковий ID, щоб при запусках з файлом не було дублікатів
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

    Console.WriteLine("\n4. Сценарій відмови: спроба архівувати неіснуючу гру...");
    service.ArchiveGame("INVALID-ID"); // Це викличе виняток
}
catch (Exception ex)
{
    // Перехоплюємо виняток у Cli і друкуємо зрозумілий текст
    Console.WriteLine($"[ПОМИЛКА]: {ex.Message}");
}