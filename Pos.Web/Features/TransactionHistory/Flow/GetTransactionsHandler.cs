using Pos.Web.Features.TransactionHistory.Core;
using Pos.Web.Features.TransactionHistory.Port;

namespace Pos.Web.Features.TransactionHistory.Flow;

public sealed class GetTransactionsHandler
{
    private readonly ITransactionRecordRepository _repository;

    public GetTransactionsHandler(ITransactionRecordRepository repository)
    {
        _repository = repository;
    }

    public async Task<(List<TransactionRecord> Records, int TotalCount)> HandleAsync(GetTransactionsQuery query, CancellationToken ct = default)
    {
        var records = await _repository.GetAllAsync(
            query.StartDate,
            query.EndDate,
            query.SearchTerm,
            query.Page,
            query.PageSize,
            ct);

        var totalCount = await _repository.GetCountAsync(
            query.StartDate,
            query.EndDate,
            query.SearchTerm,
            ct);

        return (records, totalCount);
    }
}
