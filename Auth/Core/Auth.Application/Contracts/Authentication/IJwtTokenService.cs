
using Auth.Domain.Entities;

namespace Auth.Application.Contracts.Authentication
{
    public interface IJwtTokenService
    {
        string GenerateAccessToken(User user);
        RefreshToken GenerateRefreshToken();
    }
}
