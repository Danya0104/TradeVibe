using System.ComponentModel.DataAnnotations.Schema;
using TradeVibe.Models.Customization;

namespace TradeVibe.API.Models;

public partial class Notification : BaseModel
{
    public string? UserId { get; set; }
    public int? CustomerId { get; set; }

    public string Message { get; set; }

    public bool IsRead { get; set; }

    [InverseProperty("Notifications")]
    public virtual Customer? Customer { get; set; }
    [InverseProperty("Notifications")]
    public virtual ApplicationUser? User { get; set; }
}
