using Core.Abstractions;
using Core.Domain;

namespace Core.Services;

// Сервіс приймає інтерфейс IGameStore через первинний конструктор
public sealed class GameService(IGameStore store)
{
    // Захищаємося від null (якщо хтось випадково передасть порожню залежність)[cite: 5, 8]
    private readonly IGameStore _store = store ?? throw new ArgumentNullException(nameof(store));

    // Створення нової гри
    public Game Add(string id, string genre, string title, int year, string? developer)
    {
        // 1. Спочатку створюємо сутність (тут спрацюють ваші доменні перевірки з Game.Create)
        var game = Game.Create(id, genre, title, year, developer);
        
        // 2. Зберігаємо у сховище (нам байдуже, файл це чи пам'ять)
        _store.Add(game);
        
        return game;
    }

    // Архівація існуючої гри
    public void ArchiveGame(string id)
    {
        // 1. Шукаємо гру. Якщо GetById повертає null, одразу кидаємо помилку через ?? throw
        var game = _store.GetById(id) ?? throw new InvalidOperationException($"Немає запису з id={id}.");
        
        // 2. Викликаємо метод сутності, який ми писали в Лаб 4[cite: 5]
        game.Archive();
        
        // 3. Кажемо сховищу оновити запис[cite: 5]
        _store.Update(game);
    }

    // Отримання списку всіх ігор
    public IReadOnlyList<Game> All() => _store.List();

    // Пошук гри за ID
    public Game? Find(string id) => _store.GetById(id);
}