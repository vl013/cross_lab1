using Core.Abstractions;
using Core.Domain;
using Core.Exceptions;

namespace Core.Storage;

public sealed class InMemoryGameStore(IEnumerable<Game>? seed = null) : IGameStore
{
    private readonly object _sync = new();
    private readonly Dictionary<string, Game> _items =
        (seed ?? []).ToDictionary(p => p.Id, StringComparer.OrdinalIgnoreCase);

    public IReadOnlyList<Game> List()
    {
        lock (_sync)
        {
            return _items.Values.ToList();
        }
    }

    public Game? GetById(string id)
    {
        lock (_sync)
        {
            return _items.GetValueOrDefault(id);
        }
    }

    public void Update(Game item)
    {
        ArgumentNullException.ThrowIfNull(item);
        lock (_sync)
        {
            _items[item.Id] = item;
        }
    }

    public bool Remove(string id)
    {
        lock (_sync)
        {
            return _items.Remove(id);
        }
    }

    public void Add(Game item)
    {
        ArgumentNullException.ThrowIfNull(item);
        lock (_sync)
        {
            if (_items.ContainsKey(item.Id))
                throw new DomainException($"Запис з id={item.Id} уже існує.");

            _items.Add(item.Id, item);
        }
    }
}