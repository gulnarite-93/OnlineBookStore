using OnlineBookStore.Business.DTOs.Authors;
using OnlineBookStore.Business.DTOs.Books;
using OnlineBookStore.Business.DTOs.Categories;
using OnlineBookStore.Domain.Entities;

namespace OnlineBookStore.Business.Mappings;

public static class CatalogMappings
{
    public static AuthorDto ToDto(this Author author) => new()
    {
        Id = author.Id,
        FullName = author.FullName,
        Biography = author.Biography
    };

    public static Author ToEntity(this CreateAuthorDto dto) => new()
    {
        FullName = dto.FullName.Trim(),
        Biography = dto.Biography?.Trim()
    };

    public static CategoryDto ToDto(this Category category) => new()
    {
        Id = category.Id,
        Name = category.Name
    };

    public static Category ToEntity(this CreateCategoryDto dto) => new()
    {
        Name = dto.Name.Trim()
    };

    public static BookDto ToDto(this Book book) => new()
    {
        Id = book.Id,
        Title = book.Title,
        Description = book.Description,
        Isbn = book.Isbn,
        Price = book.Price,
        StockQuantity = book.StockQuantity,
        PublishedYear = book.PublishedYear,
        CoverImageUrl = book.CoverImageUrl,
        CreatedAt = book.CreatedAt,
        AuthorId = book.AuthorId,
        AuthorName = book.Author?.FullName ?? string.Empty,
        CategoryId = book.CategoryId,
        CategoryName = book.Category?.Name ?? string.Empty
    };

    public static Book ToEntity(this CreateBookDto dto) => new()
    {
        Title = dto.Title.Trim(),
        Description = dto.Description?.Trim(),
        Isbn = dto.Isbn.Trim(),
        Price = dto.Price,
        StockQuantity = dto.StockQuantity,
        PublishedYear = dto.PublishedYear,
        CoverImageUrl = dto.CoverImageUrl?.Trim(),
        CreatedAt = DateTime.UtcNow,
        AuthorId = dto.AuthorId,
        CategoryId = dto.CategoryId
    };
}
