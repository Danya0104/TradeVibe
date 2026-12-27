namespace TradeVibe.API.Models;

public partial class ProductViewHistory : BaseModel
{
    public long ViewId { get; set; }

    public string? UserId { get; set; }

    public int? ProductId { get; set; }

    public DateTime? ViewedAt { get; set; }

    public virtual Product? Product { get; set; }
}
