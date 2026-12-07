using Core.Abstractions;
using Core.Domain;
using Core.Events;

namespace Core.Services;

public sealed class GameService(IGameStore store, INotificationSink? sink = null)
{
    private readonly IGameStore _store = store ?? throw new ArgumentNullException(nameof(store));
    private readonly INotificationSink? _sink = sink;

    public event EventHandler<GameChangedEventArgs>? Changed; 
    // Оператор ?. потрібен, щоб програма не впала з NullReferenceException, якщо підписників ще немає

    private void OnChanged(Game game, GameChangeKind kind, string details)
    {
        var args = new GameChangedEventArgs(game.Id, game.Title, kind, details);
        Changed?.Invoke(this, args); // викликаємо після збереження гри
        _sink?.Notify($"{args.At:HH:mm:ss} {args.Kind,-8} {args.Id} ({args.Title}) -> {args.Details}");
    }

    public Game Add(string id, string genre, string title, int year, string? developer)
    {
        var game = Game.Create(id, genre, title, year, developer);
        _store.Add(game);
        OnChanged(game, GameChangeKind.Added, $"додано ({genre}, {year})");
        return game;
    }

    public void AddReview(string id, int score)
    {
        var game = _store.GetById(id) ?? throw new InvalidOperationException($"Немає запису з id={id}.");
        game.AddReview(score);
        _store.Update(game);
        OnChanged(game, GameChangeKind.Reviewed, $"додано відгук {score}/10");
    }

    public void ArchiveGame(string id)
    {
        var game = _store.GetById(id) ?? throw new InvalidOperationException($"Немає запису з id={id}.");
        game.Archive();
        _store.Update(game);
        OnChanged(game, GameChangeKind.Archived, "перенесено в архів");
    }

    public IReadOnlyList<Game> All() => _store.List();

    public Game? Find(string id) => _store.GetById(id);

    public IReadOnlyList<Game> FindAll(Func<Game, bool> predicate)
    {
        ArgumentNullException.ThrowIfNull(predicate);
        return _store.List().Where(predicate).ToList();
    }
}