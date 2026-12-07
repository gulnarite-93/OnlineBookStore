using OnlineBookStore.Business.Common;
using OnlineBookStore.Business.DTOs.Orders;

namespace OnlineBookStore.Business.Services;

public interface IOrderService
{
    Task<ServiceResult<OrderDto>> CheckoutAsync(string userId, CreateOrderDto dto);
    Task<ServiceResult<List<OrderDto>>> GetMyOrdersAsync(string userId);
    Task<ServiceResult<OrderDto>> GetMyOrderByIdAsync(string userId, int orderId);
    Task<ServiceResult<OrderDto>> CancelOrderAsync(string userId, int orderId);
    Task<ServiceResult<List<OrderDto>>> GetAllOrdersAsync();
    Task<ServiceResult<OrderDto>> UpdateOrderStatusAsync(int orderId, UpdateOrderStatusDto dto);
}
