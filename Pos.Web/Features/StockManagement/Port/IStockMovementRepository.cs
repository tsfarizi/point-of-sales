using Pos.Web.Features.StockManagement.Core;

namespace Pos.Web.Features.StockManagement.Port;

public interface IStockMovementRepository
{
    Task<List<StockMovement>> GetByStockIdAsync(Guid stockId, CancellationToken ct = default);
    Task AddAsync(StockMovement movement, CancellationToken ct = default);
}
