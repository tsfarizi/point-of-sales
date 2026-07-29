using Pos.Web.Features.PointOfSale.Core;
using Pos.Web.Features.PointOfSale.Port;

namespace Pos.Web.Features.PointOfSale.Flow;

public sealed class GetCartHandler
{
    private readonly ITransactionRepository _transactionRepository;

    public GetCartHandler(ITransactionRepository transactionRepository)
    {
        _transactionRepository = transactionRepository;
    }

    public async Task<Transaction?> HandleAsync(GetCartQuery query, CancellationToken ct = default)
    {
        var transaction = await _transactionRepository.GetByIdAsync(query.TransactionId, ct);
        if (transaction is null)
            return null;

        transaction.SubTotal = POSRules.CalculateSubTotal(transaction.Items);
        transaction.TaxAmount = POSRules.CalculateTax(transaction.SubTotal);
        transaction.TotalAmount = POSRules.CalculateTotal(transaction.SubTotal, transaction.TaxAmount);

        return transaction;
    }
}
