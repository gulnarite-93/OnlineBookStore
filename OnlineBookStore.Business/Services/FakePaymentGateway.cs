namespace OnlineBookStore.Business.Services;

public class FakePaymentGateway : IPaymentGateway
{
    private const string DeclinedCardNumber = "4000000000000002";
    private const string InsufficientFundsCardNumber = "4000000000009995";

    public Task<PaymentGatewayResponse> ProcessPaymentAsync(PaymentGatewayRequest request)
    {
        var transactionReference = $"TXN-{Guid.NewGuid():N}"[..16].ToUpperInvariant();

        if (request.CardNumber == DeclinedCardNumber)
        {
            return Task.FromResult(new PaymentGatewayResponse(
                false,
                transactionReference,
                "Kart rədd edildi."));
        }

        if (request.CardNumber == InsufficientFundsCardNumber)
        {
            return Task.FromResult(new PaymentGatewayResponse(
                false,
                transactionReference,
                "Kartda kifayət qədər vəsait yoxdur."));
        }

        return Task.FromResult(new PaymentGatewayResponse(
            true,
            transactionReference,
            "Ödəniş uğurla tamamlandı."));
    }
}
