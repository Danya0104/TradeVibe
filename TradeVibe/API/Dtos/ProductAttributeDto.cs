using System.ComponentModel.DataAnnotations;

namespace TradeVibe.API.Dtos
{
    public class ProductAttributeDto
    {
        [Required]
        [MaxLength(100)]
        public string AttributeName { get; set; } = null!;

        [Required]
        [MaxLength(200)]
        public string AttributeValue { get; set; } = null!;

        [Range(0, 999999999)]
        public decimal AdditionalPrice { get; set; } = 0;

        [Range(0, int.MaxValue)]
        public int StockQuantity { get; set; } = 0;
    }
}
