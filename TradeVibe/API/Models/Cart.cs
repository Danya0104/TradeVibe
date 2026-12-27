using TradeVibe.Models.Customization;

namespace TradeVibe.API.Models;

public partial class Cart : BaseModel
{
    public int CartId { get; set; }

    public string? UserId { get; set; }

    public string? SessionId { get; set; }

    public virtual ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();

    public virtual ApplicationUser? User { get; set; }
}
