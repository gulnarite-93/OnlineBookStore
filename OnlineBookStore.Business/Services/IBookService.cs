using OnlineBookStore.Business.Common;
using OnlineBookStore.Business.DTOs.Books;

namespace OnlineBookStore.Business.Services;

public interface IBookService
{
    Task<ServiceResult<PagedResult<BookDto>>> GetBooksAsync(BookQueryParameters parameters);
    Task<ServiceResult<List<BookDto>>> GetAllAsync();
    Task<ServiceResult<BookDto>> GetByIdAsync(int id);
    Task<ServiceResult<BookDto>> CreateAsync(CreateBookDto dto);
    Task<ServiceResult<BookDto>> UpdateAsync(int id, UpdateBookDto dto);
    Task<ServiceResult> DeleteAsync(int id);
}
