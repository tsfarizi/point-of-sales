using Pos.Web.Features.ProductCatalog.Core;

namespace Pos.Web.Features.ProductCatalog.Port;

public interface IProductRepository
{
    Task<Product?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<List<Product>> GetAllAsync(string? searchTerm = null, Guid? categoryId = null, CancellationToken ct = default);
    Task<Product?> GetBySkuAsync(string sku, CancellationToken ct = default);
    Task AddAsync(Product product, CancellationToken ct = default);
    Task UpdateAsync(Product product, CancellationToken ct = default);
    Task<bool> ExistsBySkuAsync(string sku, Guid? excludeId = null, CancellationToken ct = default);
}
