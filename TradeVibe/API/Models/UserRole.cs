using TradeVibe.Models.Customization;

namespace TradeVibe.API.Models;

public partial class UserRole
{
    public int UserRoleId { get; set; }

    public string? UserId { get; set; }

    public int? RoleId { get; set; }

    public DateTime? AssignedAt { get; set; }

    public virtual Role? Role { get; set; }

    public virtual ApplicationUser? User { get; set; }
}
