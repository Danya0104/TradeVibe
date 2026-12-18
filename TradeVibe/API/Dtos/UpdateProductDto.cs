using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace TradeVibe.API.Dtos.Products
{
    public class UpdateProductDto
    {
        [MaxLength(50)]
        public string? Sku { get; set; }

        [MaxLength(200)]
        public string? ProductName { get; set; }

        [MaxLength(500)]
        public string? ShortDescription { get; set; }

        public string? Description { get; set; }

        [Range(0.01, 999999999)]
        public decimal? BasePrice { get; set; }

        [Range(0.01, 999999999)]
        public decimal? DiscountPrice { get; set; }

        public int? CategoryId { get; set; }
        public int? BrandId { get; set; }

        [Range(0, int.MaxValue)]
        public int? StockQuantity { get; set; }

        [Range(0, 10000)]
        public decimal? Weight { get; set; }

        public bool? IsFeatured { get; set; }
        public bool? IsActive { get; set; }

        public List<ProductImageDto>? Images { get; set; }
    }
}