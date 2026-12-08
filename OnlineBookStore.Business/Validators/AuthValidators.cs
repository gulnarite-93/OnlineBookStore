using FluentValidation;
using OnlineBookStore.Business.DTOs.Auth;

namespace OnlineBookStore.Business.Validators;

public class RegisterDtoValidator : AbstractValidator<RegisterDto>
{
    public RegisterDtoValidator()
    {
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x.FullName)
            .NotEmpty().WithMessage("Ad və soyad boş ola bilməz.")
            .MaximumLength(150).WithMessage("Ad və soyad 150 simvoldan uzun ola bilməz.");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email boş ola bilməz.")
            .EmailAddress().WithMessage("Email formatı düzgün deyil.");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Parol boş ola bilməz.")
            .MinimumLength(8).WithMessage("Parol ən az 8 simvol olmalıdır.")
            .Matches("[A-Z]").WithMessage("Parol ən az 1 böyük hərf ehtiva etməlidir.")
            .Matches("[a-z]").WithMessage("Parol ən az 1 kiçik hərf ehtiva etməlidir.")
            .Matches("[0-9]").WithMessage("Parol ən az 1 rəqəm ehtiva etməlidir.");
    }
}

public class LoginDtoValidator : AbstractValidator<LoginDto>
{
    public LoginDtoValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email boş ola bilməz.")
            .EmailAddress().WithMessage("Email formatı düzgün deyil.");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Parol boş ola bilməz.");
    }
}
