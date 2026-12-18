using System;
using System.Collections.Generic;

namespace TradeVibe.API.Models;

public partial class Return : BaseModel
{
    public int ReturnId { get; set; }

    public int? OrderId { get; set; }

    public int? UserId { get; set; }

    public string? Reason { get; set; }

    public string? Status { get; set; }

    public decimal? RefundAmount { get; set; }

    public DateTime? RequestedAt { get; set; }

    public virtual Order? Order { get; set; }

    public virtual User? User { get; set; }
}
