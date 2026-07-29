using Pos.Web.Features.StockManagement.Core;

namespace Pos.Web.Features.StockManagement.Port;

public interface IStockRepository
{
    Task<Stock?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<Stock?> GetByProductIdAsync(Guid productId, CancellationToken ct = default);
    Task<List<Stock>> GetAllAsync(bool lowStockOnly = false, CancellationToken ct = default);
    Task AddAsync(Stock stock, CancellationToken ct = default);
    Task UpdateAsync(Stock stock, CancellationToken ct = default);
}
