namespace TradeVibe.API.Models;

public partial class Payment : BaseModel
{
    public int PaymentId { get; set; }

    public int? OrderId { get; set; }

    public string? PaymentMethod { get; set; }

    public string? TransactionId { get; set; }

    public decimal? Amount { get; set; }

    public string? Currency { get; set; }

    public string? Status { get; set; }

    public DateTime? PaidAt { get; set; }

    public virtual Order? Order { get; set; }

    public virtual ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();

}
