using FluentAssertions;
using OnlineBookStore.Business.DTOs.Auth;
using OnlineBookStore.Business.DTOs.Books;
using OnlineBookStore.Business.DTOs.Cart;
using OnlineBookStore.Business.DTOs.Orders;
using OnlineBookStore.Business.Validators;
using OnlineBookStore.Tests.Helpers;

namespace OnlineBookStore.Tests.Validators;

public class ValidatorTests
{
    [Fact]
    public void CreateBookDtoValidator_WithValidDto_PassesValidation()
    {
        // Arrange
        var validator = new CreateBookDtoValidator();
        var dto = TestDataBuilder.CreateValidBookDto();

        // Act
        var result = validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void CreateBookDtoValidator_WithInvalidIsbnAndNonPositivePrice_FailsValidation()
    {
        // Arrange
        var validator = new CreateBookDtoValidator();
        var dto = new CreateBookDto
        {
            Title = "",
            Isbn = "12345",
            Price = 0m,
            StockQuantity = -1,
            PublishedYear = 500,
            AuthorId = 0,
            CategoryId = 0
        };

        // Act
        var result = validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(CreateBookDto.Title));
        result.Errors.Should().Contain(e => e.PropertyName == nameof(CreateBookDto.Isbn));
        result.Errors.Should().Contain(e => e.PropertyName == nameof(CreateBookDto.Price));
        result.Errors.Should().Contain(e => e.PropertyName == nameof(CreateBookDto.StockQuantity));
        result.Errors.Should().Contain(e => e.PropertyName == nameof(CreateBookDto.PublishedYear));
    }

    [Fact]
    public void RegisterDtoValidator_WithValidDto_PassesValidation()
    {
        // Arrange
        var validator = new RegisterDtoValidator();
        var dto = new RegisterDto
        {
            FullName = "Aydın Məmmədov",
            Email = "aydin@bookstore.az",
            Password = "Password1"
        };

        // Act
        var result = validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void RegisterDtoValidator_WithInvalidEmailAndWeakPassword_FailsValidation()
    {
        // Arrange
        var validator = new RegisterDtoValidator();
        var dto = new RegisterDto
        {
            FullName = "",
            Email = "not-an-email",
            Password = "short"
        };

        // Act
        var result = validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(RegisterDto.FullName));
        result.Errors.Should().Contain(e => e.PropertyName == nameof(RegisterDto.Email));
        result.Errors.Should().Contain(e => e.PropertyName == nameof(RegisterDto.Password));
    }

    [Fact]
    public void CreateOrderDtoValidator_WithValidShippingAddress_PassesValidation()
    {
        // Arrange
        var validator = new CreateOrderDtoValidator();
        var dto = new CreateOrderDto { ShippingAddress = "Bakı şəhəri, Nəsimi rayonu" };

        // Act
        var result = validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void CreateOrderDtoValidator_WithEmptyOrTooLongShippingAddress_FailsValidation()
    {
        // Arrange
        var validator = new CreateOrderDtoValidator();

        // Act
        var emptyResult = validator.Validate(new CreateOrderDto { ShippingAddress = "" });
        var longResult = validator.Validate(new CreateOrderDto { ShippingAddress = new string('a', 301) });

        // Assert
        emptyResult.IsValid.Should().BeFalse();
        longResult.IsValid.Should().BeFalse();
    }

    [Fact]
    public void CartDtoValidators_WithValidAndInvalidQuantities_BehaveCorrectly()
    {
        // Arrange
        var addValidator = new AddCartItemDtoValidator();
        var updateValidator = new UpdateCartItemDtoValidator();

        // Act & Assert
        addValidator.Validate(new AddCartItemDto { BookId = 1, Quantity = 1 }).IsValid.Should().BeTrue();
        addValidator.Validate(new AddCartItemDto { BookId = 0, Quantity = 0 }).IsValid.Should().BeFalse();
        updateValidator.Validate(new UpdateCartItemDto { Quantity = 2 }).IsValid.Should().BeTrue();
        updateValidator.Validate(new UpdateCartItemDto { Quantity = 0 }).IsValid.Should().BeFalse();
    }

    [Fact]
    public void PayOrderDtoValidator_WithValidAndInvalidInputs_BehavesCorrectly()
    {
        // Arrange
        var validator = new PayOrderDtoValidator();

        // Act & Assert
        validator.Validate(TestDataBuilder.CreatePayDto()).IsValid.Should().BeTrue();
        validator.Validate(TestDataBuilder.CreatePayDto(cardNumber: "123", cvv: "1")).IsValid.Should().BeFalse();
    }
}
