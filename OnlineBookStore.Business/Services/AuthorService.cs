using OnlineBookStore.Business.Common;
using OnlineBookStore.Business.DTOs.Authors;
using OnlineBookStore.Business.Mappings;
using OnlineBookStore.Data.Repositories;

namespace OnlineBookStore.Business.Services;

public class AuthorService : IAuthorService
{
    private readonly IAuthorRepository _authorRepository;

    public AuthorService(IAuthorRepository authorRepository)
    {
        _authorRepository = authorRepository;
    }

    public async Task<ServiceResult<List<AuthorDto>>> GetAllAsync()
    {
        var authors = await _authorRepository.GetAllAsync();
        return ServiceResult<List<AuthorDto>>.Success(authors.Select(a => a.ToDto()).ToList());
    }

    public async Task<ServiceResult<AuthorDto>> GetByIdAsync(int id)
    {
        var author = await _authorRepository.GetByIdAsync(id);
        if (author is null)
        {
            return ServiceResult<AuthorDto>.NotFound("Müəllif tapılmadı.");
        }

        return ServiceResult<AuthorDto>.Success(author.ToDto());
    }

    public async Task<ServiceResult<AuthorDto>> CreateAsync(CreateAuthorDto dto)
    {
        var validationError = ValidateAuthor(dto.FullName, dto.Biography);
        if (validationError is not null)
        {
            return ServiceResult<AuthorDto>.BadRequest(validationError);
        }

        var author = dto.ToEntity();
        await _authorRepository.AddAsync(author);

        return ServiceResult<AuthorDto>.Success(author.ToDto());
    }

    public async Task<ServiceResult<AuthorDto>> UpdateAsync(int id, UpdateAuthorDto dto)
    {
        var author = await _authorRepository.GetByIdAsync(id);
        if (author is null)
        {
            return ServiceResult<AuthorDto>.NotFound("Müəllif tapılmadı.");
        }

        var validationError = ValidateAuthor(dto.FullName, dto.Biography);
        if (validationError is not null)
        {
            return ServiceResult<AuthorDto>.BadRequest(validationError);
        }

        author.FullName = dto.FullName.Trim();
        author.Biography = dto.Biography?.Trim();

        await _authorRepository.UpdateAsync(author);
        return ServiceResult<AuthorDto>.Success(author.ToDto());
    }

    public async Task<ServiceResult> DeleteAsync(int id)
    {
        var author = await _authorRepository.GetByIdAsync(id);
        if (author is null)
        {
            return ServiceResult.NotFound("Müəllif tapılmadı.");
        }

        if (await _authorRepository.HasBooksAsync(id))
        {
            return ServiceResult.BadRequest("Bu müəllifin kitabları var, silmək olmaz.");
        }

        await _authorRepository.DeleteAsync(author);
        return ServiceResult.Success();
    }

    private static string? ValidateAuthor(string fullName, string? biography)
    {
        if (string.IsNullOrWhiteSpace(fullName))
        {
            return "Müəllifin adı boş ola bilməz.";
        }

        if (fullName.Trim().Length > 150)
        {
            return "Müəllifin adı 150 simvoldan uzun ola bilməz.";
        }

        if (biography is not null && biography.Trim().Length > 2000)
        {
            return "Bioqrafiya 2000 simvoldan uzun ola bilməz.";
        }

        return null;
    }
}
