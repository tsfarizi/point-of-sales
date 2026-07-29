using Pos.Web.Features.StockManagement.Core;
using Pos.Web.Features.StockManagement.Port;

namespace Pos.Web.Features.StockManagement.Flow;

public sealed class GetStockHistoryHandler
{
    private readonly IStockMovementRepository _stockMovementRepository;

    public GetStockHistoryHandler(IStockMovementRepository stockMovementRepository)
    {
        _stockMovementRepository = stockMovementRepository;
    }

    public async Task<List<StockMovement>> HandleAsync(GetStockHistoryQuery query, CancellationToken ct = default)
    {
        return await _stockMovementRepository.GetByStockIdAsync(query.StockId, ct);
    }
}
