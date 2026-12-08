using FluentValidation;
using OnlineBookStore.Business.DTOs.Payments;

namespace OnlineBookStore.Business.Validators;

public class PayOrderDtoValidator : AbstractValidator<PayOrderDto>
{
    public PayOrderDtoValidator()
    {
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x.CardHolderName)
            .NotEmpty().WithMessage("Kart sahibinin adı boş ola bilməz.")
            .MaximumLength(100).WithMessage("Kart sahibinin adı 100 simvoldan uzun ola bilməz.");

        RuleFor(x => x.CardNumber)
            .NotEmpty().WithMessage("Kart nömrəsi boş ola bilməz.")
            .Must(HaveValidDigitFormat).WithMessage("Kart nömrəsi 13-19 rəqəmdən ibarət olmalıdır.");

        RuleFor(x => x.ExpiryMonth)
            .InclusiveBetween(1, 12).WithMessage("Kartın son istifadə ayı 1 ilə 12 arasında olmalıdır.");

        RuleFor(x => x.ExpiryYear)
            .InclusiveBetween(2000, 2100).WithMessage("Kartın son istifadə ili düzgün deyil.");

        RuleFor(x => x.Cvv)
            .NotEmpty().WithMessage("CVV kodu boş ola bilməz.")
            .Matches(@"^\d{3,4}$").WithMessage("CVV kodu 3 və ya 4 rəqəmdən ibarət olmalıdır.");
    }

    private static bool HaveValidDigitFormat(string? cardNumber)
    {
        if (string.IsNullOrWhiteSpace(cardNumber))
        {
            return false;
        }

        var digits = cardNumber.Replace(" ", string.Empty).Replace("-", string.Empty).Trim();
        return digits.Length is >= 13 and <= 19 && digits.All(char.IsDigit);
    }
}
