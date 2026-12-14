# CrossApp
Наскрізний проєкт з крос-платформного програмування.
Предметна область: Каталог відеоігор. Сутності: Game.
Призначення: облік ігор, додавання відгуків та архівування.

## Інваріанти доменної моделі (Лабораторна 4)
- **ID, Назва та Жанр** не можуть бути порожніми.
- **Рік випуску** має бути в межах від 1950 до поточного.
- **Оцінка відгуку** має бути в діапазоні від 1 до 10.
- **Заборонено** додавати нові відгуки до гри, яку вже перенесено в архів.
- **Заборонено** повторно архівувати гру, якщо вона вже має статус "В архіві".

## Сервісний шар та DI (Лабораторна робота 5)
- **Контракт (Інтерфейс):** `IGameStore` (визначає методи `List`, `GetById`, `Add`, `Update`, `Remove`).
- **Реалізації сховища:** 
  - `InMemoryGameStore` (зберігає дані в оперативній пам'яті, очищується при виході).
  - `FileGameStore` (зберігає дані у файлі JSON, накопичує записи між запусками).
- **Сервіс:** `GameService` (залежить лише від абстракції `IGameStore`, не знає про конкретний спосіб збереження).
## Запуск
dotnet build

dotnet run --project src/Cli

## Публікація
| Режим | Розмір publish | Потрібен runtime |
|---|---|---|
| win-x64 self-contained | ~76 МБ | ні |
| win-x64 framework-dependent | ~198 KB | так (.NET 10) |

## Доменні події та делегати (Лабораторна робота 6)
- **Подія та аргументи (`Core/Events`):** `GameChangeKind` (`Added`, `Reviewed`, `Archived`, `Removed`) та `GameChangedEventArgs` (`Id`, `Title`, `Kind`, `Details`, `At`).
- **Видавець (`GameService`):** оголошує `event EventHandler<GameChangedEventArgs>? Changed` та викликає `Changed?.Invoke(...)` виключно після успішної зміни стану сутності. Додано пошук за предикатом `FindAll(Func<Game, bool> predicate)`.
- **Підписники (`Cli/Program.cs`):** локальний метод `OnGameChanged` (пише у консоль та `logs/app.log`, демонструє `+=` і `-=`) та лямбда-вираз із замиканням для підрахунку подій.
- **Додатково:** інтерфейс `INotificationSink` (`ConsoleSink` / `FileSink`) через конструктор `GameService` та метод `GameDomainImporter.ImportValidGames` із колбеком `Action<string>` для пропущених рядків.

## Аналітичні звіти на LINQ to Objects (Лабораторна робота 7)
- **DTO та сервіс звітів (`Core/Reports`):** незмінні записи `GameLine` і `GroupSummary`, а також клас `ReportService` із методами `TopNewest`, `ClassicGames`, `ByGenre`, `Totals` та `ClassicGamesDeferred`.
- **Початкові дані (`Core/SampleData.cs`):** розширено до 16 відеоігор у 4 жанрах (`RPG`, `Action`, `Strategy`, `Indie`).
- **Підкоманди CLI (`Cli/Program.cs`):** `report-top`, `report-classic`, `report-groups`, `report-sum`, `demo-deferred`.
- **Відкладене виконання LINQ:** оператори `Where` та `Select` лише будують опис запиту, але не обробляють колекцію в момент оголошення. Фактичне обчислення відбувається лише під час перебирання результату або виклику завершального оператора (`Count()`, `ToList()`). Саме тому в `demo-deferred` перший виклик `query.Count()` повернув `4`, а після додавання нової гри до `source` повторний виклик `query.Count()` заново пройшов оновлений список і повернув `5`. Після виклику `query.ToList()` результат матеріалізувався в окремий список `snapshot`, тому подальше очищення `source.Clear()` на нього вже не вплинуло.


# CrossApp — Каталог відеоігор (.NET 10)

Кросплатформний застосунок для обліку, аналітики та керування каталогом відеоігор, побудований за принципами чистої архітектури з відокремленням доменного шару (`Core`) від точок входу (`Cli` та `Api`).

---

## Структура проєкту

- **`src/Core`** — доменна модель, інваріанти, сховища, події, імпорт та аналітичні звіти (без залежностей від консолі чи HTTP):
  - `Domain/` — сутність `Game` (з інкапсуляцією стану та валідацією) і статус `GameStatus`.
  - `Abstractions/` — інтерфейси `IGameStore` (з асинхронними методами та `CancellationToken`) і `INotificationSink`.
  - `Storage/` — реалізації сховищ `InMemoryGameStore` (потокобезпечне через `lock`), `FileGameStore`, `CachingGameStore`, фабрика `StoreFactory`.
  - `Services/` — `GameService` із доменною подією `Changed` (`EventHandler<GameChangedEventArgs>`).
  - `Reports/` — незмінні DTO (`GameLine`, `GroupSummary`, `GameActivityLine`), сервіс аналітики `ReportService` та власний метод-розширення `TopBy<T>`.
  - `SampleData.cs` — початковий набір із 16 відеоігор у 4 жанрах (`RPG`, `Action`, `Strategy`, `Indie`).
- **`src/Cli`** — консольний клієнт для демонстрації подій, підписок і формування звітів.
- **`src/Api`** — вебсервіс на базі ASP.NET Core Minimal API з валідацією (`ProblemDetails` / RFC 9457) та документацією OpenAPI + Scalar.

---

## Запуск проєкту

### 1. Веб-API (Лабораторна робота №10)
Сервер зафіксовано на порту **`5080`**:
```bash
dotnet run --project src/Api --urls http://localhost:5080