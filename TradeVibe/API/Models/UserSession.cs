using TradeVibe.Models.Customization;

namespace TradeVibe.API.Models;

public partial class UserSession
{
    public Guid SessionId { get; set; }

    public string? UserId { get; set; }

    public string? DeviceToken { get; set; }

    public string? DeviceType { get; set; }

    public string? RefreshToken { get; set; }

    public DateTime? ExpiresAt { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual ApplicationUser? User { get; set; }
}
