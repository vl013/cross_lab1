using Core.Domain;
namespace Core.Abstractions;

public interface IGameStore
{
    IReadOnlyList<Game> List();
    Game? GetById(string id);
    void Add(Game item);
    void Update(Game item);
    bool Remove(string id);
}