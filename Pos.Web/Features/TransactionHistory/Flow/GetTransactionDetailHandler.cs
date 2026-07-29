using Pos.Web.Features.TransactionHistory.Core;
using Pos.Web.Features.TransactionHistory.Port;

namespace Pos.Web.Features.TransactionHistory.Flow;

public sealed class GetTransactionDetailHandler
{
    private readonly ITransactionRecordRepository _repository;

    public GetTransactionDetailHandler(ITransactionRecordRepository repository)
    {
        _repository = repository;
    }

    public async Task<TransactionRecord?> HandleAsync(GetTransactionDetailQuery query, CancellationToken ct = default)
    {
        return await _repository.GetByIdAsync(query.TransactionRecordId, ct);
    }
}
