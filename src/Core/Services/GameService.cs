using Core.Abstractions;
using Core.Domain;

namespace Core.Services;

public sealed class GameService(IGameStore store)
{
    private readonly IGameStore _store = store ?? throw new ArgumentNullException(nameof(store));

    public Game Add(string id, string genre, string title, int year, string? developer)
    {
        var game = Game.Create(id, genre, title, year, developer);
        _store.Add(game);
        return game;
    }

    public void ArchiveGame(string id)
    {
        var game = _store.GetById(id) ?? throw new InvalidOperationException($"Немає запису з id={id}.");
        game.Archive();
        _store.Update(game);
    }

    public IReadOnlyList<Game> All() => _store.List();

    public Game? Find(string id) => _store.GetById(id);

    public IReadOnlyList<Game> Search(Func<Game, bool> predicate)
    {
        ArgumentNullException.ThrowIfNull(predicate);
        return _store.List().Where(predicate).ToList();
    }
}