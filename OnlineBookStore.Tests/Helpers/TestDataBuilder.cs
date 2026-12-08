using OnlineBookStore.Business.DTOs.Books;
using OnlineBookStore.Business.DTOs.Payments;
using OnlineBookStore.Data;
using OnlineBookStore.Domain.Entities;
using OnlineBookStore.Domain.Enums;

namespace OnlineBookStore.Tests.Helpers;

public static class TestDataBuilder
{
    public static async Task<ApplicationUser> SeedUserAsync(
        AppDbContext context,
        string id = "user-1",
        string email = "customer@test.az",
        string fullName = "Test Customer")
    {
        var user = new ApplicationUser
        {
            Id = id,
            UserName = email,
            NormalizedUserName = email.ToUpperInvariant(),
            Email = email,
            NormalizedEmail = email.ToUpperInvariant(),
            FullName = fullName,
            CreatedAt = DateTime.UtcNow
        };

        context.Users.Add(user);
        await context.SaveChangesAsync();
        return user;
    }

    public static async Task<Author> SeedAuthorAsync(
        AppDbContext context,
        string fullName = "Test Author",
        string? biography = "Bio")
    {
        var author = new Author
        {
            FullName = fullName,
            Biography = biography
        };

        context.Authors.Add(author);
        await context.SaveChangesAsync();
        return author;
    }

    public static async Task<Category> SeedCategoryAsync(
        AppDbContext context,
        string name = "Test Category")
    {
        var category = new Category { Name = name };
        context.Categories.Add(category);
        await context.SaveChangesAsync();
        return category;
    }

    public static async Task<Book> SeedBookAsync(
        AppDbContext context,
        int authorId,
        int categoryId,
        string title = "Test Book",
        decimal price = 20.00m,
        int stockQuantity = 10,
        string? isbn = null,
        int publishedYear = 2024)
    {
        var book = new Book
        {
            Title = title,
            Description = "Test description",
            Isbn = isbn ?? $"978{Random.Shared.Next(100000000, 999999999)}1",
            Price = price,
            StockQuantity = stockQuantity,
            PublishedYear = publishedYear,
            CreatedAt = DateTime.UtcNow,
            AuthorId = authorId,
            CategoryId = categoryId
        };

        context.Books.Add(book);
        await context.SaveChangesAsync();
        return book;
    }

    public static async Task<Order> SeedOrderAsync(
        AppDbContext context,
        string userId,
        OrderStatus status,
        params (Book Book, int Quantity)[] items)
    {
        var orderItems = items.Select(x => new OrderItem
        {
            BookId = x.Book.Id,
            BookTitle = x.Book.Title,
            UnitPrice = x.Book.Price,
            Quantity = x.Quantity
        }).ToList();

        var order = new Order
        {
            UserId = userId,
            OrderDate = DateTime.UtcNow,
            Status = status,
            TotalAmount = orderItems.Sum(i => i.UnitPrice * i.Quantity),
            ShippingAddress = "Bakı, Nizami küçəsi 10",
            Items = orderItems
        };

        context.Orders.Add(order);
        await context.SaveChangesAsync();
        return order;
    }

    public static PayOrderDto CreatePayDto(
        string cardNumber = "4242424242424242",
        string cardHolderName = "Test Customer",
        int expiryMonth = 12,
        int? expiryYear = null,
        string cvv = "123") => new()
    {
        CardNumber = cardNumber,
        CardHolderName = cardHolderName,
        ExpiryMonth = expiryMonth,
        ExpiryYear = expiryYear ?? DateTime.UtcNow.Year + 2,
        Cvv = cvv
    };

    public static CreateBookDto CreateValidBookDto(
        int authorId = 1,
        int categoryId = 1,
        string title = "Yeni Kitab",
        string isbn = "978-9952-36-999-1",
        decimal price = 25.00m,
        int stockQuantity = 10,
        int publishedYear = 2025) => new()
    {
        Title = title,
        Description = "Təsvir",
        Isbn = isbn,
        Price = price,
        StockQuantity = stockQuantity,
        PublishedYear = publishedYear,
        AuthorId = authorId,
        CategoryId = categoryId
    };
}
