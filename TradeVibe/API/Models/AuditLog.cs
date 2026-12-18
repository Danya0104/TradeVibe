using System;
using System.Collections.Generic;

namespace TradeVibe.API.Models;

public partial class AuditLog : BaseModel
{
    public long AuditId { get; set; }

    public int? UserId { get; set; }

    public string? Action { get; set; }

    public string? EntityName { get; set; }

    public string? EntityId { get; set; }

    public string? OldValues { get; set; }

    public string? NewValues { get; set; }

    public string? Ipaddress { get; set; }

}
