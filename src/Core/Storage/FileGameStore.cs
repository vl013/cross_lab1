using System.Text.Json;
using Core.Abstractions;
using Core.Domain;
using Core.Dto;


namespace Core.Storage;

public sealed class FileGameStore(string path) : IGameStore
{
    // Налаштування, щоб JSON у файлі був красивим (з відступами та перенесеннями)
    private static readonly JsonSerializerOptions Options = new() { WriteIndented = true };
    
    // Кеш у пам'яті[cite: 4]
    private readonly Dictionary<string, Game> _cache = new(StringComparer.OrdinalIgnoreCase);
    private readonly string _path = Path.GetFullPath(path);
    private bool _loaded;

    // Читаємо файл лише один раз при першому зверненні
    private void EnsureLoaded()
    {
        if (_loaded) return;
        
        if (File.Exists(_path))
        {
            var json = File.ReadAllText(_path);
            var dtos = JsonSerializer.Deserialize<List<GameDto>>(json) ?? [];
            
            foreach (var dto in dtos) 
            { 
                var game = Game.FromDto(dto); 
                _cache[game.Id] = game; 
            }
        }
        _loaded = true;
    }

    // Записуємо дані на диск після кожної зміни[cite: 4, 5]
    private void Flush()
    {
        // Створюємо папку, якщо її ще немає (оператор ! означає, що ми впевнені, що шлях не null)
        Directory.CreateDirectory(Path.GetDirectoryName(_path)!);
        
        var dtos = _cache.Values.Select(p => p.ToDto()).ToList();
        File.WriteAllText(_path, JsonSerializer.Serialize(dtos, Options));
    }

    public IReadOnlyList<Game> List()
    {
        EnsureLoaded();
        return _cache.Values.ToList();
    }

    public Game? GetById(string id)
    {
        EnsureLoaded();
        return _cache.GetValueOrDefault(id); // here
    }

    public void Add(Game item)
    {
        ArgumentNullException.ThrowIfNull(item);
        EnsureLoaded();
        
        if (_cache.ContainsKey(item.Id))
            throw new InvalidOperationException($"Запис з id={item.Id} уже існує.");
            
        _cache.Add(item.Id, item);
        Flush(); // Одразу зберігаємо на диск
    }

    public void Update(Game item)
    {
        EnsureLoaded();
        _cache[item.Id] = item;
        Flush(); // Зберігаємо на диск
    }

    public bool Remove(string id)
    {
        EnsureLoaded();
        if (!_cache.Remove(id)) return false;
        
        Flush(); // Зберігаємо на диск
        return true;
    }
}