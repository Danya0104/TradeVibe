using TradeVibe.API.Dtos.Auth;
using TradeVibe.Dtos.Auth;

namespace TradeVibe.API.Services.Interfaces;

public interface IAuthService
{
    /// <summary>
    /// Registers a new user account.
    /// </summary>
    Task<AuthResult> RegisterAsync(RegisterDto dto);

    /// <summary>
    /// Authenticates a user and returns JWT access + refresh tokens.
    /// </summary>
    Task<AuthResult> LoginAsync(LoginDto dto);

    /// <summary>
    /// Exchanges a valid refresh token for a new access token (and rotated refresh token).
    /// </summary>
    Task<AuthResult> RefreshTokenAsync(string refreshToken);
    Task<bool> LogoutAsync(string userId);
    Task<UserDto> GetCurrentUserAsync(string userId);
}