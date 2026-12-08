using FluentAssertions;
using OnlineBookStore.Business.Common;
using OnlineBookStore.Business.Services;
using OnlineBookStore.Data.Repositories;
using OnlineBookStore.Domain.Enums;
using OnlineBookStore.Tests.Helpers;

namespace OnlineBookStore.Tests.Payments;

public class FakePaymentGatewayTests
{
    private readonly FakePaymentGateway _gateway = new();

    [Fact]
    public async Task ProcessPaymentAsync_WithValidTestCard4242_ReturnsSucceeded()
    {
        // Arrange
        var request = new PaymentGatewayRequest(25.00m, "4242424242424242", "Test User", 12, 2028, "123");

        // Act
        var response = await _gateway.ProcessPaymentAsync(request);

        // Assert
        response.Succeeded.Should().BeTrue();
        response.TransactionReference.Should().StartWith("TXN-");
        response.Message.Should().Be("Ödəniş uğurla tamamlandı.");
    }

    [Fact]
    public async Task ProcessPaymentAsync_WithDeclinedCard_ReturnsFailedWithDeclinedMessage()
    {
        // Arrange
        var request = new PaymentGatewayRequest(25.00m, "4000000000000002", "Test User", 12, 2028, "123");

        // Act
        var response = await _gateway.ProcessPaymentAsync(request);

        // Assert
        response.Succeeded.Should().BeFalse();
        response.Message.Should().Be("Kart rədd edildi.");
        response.TransactionReference.Should().StartWith("TXN-");
    }

    [Fact]
    public async Task ProcessPaymentAsync_WithInsufficientFundsCard_ReturnsFailedWithInsufficientFundsMessage()
    {
        // Arrange
        var request = new PaymentGatewayRequest(25.00m, "4000000000009995", "Test User", 12, 2028, "123");

        // Act
        var response = await _gateway.ProcessPaymentAsync(request);

        // Assert
        response.Succeeded.Should().BeFalse();
        response.Message.Should().Be("Kartda kifayət qədər vəsait yoxdur.");
    }

    [Fact]
    public async Task ProcessPaymentAsync_WithOtherLuhnValidCard_ReturnsSucceeded()
    {
        // Arrange
        var request = new PaymentGatewayRequest(25.00m, "5500000000000004", "Test User", 12, 2028, "456");

        // Act
        var response = await _gateway.ProcessPaymentAsync(request);

        // Assert
        response.Succeeded.Should().BeTrue();
        response.TransactionReference.Should().StartWith("TXN-");
    }

    [Fact]
    public async Task PayOrderAsync_WithInvalidLuhnCardNumber_ReturnsValidationErrorWithoutSavingPayment()
    {
        // Arrange
        using var db = new TestDatabase();
        var user = await TestDataBuilder.SeedUserAsync(db.Context);
        var book = db.Context.Books.First();
        var order = await TestDataBuilder.SeedOrderAsync(db.Context, user.Id, OrderStatus.Pending, (book, 1));
        var service = CreatePaymentService(db);
        var dto = TestDataBuilder.CreatePayDto(cardNumber: "4242424242424243");

        // Act
        var result = await service.PayOrderAsync(user.Id, order.Id, dto);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.BadRequest);
        result.ErrorMessage.Should().Be("Kart nömrəsi yanlışdır.");
        db.Context.Payments.Should().BeEmpty();
    }

    [Fact]
    public async Task PayOrderAsync_WithExpiredCard_ReturnsValidationError()
    {
        // Arrange
        using var db = new TestDatabase();
        var user = await TestDataBuilder.SeedUserAsync(db.Context);
        var book = db.Context.Books.First();
        var order = await TestDataBuilder.SeedOrderAsync(db.Context, user.Id, OrderStatus.Pending, (book, 1));
        var service = CreatePaymentService(db);
        var dto = TestDataBuilder.CreatePayDto(expiryMonth: 1, expiryYear: 2020);

        // Act
        var result = await service.PayOrderAsync(user.Id, order.Id, dto);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.BadRequest);
        result.ErrorMessage.Should().Be("Kartın son istifadə tarixi keçib.");
    }

    [Fact]
    public async Task PayOrderAsync_WithInvalidCvvFormat_ReturnsValidationError()
    {
        // Arrange
        using var db = new TestDatabase();
        var user = await TestDataBuilder.SeedUserAsync(db.Context);
        var book = db.Context.Books.First();
        var order = await TestDataBuilder.SeedOrderAsync(db.Context, user.Id, OrderStatus.Pending, (book, 1));
        var service = CreatePaymentService(db);
        var dto = TestDataBuilder.CreatePayDto(cvv: "12a");

        // Act
        var result = await service.PayOrderAsync(user.Id, order.Id, dto);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.BadRequest);
        result.ErrorMessage.Should().Be("CVV kodu düzgün formatda deyil.");
    }

    private static PaymentService CreatePaymentService(TestDatabase db)
    {
        return new PaymentService(
            new OrderRepository(db.Context),
            new PaymentRepository(db.Context),
            new FakePaymentGateway());
    }
}
