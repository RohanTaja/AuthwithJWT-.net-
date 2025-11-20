using Authorization.Entities;
using Authorization.Model;

namespace Authorization.Services
{
    public interface IAuthService
    {
        
        Task<User?> RegisterAsync(UserDto request);
        Task<TokenRefreshDto?> loginAsync(UserDto request);
        Task<TokenRefreshDto?> RefreshTokenAsync(RefreshTokenRequestDto request);
    }
}