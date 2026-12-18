using System;
using System.Collections.Generic;

namespace TradeVibe.API.Models;

public partial class UserSession
{
    public Guid SessionId { get; set; }

    public int? UserId { get; set; }

    public string? DeviceToken { get; set; }

    public string? DeviceType { get; set; }

    public string? RefreshToken { get; set; }

    public DateTime? ExpiresAt { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual User? User { get; set; }
}
