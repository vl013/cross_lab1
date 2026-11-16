using Core.Abstractions;
using Core.Domain;

namespace Core.Storage;

public sealed class CachingGameStore(IGameStore inner) : IGameStore
{
    private readonly IGameStore _inner = inner ?? throw new ArgumentNullException(nameof(inner));
    private Dictionary<string, Game>? _cache;

    private void EnsureCache()
    {
        _cache ??= _inner.List().ToDictionary(g => g.Id, StringComparer.OrdinalIgnoreCase);
    }

    public IReadOnlyList<Game> List()
    {
        EnsureCache();
        return _cache!.Values.ToList();
    }

    public Game? GetById(string id)
    {
        EnsureCache();
        return _cache!.GetValueOrDefault(id);
    }

    public void Add(Game item)
    {
        _inner.Add(item);
        if (_cache is not null)
            _cache[item.Id] = item;
    }

    public void Update(Game item)
    {
        _inner.Update(item);
        if (_cache is not null)
            _cache[item.Id] = item;
    }

    public bool Remove(string id)
    {
        bool removed = _inner.Remove(id);
        if (removed && _cache is not null)
            _cache.Remove(id);
        return removed;
    }
}