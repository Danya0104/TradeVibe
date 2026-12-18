using System;
using System.Collections.Generic;

namespace TradeVibe.API.Models;

public partial class Wishlist : BaseModel
{
    public int WishlistId { get; set; }

    public int? UserId { get; set; }

    public int? ProductId { get; set; }

    public virtual Product? Product { get; set; }

    public virtual User? User { get; set; }
}
