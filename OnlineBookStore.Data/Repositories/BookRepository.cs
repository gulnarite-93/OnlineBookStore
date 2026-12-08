using Microsoft.EntityFrameworkCore;
using OnlineBookStore.Domain.Entities;

namespace OnlineBookStore.Data.Repositories;

public class BookRepository : IBookRepository
{
    private readonly AppDbContext _context;

    public BookRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Book>> GetAllAsync()
    {
        return await _context.Books
            .Include(b => b.Author)
            .Include(b => b.Category)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<(List<Book> Items, int TotalCount)> GetPagedAsync(BookQueryFilter filter)
    {
        var query = _context.Books
            .Include(b => b.Author)
            .Include(b => b.Category)
            .AsNoTracking()
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var term = filter.Search.Trim().ToLower();
            query = query.Where(b =>
                b.Title.ToLower().Contains(term) ||
                b.Author.FullName.ToLower().Contains(term) ||
                b.Isbn.ToLower().Contains(term));
        }

        if (filter.CategoryId.HasValue)
        {
            query = query.Where(b => b.CategoryId == filter.CategoryId.Value);
        }

        if (filter.AuthorId.HasValue)
        {
            query = query.Where(b => b.AuthorId == filter.AuthorId.Value);
        }

        if (filter.MinPrice.HasValue)
        {
            query = query.Where(b => b.Price >= filter.MinPrice.Value);
        }

        if (filter.MaxPrice.HasValue)
        {
            query = query.Where(b => b.Price <= filter.MaxPrice.Value);
        }

        if (filter.InStockOnly)
        {
            query = query.Where(b => b.StockQuantity > 0);
        }

        var totalCount = await query.CountAsync();

        query = filter.SortBy switch
        {
            "title" => filter.SortDescending
                ? query.OrderByDescending(b => b.Title).ThenByDescending(b => b.Id)
                : query.OrderBy(b => b.Title).ThenBy(b => b.Id),
            "price" => filter.SortDescending
                ? query.OrderByDescending(b => b.Price).ThenByDescending(b => b.Id)
                : query.OrderBy(b => b.Price).ThenBy(b => b.Id),
            "year" => filter.SortDescending
                ? query.OrderByDescending(b => b.PublishedYear).ThenByDescending(b => b.Id)
                : query.OrderBy(b => b.PublishedYear).ThenBy(b => b.Id),
            _ => filter.SortDescending
                ? query.OrderByDescending(b => b.CreatedAt).ThenByDescending(b => b.Id)
                : query.OrderBy(b => b.CreatedAt).ThenBy(b => b.Id)
        };

        var items = await query
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync();

        return (items, totalCount);
    }

    public async Task<Book?> GetByIdAsync(int id)
    {
        return await _context.Books
            .Include(b => b.Author)
            .Include(b => b.Category)
            .AsNoTracking()
            .FirstOrDefaultAsync(b => b.Id == id);
    }

    public async Task<bool> IsbnExistsAsync(string isbn, int? excludeBookId = null)
    {
        return await _context.Books.AnyAsync(b =>
            b.Isbn == isbn && (!excludeBookId.HasValue || b.Id != excludeBookId.Value));
    }

    public async Task AddAsync(Book book)
    {
        _context.Books.Add(book);
        await _context.SaveChangesAsync();

        await _context.Entry(book).Reference(b => b.Author).LoadAsync();
        await _context.Entry(book).Reference(b => b.Category).LoadAsync();
    }

    public async Task UpdateAsync(Book book)
    {
        book.Author = null!;
        book.Category = null!;

        _context.Books.Update(book);
        await _context.SaveChangesAsync();

        await _context.Entry(book).Reference(b => b.Author).LoadAsync();
        await _context.Entry(book).Reference(b => b.Category).LoadAsync();
    }

    public async Task DeleteAsync(Book book)
    {
        book.Author = null!;
        book.Category = null!;

        _context.Books.Remove(book);
        await _context.SaveChangesAsync();
    }
}
