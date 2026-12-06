using OnlineBookStore.Domain.Entities;

namespace OnlineBookStore.Business.Services;

public record JwtTokenResult(string Token, DateTime ExpiresAt);

public interface IJwtTokenGenerator
{
    JwtTokenResult GenerateToken(ApplicationUser user, IList<string> roles);
}
