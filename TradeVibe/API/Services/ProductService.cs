using Microsoft.EntityFrameworkCore;
using TradeVibe.API.Dtos;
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
                    Sku = p.Sku,
                    Name = p.ProductName,
                    ShortDescription = p.ShortDescription,
                    Description = p.Description,
                    Price = p.BasePrice,
                    DiscountPrice = p.DiscountPrice,
                    Stock = p.StockQuantity ?? 0,
                    Category = p.Category != null ? p.Category.Name : null,
                    CategoryId = p.CategoryId,
                    Brand = p.Brand != null ? p.Brand.BrandName : null,
                    BrandId = p.BrandId,
                    Weight = p.Weight,
                    IsFeatured = p.IsFeatured ?? false,
                    IsActive = p.IsActive ?? false,
                    CreatedAt = p.CreatedAt,

                    Images = p.ProductImages
                        .OrderBy(i => i.DisplayOrder ?? 0)
                        .Select(i => new ProductImageDto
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
                Sku = p.Sku,
                Name = p.ProductName,
                ShortDescription = p.ShortDescription,
                Description = p.Description,
                Price = p.BasePrice,
                DiscountPrice = p.DiscountPrice,
                Stock = p.StockQuantity ?? 0,
                Category = p.Category != null ? p.Category.Name : null,
                CategoryId = p.CategoryId,
                Brand = p.Brand != null ? p.Brand.BrandName : null,
                BrandId = p.BrandId,
                Weight = p.Weight,
                IsFeatured = p.IsFeatured ?? false,
                IsActive = p.IsActive ?? false,
                CreatedAt = p.CreatedAt,

                Images = p.ProductImages
                        .OrderBy(i => i.DisplayOrder ?? 0)
                        .Select(i => new ProductImageDto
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
                            ProductReviewId = r.ReviewId,
                            Rating = r.Rating ?? 0,
                            Title = r.Title,
                            Comment = r.Comment,
                            CreatedAt = r.CreatedAt
                        }).ToList()
            };

            return dto;
        }

        public async Task<bool> CreateAsync(CreateProductDto dto, CancellationToken ct = default)
        {
            // Check SKU uniqueness
            var skuExists = await _db.Products
                .AnyAsync(p => p.Sku == dto.SKU, ct);
            if (skuExists)
                throw new ArgumentException($"SKU '{dto.SKU}' already exists.");

            // Check category exists
            var categoryExists = await _db.Categories
                .AnyAsync(c => c.Id == dto.CategoryId, ct);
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

        public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
        {
            var product = await _db.Products.FirstOrDefaultAsync(p => p.ProductId == id, ct);
            if (product is null)
                return false;

            // Soft delete
            product.IsActive = false;
            product.UpdatedAt = DateTime.UtcNow;

            await _db.SaveChangesAsync(ct);

            _logger.LogInformation("Soft-deleted product {ProductId}", id);

            return true;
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

        public List<SearchComboBoxDto> GetSearchComboBoxDtos()
        {
            return new List<SearchComboBoxDto>()
            {
                new SearchComboBoxDto()
                {
                    PropertyTitle = nameof(Product.ProductName),
                    DisplayName = "Product Name"
                },
                new SearchComboBoxDto()
                {
                    PropertyTitle = "CategoryName",
                    DisplayName = "Category Name"
                },
                new SearchComboBoxDto()
                {
                    PropertyTitle = "SubcategoryName",
                    DisplayName = "Subcategory Name"
                }
            };
        }

        public List<SearchComboBoxDto> GetOrderByComboBoxDtos()
        {
            return new List<SearchComboBoxDto>()
            {
                new SearchComboBoxDto()
                {
                    PropertyTitle = nameof(Product.ProductName),
                    DisplayName = "Product Name"
                },
                new SearchComboBoxDto()
                {
                    PropertyTitle = "SubcategoryName",
                    DisplayName = "Subcategory Name"
                },
                new SearchComboBoxDto()
                {
                    PropertyTitle = "CategoryName",
                    DisplayName = "Category Name"
                }
            };
        }

        public async Task<List<ProductDto>> FilterProductsAsync(
         string searchString,
         string? searchProperty,
         string? sortProperty,
         decimal? fromPrice,
         decimal? ToPrice,
         string? categoryCode,
         string? subcategoryCode,
         int? minRating,
         bool sortAscending = false)
        {

            var filteredResult = _db.Products.AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {

                switch (searchProperty)
                {
                    case nameof(Product.ProductName):
                        filteredResult = filteredResult.Where(item => item.ProductName.ToLower().Contains(searchString.ToLower()));
                        break;
                    case "CategoryName":
                        filteredResult = filteredResult.Where(item => item.Category.Name.ToLower().Contains(searchString.ToLower()));
                        break;
                }

                if (searchProperty == null)
                {
                    filteredResult = filteredResult.Where(n =>
                                n.ProductName.ToLower().Contains(searchString.ToLower()) ||
                                n.Description.ToLower().Contains(searchString.ToLower()) ||
                                n.ShortDescription.ToLower().Contains(searchString.ToLower())
                        )
                        .AsQueryable();
                }
            }

            if (fromPrice.HasValue)
            {
                filteredResult = filteredResult.Where(item => item.BasePrice >= fromPrice.Value);
            }

            if (ToPrice.HasValue)
            {
                filteredResult = filteredResult.Where(item => item.BasePrice <= ToPrice.Value);
            }

            if (!string.IsNullOrEmpty(categoryCode))
                filteredResult = filteredResult.Where(p => p.ProductCategories.Any(pc => pc.Category.Code == categoryCode && pc.IsActive));

            if (!string.IsNullOrEmpty(subcategoryCode))
                filteredResult = filteredResult.Where(p => p.ProductCategories.Any(pc => pc.Category.Subcategories.Any(sc => sc.Code.Contains(subcategoryCode) && sc.IsActive == true)));

            if (minRating.HasValue)
                filteredResult = filteredResult.Where(item => item.ProductReviews.ToList().Sum(r => r.Rating) >= minRating);


            if (!string.IsNullOrEmpty(sortProperty))
            {
                switch (sortProperty)
                {
                    case "CategoryName":
                        filteredResult = sortAscending ? filteredResult.OrderBy(item => item.ProductCategories.First().Category.Name) : filteredResult.OrderByDescending(item => item.ProductCategories.First().Category.Name);
                        break;
                    case nameof(Product.ProductName):
                        filteredResult = sortAscending ? filteredResult.OrderBy(item => item.ProductName) : filteredResult.OrderByDescending(item => item.ProductName);
                        break;
                    case "SubcategoryName":
                        filteredResult = sortAscending ? filteredResult.OrderBy(item => item.ProductCategories.First().Category.Name) : filteredResult.OrderByDescending(item => item.ProductCategories.First().Category.Name);
                        break;
                }
            }
            else
            {
                filteredResult = filteredResult.OrderByDescending(p => p.ProductReviews.Sum(r => r.Rating));
            }

            return filteredResult.Select(p => new ProductDto
            {
                ProductId = p.ProductId,
                Sku = p.Sku,
                Name = p.ProductName,
                ShortDescription = p.ShortDescription,
                Description = p.Description,
                Price = p.BasePrice,
                DiscountPrice = p.DiscountPrice,
                Stock = p.StockQuantity ?? 0,
                Category = p.Category != null ? p.Category.Name : null,
                CategoryId = p.CategoryId,
                Brand = p.Brand != null ? p.Brand.BrandName : null,
                BrandId = p.BrandId,
                Weight = p.Weight,
                IsFeatured = p.IsFeatured ?? false,
                IsActive = p.IsActive ?? false,
                CreatedAt = p.CreatedAt,

                Images = p.ProductImages
                        .OrderBy(i => i.DisplayOrder ?? 0)
                        .Select(i => new ProductImageDto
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
                            ProductReviewId = r.ReviewId,
                            Rating = r.Rating ?? 0,
                            Title = r.Title,
                            Comment = r.Comment,
                            CreatedAt = r.CreatedAt
                        }).ToList()
            }).ToList();
        }
    }
}