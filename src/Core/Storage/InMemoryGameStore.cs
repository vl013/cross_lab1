using Core.Abstractions;
using Core.Domain;

namespace Core.Storage;

// Клас реалізує наш інтерфейс і має первинний конструктор (новий синтаксис C#)
public sealed class InMemoryGameStore(IEnumerable<Game>? seed = null) : IGameStore
{
    private readonly Dictionary<string, Game> _items =
        (seed ?? []).ToDictionary(p => p.Id, StringComparer.OrdinalIgnoreCase);

    public IReadOnlyList<Game> List() => _items.Values.ToList();
    
    public Game? GetById(string id) => _items.GetValueOrDefault(id);
    
    public void Update(Game item) => _items[item.Id] = item;
    
    public bool Remove(string id) => _items.Remove(id);

    public void Add(Game item)
    {
        ArgumentNullException.ThrowIfNull(item); // захищаємо від null
        
        if (_items.ContainsKey(item.Id))
            throw new InvalidOperationException($"Запис з id={item.Id} уже існує.");
            
        _items.Add(item.Id, item);
    }
}