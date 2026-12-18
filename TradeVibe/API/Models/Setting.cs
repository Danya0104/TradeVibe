using System;
using System.Collections.Generic;

namespace TradeVibe.API.Models;

public partial class Setting : BaseModel
{
    public int SettingId { get; set; }

    public string? SettingKey { get; set; }

    public string? SettingValue { get; set; }

    public string? Description { get; set; }
}
