using System;
using System.Collections.Generic;

namespace TradeVibe.API.Models;

public partial class Banner : BaseModel
{
    public int BannerId { get; set; }

    public string? Title { get; set; }

    public string? ImageUrl { get; set; }

    public string? LinkUrl { get; set; }

    public int? DisplayOrder { get; set; }


    public DateTime? StartDate { get; set; }

    public DateTime? EndDate { get; set; }
}
