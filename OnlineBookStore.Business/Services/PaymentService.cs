using OnlineBookStore.Business.Common;
using OnlineBookStore.Business.DTOs.Payments;
using OnlineBookStore.Business.Mappings;
using OnlineBookStore.Data.Repositories;
using OnlineBookStore.Domain.Entities;
using OnlineBookStore.Domain.Enums;

namespace OnlineBookStore.Business.Services;

public class PaymentService : IPaymentService
{
    private readonly IOrderRepository _orderRepository;
    private readonly IPaymentRepository _paymentRepository;
    private readonly IPaymentGateway _paymentGateway;

    public PaymentService(
        IOrderRepository orderRepository,
        IPaymentRepository paymentRepository,
        IPaymentGateway paymentGateway)
    {
        _orderRepository = orderRepository;
        _paymentRepository = paymentRepository;
        _paymentGateway = paymentGateway;
    }

    public async Task<ServiceResult<PaymentResultDto>> PayOrderAsync(string userId, int orderId, PayOrderDto dto)
    {
        var (validationError, sanitizedCardNumber) = ValidateCardInput(dto);
        if (validationError is not null)
        {
            return ServiceResult<PaymentResultDto>.BadRequest(validationError);
        }

        await using var transaction = await _orderRepository.BeginTransactionAsync();

        try
        {
            var order = await _orderRepository.GetByIdAsync(orderId);
            if (order is null)
            {
                await transaction.RollbackAsync();
                return ServiceResult<PaymentResultDto>.NotFound("Sifariş tapılmadı.");
            }

            if (order.UserId != userId)
            {
                await transaction.RollbackAsync();
                return ServiceResult<PaymentResultDto>.Forbidden("Bu sifarişi ödəmək icazəniz yoxdur.");
            }

            if (order.Status == OrderStatus.Paid)
            {
                await transaction.RollbackAsync();
                return ServiceResult<PaymentResultDto>.BadRequest("Bu sifariş artıq ödənilib.");
            }

            if (order.Status != OrderStatus.Pending)
            {
                await transaction.RollbackAsync();
                return ServiceResult<PaymentResultDto>.BadRequest("Yalnız gözləmədə olan sifariş ödənilə bilər.");
            }

            var gatewayResponse = await _paymentGateway.ProcessPaymentAsync(new PaymentGatewayRequest(
                order.TotalAmount,
                sanitizedCardNumber,
                dto.CardHolderName.Trim(),
                dto.ExpiryMonth,
                dto.ExpiryYear,
                dto.Cvv.Trim()));

            var payment = new Payment
            {
                OrderId = order.Id,
                Amount = order.TotalAmount,
                Status = gatewayResponse.Succeeded ? PaymentStatus.Succeeded : PaymentStatus.Failed,
                CardLast4 = sanitizedCardNumber[^4..],
                TransactionReference = gatewayResponse.TransactionReference,
                FailureReason = gatewayResponse.Succeeded ? null : gatewayResponse.Message,
                CreatedAt = DateTime.UtcNow
            };

            if (gatewayResponse.Succeeded)
            {
                order.Status = OrderStatus.Paid;
            }

            await _paymentRepository.AddAsync(payment);
            await _orderRepository.SaveChangesAsync();
            await transaction.CommitAsync();

            var resultDto = payment.ToResultDto(gatewayResponse.Message);

            return gatewayResponse.Succeeded
                ? ServiceResult<PaymentResultDto>.Success(resultDto)
                : ServiceResult<PaymentResultDto>.BadRequest(gatewayResponse.Message, resultDto);
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<ServiceResult<List<PaymentResultDto>>> GetOrderPaymentsAsync(string userId, bool isAdmin, int orderId)
    {
        var order = await _orderRepository.GetByIdAsync(orderId);
        if (order is null)
        {
            return ServiceResult<List<PaymentResultDto>>.NotFound("Sifariş tapılmadı.");
        }

        if (!isAdmin && order.UserId != userId)
        {
            return ServiceResult<List<PaymentResultDto>>.Forbidden("Bu sifarişin ödəniş tarixçəsinə baxmaq icazəniz yoxdur.");
        }

        var payments = await _paymentRepository.GetByOrderIdAsync(orderId);
        var results = payments
            .Select(p => p.ToResultDto(
                p.Status == PaymentStatus.Succeeded
                    ? "Ödəniş uğurla tamamlandı."
                    : p.FailureReason ?? "Ödəniş uğursuz oldu."))
            .ToList();

        return ServiceResult<List<PaymentResultDto>>.Success(results);
    }

    private static (string? ErrorMessage, string SanitizedCardNumber) ValidateCardInput(PayOrderDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.CardHolderName))
        {
            return ("Kart sahibinin adı boş ola bilməz.", string.Empty);
        }

        var sanitizedCardNumber = (dto.CardNumber ?? string.Empty)
            .Replace(" ", string.Empty)
            .Replace("-", string.Empty)
            .Trim();

        if (sanitizedCardNumber.Length is < 13 or > 19 ||
            !sanitizedCardNumber.All(char.IsDigit) ||
            !PassesLuhnCheck(sanitizedCardNumber))
        {
            return ("Kart nömrəsi yanlışdır.", string.Empty);
        }

        if (dto.ExpiryMonth < 1 || dto.ExpiryMonth > 12 || dto.ExpiryYear < 2000 || dto.ExpiryYear > 2100)
        {
            return ("Kartın son istifadə tarixi yanlışdır.", string.Empty);
        }

        var now = DateTime.UtcNow;
        if (dto.ExpiryYear < now.Year || (dto.ExpiryYear == now.Year && dto.ExpiryMonth < now.Month))
        {
            return ("Kartın son istifadə tarixi keçib.", string.Empty);
        }

        var cvv = (dto.Cvv ?? string.Empty).Trim();
        if (cvv.Length is < 3 or > 4 || !cvv.All(char.IsDigit))
        {
            return ("CVV kodu düzgün formatda deyil.", string.Empty);
        }

        return (null, sanitizedCardNumber);
    }

    private static bool PassesLuhnCheck(string digits)
    {
        var sum = 0;
        var alternate = false;

        for (var i = digits.Length - 1; i >= 0; i--)
        {
            var digit = digits[i] - '0';
            if (alternate)
            {
                digit *= 2;
                if (digit > 9)
                {
                    digit -= 9;
                }
            }

            sum += digit;
            alternate = !alternate;
        }

        return sum % 10 == 0;
    }
}
