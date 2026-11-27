using Core.Dto;
using Core.Domain;

namespace Core.Import;

public static class GameDomainImporter
{
    // Перетворює ImportResult<GameDto> (дані) на сутності Game з перевіркою бізнес-правил
    public static (IReadOnlyList<Game> Games, IReadOnlyList<string> Errors) MapToDomain(ImportResult<GameDto> importResult)
    {
        var games = new List<Game>();
        var errors = new List<string>(importResult.Errors); // Копіюємо помилки парсингу з ImportResult

        foreach (var dto in importResult.Items)
        {
            try
            {
                var game = Game.FromDto(dto); // Тут спрацьовують інваріанти домену
                games.Add(game);
            }
            catch (Exception ex)
            {
                errors.Add($"Помилка домену для гри {dto.Id}: {ex.Message}");
            }
        }

        return (games.AsReadOnly(), errors.AsReadOnly());
    }

    // Метод із делегатом Action<string> для сповіщення зовнішнього коду про пропущені рядки
    public static List<Game> ImportValidGames(IEnumerable<GameDto> dtos, Action<string>? onSkipped = null)
    {
        var validGames = new List<Game>();
        int lineNumber = 0;

        foreach (var dto in dtos)
        {
            lineNumber++;
            try
            {
                validGames.Add(Game.FromDto(dto));
            }
            catch (Exception ex)
            {
                onSkipped?.Invoke($"Рядок #{lineNumber} ({dto.Id} - {dto.Title}): {ex.Message}");
            }
        }

        return validGames;
    }
}