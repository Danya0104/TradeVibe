using TradeVibe.Models.Customization;

namespace TradeVibe.API.Models;

public partial class Notification
{
    public int NotificationId { get; set; }

    public string? UserId { get; set; }

    public string? Title { get; set; }

    public string? Message { get; set; }

    public string? Type { get; set; }

    public bool? IsRead { get; set; }

    public virtual ApplicationUser? User { get; set; }
}
