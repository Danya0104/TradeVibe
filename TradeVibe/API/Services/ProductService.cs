using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TradeVibe.API.Dtos;
using TradeVibe.API.Dtos.Common;
using TradeVibe.API.Dtos.Products;
using TradeVibe.API.Models;
using TradeVibe.API.Services.Interfaces;
using TradeVibe.Data;

namespace TradeVibe.API.Services
{
    public class ProductService : IProductService
    {
        private readonly AppDbContext _db;
        private readonly ILogger<ProductService> _logger;

        public ProductService(AppDbContext db, ILogger<ProductService> logger)
        {
            _db = db;
            _logger = logger;
        }

        public async Task<IReadOnlyList<ProductDto>> GetActiveAsync(int take = 50, CancellationToken ct = default)
        {
            take = Math.Clamp(take, 1, 200);

            return await _db.Products
                .AsNoTracking()
                .Where(p => p.IsActive == true)
                .OrderByDescending(p => p.CreatedAt)
                .Take(take)
                .Select(p => new ProductDto
                {
                    ProductId = p.ProductId,
                    Name = p.ProductName,
                    Description = p.Description,
                    Price = p.BasePrice,
                    Stock = p.StockQuantity ?? 0,
                    Category = p.Category != null ? p.Category.CategoryName : null,
                    IsActive = p.IsActive ?? false,
                    CreatedAt = p.CreatedAt,

                    Images = p.ProductImages.Select(i => new ProductImageDto
                    {
                        ProductImageId = i.ImageId,
                        ImageUrl = i.ImageUrl,
                        AltText = i.AltText,
                        IsPrimary = i.IsPrimary ?? false,
                        DisplayOrder = i.DisplayOrder ?? 0
                    }).ToList(),

                    RecentReviews = p.ProductReviews
                        .OrderByDescending(r => r.CreatedAt)
                        .Take(5)
                        .Select(r => new ProductReviewDto   // ✅ FIXED: was ProductImageDto
                        {
                            ProductReviewId = r.ReviewId,
                            Rating = r.Rating ?? 0,
                            Title = r.Title,
                            Comment = r.Comment,
                            CreatedAt = r.CreatedAt
                        }).ToList()
                })
                .ToListAsync(ct);
        }
        public async Task<ProductDto?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            var p = await _db.Products
                .AsNoTracking()
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .Include(p => p.ProductImages)
                .Include(p => p.ProductReviews)
                .FirstOrDefaultAsync(p => p.ProductId == id, ct);

            if (p is null) return null;

            var dto = new ProductDto
            {
                ProductId = p.ProductId,
                Name = p.ProductName,
                Description = p.Description,
                Price = p.BasePrice,
                Stock = p.StockQuantity ?? 0,
                Category = p.Category != null ? p.Category.CategoryName : null,
                IsActive = p.IsActive ?? false,
                CreatedAt = p.CreatedAt,

                Images = p.ProductImages.Select(i => new ProductImageDto
                {
                    ProductImageId = i.ImageId,
                    ImageUrl = i.ImageUrl,
                    AltText = i.AltText,
                    IsPrimary = i.IsPrimary ?? false,
                    DisplayOrder = i.DisplayOrder ?? 0
                }).ToList(),

                RecentReviews = p.ProductReviews
                        .OrderByDescending(r => r.CreatedAt)
                        .Take(5)
                        .Select(r => new ProductReviewDto
                        {
                            ProductReviewId = r.ReviewId, // Adjust to your actual DB property
                            Rating = r.Rating ?? 0,
                            Title = r.Title,
                            Comment = r.Comment,
                            CreatedAt = r.CreatedAt
                        }).ToList()
            };

            return dto;
        }

        [HttpPost]
        [Authorize(Policy = "AdminOnly")]
        public async Task<bool> CreateAsync(CreateProductDto dto, CancellationToken ct = default)
        {
            // Check SKU uniqueness
            var skuExists = await _db.Products
                .AnyAsync(p => p.Sku == dto.SKU, ct);
            if (skuExists)
                throw new ArgumentException($"SKU '{dto.SKU}' already exists.");

            // Check category exists
            var categoryExists = await _db.Categories
                .AnyAsync(c => c.CategoryId == dto.CategoryId, ct);
            if (!categoryExists)
                throw new ArgumentException($"Category {dto.CategoryId} not found.");

            var product = new Product
            {
                Sku = dto.SKU,
                ProductName = dto.ProductName,
                ShortDescription = dto.ShortDescription,
                Description = dto.Description,
                BasePrice = (decimal)dto.CostPrice,
                DiscountPrice = dto.DiscountPrice,
                CategoryId = dto.CategoryId,
                BrandId = dto.BrandId,
                StockQuantity = dto.StockQuantity,
                Weight = dto.Weight,
                IsFeatured = dto.IsFeatured,
                IsActive = dto.IsActive,
                CreatedAt = DateTime.UtcNow
            };

            if (dto.Images?.Any() == true)
            {
                product.ProductImages = dto.Images.Select((img, idx) => new ProductImage
                {
                    ImageUrl = img.ImageUrl,
                    AltText = img.AltText,
                    IsPrimary = img.IsPrimary || idx == 0,
                    DisplayOrder = img.DisplayOrder
                }).ToList();
            }

            _db.Products.Add(product);
            var rows = await _db.SaveChangesAsync(ct);

            _logger.LogInformation("Created product {ProductId} ({Name})", product.ProductId, product.ProductName);

            return rows > 0;
        }
        public async Task<Product?> UpdateAsync(int id, UpdateProductDto dto, CancellationToken ct = default)
        {
            var product = await _db.Products.FirstOrDefaultAsync(p => p.ProductId == id, ct);
            if (product is null)
                return product;

            ApplyTo(dto, product);

            product.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync(ct);

            _logger.LogInformation("Updated product {ProductId}", id);

            return product;
        }

        public async Task<Result<bool>> DeleteAsync(int id, CancellationToken ct = default)
        {
            var product = await _db.Products.FirstOrDefaultAsync(p => p.ProductId == id, ct);
            if (product is null)
                return Result<bool>.NotFound($"Product {id} not found.");

            // Soft delete
            product.IsActive = false;
            product.UpdatedAt = DateTime.UtcNow;

            await _db.SaveChangesAsync(ct);

            _logger.LogInformation("Soft-deleted product {ProductId}", id);

            return Result<bool>.Ok(true);
        }

        public void ApplyTo(UpdateProductDto dto, Product p)
        {
            if (dto.Sku is not null) p.Sku = dto.Sku;
            if (dto.ProductName is not null) p.ProductName = dto.ProductName;
            if (dto.Description is not null) p.Description = dto.Description;
            if (dto.ShortDescription is not null) p.ShortDescription = dto.ShortDescription;
            if (dto.CategoryId is not null) p.CategoryId = dto.CategoryId;
            if (dto.BrandId is not null) p.BrandId = dto.BrandId;
            if (dto.BasePrice is not null) p.BasePrice = dto.BasePrice.Value;
            if (dto.DiscountPrice is not null) p.DiscountPrice = dto.DiscountPrice;
            if (dto.StockQuantity is not null) p.StockQuantity = dto.StockQuantity;
            if (dto.Weight is not null) p.Weight = dto.Weight;
            if (dto.IsFeatured is not null) p.IsFeatured = dto.IsFeatured;
            if (dto.IsActive is not null) p.IsActive = dto.IsActive;

            p.UpdatedAt = DateTime.UtcNow;
        }
    }
}