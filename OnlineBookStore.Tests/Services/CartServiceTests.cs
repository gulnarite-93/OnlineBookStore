using FluentAssertions;
using OnlineBookStore.Business.Common;
using OnlineBookStore.Business.DTOs.Cart;
using OnlineBookStore.Business.Services;
using OnlineBookStore.Data.Repositories;
using OnlineBookStore.Tests.Helpers;

namespace OnlineBookStore.Tests.Services;

public class CartServiceTests
{
    [Fact]
    public async Task AddItemAsync_WithValidBook_AddsItemToCart()
    {
        // Arrange
        using var db = new TestDatabase();
        var user = await TestDataBuilder.SeedUserAsync(db.Context);
        var book = db.Context.Books.First();
        var service = CreateCartService(db);

        // Act
        var result = await service.AddItemAsync(user.Id, new AddCartItemDto { BookId = book.Id, Quantity = 2 });

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data!.Items.Should().ContainSingle();
        result.Data.Items[0].BookId.Should().Be(book.Id);
        result.Data.Items[0].Quantity.Should().Be(2);
        result.Data.TotalAmount.Should().Be(book.Price * 2);
    }

    [Fact]
    public async Task AddItemAsync_WhenSameBookAddedAgain_IncrementsQuantity()
    {
        // Arrange
        using var db = new TestDatabase();
        var user = await TestDataBuilder.SeedUserAsync(db.Context);
        var book = db.Context.Books.First();
        var service = CreateCartService(db);

        await service.AddItemAsync(user.Id, new AddCartItemDto { BookId = book.Id, Quantity = 2 });

        // Act
        var result = await service.AddItemAsync(user.Id, new AddCartItemDto { BookId = book.Id, Quantity = 3 });

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data!.Items.Should().ContainSingle();
        result.Data.Items[0].Quantity.Should().Be(5);
    }

    [Fact]
    public async Task AddItemAsync_WhenQuantityExceedsStock_ReturnsBadRequest()
    {
        // Arrange
        using var db = new TestDatabase();
        var user = await TestDataBuilder.SeedUserAsync(db.Context);
        var author = await TestDataBuilder.SeedAuthorAsync(db.Context);
        var category = await TestDataBuilder.SeedCategoryAsync(db.Context);
        var book = await TestDataBuilder.SeedBookAsync(db.Context, author.Id, category.Id, stockQuantity: 3);
        var service = CreateCartService(db);

        // Act
        var result = await service.AddItemAsync(user.Id, new AddCartItemDto { BookId = book.Id, Quantity = 4 });

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.BadRequest);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-2)]
    public async Task AddItemAsync_WhenQuantityIsLessThanOne_ReturnsBadRequest(int quantity)
    {
        // Arrange
        using var db = new TestDatabase();
        var user = await TestDataBuilder.SeedUserAsync(db.Context);
        var book = db.Context.Books.First();
        var service = CreateCartService(db);

        // Act
        var result = await service.AddItemAsync(user.Id, new AddCartItemDto { BookId = book.Id, Quantity = quantity });

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.BadRequest);
        result.ErrorMessage.Should().Be("Miqdar ən az 1 olmalıdır.");
    }

    [Fact]
    public async Task UpdateItemQuantityAsync_WhenQuantityIsLessThanOne_ReturnsBadRequest()
    {
        // Arrange
        using var db = new TestDatabase();
        var user = await TestDataBuilder.SeedUserAsync(db.Context);
        var book = db.Context.Books.First();
        var service = CreateCartService(db);
        await service.AddItemAsync(user.Id, new AddCartItemDto { BookId = book.Id, Quantity = 1 });

        // Act
        var result = await service.UpdateItemQuantityAsync(user.Id, book.Id, new UpdateCartItemDto { Quantity = 0 });

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.BadRequest);
    }

    [Fact]
    public async Task RemoveItemAsync_RemovesBookFromCart()
    {
        // Arrange
        using var db = new TestDatabase();
        var user = await TestDataBuilder.SeedUserAsync(db.Context);
        var books = db.Context.Books.Take(2).ToList();
        var service = CreateCartService(db);
        await service.AddItemAsync(user.Id, new AddCartItemDto { BookId = books[0].Id, Quantity = 1 });
        await service.AddItemAsync(user.Id, new AddCartItemDto { BookId = books[1].Id, Quantity = 1 });

        // Act
        var removeResult = await service.RemoveItemAsync(user.Id, books[0].Id);
        var cartResult = await service.GetCartAsync(user.Id);

        // Assert
        removeResult.IsSuccess.Should().BeTrue();
        cartResult.Data!.Items.Should().ContainSingle(i => i.BookId == books[1].Id);
    }

    [Fact]
    public async Task ClearCartAsync_RemovesAllItemsFromCart()
    {
        // Arrange
        using var db = new TestDatabase();
        var user = await TestDataBuilder.SeedUserAsync(db.Context);
        var books = db.Context.Books.Take(2).ToList();
        var service = CreateCartService(db);
        await service.AddItemAsync(user.Id, new AddCartItemDto { BookId = books[0].Id, Quantity = 1 });
        await service.AddItemAsync(user.Id, new AddCartItemDto { BookId = books[1].Id, Quantity = 2 });

        // Act
        var clearResult = await service.ClearCartAsync(user.Id);
        var cartResult = await service.GetCartAsync(user.Id);

        // Assert
        clearResult.IsSuccess.Should().BeTrue();
        cartResult.Data!.Items.Should().BeEmpty();
        cartResult.Data.TotalAmount.Should().Be(0m);
    }

    private static CartService CreateCartService(TestDatabase db)
    {
        return new CartService(new CartRepository(db.Context), new BookRepository(db.Context));
    }
}
