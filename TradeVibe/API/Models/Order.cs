using TradeVibe.Models.Customization;

namespace TradeVibe.API.Models;

public partial class Order : BaseModel
{
    public int OrderId { get; set; }

    public string OrderNumber { get; set; } = null!;

    public string? UserId { get; set; }

    public int? ShippingAddressId { get; set; }

    public int? BillingAddressId { get; set; }

    public decimal? SubTotal { get; set; }

    public decimal? TaxAmount { get; set; }

    public decimal? ShippingAmount { get; set; }

    public decimal? DiscountAmount { get; set; }

    public decimal? TotalAmount { get; set; }

    public string? OrderStatus { get; set; }

    public string? PaymentStatus { get; set; }

    public string? Notes { get; set; }

    public virtual Address? BillingAddress { get; set; }

    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

    public virtual ICollection<OrderStatusHistory> OrderStatusHistories { get; set; } = new List<OrderStatusHistory>();

    public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();

    public virtual ICollection<Return> Returns { get; set; } = new List<Return>();

    public virtual Address? ShippingAddress { get; set; }

    public virtual ApplicationUser? User { get; set; }
}
