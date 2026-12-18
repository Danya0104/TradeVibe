using TradeVibe.API.Dtos;
using TradeVibe.API.Dtos.Common;
using TradeVibe.API.Dtos.Products;
using TradeVibe.API.Models;

namespace TradeVibe.API.Services.Interfaces;

public interface IProductService
{
    Task<IReadOnlyList<ProductDto>> GetActiveAsync(int take = 50, CancellationToken ct = default);
    Task<ProductDto> GetByIdAsync(int id, CancellationToken ct = default);

    Task<bool> CreateAsync(CreateProductDto dto, CancellationToken ct = default);
    Task<Product?> UpdateAsync(int id, UpdateProductDto dto, CancellationToken ct = default);

    Task<Result<bool>> DeleteAsync(int id, CancellationToken ct = default);
}