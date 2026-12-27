using TradeVibe.API.Models;

namespace TradeVibe.API.Dtos.Auth
{
    public class ProductDto
    {
        public string Sku { get; set; } = null!;

        public string ProductName { get; set; } = null!;

        public string? Description { get; set; }

        public string? ShortDescription { get; set; }

        public int? CategoryId { get; set; }

        public decimal BasePrice { get; set; }

        public decimal? DiscountPrice { get; set; }

        public int? StockQuantity { get; set; }

        public decimal? Weight { get; set; }

        public bool? IsFeatured { get; set; }
        public bool? IsActive { get; set; }

        public string? BrandName { get; set; }

        public virtual ICollection<ProductReview> ProductReviews { get; set; } = new List<ProductReview>();
    }
}
