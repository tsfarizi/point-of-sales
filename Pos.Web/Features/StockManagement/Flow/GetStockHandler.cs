using Pos.Web.Features.StockManagement.Core;
using Pos.Web.Features.StockManagement.Port;

namespace Pos.Web.Features.StockManagement.Flow;

public sealed class GetStockHandler
{
    private readonly IStockRepository _stockRepository;

    public GetStockHandler(IStockRepository stockRepository)
    {
        _stockRepository = stockRepository;
    }

    public async Task<List<Stock>> HandleAsync(GetStockQuery query, CancellationToken ct = default)
    {
        return await _stockRepository.GetAllAsync(query.LowStockOnly, ct);
    }
}
