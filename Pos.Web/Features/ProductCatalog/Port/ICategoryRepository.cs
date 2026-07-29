using Pos.Web.Features.ProductCatalog.Core;

namespace Pos.Web.Features.ProductCatalog.Port;

public interface ICategoryRepository
{
    Task<Category?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<List<Category>> GetAllAsync(CancellationToken ct = default);
    Task AddAsync(Category category, CancellationToken ct = default);
}
