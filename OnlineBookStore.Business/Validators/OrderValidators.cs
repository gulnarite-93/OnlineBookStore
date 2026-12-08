using FluentValidation;
using OnlineBookStore.Business.DTOs.Orders;

namespace OnlineBookStore.Business.Validators;

public class CreateOrderDtoValidator : AbstractValidator<CreateOrderDto>
{
    public CreateOrderDtoValidator()
    {
        RuleFor(x => x.ShippingAddress)
            .NotEmpty().WithMessage("Çatdırılma ünvanı boş ola bilməz.")
            .MaximumLength(300).WithMessage("Çatdırılma ünvanı 300 simvoldan uzun ola bilməz.");
    }
}
