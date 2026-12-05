using OnlineBookStore.Domain.Entities;

namespace OnlineBookStore.Data.Repositories;

public interface IAuthorRepository
{
    Task<List<Author>> GetAllAsync();
    Task<Author?> GetByIdAsync(int id);
    Task<bool> ExistsAsync(int id);
    Task<bool> HasBooksAsync(int id);
    Task AddAsync(Author author);
    Task UpdateAsync(Author author);
    Task DeleteAsync(Author author);
}
