using System.Net.Mail;
using Microsoft.AspNetCore.Identity;
using OnlineBookStore.Business.Common;
using OnlineBookStore.Business.DTOs.Auth;
using OnlineBookStore.Domain.Constants;
using OnlineBookStore.Domain.Entities;

namespace OnlineBookStore.Business.Services;

public class AuthService : IAuthService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;

    public AuthService(
        UserManager<ApplicationUser> userManager,
        IJwtTokenGenerator jwtTokenGenerator)
    {
        _userManager = userManager;
        _jwtTokenGenerator = jwtTokenGenerator;
    }

    public async Task<ServiceResult<AuthResponseDto>> RegisterAsync(RegisterDto dto)
    {
        var validationError = ValidateRegisterInput(dto);
        if (validationError is not null)
        {
            return ServiceResult<AuthResponseDto>.BadRequest(validationError);
        }

        var normalizedEmail = dto.Email.Trim();
        var existingUser = await _userManager.FindByEmailAsync(normalizedEmail);
        if (existingUser is not null)
        {
            return ServiceResult<AuthResponseDto>.BadRequest("Bu email artıq qeydiyyatdadır.");
        }

        var user = new ApplicationUser
        {
            UserName = normalizedEmail,
            Email = normalizedEmail,
            FullName = dto.FullName.Trim(),
            CreatedAt = DateTime.UtcNow
        };

        var createResult = await _userManager.CreateAsync(user, dto.Password);
        if (!createResult.Succeeded)
        {
            return ServiceResult<AuthResponseDto>.BadRequest(TranslateIdentityError(createResult.Errors));
        }

        var roleResult = await _userManager.AddToRoleAsync(user, AppRoles.Customer);
        if (!roleResult.Succeeded)
        {
            return ServiceResult<AuthResponseDto>.BadRequest("İstifadəçi rolu təyin edilərkən xəta baş verdi.");
        }

        var roles = new List<string> { AppRoles.Customer };
        var tokenResult = _jwtTokenGenerator.GenerateToken(user, roles);

        return ServiceResult<AuthResponseDto>.Success(new AuthResponseDto
        {
            Token = tokenResult.Token,
            Email = user.Email!,
            FullName = user.FullName,
            Role = AppRoles.Customer,
            ExpiresAt = tokenResult.ExpiresAt
        });
    }

    public async Task<ServiceResult<AuthResponseDto>> LoginAsync(LoginDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Email))
        {
            return ServiceResult<AuthResponseDto>.BadRequest("Email boş ola bilməz.");
        }

        if (string.IsNullOrWhiteSpace(dto.Password))
        {
            return ServiceResult<AuthResponseDto>.BadRequest("Parol boş ola bilməz.");
        }

        var user = await _userManager.FindByEmailAsync(dto.Email.Trim());
        if (user is null)
        {
            return ServiceResult<AuthResponseDto>.Unauthorized("Email və ya parol yanlışdır.");
        }

        var passwordValid = await _userManager.CheckPasswordAsync(user, dto.Password);
        if (!passwordValid)
        {
            return ServiceResult<AuthResponseDto>.Unauthorized("Email və ya parol yanlışdır.");
        }

        var roles = await _userManager.GetRolesAsync(user);
        var tokenResult = _jwtTokenGenerator.GenerateToken(user, roles);

        return ServiceResult<AuthResponseDto>.Success(new AuthResponseDto
        {
            Token = tokenResult.Token,
            Email = user.Email!,
            FullName = user.FullName,
            Role = roles.FirstOrDefault() ?? string.Empty,
            ExpiresAt = tokenResult.ExpiresAt
        });
    }

    private static string? ValidateRegisterInput(RegisterDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.FullName))
        {
            return "Ad və soyad boş ola bilməz.";
        }

        if (dto.FullName.Trim().Length > 150)
        {
            return "Ad və soyad 150 simvoldan uzun ola bilməz.";
        }

        if (string.IsNullOrWhiteSpace(dto.Email))
        {
            return "Email boş ola bilməz.";
        }

        if (!IsValidEmail(dto.Email.Trim()))
        {
            return "Email formatı düzgün deyil.";
        }

        if (string.IsNullOrWhiteSpace(dto.Password))
        {
            return "Parol boş ola bilməz.";
        }

        if (dto.Password.Length < 8)
        {
            return "Parol ən az 8 simvol olmalıdır.";
        }

        if (!dto.Password.Any(char.IsUpper))
        {
            return "Parol ən az 1 böyük hərf ehtiva etməlidir.";
        }

        if (!dto.Password.Any(char.IsLower))
        {
            return "Parol ən az 1 kiçik hərf ehtiva etməlidir.";
        }

        if (!dto.Password.Any(char.IsDigit))
        {
            return "Parol ən az 1 rəqəm ehtiva etməlidir.";
        }

        return null;
    }

    private static bool IsValidEmail(string email)
    {
        return MailAddress.TryCreate(email, out var address)
            && string.Equals(address.Address, email, StringComparison.OrdinalIgnoreCase);
    }

    private static string TranslateIdentityError(IEnumerable<IdentityError> errors)
    {
        var firstCode = errors.FirstOrDefault()?.Code;
        return firstCode switch
        {
            "DuplicateEmail" or "DuplicateUserName" => "Bu email artıq qeydiyyatdadır.",
            "InvalidEmail" or "InvalidUserName" => "Email formatı düzgün deyil.",
            "PasswordTooShort" => "Parol ən az 8 simvol olmalıdır.",
            "PasswordRequiresUpper" => "Parol ən az 1 böyük hərf ehtiva etməlidir.",
            "PasswordRequiresLower" => "Parol ən az 1 kiçik hərf ehtiva etməlidir.",
            "PasswordRequiresDigit" => "Parol ən az 1 rəqəm ehtiva etməlidir.",
            _ => "Qeydiyyat zamanı xəta baş verdi."
        };
    }
}
