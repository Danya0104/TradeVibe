using System;

namespace TradeVibe.API.Dtos.Products
{
    public class ProductReviewDto
    {
        public int ProductReviewId { get; set; }
        public int Rating { get; set; }
        public string? Title { get; set; }
        public string? Comment { get; set; }
        public DateTime? CreatedAt { get; set; }
        public string? UserName { get; set; }
    }
}