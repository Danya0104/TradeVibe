using TradeVibe.API.Dtos.Auth;

namespace TradeVibe.API.Common.Extensions
{
    public static class AuthMappingExtensions
    {
        public static TokenResponseDto ToTokenResponse(this AuthResult result)
        {
            if (result == null) return null;

            return new TokenResponseDto
            {
                AccessToken = result.AccessToken,
                RefreshToken = result.RefreshToken,
                ExpiresAt = result.ExpiresAt,
                
                User = result.User
            };
        }
    }
}