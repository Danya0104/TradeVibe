using System;
using System.Collections.Generic;

namespace TradeVibe.API.Models;

public partial class EmailLog : BaseModel
{
    public int EmailLogId { get; set; }

    public string? RecipientEmail { get; set; }

    public string? Subject { get; set; }

    public string? Body { get; set; }

    public string? Status { get; set; }

    public DateTime? SentAt { get; set; }
}
