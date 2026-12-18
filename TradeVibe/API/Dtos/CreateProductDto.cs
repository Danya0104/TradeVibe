using System.ComponentModel.DataAnnotations;

namespace TradeVibe.API.Dtos.Products
{
    public class CreateProductDto
    {
        [Required(ErrorMessage = "Category is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Invalid category.")]
        public int CategoryId { get; set; }

        [Required(ErrorMessage = "SKU is required.")]
        [MaxLength(50)]
        public string SKU { get; set; } = null!;

        [Required(ErrorMessage = "Product name is required.")]
        [MaxLength(200)]
        public string ProductName { get; set; } = null!;

        [MaxLength(500)]
        public string? ShortDescription { get; set; }

        public string? Description { get; set; }

        [Required]
        [Range(0.01, 999999999, ErrorMessage = "Price must be greater than 0.")]
        public decimal Price { get; set; }

        [Range(0.01, 999999999)]
        public decimal? DiscountPrice { get; set; }

        [Range(0, 999999999)]
        public decimal? CostPrice { get; set; }

        [Required]
        [Range(0, int.MaxValue, ErrorMessage = "Stock cannot be negative.")]
        public int StockQuantity { get; set; }

        [Range(0, int.MaxValue)]
        public int? ReorderLevel { get; set; }

        [MaxLength(100)]
        public string? Brand { get; set; }

        [Range(0, 10000)]
        public decimal? Weight { get; set; }

        public bool IsFeatured { get; set; } = false;

        public bool IsActive { get; set; } = true;

        // ---- Related collections ----

        public List<ProductImageDto> Images { get; set; } = new();

        public List<ProductAttributeDto> Attributes { get; set; } = new();
        public int? BrandId { get; internal set; }
    }
}