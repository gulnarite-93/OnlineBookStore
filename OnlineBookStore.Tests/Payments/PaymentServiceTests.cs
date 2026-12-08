using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using OnlineBookStore.Business.Common;
using OnlineBookStore.Business.Services;
using OnlineBookStore.Data.Repositories;
using OnlineBookStore.Domain.Enums;
using OnlineBookStore.Tests.Helpers;

namespace OnlineBookStore.Tests.Payments;

public class PaymentServiceTests
{
    [Fact]
    public async Task PayOrderAsync_WhenSuccessful_UpdatesOrderToPaidAndPersistsSucceededPayment()
    {
        // Arrange
        using var db = new TestDatabase();
        var user = await TestDataBuilder.SeedUserAsync(db.Context);
        var book = db.Context.Books.First();
        var order = await TestDataBuilder.SeedOrderAsync(db.Context, user.Id, OrderStatus.Pending, (book, 2));
        var service = CreatePaymentService(db);
        var dto = TestDataBuilder.CreatePayDto(cardNumber: "4242424242424242");

        // Act
        var result = await service.PayOrderAsync(user.Id, order.Id, dto);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data!.Status.Should().Be(PaymentStatus.Succeeded);
        result.Data.CardLast4.Should().Be("4242");
        result.Data.Amount.Should().Be(order.TotalAmount);

        using var verifyContext = db.CreateSeparateContext();
        var savedOrder = await verifyContext.Orders.FindAsync(order.Id);
        savedOrder!.Status.Should().Be(OrderStatus.Paid);

        var savedPayment = await verifyContext.Payments.SingleAsync(p => p.OrderId == order.Id);
        savedPayment.Status.Should().Be(PaymentStatus.Succeeded);
        savedPayment.FailureReason.Should().BeNull();
    }

    [Fact]
    public async Task PayOrderAsync_WhenGatewayDeclines_SavesFailedPaymentAndKeepsOrderPending()
    {
        // Arrange
        using var db = new TestDatabase();
        var user = await TestDataBuilder.SeedUserAsync(db.Context);
        var book = db.Context.Books.First();
        var order = await TestDataBuilder.SeedOrderAsync(db.Context, user.Id, OrderStatus.Pending, (book, 1));
        var service = CreatePaymentService(db);
        var dto = TestDataBuilder.CreatePayDto(cardNumber: "4000000000000002");

        // Act
        var result = await service.PayOrderAsync(user.Id, order.Id, dto);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.BadRequest);
        result.ErrorMessage.Should().Be("Kart rədd edildi.");
        result.Data!.Status.Should().Be(PaymentStatus.Failed);

        using var verifyContext = db.CreateSeparateContext();
        var savedOrder = await verifyContext.Orders.FindAsync(order.Id);
        savedOrder!.Status.Should().Be(OrderStatus.Pending);

        var savedPayment = await verifyContext.Payments.SingleAsync(p => p.OrderId == order.Id);
        savedPayment.Status.Should().Be(PaymentStatus.Failed);
        savedPayment.FailureReason.Should().Be("Kart rədd edildi.");
    }

    [Fact]
    public async Task PayOrderAsync_AfterFailedAttempt_CanRetryWithValidCardAndSucceed()
    {
        // Arrange
        using var db = new TestDatabase();
        var user = await TestDataBuilder.SeedUserAsync(db.Context);
        var book = db.Context.Books.First();
        var order = await TestDataBuilder.SeedOrderAsync(db.Context, user.Id, OrderStatus.Pending, (book, 1));
        var service = CreatePaymentService(db);

        await service.PayOrderAsync(user.Id, order.Id, TestDataBuilder.CreatePayDto("4000000000009995"));

        // Act
        var retryResult = await service.PayOrderAsync(user.Id, order.Id, TestDataBuilder.CreatePayDto("4242424242424242"));

        // Assert
        retryResult.IsSuccess.Should().BeTrue();
        retryResult.Data!.Status.Should().Be(PaymentStatus.Succeeded);

        using var verifyContext = db.CreateSeparateContext();
        var payments = await verifyContext.Payments.Where(p => p.OrderId == order.Id).ToListAsync();
        payments.Should().HaveCount(2);
        payments.Should().Contain(p => p.Status == PaymentStatus.Failed);
        payments.Should().Contain(p => p.Status == PaymentStatus.Succeeded);
    }

    [Fact]
    public async Task PayOrderAsync_WhenOrderIsAlreadyPaid_ReturnsBadRequest()
    {
        // Arrange
        using var db = new TestDatabase();
        var user = await TestDataBuilder.SeedUserAsync(db.Context);
        var book = db.Context.Books.First();
        var order = await TestDataBuilder.SeedOrderAsync(db.Context, user.Id, OrderStatus.Paid, (book, 1));
        var service = CreatePaymentService(db);

        // Act
        var result = await service.PayOrderAsync(user.Id, order.Id, TestDataBuilder.CreatePayDto());

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.BadRequest);
        result.ErrorMessage.Should().Be("Bu sifariş artıq ödənilib.");
    }

    [Fact]
    public async Task PayOrderAsync_WhenOrderIsCancelled_ReturnsBadRequest()
    {
        // Arrange
        using var db = new TestDatabase();
        var user = await TestDataBuilder.SeedUserAsync(db.Context);
        var book = db.Context.Books.First();
        var order = await TestDataBuilder.SeedOrderAsync(db.Context, user.Id, OrderStatus.Cancelled, (book, 1));
        var service = CreatePaymentService(db);

        // Act
        var result = await service.PayOrderAsync(user.Id, order.Id, TestDataBuilder.CreatePayDto());

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.BadRequest);
        result.ErrorMessage.Should().Be("Yalnız gözləmədə olan sifariş ödənilə bilər.");
    }

    [Fact]
    public async Task PayOrderAsync_WhenOrderBelongsToAnotherUser_ReturnsForbidden()
    {
        // Arrange
        using var db = new TestDatabase();
        var owner = await TestDataBuilder.SeedUserAsync(db.Context, "owner-1", "owner@test.az");
        var otherUser = await TestDataBuilder.SeedUserAsync(db.Context, "other-1", "other@test.az");
        var book = db.Context.Books.First();
        var order = await TestDataBuilder.SeedOrderAsync(db.Context, owner.Id, OrderStatus.Pending, (book, 1));
        var service = CreatePaymentService(db);

        // Act
        var result = await service.PayOrderAsync(otherUser.Id, order.Id, TestDataBuilder.CreatePayDto());

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Forbidden);
    }

    [Fact]
    public async Task PayOrderAsync_PersistsOnlyCardLast4AndExcludesFullCardAndCvv()
    {
        // Arrange
        using var db = new TestDatabase();
        var user = await TestDataBuilder.SeedUserAsync(db.Context);
        var book = db.Context.Books.First();
        var order = await TestDataBuilder.SeedOrderAsync(db.Context, user.Id, OrderStatus.Pending, (book, 1));
        var service = CreatePaymentService(db);
        const string fullCardNumber = "4242424242424242";
        const string cvv = "987";

        // Act
        await service.PayOrderAsync(
            user.Id,
            order.Id,
            TestDataBuilder.CreatePayDto(cardNumber: fullCardNumber, cvv: cvv));

        // Assert
        var paymentColumns = db.Context.Model
            .FindEntityType(typeof(OnlineBookStore.Domain.Entities.Payment))!
            .GetProperties()
            .Select(p => p.Name)
            .ToList();

        paymentColumns.Should().Contain("CardLast4");
        paymentColumns.Should().NotContain("CardNumber");
        paymentColumns.Should().NotContain("Cvv");

        using var verifyContext = db.CreateSeparateContext();
        var payment = await verifyContext.Payments.SingleAsync(p => p.OrderId == order.Id);
        payment.CardLast4.Should().Be("4242");
        payment.TransactionReference.Should().NotContain(fullCardNumber).And.NotContain(cvv);
    }

    private static PaymentService CreatePaymentService(TestDatabase db)
    {
        return new PaymentService(
            new OrderRepository(db.Context),
            new PaymentRepository(db.Context),
            new FakePaymentGateway());
    }
}
