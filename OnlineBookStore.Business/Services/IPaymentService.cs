using OnlineBookStore.Business.Common;
using OnlineBookStore.Business.DTOs.Payments;

namespace OnlineBookStore.Business.Services;

public interface IPaymentService
{
    Task<ServiceResult<PaymentResultDto>> PayOrderAsync(string userId, int orderId, PayOrderDto dto);
    Task<ServiceResult<List<PaymentResultDto>>> GetOrderPaymentsAsync(string userId, bool isAdmin, int orderId);
}
