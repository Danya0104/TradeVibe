using TradeVibe.API.Models;
using TradeVibe.Models.Customization;

namespace TradeVibe.API.Services.Interfaces
{
    public interface ITokenService
    {
        (string token, DateTime expires) GenerateAccessToken(ApplicationUser user, string role);
        string GenerateRefreshToken();
    }
}