namespace Core.Reports;
// Ми повертаємо незмінний record (GameLine), а не доменну сутність Game.
//  У Game є внутрішня бізнес-логіка (методи архівації, список оцінок), яка звіту не потрібна
public sealed record GameLine(
    string Id,
    string Title,
    string Genre,
    int Year,
    string Developer);