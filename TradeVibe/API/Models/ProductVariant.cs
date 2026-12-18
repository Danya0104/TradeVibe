using System;
using System.Collections.Generic;

namespace TradeVibe.API.Models;

public partial class ProductVariant : BaseModel
{
    public int VariantId { get; set; }

    public int? ProductId { get; set; }

    public string? VariantName { get; set; }

    public string? Sku { get; set; }

    public decimal? PriceAdjustment { get; set; }

    public int? StockQuantity { get; set; }

    public string? ImageUrl { get; set; }

    public virtual ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();

    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

    public virtual Product? Product { get; set; }
}
