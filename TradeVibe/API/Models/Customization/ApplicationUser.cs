using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using TradeVibe.API.Models;

namespace TradeVibe.Models.Customization
{

    public class ApplicationUser : IdentityUser
    {

        [Display(Name = "Full Name")]
        public string? FullName { get; set; } = default!;

        [Display(Name = "First Name")]
        [Required]
        public string? FirstName { get; set; }

        [Display(Name = "Last Name")]
        [Required]
        public string? LastName { get; set; }

        [Display(Name = "Role")]
        [Required]
        public string? Role { get; set; }

        [Display(Name = "Is Admin")]
        public bool IsAdmin { get; set; }
        public bool IsActive { get; set; }
        public bool IsAuthenticated { get; set; }

        public DateTime DateCreated { get; set; } = DateTime.Now;
        public DateTime? DateUpdated { get; set; }
        public DateTime? DateDeleted { get; set; }

        public virtual ICollection<Address> Addresses { get; set; } = new List<Address>();

        public virtual ICollection<Cart> Carts { get; set; } = new List<Cart>();

        public virtual ICollection<Notification> Notifications { get; set; } = new List<Notification>();

        public virtual ICollection<Order> Orders { get; set; } = new List<Order>();

        public virtual ICollection<ProductReview> ProductReviews { get; set; } = new List<ProductReview>();

        public virtual ICollection<Return> Returns { get; set; } = new List<Return>();

        public virtual ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();

        public virtual ICollection<UserSession> UserSessions { get; set; } = new List<UserSession>();

        public virtual ICollection<Wishlist> Wishlists { get; set; } = new List<Wishlist>();
        public virtual ICollection<Customer> Customers { get; set; } = new List<Customer>();
    }
}
