using Pos.Core.Shared;
using Pos.Web.Features.PointOfSale.Core;
using Pos.Web.Features.PointOfSale.Port;
using Pos.Web.Features.StockManagement.Core;
using Pos.Web.Features.StockManagement.Port;

namespace Pos.Web.Features.PointOfSale.Flow;

public sealed class CompleteTransactionHandler
{
    private readonly ITransactionRepository _transactionRepository;
    private readonly IStockRepository _stockRepository;
    private readonly IPaymentProcessor _paymentProcessor;
    private readonly IMessageBus _messageBus;

    public CompleteTransactionHandler(
        ITransactionRepository transactionRepository,
        IStockRepository stockRepository,
        IPaymentProcessor paymentProcessor,
        IMessageBus messageBus)
    {
        _transactionRepository = transactionRepository;
        _stockRepository = stockRepository;
        _paymentProcessor = paymentProcessor;
        _messageBus = messageBus;
    }

    public async Task<Transaction?> HandleAsync(CompleteTransactionCommand command, CancellationToken ct = default)
    {
        var errors = TransactionValidator.Validate(command);
        if (errors.Count > 0)
            return null;

        var transaction = await _transactionRepository.GetByIdAsync(command.TransactionId, ct);
        if (transaction is null)
            return null;

        transaction.PaymentMethod = command.PaymentMethod;
        transaction.AmountPaid = command.AmountPaid;

        if (!POSRules.CanCompleteTransaction(transaction))
            return null;

        foreach (var item in transaction.Items)
        {
            var stock = await _stockRepository.GetByProductIdAsync(item.ProductId, ct);
            if (stock is null || stock.Quantity < item.Quantity)
                return null;

            stock.Quantity -= item.Quantity;
            stock.LastUpdated = DateTime.UtcNow;
            await _stockRepository.UpdateAsync(stock, ct);
        }

        var paymentResult = await _paymentProcessor.ProcessAsync(command.PaymentMethod, transaction.TotalAmount, ct);
        if (!paymentResult.Success)
            return null;

        transaction.ChangeAmount = POSRules.CalculateChange(transaction.AmountPaid, transaction.TotalAmount);
        transaction.Status = TransactionStatus.Completed;
        transaction.CompletedAt = DateTime.UtcNow;

        await _transactionRepository.UpdateAsync(transaction, ct);

        await _messageBus.PublishAsync(new TransactionCompletedEvent(
            transaction.Id,
            transaction.TransactionNumber,
            transaction.TotalAmount,
            transaction.AmountPaid,
            transaction.ChangeAmount,
            transaction.PaymentMethod,
            transaction.Items.Count
        ), ct);

        return transaction;
    }
}
