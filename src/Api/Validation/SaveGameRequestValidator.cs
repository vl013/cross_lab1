using Api.Contracts;
using FluentValidation;

namespace Api.Validation;

public sealed class SaveGameRequestValidator : AbstractValidator<SaveGameRequest>
{
    public SaveGameRequestValidator()
    {
        RuleFor(x => x.Genre)
            .NotEmpty().WithMessage("Жанр обов'язковий.")
            .MaximumLength(50).WithMessage("Жанр не може перевищувати 50 символів.");

        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Назва гри обов'язкова.")
            .MaximumLength(200).WithMessage("Назва гри не може перевищувати 200 символів.");

        int maxYear = DateTime.Now.Year + 5;
        RuleFor(x => x.Year)
            .InclusiveBetween(1950, maxYear)
            .WithMessage($"Рік випуску має бути в межах від 1950 до {maxYear}.");

        RuleFor(x => x.Developer)
            .MaximumLength(100).WithMessage("Назва розробника не може перевищувати 100 символів.")
            .When(x => x.Developer is not null);
    }
}