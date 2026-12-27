using TradeVibe.Models.Customization;

namespace TradeVibe.API.Models;

public partial class ProductReview : BaseModel
{
    public int ReviewId { get; set; }

    public int? ProductId { get; set; }

    public string? UserId { get; set; }

    public int? Rating { get; set; }

    public string? Title { get; set; }

    public string? Comment { get; set; }

    public bool? IsVerifiedPurchase { get; set; }

    public bool? IsApproved { get; set; }

    public virtual Product? Product { get; set; }

    public virtual ApplicationUser? User { get; set; }
}
