using OnlineBookStore.Domain.Entities;

namespace OnlineBookStore.Data.Repositories;

public interface IBookRepository
{
    Task<List<Book>> GetAllAsync();
    Task<(List<Book> Items, int TotalCount)> GetPagedAsync(BookQueryFilter filter);
    Task<Book?> GetByIdAsync(int id);
    Task<bool> IsbnExistsAsync(string isbn, int? excludeBookId = null);
    Task AddAsync(Book book);
    Task UpdateAsync(Book book);
    Task DeleteAsync(Book book);
}
