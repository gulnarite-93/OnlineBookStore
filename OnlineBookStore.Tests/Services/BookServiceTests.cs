using FluentAssertions;
using OnlineBookStore.Business.Common;
using OnlineBookStore.Business.DTOs.Books;
using OnlineBookStore.Business.Services;
using OnlineBookStore.Data.Repositories;
using OnlineBookStore.Tests.Helpers;

namespace OnlineBookStore.Tests.Services;

public class BookServiceTests
{
    [Fact]
    public async Task CreateAsync_WhenAuthorDoesNotExist_ReturnsBadRequest()
    {
        // Arrange
        using var db = new TestDatabase();
        var service = CreateBookService(db);
        var dto = TestDataBuilder.CreateValidBookDto(authorId: 999, categoryId: 1);

        // Act
        var result = await service.CreateAsync(dto);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.BadRequest);
        result.ErrorMessage.Should().Be("Göstərilən müəllif tapılmadı.");
    }

    [Fact]
    public async Task CreateAsync_WhenCategoryDoesNotExist_ReturnsBadRequest()
    {
        // Arrange
        using var db = new TestDatabase();
        var service = CreateBookService(db);
        var dto = TestDataBuilder.CreateValidBookDto(authorId: 1, categoryId: 999);

        // Act
        var result = await service.CreateAsync(dto);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.BadRequest);
        result.ErrorMessage.Should().Be("Göstərilən kateqoriya tapılmadı.");
    }

    [Fact]
    public async Task AuthorDeleteAsync_WhenAuthorHasBooks_ReturnsBadRequest()
    {
        // Arrange
        using var db = new TestDatabase();
        var authorService = new AuthorService(new AuthorRepository(db.Context));

        // Act (Author 1 has seeded books)
        var result = await authorService.DeleteAsync(1);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.BadRequest);
        result.ErrorMessage.Should().Be("Bu müəllifin kitabları var, silmək olmaz.");
    }

    [Fact]
    public async Task CategoryDeleteAsync_WhenCategoryHasBooks_ReturnsBadRequest()
    {
        // Arrange
        using var db = new TestDatabase();
        var categoryService = new CategoryService(new CategoryRepository(db.Context));

        // Act (Category 1 has seeded books)
        var result = await categoryService.DeleteAsync(1);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.BadRequest);
        result.ErrorMessage.Should().Be("Bu kateqoriyanın kitabları var, silmək olmaz.");
    }

    [Theory]
    [InlineData("clean", 2)]
    [InlineData("NIZAMI", 2)]
    [InlineData("9780132350884", 1)]
    public async Task GetBooksAsync_SearchMatchesTitleAuthorAndIsbnCaseInsensitively(string search, int expectedCount)
    {
        // Arrange
        using var db = new TestDatabase();
        var service = CreateBookService(db);

        // Act
        var result = await service.GetBooksAsync(new BookQueryParameters { Search = search });

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data!.TotalCount.Should().Be(expectedCount);
    }

    [Fact]
    public async Task GetBooksAsync_FiltersByCategoryPriceRangeAndInStockOnly()
    {
        // Arrange
        using var db = new TestDatabase();
        var author = await TestDataBuilder.SeedAuthorAsync(db.Context);
        var category = await TestDataBuilder.SeedCategoryAsync(db.Context);
        await TestDataBuilder.SeedBookAsync(db.Context, author.Id, category.Id, title: "Out of Stock", price: 15m, stockQuantity: 0);
        await TestDataBuilder.SeedBookAsync(db.Context, author.Id, category.Id, title: "In Stock Match", price: 18m, stockQuantity: 5);
        await TestDataBuilder.SeedBookAsync(db.Context, author.Id, category.Id, title: "Too Expensive", price: 40m, stockQuantity: 5);
        var service = CreateBookService(db);

        // Act
        var result = await service.GetBooksAsync(new BookQueryParameters
        {
            CategoryId = category.Id,
            MinPrice = 10m,
            MaxPrice = 25m,
            InStockOnly = true
        });

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data!.Items.Should().ContainSingle(b => b.Title == "In Stock Match");
    }

    [Fact]
    public async Task GetBooksAsync_SortsByPriceDescAndPaginatesCorrectly()
    {
        // Arrange
        using var db = new TestDatabase();
        var service = CreateBookService(db);

        // Act
        var page1 = await service.GetBooksAsync(new BookQueryParameters
        {
            SortBy = "price",
            SortDirection = "desc",
            Page = 1,
            PageSize = 3
        });

        // Assert
        page1.IsSuccess.Should().BeTrue();
        page1.Data!.TotalCount.Should().Be(8);
        page1.Data.TotalPages.Should().Be(3);
        page1.Data.Items.Should().HaveCount(3);
        page1.Data.Items.Select(b => b.Price).Should().BeInDescendingOrder();
    }

    [Theory]
    [InlineData(0, 0, 1, 12)]
    [InlineData(-3, 100, 1, 50)]
    public async Task GetBooksAsync_WithOutOfRangePageOrPageSize_ClampsWithoutError(
        int inputPage, int inputPageSize, int expectedPage, int expectedPageSize)
    {
        // Arrange
        using var db = new TestDatabase();
        var service = CreateBookService(db);

        // Act
        var result = await service.GetBooksAsync(new BookQueryParameters
        {
            Page = inputPage,
            PageSize = inputPageSize
        });

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data!.Page.Should().Be(expectedPage);
        result.Data.PageSize.Should().Be(expectedPageSize);
    }

    [Fact]
    public async Task GetBooksAsync_WhenMinPriceExceedsMaxPrice_ReturnsBadRequest()
    {
        // Arrange
        using var db = new TestDatabase();
        var service = CreateBookService(db);

        // Act
        var result = await service.GetBooksAsync(new BookQueryParameters { MinPrice = 50m, MaxPrice = 10m });

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.BadRequest);
    }

    [Fact]
    public async Task GetBooksAsync_WithInvalidSortBy_ReturnsBadRequest()
    {
        // Arrange
        using var db = new TestDatabase();
        var service = CreateBookService(db);

        // Act
        var result = await service.GetBooksAsync(new BookQueryParameters { SortBy = "invalid_field" });

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.BadRequest);
    }

    private static BookService CreateBookService(TestDatabase db)
    {
        return new BookService(
            new BookRepository(db.Context),
            new AuthorRepository(db.Context),
            new CategoryRepository(db.Context));
    }
}
