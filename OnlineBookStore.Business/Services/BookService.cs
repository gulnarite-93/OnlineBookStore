using OnlineBookStore.Business.Common;
using OnlineBookStore.Business.DTOs.Books;
using OnlineBookStore.Business.Mappings;
using OnlineBookStore.Data.Repositories;

namespace OnlineBookStore.Business.Services;

public class BookService : IBookService
{
    private readonly IBookRepository _bookRepository;
    private readonly IAuthorRepository _authorRepository;
    private readonly ICategoryRepository _categoryRepository;

    public BookService(
        IBookRepository bookRepository,
        IAuthorRepository authorRepository,
        ICategoryRepository categoryRepository)
    {
        _bookRepository = bookRepository;
        _authorRepository = authorRepository;
        _categoryRepository = categoryRepository;
    }

    private static readonly HashSet<string> AllowedSortFields =
    [
        "title",
        "price",
        "year",
        "newest"
    ];

    public async Task<ServiceResult<PagedResult<BookDto>>> GetBooksAsync(BookQueryParameters parameters)
    {
        if (parameters.MinPrice.HasValue && parameters.MaxPrice.HasValue &&
            parameters.MinPrice.Value > parameters.MaxPrice.Value)
        {
            return ServiceResult<PagedResult<BookDto>>.BadRequest("Minimum qiymət maksimum qiymətdən böyük ola bilməz.");
        }

        var sortBy = string.IsNullOrWhiteSpace(parameters.SortBy)
            ? "newest"
            : parameters.SortBy.Trim().ToLowerInvariant();

        if (!AllowedSortFields.Contains(sortBy))
        {
            return ServiceResult<PagedResult<BookDto>>.BadRequest(
                "Yanlış sıralama sahəsi. İcazə verilən dəyərlər: title, price, year, newest.");
        }

        bool sortDescending;
        if (string.IsNullOrWhiteSpace(parameters.SortDirection))
        {
            sortDescending = sortBy == "newest";
        }
        else
        {
            var direction = parameters.SortDirection.Trim().ToLowerInvariant();
            if (direction is not ("asc" or "desc"))
            {
                return ServiceResult<PagedResult<BookDto>>.BadRequest(
                    "Sıralama istiqaməti yalnız 'asc' və ya 'desc' ola bilər.");
            }

            sortDescending = direction == "desc";
        }

        var page = parameters.Page < 1 ? 1 : parameters.Page;
        var pageSize = parameters.PageSize <= 0 ? 12 : Math.Min(parameters.PageSize, 50);

        var filter = new BookQueryFilter(
            parameters.Search,
            parameters.CategoryId,
            parameters.AuthorId,
            parameters.MinPrice,
            parameters.MaxPrice,
            parameters.InStockOnly,
            sortBy,
            sortDescending,
            page,
            pageSize);

        var (items, totalCount) = await _bookRepository.GetPagedAsync(filter);
        var totalPages = totalCount == 0 ? 0 : (int)Math.Ceiling(totalCount / (double)pageSize);

        return ServiceResult<PagedResult<BookDto>>.Success(new PagedResult<BookDto>
        {
            Items = items.Select(b => b.ToDto()).ToList(),
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount,
            TotalPages = totalPages
        });
    }

    public async Task<ServiceResult<List<BookDto>>> GetAllAsync()
    {
        var books = await _bookRepository.GetAllAsync();
        return ServiceResult<List<BookDto>>.Success(books.Select(b => b.ToDto()).ToList());
    }

    public async Task<ServiceResult<BookDto>> GetByIdAsync(int id)
    {
        var book = await _bookRepository.GetByIdAsync(id);
        if (book is null)
        {
            return ServiceResult<BookDto>.NotFound("Kitab tapılmadı.");
        }

        return ServiceResult<BookDto>.Success(book.ToDto());
    }

    public async Task<ServiceResult<BookDto>> CreateAsync(CreateBookDto dto)
    {
        var validationError = await ValidateBookAsync(
            dto.Title,
            dto.Description,
            dto.Isbn,
            dto.Price,
            dto.StockQuantity,
            dto.CoverImageUrl,
            dto.AuthorId,
            dto.CategoryId);

        if (validationError is not null)
        {
            return ServiceResult<BookDto>.BadRequest(validationError);
        }

        var book = dto.ToEntity();
        await _bookRepository.AddAsync(book);

        return ServiceResult<BookDto>.Success(book.ToDto());
    }

    public async Task<ServiceResult<BookDto>> UpdateAsync(int id, UpdateBookDto dto)
    {
        var book = await _bookRepository.GetByIdAsync(id);
        if (book is null)
        {
            return ServiceResult<BookDto>.NotFound("Kitab tapılmadı.");
        }

        var validationError = await ValidateBookAsync(
            dto.Title,
            dto.Description,
            dto.Isbn,
            dto.Price,
            dto.StockQuantity,
            dto.CoverImageUrl,
            dto.AuthorId,
            dto.CategoryId,
            excludeBookId: id);

        if (validationError is not null)
        {
            return ServiceResult<BookDto>.BadRequest(validationError);
        }

        book.Title = dto.Title.Trim();
        book.Description = dto.Description?.Trim();
        book.Isbn = dto.Isbn.Trim();
        book.Price = dto.Price;
        book.StockQuantity = dto.StockQuantity;
        book.PublishedYear = dto.PublishedYear;
        book.CoverImageUrl = dto.CoverImageUrl?.Trim();
        book.AuthorId = dto.AuthorId;
        book.CategoryId = dto.CategoryId;

        await _bookRepository.UpdateAsync(book);
        return ServiceResult<BookDto>.Success(book.ToDto());
    }

    public async Task<ServiceResult> DeleteAsync(int id)
    {
        var book = await _bookRepository.GetByIdAsync(id);
        if (book is null)
        {
            return ServiceResult.NotFound("Kitab tapılmadı.");
        }

        await _bookRepository.DeleteAsync(book);
        return ServiceResult.Success();
    }

    private async Task<string?> ValidateBookAsync(
        string title,
        string? description,
        string isbn,
        decimal price,
        int stockQuantity,
        string? coverImageUrl,
        int authorId,
        int categoryId,
        int? excludeBookId = null)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            return "Kitabın adı boş ola bilməz.";
        }

        if (title.Trim().Length > 200)
        {
            return "Kitabın adı 200 simvoldan uzun ola bilməz.";
        }

        if (description is not null && description.Trim().Length > 2000)
        {
            return "Təsvir 2000 simvoldan uzun ola bilməz.";
        }

        if (string.IsNullOrWhiteSpace(isbn))
        {
            return "ISBN boş ola bilməz.";
        }

        var normalizedIsbn = isbn.Trim();
        if (normalizedIsbn.Length > 20)
        {
            return "ISBN 20 simvoldan uzun ola bilməz.";
        }

        if (coverImageUrl is not null && coverImageUrl.Trim().Length > 500)
        {
            return "Üz qabığı şəklinin ünvanı 500 simvoldan uzun ola bilməz.";
        }

        if (price < 0)
        {
            return "Qiymət mənfi ola bilməz.";
        }

        if (stockQuantity < 0)
        {
            return "Stok sayı mənfi ola bilməz.";
        }

        if (!await _authorRepository.ExistsAsync(authorId))
        {
            return "Göstərilən müəllif tapılmadı.";
        }

        if (!await _categoryRepository.ExistsAsync(categoryId))
        {
            return "Göstərilən kateqoriya tapılmadı.";
        }

        if (await _bookRepository.IsbnExistsAsync(normalizedIsbn, excludeBookId))
        {
            return "Bu ISBN nömrəli kitab artıq mövcuddur.";
        }

        return null;
    }
}
