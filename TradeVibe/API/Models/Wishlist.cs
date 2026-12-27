using TradeVibe.Models.Customization;

namespace TradeVibe.API.Models;

public partial class Wishlist : BaseModel
{
    public int WishlistId { get; set; }

    public string? UserId { get; set; }

    public int? ProductId { get; set; }

    public virtual Product? Product { get; set; }

    public virtual ApplicationUser? User { get; set; }
}
