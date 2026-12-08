using FluentValidation;
using OnlineBookStore.Business.DTOs.Categories;

namespace OnlineBookStore.Business.Validators;

public class CreateCategoryDtoValidator : AbstractValidator<CreateCategoryDto>
{
    public CreateCategoryDtoValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Kateqoriya adı boş ola bilməz.")
            .MaximumLength(100).WithMessage("Kateqoriya adı 100 simvoldan uzun ola bilməz.");
    }
}

public class UpdateCategoryDtoValidator : AbstractValidator<UpdateCategoryDto>
{
    public UpdateCategoryDtoValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Kateqoriya adı boş ola bilməz.")
            .MaximumLength(100).WithMessage("Kateqoriya adı 100 simvoldan uzun ola bilməz.");
    }
}
