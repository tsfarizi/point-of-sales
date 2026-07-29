using Pos.Web.Features.PointOfSale.Core;
using Pos.Web.Features.PointOfSale.Port;

namespace Pos.Web.Features.PointOfSale.Flow;

public sealed class RemoveFromCartHandler
{
    private readonly ITransactionRepository _transactionRepository;

    public RemoveFromCartHandler(ITransactionRepository transactionRepository)
    {
        _transactionRepository = transactionRepository;
    }

    public async Task<Transaction?> HandleAsync(RemoveFromCartCommand command, CancellationToken ct = default)
    {
        var errors = TransactionValidator.Validate(command);
        if (errors.Count > 0)
            return null;

        var transaction = await _transactionRepository.GetByIdAsync(command.TransactionId, ct);
        if (transaction is null || transaction.Status != TransactionStatus.Pending)
            return null;

        var item = transaction.Items.FirstOrDefault(i => i.ProductId == command.ProductId);
        if (item is null)
            return null;

        transaction.Items.Remove(item);

        RecalculateTotals(transaction);

        await _transactionRepository.UpdateAsync(transaction, ct);

        return transaction;
    }

    private static void RecalculateTotals(Transaction transaction)
    {
        transaction.SubTotal = POSRules.CalculateSubTotal(transaction.Items);
        transaction.TaxAmount = POSRules.CalculateTax(transaction.SubTotal);
        transaction.TotalAmount = POSRules.CalculateTotal(transaction.SubTotal, transaction.TaxAmount);
    }
}
