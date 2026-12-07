namespace OnlineBookStore.Business.Services;

public record PaymentGatewayRequest(
    decimal Amount,
    string CardNumber,
    string CardHolderName,
    int ExpiryMonth,
    int ExpiryYear,
    string Cvv);

public record PaymentGatewayResponse(
    bool Succeeded,
    string TransactionReference,
    string Message);

public interface IPaymentGateway
{
    Task<PaymentGatewayResponse> ProcessPaymentAsync(PaymentGatewayRequest request);
}
