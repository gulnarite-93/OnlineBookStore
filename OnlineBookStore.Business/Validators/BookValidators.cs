using FluentValidation;
using OnlineBookStore.Business.DTOs.Books;

namespace OnlineBookStore.Business.Validators;

internal static class BookValidationRules
{
    public static bool IsValidIsbn(string? isbn)
    {
        if (string.IsNullOrWhiteSpace(isbn))
        {
            return false;
        }

        var digitsOnly = isbn.Trim().Replace("-", string.Empty);
        return (digitsOnly.Length == 10 || digitsOnly.Length == 13) && digitsOnly.All(char.IsDigit);
    }

    public static void ApplyBookRules<T>(
        AbstractValidator<T> validator,
        System.Linq.Expressions.Expression<Func<T, string>> title,
        System.Linq.Expressions.Expression<Func<T, string?>> description,
        System.Linq.Expressions.Expression<Func<T, string>> isbn,
        System.Linq.Expressions.Expression<Func<T, decimal>> price,
        System.Linq.Expressions.Expression<Func<T, int>> stockQuantity,
        System.Linq.Expressions.Expression<Func<T, int>> publishedYear,
        System.Linq.Expressions.Expression<Func<T, string?>> coverImageUrl,
        System.Linq.Expressions.Expression<Func<T, int>> authorId,
        System.Linq.Expressions.Expression<Func<T, int>> categoryId)
    {
        var maxYear = DateTime.UtcNow.Year + 1;

        validator.RuleFor(title)
            .NotEmpty().WithMessage("Kitabın adı boş ola bilməz.")
            .MaximumLength(200).WithMessage("Kitabın adı 200 simvoldan uzun ola bilməz.");

        validator.RuleFor(description)
            .MaximumLength(2000).WithMessage("Təsvir 2000 simvoldan uzun ola bilməz.")
            .When(x => description.Compile()(x) is not null);

        validator.RuleFor(isbn)
            .NotEmpty().WithMessage("ISBN boş ola bilməz.")
            .MaximumLength(20).WithMessage("ISBN 20 simvoldan uzun ola bilməz.")
            .Must(IsValidIsbn).WithMessage("ISBN 10 və ya 13 rəqəmdən ibarət olmalıdır (defis istifadə oluna bilər).");

        validator.RuleFor(price)
            .GreaterThan(0).WithMessage("Qiymət 0-dan böyük olmalıdır.");

        validator.RuleFor(stockQuantity)
            .GreaterThanOrEqualTo(0).WithMessage("Stok sayı mənfi ola bilməz.");

        validator.RuleFor(publishedYear)
            .InclusiveBetween(1000, maxYear)
            .WithMessage($"Nəşr ili 1000 ilə {maxYear} arasında olmalıdır.");

        validator.RuleFor(coverImageUrl)
            .MaximumLength(500).WithMessage("Üz qabığı şəklinin ünvanı 500 simvoldan uzun ola bilməz.")
            .When(x => coverImageUrl.Compile()(x) is not null);

        validator.RuleFor(authorId)
            .GreaterThan(0).WithMessage("Müəllif seçilməlidir.");

        validator.RuleFor(categoryId)
            .GreaterThan(0).WithMessage("Kateqoriya seçilməlidir.");
    }
}

public class CreateBookDtoValidator : AbstractValidator<CreateBookDto>
{
    public CreateBookDtoValidator()
    {
        RuleLevelCascadeMode = CascadeMode.Stop;

        BookValidationRules.ApplyBookRules(
            this,
            x => x.Title,
            x => x.Description,
            x => x.Isbn,
            x => x.Price,
            x => x.StockQuantity,
            x => x.PublishedYear,
            x => x.CoverImageUrl,
            x => x.AuthorId,
            x => x.CategoryId);
    }
}

public class UpdateBookDtoValidator : AbstractValidator<UpdateBookDto>
{
    public UpdateBookDtoValidator()
    {
        RuleLevelCascadeMode = CascadeMode.Stop;

        BookValidationRules.ApplyBookRules(
            this,
            x => x.Title,
            x => x.Description,
            x => x.Isbn,
            x => x.Price,
            x => x.StockQuantity,
            x => x.PublishedYear,
            x => x.CoverImageUrl,
            x => x.AuthorId,
            x => x.CategoryId);
    }
}
