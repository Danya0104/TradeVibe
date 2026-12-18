using System;
using System.Collections.Generic;

namespace TradeVibe.API.Models;

public partial class Supplier : BaseModel
{
    public int SupplierId { get; set; }

    public string? SupplierName { get; set; }

    public string? ContactPerson { get; set; }

    public string? Email { get; set; }

    public string? Phone { get; set; }

    public string? Address { get; set; }
}
