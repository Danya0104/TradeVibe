using System;
using System.Collections.Generic;

namespace TradeVibe.API.Dtos.Products
{
    public class ProductDto
    {
        public int ProductId { get; set; }
        public string? Sku { get; set; }
        public string? Name { get; set; }
        public string? ShortDescription { get; set; }
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public decimal? DiscountPrice { get; set; }
        public int Stock { get; set; }
        public string? Category { get; set; }
        public int? CategoryId { get; set; }
        public string? Brand { get; set; }
        public int? BrandId { get; set; }
        public decimal? Weight { get; set; }
        public bool IsFeatured { get; set; }
        public bool IsActive { get; set; }
        public DateTime? CreatedAt { get; set; }

        public List<ProductImageDto> Images { get; set; } = new();
        public List<ProductReviewDto> RecentReviews { get; set; } = new();
    }
}