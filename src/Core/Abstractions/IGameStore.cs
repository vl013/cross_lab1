using Core.Domain;

namespace Core.Abstractions;

public interface IGameStore
{
    IReadOnlyList<Game> List();
    Game? GetById(string id);
    void Add(Game item);
    void Update(Game item);
    bool Remove(string id);

    Task<IReadOnlyList<Game>> ListAsync(CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        return Task.FromResult(List());
    }

    Task<Game?> GetByIdAsync(string id, CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        return Task.FromResult(GetById(id));
    }

    Task AddAsync(Game item, CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        Add(item);
        return Task.CompletedTask;
    }

    Task UpdateAsync(Game item, CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        Update(item);
        return Task.CompletedTask;
    }

    Task<bool> RemoveAsync(string id, CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        return Task.FromResult(Remove(id));
    }
}