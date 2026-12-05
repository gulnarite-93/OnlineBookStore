using OnlineBookStore.Business.Common;
using OnlineBookStore.Business.DTOs.Categories;

namespace OnlineBookStore.Business.Services;

public interface ICategoryService
{
    Task<ServiceResult<List<CategoryDto>>> GetAllAsync();
    Task<ServiceResult<CategoryDto>> GetByIdAsync(int id);
    Task<ServiceResult<CategoryDto>> CreateAsync(CreateCategoryDto dto);
    Task<ServiceResult<CategoryDto>> UpdateAsync(int id, UpdateCategoryDto dto);
    Task<ServiceResult> DeleteAsync(int id);
}
