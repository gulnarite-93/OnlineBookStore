using OnlineBookStore.Business.DTOs.Cart;
using OnlineBookStore.Business.DTOs.Orders;
using OnlineBookStore.Business.DTOs.Payments;
using OnlineBookStore.Domain.Entities;

namespace OnlineBookStore.Business.Mappings;

public static class OrderMappings
{
    public static CartDto ToDto(this Cart cart)
    {
        var items = cart.Items.Select(i => i.ToDto()).ToList();

        return new CartDto
        {
            Id = cart.Id,
            Items = items,
            TotalAmount = items.Sum(i => i.Subtotal),
            UpdatedAt = cart.UpdatedAt
        };
    }

    public static CartItemDto ToDto(this CartItem item)
    {
        var unitPrice = item.Book?.Price ?? 0m;

        return new CartItemDto
        {
            BookId = item.BookId,
            BookTitle = item.Book?.Title ?? string.Empty,
            UnitPrice = unitPrice,
            Quantity = item.Quantity,
            Subtotal = unitPrice * item.Quantity,
            CoverImageUrl = item.Book?.CoverImageUrl
        };
    }

    public static OrderDto ToDto(this Order order) => new()
    {
        Id = order.Id,
        UserId = order.UserId,
        CustomerEmail = order.User?.Email ?? string.Empty,
        CustomerName = order.User?.FullName ?? string.Empty,
        OrderDate = order.OrderDate,
        Status = order.Status,
        TotalAmount = order.TotalAmount,
        ShippingAddress = order.ShippingAddress,
        Items = order.Items.Select(i => i.ToDto()).ToList()
    };

    public static OrderItemDto ToDto(this OrderItem item) => new()
    {
        BookId = item.BookId,
        BookTitle = item.BookTitle,
        UnitPrice = item.UnitPrice,
        Quantity = item.Quantity,
        Subtotal = item.UnitPrice * item.Quantity
    };

    public static PaymentResultDto ToResultDto(this Payment payment, string message) => new()
    {
        PaymentId = payment.Id,
        Status = payment.Status,
        TransactionReference = payment.TransactionReference,
        Message = message,
        CardLast4 = payment.CardLast4,
        Amount = payment.Amount,
        CreatedAt = payment.CreatedAt
    };
}
