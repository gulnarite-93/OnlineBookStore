using OnlineBookStore.Business.Common;
using OnlineBookStore.Business.DTOs.Categories;
using OnlineBookStore.Business.Mappings;
using OnlineBookStore.Data.Repositories;

namespace OnlineBookStore.Business.Services;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _categoryRepository;

    public CategoryService(ICategoryRepository categoryRepository)
    {
        _categoryRepository = categoryRepository;
    }

    public async Task<ServiceResult<List<CategoryDto>>> GetAllAsync()
    {
        var categories = await _categoryRepository.GetAllAsync();
        return ServiceResult<List<CategoryDto>>.Success(categories.Select(c => c.ToDto()).ToList());
    }

    public async Task<ServiceResult<CategoryDto>> GetByIdAsync(int id)
    {
        var category = await _categoryRepository.GetByIdAsync(id);
        if (category is null)
        {
            return ServiceResult<CategoryDto>.NotFound("Kateqoriya tapılmadı.");
        }

        return ServiceResult<CategoryDto>.Success(category.ToDto());
    }

    public async Task<ServiceResult<CategoryDto>> CreateAsync(CreateCategoryDto dto)
    {
        var validationError = ValidateCategory(dto.Name);
        if (validationError is not null)
        {
            return ServiceResult<CategoryDto>.BadRequest(validationError);
        }

        var category = dto.ToEntity();
        await _categoryRepository.AddAsync(category);

        return ServiceResult<CategoryDto>.Success(category.ToDto());
    }

    public async Task<ServiceResult<CategoryDto>> UpdateAsync(int id, UpdateCategoryDto dto)
    {
        var category = await _categoryRepository.GetByIdAsync(id);
        if (category is null)
        {
            return ServiceResult<CategoryDto>.NotFound("Kateqoriya tapılmadı.");
        }

        var validationError = ValidateCategory(dto.Name);
        if (validationError is not null)
        {
            return ServiceResult<CategoryDto>.BadRequest(validationError);
        }

        category.Name = dto.Name.Trim();

        await _categoryRepository.UpdateAsync(category);
        return ServiceResult<CategoryDto>.Success(category.ToDto());
    }

    public async Task<ServiceResult> DeleteAsync(int id)
    {
        var category = await _categoryRepository.GetByIdAsync(id);
        if (category is null)
        {
            return ServiceResult.NotFound("Kateqoriya tapılmadı.");
        }

        if (await _categoryRepository.HasBooksAsync(id))
        {
            return ServiceResult.BadRequest("Bu kateqoriyanın kitabları var, silmək olmaz.");
        }

        await _categoryRepository.DeleteAsync(category);
        return ServiceResult.Success();
    }

    private static string? ValidateCategory(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return "Kateqoriya adı boş ola bilməz.";
        }

        if (name.Trim().Length > 100)
        {
            return "Kateqoriya adı 100 simvoldan uzun ola bilməz.";
        }

        return null;
    }
}
