using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using OnlineBookStore.Business.Common;
using OnlineBookStore.Business.DTOs.Cart;
using OnlineBookStore.Business.DTOs.Orders;
using OnlineBookStore.Business.Services;
using OnlineBookStore.Data.Repositories;
using OnlineBookStore.Domain.Enums;
using OnlineBookStore.Tests.Helpers;

namespace OnlineBookStore.Tests.Services;

public class OrderServiceTests
{
    [Fact]
    public async Task CheckoutAsync_WithValidCart_CreatesOrderReducesStockClearsCartAndCopiesBookSnapshot()
    {
        // Arrange
        using var db = new TestDatabase();
        var user = await TestDataBuilder.SeedUserAsync(db.Context);
        var author = await TestDataBuilder.SeedAuthorAsync(db.Context);
        var category = await TestDataBuilder.SeedCategoryAsync(db.Context);
        var book = await TestDataBuilder.SeedBookAsync(db.Context, author.Id, category.Id, title: "Original Title", price: 30.00m, stockQuantity: 5);

        var cartService = new CartService(new CartRepository(db.Context), new BookRepository(db.Context));
        await cartService.AddItemAsync(user.Id, new AddCartItemDto { BookId = book.Id, Quantity = 2 });

        var orderService = CreateOrderService(db);

        // Act
        var result = await orderService.CheckoutAsync(user.Id, new CreateOrderDto { ShippingAddress = "Bakı, Yasamal" });

        // Later mutate book title and price to prove OrderItem snapshot stays unchanged
        book.Title = "Changed Title";
        book.Price = 99.00m;
        await db.Context.SaveChangesAsync();

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data!.Status.Should().Be(OrderStatus.Pending);
        result.Data.TotalAmount.Should().Be(60.00m);
        result.Data.Items.Should().ContainSingle();
        result.Data.Items[0].BookTitle.Should().Be("Original Title");
        result.Data.Items[0].UnitPrice.Should().Be(30.00m);

        using var verifyContext = db.CreateSeparateContext();
        var savedBook = await verifyContext.Books.FindAsync(book.Id);
        savedBook!.StockQuantity.Should().Be(3);

        var savedCart = await verifyContext.Carts.Include(c => c.Items).SingleAsync(c => c.UserId == user.Id);
        savedCart.Items.Should().BeEmpty();

        var savedOrderItem = await verifyContext.OrderItems.SingleAsync(oi => oi.OrderId == result.Data.Id);
        savedOrderItem.BookTitle.Should().Be("Original Title");
        savedOrderItem.UnitPrice.Should().Be(30.00m);
    }

    [Fact]
    public async Task CheckoutAsync_WhenCartIsEmpty_ReturnsBadRequest()
    {
        // Arrange
        using var db = new TestDatabase();
        var user = await TestDataBuilder.SeedUserAsync(db.Context);
        var orderService = CreateOrderService(db);

        // Act
        var result = await orderService.CheckoutAsync(user.Id, new CreateOrderDto { ShippingAddress = "Bakı" });

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.BadRequest);
        result.ErrorMessage.Should().Be("Səbət boşdur.");
    }

    [Fact]
    public async Task CheckoutAsync_WhenStockIsInsufficient_RejectsEntireOrderAndKeepsStockUnchanged()
    {
        // Arrange
        using var db = new TestDatabase();
        var user = await TestDataBuilder.SeedUserAsync(db.Context);
        var author = await TestDataBuilder.SeedAuthorAsync(db.Context);
        var category = await TestDataBuilder.SeedCategoryAsync(db.Context);
        var book1 = await TestDataBuilder.SeedBookAsync(db.Context, author.Id, category.Id, title: "Book 1", stockQuantity: 5);
        var book2 = await TestDataBuilder.SeedBookAsync(db.Context, author.Id, category.Id, title: "Book 2", stockQuantity: 2);

        var cartService = new CartService(new CartRepository(db.Context), new BookRepository(db.Context));
        await cartService.AddItemAsync(user.Id, new AddCartItemDto { BookId = book1.Id, Quantity = 2 });
        await cartService.AddItemAsync(user.Id, new AddCartItemDto { BookId = book2.Id, Quantity = 2 });

        // Reduce book2 stock in a separate context after adding to cart
        using (var otherContext = db.CreateSeparateContext())
        {
            var b2 = await otherContext.Books.FindAsync(book2.Id);
            b2!.StockQuantity = 1;
            await otherContext.SaveChangesAsync();
        }

        // Use fresh context so CartService/OrderService sees current DB stock
        using var freshContext = db.CreateSeparateContext();
        var orderService = new OrderService(new OrderRepository(freshContext), new CartRepository(freshContext));

        // Act
        var result = await orderService.CheckoutAsync(user.Id, new CreateOrderDto { ShippingAddress = "Bakı" });

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.BadRequest);
        result.ErrorMessage.Should().Contain("Book 2");

        using var verifyContext = db.CreateSeparateContext();
        (await verifyContext.Orders.CountAsync()).Should().Be(0);
        (await verifyContext.Books.FindAsync(book1.Id))!.StockQuantity.Should().Be(5);
        (await verifyContext.Books.FindAsync(book2.Id))!.StockQuantity.Should().Be(1);
    }

    [Fact]
    public async Task CancelOrderAsync_WhenOrderIsPending_CancelsOrderAndRestoresStock()
    {
        // Arrange
        using var db = new TestDatabase();
        var user = await TestDataBuilder.SeedUserAsync(db.Context);
        var author = await TestDataBuilder.SeedAuthorAsync(db.Context);
        var category = await TestDataBuilder.SeedCategoryAsync(db.Context);
        var book = await TestDataBuilder.SeedBookAsync(db.Context, author.Id, category.Id, stockQuantity: 4);
        var order = await TestDataBuilder.SeedOrderAsync(db.Context, user.Id, OrderStatus.Pending, (book, 3));
        var orderService = CreateOrderService(db);

        // Act
        var result = await orderService.CancelOrderAsync(user.Id, order.Id);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data!.Status.Should().Be(OrderStatus.Cancelled);

        using var verifyContext = db.CreateSeparateContext();
        (await verifyContext.Books.FindAsync(book.Id))!.StockQuantity.Should().Be(7);
    }

    [Fact]
    public async Task CancelOrderAsync_WhenOrderIsPaid_ReturnsBadRequestForCustomer()
    {
        // Arrange
        using var db = new TestDatabase();
        var user = await TestDataBuilder.SeedUserAsync(db.Context);
        var book = db.Context.Books.First();
        var order = await TestDataBuilder.SeedOrderAsync(db.Context, user.Id, OrderStatus.Paid, (book, 1));
        var orderService = CreateOrderService(db);

        // Act
        var result = await orderService.CancelOrderAsync(user.Id, order.Id);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.BadRequest);
    }

    [Theory]
    [InlineData(OrderStatus.Pending)]
    [InlineData(OrderStatus.Paid)]
    public async Task UpdateOrderStatusAsync_WhenAdminCancelsPendingOrPaidOrder_CancelsAndRestoresStock(OrderStatus initialStatus)
    {
        // Arrange
        using var db = new TestDatabase();
        var user = await TestDataBuilder.SeedUserAsync(db.Context);
        var author = await TestDataBuilder.SeedAuthorAsync(db.Context);
        var category = await TestDataBuilder.SeedCategoryAsync(db.Context);
        var book = await TestDataBuilder.SeedBookAsync(db.Context, author.Id, category.Id, stockQuantity: 5);
        var order = await TestDataBuilder.SeedOrderAsync(db.Context, user.Id, initialStatus, (book, 2));
        var orderService = CreateOrderService(db);

        // Act
        var result = await orderService.UpdateOrderStatusAsync(order.Id, new UpdateOrderStatusDto { Status = OrderStatus.Cancelled });

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data!.Status.Should().Be(OrderStatus.Cancelled);

        using var verifyContext = db.CreateSeparateContext();
        (await verifyContext.Books.FindAsync(book.Id))!.StockQuantity.Should().Be(7);
    }

    [Fact]
    public async Task UpdateOrderStatusAsync_WithAllowedForwardTransitions_Succeeds()
    {
        // Arrange
        using var db = new TestDatabase();
        var user = await TestDataBuilder.SeedUserAsync(db.Context);
        var book = db.Context.Books.First();
        var order = await TestDataBuilder.SeedOrderAsync(db.Context, user.Id, OrderStatus.Pending, (book, 1));
        var orderService = CreateOrderService(db);

        // Act & Assert
        (await orderService.UpdateOrderStatusAsync(order.Id, new UpdateOrderStatusDto { Status = OrderStatus.Paid }))
            .Data!.Status.Should().Be(OrderStatus.Paid);

        (await orderService.UpdateOrderStatusAsync(order.Id, new UpdateOrderStatusDto { Status = OrderStatus.Shipped }))
            .Data!.Status.Should().Be(OrderStatus.Shipped);

        (await orderService.UpdateOrderStatusAsync(order.Id, new UpdateOrderStatusDto { Status = OrderStatus.Delivered }))
            .Data!.Status.Should().Be(OrderStatus.Delivered);
    }

    [Theory]
    [InlineData(OrderStatus.Pending, OrderStatus.Shipped)]
    [InlineData(OrderStatus.Pending, OrderStatus.Delivered)]
    [InlineData(OrderStatus.Paid, OrderStatus.Delivered)]
    [InlineData(OrderStatus.Shipped, OrderStatus.Cancelled)]
    [InlineData(OrderStatus.Delivered, OrderStatus.Cancelled)]
    [InlineData(OrderStatus.Cancelled, OrderStatus.Paid)]
    public async Task UpdateOrderStatusAsync_WithInvalidTransition_ReturnsBadRequest(OrderStatus from, OrderStatus to)
    {
        // Arrange
        using var db = new TestDatabase();
        var user = await TestDataBuilder.SeedUserAsync(db.Context);
        var book = db.Context.Books.First();
        var order = await TestDataBuilder.SeedOrderAsync(db.Context, user.Id, from, (book, 1));
        var orderService = CreateOrderService(db);

        // Act
        var result = await orderService.UpdateOrderStatusAsync(order.Id, new UpdateOrderStatusDto { Status = to });

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.BadRequest);
    }

    [Fact]
    public async Task GetMyOrderByIdAsync_WhenOrderBelongsToAnotherUser_ReturnsForbidden()
    {
        // Arrange
        using var db = new TestDatabase();
        var owner = await TestDataBuilder.SeedUserAsync(db.Context, "owner-1", "owner@test.az");
        var other = await TestDataBuilder.SeedUserAsync(db.Context, "other-1", "other@test.az");
        var book = db.Context.Books.First();
        var order = await TestDataBuilder.SeedOrderAsync(db.Context, owner.Id, OrderStatus.Pending, (book, 1));
        var orderService = CreateOrderService(db);

        // Act
        var result = await orderService.GetMyOrderByIdAsync(other.Id, order.Id);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Forbidden);
    }

    private static OrderService CreateOrderService(TestDatabase db)
    {
        return new OrderService(new OrderRepository(db.Context), new CartRepository(db.Context));
    }
}
