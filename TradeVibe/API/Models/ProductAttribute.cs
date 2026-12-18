using System;
using System.Collections.Generic;

namespace TradeVibe.API.Models;

public partial class ProductAttribute : BaseModel
{
    public int AttributeId { get; set; }

    public int? ProductId { get; set; }

    public string? AttributeName { get; set; }

    public string? AttributeValue { get; set; }

    public virtual Product? Product { get; set; }
}
