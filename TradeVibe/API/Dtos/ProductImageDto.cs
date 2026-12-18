using System.ComponentModel.DataAnnotations;

namespace TradeVibe.API.Dtos
{
    public class ProductImageDto
    {
        [Required]
        [MaxLength(500)]
        public string ImageUrl { get; set; } = null!;

        [MaxLength(200)]
        public string? AltText { get; set; }

        public bool IsPrimary { get; set; } = false;

        public int DisplayOrder { get; set; } = 0;
        public int ProductImageId { get; internal set; }
    }

}
