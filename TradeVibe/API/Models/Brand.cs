using System;
using System.Collections.Generic;

namespace TradeVibe.API.Models;

public partial class Brand : BaseModel
{
    public int BrandId { get; set; }

    public string BrandName { get; set; } = null!;

    public string? LogoUrl { get; set; }

    public string? Description { get; set; }

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
