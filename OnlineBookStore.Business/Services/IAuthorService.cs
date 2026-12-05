using OnlineBookStore.Business.Common;
using OnlineBookStore.Business.DTOs.Authors;

namespace OnlineBookStore.Business.Services;

public interface IAuthorService
{
    Task<ServiceResult<List<AuthorDto>>> GetAllAsync();
    Task<ServiceResult<AuthorDto>> GetByIdAsync(int id);
    Task<ServiceResult<AuthorDto>> CreateAsync(CreateAuthorDto dto);
    Task<ServiceResult<AuthorDto>> UpdateAsync(int id, UpdateAuthorDto dto);
    Task<ServiceResult> DeleteAsync(int id);
}
