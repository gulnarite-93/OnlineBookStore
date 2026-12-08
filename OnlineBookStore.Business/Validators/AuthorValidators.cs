using FluentValidation;
using OnlineBookStore.Business.DTOs.Authors;

namespace OnlineBookStore.Business.Validators;

public class CreateAuthorDtoValidator : AbstractValidator<CreateAuthorDto>
{
    public CreateAuthorDtoValidator()
    {
        RuleFor(x => x.FullName)
            .NotEmpty().WithMessage("Müəllifin adı boş ola bilməz.")
            .MaximumLength(150).WithMessage("Müəllifin adı 150 simvoldan uzun ola bilməz.");

        RuleFor(x => x.Biography)
            .MaximumLength(2000).WithMessage("Bioqrafiya 2000 simvoldan uzun ola bilməz.")
            .When(x => x.Biography is not null);
    }
}

public class UpdateAuthorDtoValidator : AbstractValidator<UpdateAuthorDto>
{
    public UpdateAuthorDtoValidator()
    {
        RuleFor(x => x.FullName)
            .NotEmpty().WithMessage("Müəllifin adı boş ola bilməz.")
            .MaximumLength(150).WithMessage("Müəllifin adı 150 simvoldan uzun ola bilməz.");

        RuleFor(x => x.Biography)
            .MaximumLength(2000).WithMessage("Bioqrafiya 2000 simvoldan uzun ola bilməz.")
            .When(x => x.Biography is not null);
    }
}
