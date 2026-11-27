using Core.Abstractions;

namespace Core.Storage;

public static class StoreFactory
{
    public static IGameStore Create(string[] args)
    {
        bool useFile = args.Contains("--file");
        bool useCache = args.Contains("--cache");
        string dataPath = Path.Combine(AppContext.BaseDirectory, "data", "games.json");

        IGameStore store = useFile
            ? new FileGameStore(dataPath) // Файлове сховище. Якщо ні. Сховище в памяті
            : new InMemoryGameStore();

        return useCache ? new CachingGameStore(store) : store; // Конкретна реалізація файла --file створ файлове сховище 
    }
}