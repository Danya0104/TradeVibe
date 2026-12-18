using System;
using System.Collections.Generic;

namespace TradeVibe.API.Models;

public partial class ShippingMethod : BaseModel
{
    public int ShippingMethodId { get; set; }

    public string? MethodName { get; set; }

    public string? Description { get; set; }

    public decimal? Cost { get; set; }

    public int? EstimatedDays { get; set; }

}
