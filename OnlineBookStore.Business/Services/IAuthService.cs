using OnlineBookStore.Business.Common;
using OnlineBookStore.Business.DTOs.Auth;

namespace OnlineBookStore.Business.Services;

public interface IAuthService
{
    Task<ServiceResult<AuthResponseDto>> RegisterAsync(RegisterDto dto);
    Task<ServiceResult<AuthResponseDto>> LoginAsync(LoginDto dto);
}
