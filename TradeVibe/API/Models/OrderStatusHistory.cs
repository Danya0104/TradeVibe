using System;
using System.Collections.Generic;

namespace TradeVibe.API.Models;

public partial class OrderStatusHistory : BaseModel
{
    public int HistoryId { get; set; }

    public int? OrderId { get; set; }

    public string? Status { get; set; }

    public string? Comments { get; set; }

    public int? ChangedBy { get; set; }

    public virtual Order? Order { get; set; }
}
