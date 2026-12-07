using Microsoft.EntityFrameworkCore;
using OnlineBookStore.Business.Common;
using OnlineBookStore.Business.DTOs.Orders;
using OnlineBookStore.Business.Mappings;
using OnlineBookStore.Data.Repositories;
using OnlineBookStore.Domain.Entities;
using OnlineBookStore.Domain.Enums;

namespace OnlineBookStore.Business.Services;

public class OrderService : IOrderService
{
    private readonly IOrderRepository _orderRepository;
    private readonly ICartRepository _cartRepository;

    public OrderService(IOrderRepository orderRepository, ICartRepository cartRepository)
    {
        _orderRepository = orderRepository;
        _cartRepository = cartRepository;
    }

    public async Task<ServiceResult<OrderDto>> CheckoutAsync(string userId, CreateOrderDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.ShippingAddress))
        {
            return ServiceResult<OrderDto>.BadRequest("Çatdırılma ünvanı boş ola bilməz.");
        }

        if (dto.ShippingAddress.Trim().Length > 500)
        {
            return ServiceResult<OrderDto>.BadRequest("Çatdırılma ünvanı 500 simvoldan uzun ola bilməz.");
        }

        await using var transaction = await _orderRepository.BeginTransactionAsync();

        try
        {
            var cart = await _cartRepository.GetByUserIdAsync(userId);
            if (cart is null || cart.Items.Count == 0)
            {
                await transaction.RollbackAsync();
                return ServiceResult<OrderDto>.BadRequest("Səbət boşdur.");
            }

            var orderItems = new List<OrderItem>();
            foreach (var cartItem in cart.Items)
            {
                var book = cartItem.Book;
                if (book.StockQuantity < cartItem.Quantity)
                {
                    await transaction.RollbackAsync();
                    return ServiceResult<OrderDto>.BadRequest($"'{book.Title}' üçün kifayət qədər stok yoxdur.");
                }

                book.StockQuantity -= cartItem.Quantity;

                orderItems.Add(new OrderItem
                {
                    BookId = book.Id,
                    BookTitle = book.Title,
                    UnitPrice = book.Price,
                    Quantity = cartItem.Quantity
                });
            }

            var now = DateTime.UtcNow;
            var order = new Order
            {
                UserId = userId,
                OrderDate = now,
                Status = OrderStatus.Pending,
                TotalAmount = orderItems.Sum(i => i.UnitPrice * i.Quantity),
                ShippingAddress = dto.ShippingAddress.Trim(),
                Items = orderItems
            };

            await _orderRepository.AddOrderAsync(order);
            _cartRepository.RemoveItems(cart.Items);
            cart.UpdatedAt = now;

            await _orderRepository.SaveChangesAsync();
            await transaction.CommitAsync();

            var createdOrder = await _orderRepository.GetByIdAsync(order.Id);
            return ServiceResult<OrderDto>.Success((createdOrder ?? order).ToDto());
        }
        catch (DbUpdateConcurrencyException)
        {
            await transaction.RollbackAsync();
            return ServiceResult<OrderDto>.BadRequest("Sifariş zamanı kitab stoku dəyişdi. Zəhmət olmasa yenidən cəhd edin.");
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<ServiceResult<List<OrderDto>>> GetMyOrdersAsync(string userId)
    {
        var orders = await _orderRepository.GetByUserIdAsync(userId);
        return ServiceResult<List<OrderDto>>.Success(orders.Select(o => o.ToDto()).ToList());
    }

    public async Task<ServiceResult<OrderDto>> GetMyOrderByIdAsync(string userId, int orderId)
    {
        var order = await _orderRepository.GetByIdAsync(orderId);
        if (order is null)
        {
            return ServiceResult<OrderDto>.NotFound("Sifariş tapılmadı.");
        }

        if (order.UserId != userId)
        {
            return ServiceResult<OrderDto>.Forbidden("Bu sifarişə baxmaq icazəniz yoxdur.");
        }

        return ServiceResult<OrderDto>.Success(order.ToDto());
    }

    public async Task<ServiceResult<OrderDto>> CancelOrderAsync(string userId, int orderId)
    {
        await using var transaction = await _orderRepository.BeginTransactionAsync();

        try
        {
            var order = await _orderRepository.GetByIdAsync(orderId);
            if (order is null)
            {
                await transaction.RollbackAsync();
                return ServiceResult<OrderDto>.NotFound("Sifariş tapılmadı.");
            }

            if (order.UserId != userId)
            {
                await transaction.RollbackAsync();
                return ServiceResult<OrderDto>.Forbidden("Bu sifarişi ləğv etmək icazəniz yoxdur.");
            }

            if (order.Status != OrderStatus.Pending)
            {
                await transaction.RollbackAsync();
                return ServiceResult<OrderDto>.BadRequest("Bu sifarişi ləğv etmək olmaz.");
            }

            RestoreBookStock(order);
            order.Status = OrderStatus.Cancelled;

            await _orderRepository.SaveChangesAsync();
            await transaction.CommitAsync();

            return ServiceResult<OrderDto>.Success(order.ToDto());
        }
        catch (DbUpdateConcurrencyException)
        {
            await transaction.RollbackAsync();
            return ServiceResult<OrderDto>.BadRequest("Stok yenilənərkən rəqabət xətası baş verdi. Zəhmət olmasa yenidən cəhd edin.");
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<ServiceResult<List<OrderDto>>> GetAllOrdersAsync()
    {
        var orders = await _orderRepository.GetAllAsync();
        return ServiceResult<List<OrderDto>>.Success(orders.Select(o => o.ToDto()).ToList());
    }

    public async Task<ServiceResult<OrderDto>> UpdateOrderStatusAsync(int orderId, UpdateOrderStatusDto dto)
    {
        if (!Enum.IsDefined(typeof(OrderStatus), dto.Status))
        {
            return ServiceResult<OrderDto>.BadRequest("Yanlış sifariş statusu.");
        }

        await using var transaction = await _orderRepository.BeginTransactionAsync();

        try
        {
            var order = await _orderRepository.GetByIdAsync(orderId);
            if (order is null)
            {
                await transaction.RollbackAsync();
                return ServiceResult<OrderDto>.NotFound("Sifariş tapılmadı.");
            }

            if (!IsValidStatusTransition(order.Status, dto.Status))
            {
                await transaction.RollbackAsync();
                return ServiceResult<OrderDto>.BadRequest("Sifariş statusunun bu keçidinə icazə verilmir.");
            }

            if (dto.Status == OrderStatus.Cancelled)
            {
                RestoreBookStock(order);
            }

            order.Status = dto.Status;

            await _orderRepository.SaveChangesAsync();
            await transaction.CommitAsync();

            return ServiceResult<OrderDto>.Success(order.ToDto());
        }
        catch (DbUpdateConcurrencyException)
        {
            await transaction.RollbackAsync();
            return ServiceResult<OrderDto>.BadRequest("Stok yenilənərkən rəqabət xətası baş verdi. Zəhmət olmasa yenidən cəhd edin.");
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    private static void RestoreBookStock(Order order)
    {
        foreach (var item in order.Items)
        {
            item.Book.StockQuantity += item.Quantity;
        }
    }

    private static bool IsValidStatusTransition(OrderStatus currentStatus, OrderStatus targetStatus)
    {
        return (currentStatus, targetStatus) switch
        {
            (OrderStatus.Pending, OrderStatus.Paid) => true,
            (OrderStatus.Pending, OrderStatus.Cancelled) => true,
            (OrderStatus.Paid, OrderStatus.Shipped) => true,
            (OrderStatus.Paid, OrderStatus.Cancelled) => true,
            (OrderStatus.Shipped, OrderStatus.Delivered) => true,
            _ => false
        };
    }
}
