using System.ComponentModel.DataAnnotations.Schema;

namespace TradeVibe.API.Models;

public partial class Product : BaseModel
{
    public int ProductId { get; set; }

    public string Sku { get; set; } = null!;

    public string ProductName { get; set; } = null!;

    public string? Description { get; set; }

    public string? ShortDescription { get; set; }

    public int? CategoryId { get; set; }

    public int? BrandId { get; set; }

    public decimal BasePrice { get; set; }

    public decimal? DiscountPrice { get; set; }

    public int? StockQuantity { get; set; }

    public decimal? Weight { get; set; }

    public bool? IsFeatured { get; set; }

    public virtual Brand? Brand { get; set; }

    public virtual ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();

    public virtual Category? Category { get; set; }

    public int SubcategoryId { get; set; }
    // Many-to-One: A Product belongs to one Subcategory
    [ForeignKey("SubcategoryId")]
    [InverseProperty("Products")]
    public virtual Subcategory Subcategory { get; set; } = null!;

    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

    public virtual ICollection<ProductAttribute> ProductAttributes { get; set; } = new List<ProductAttribute>();

    public virtual ICollection<ProductImage> ProductImages { get; set; } = new List<ProductImage>();

    public virtual ICollection<ProductReview> ProductReviews { get; set; } = new List<ProductReview>();

    public virtual ICollection<ProductVariant> ProductVariants { get; set; } = new List<ProductVariant>();

    public virtual ICollection<ProductViewHistory> ProductViewHistories { get; set; } = new List<ProductViewHistory>();
    public virtual ICollection<ProductCategory> ProductCategories { get; set; } = new List<ProductCategory>();
    public virtual ICollection<Wishlist> Wishlists { get; set; } = new List<Wishlist>();
    public virtual ICollection<InvoiceItem> InvoiceItems { get; set; } = new List<InvoiceItem>();

}
