using System;
using System.Collections.Generic;

namespace TradeVibe.API.Models;

public partial class Cart : BaseModel
{
    public int CartId { get; set; }

    public int? UserId { get; set; }

    public string? SessionId { get; set; }

    public virtual ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();

    public virtual User? User { get; set; }
}
