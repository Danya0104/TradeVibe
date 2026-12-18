using System;
using System.Collections.Generic;

namespace TradeVibe.API.Models;

public partial class Address : BaseModel
{
    public int AddressId { get; set; }

    public int? UserId { get; set; }

    public string? AddressType { get; set; }

    public string? FlatNumber { get; set; }

    public string? HouseNumber { get; set; }

    public string? Street { get; set; }

    public string? City { get; set; }

    public string? State { get; set; }

    public string? PostalCode { get; set; }

    public string? Country { get; set; }

    public bool? IsDefault { get; set; }

    public int? CustomerId { get; set; }

    public virtual ICollection<Order> OrderBillingAddresses { get; set; } = new List<Order>();

    public virtual ICollection<Order> OrderShippingAddresses { get; set; } = new List<Order>();

    public virtual User? User { get; set; }
}
