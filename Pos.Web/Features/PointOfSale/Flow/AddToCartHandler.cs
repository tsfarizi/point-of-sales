using Pos.Web.Features.PointOfSale.Core;
using Pos.Web.Features.PointOfSale.Port;
using Pos.Web.Features.ProductCatalog.Port;
using Pos.Web.Features.StockManagement.Port;

namespace Pos.Web.Features.PointOfSale.Flow;

public sealed class AddToCartHandler
{
    private readonly ITransactionRepository _transactionRepository;
    private readonly IProductRepository _productRepository;
    private readonly IStockRepository _stockRepository;

    public AddToCartHandler(
        ITransactionRepository transactionRepository,
        IProductRepository productRepository,
        IStockRepository stockRepository)
    {
        _transactionRepository = transactionRepository;
        _productRepository = productRepository;
        _stockRepository = stockRepository;
    }

    public async Task<Transaction?> HandleAsync(AddToCartCommand command, CancellationToken ct = default)
    {
        var errors = TransactionValidator.Validate(command);
        if (errors.Count > 0)
            return null;

        var transaction = await _transactionRepository.GetByIdAsync(command.TransactionId, ct);
        if (transaction is null || transaction.Status != TransactionStatus.Pending)
            return null;

        var product = await _productRepository.GetByIdAsync(command.ProductId, ct);
        if (product is null || !product.IsActive)
            return null;

        var stock = await _stockRepository.GetByProductIdAsync(command.ProductId, ct);
        if (stock is null)
            return null;

        var existingItem = transaction.Items.FirstOrDefault(i => i.ProductId == command.ProductId);
        var currentQuantity = existingItem?.Quantity ?? 0;
        var requestedTotal = currentQuantity + command.Quantity;

        if (stock.Quantity < requestedTotal)
            return null;

        if (existingItem is not null)
        {
            existingItem.Quantity = requestedTotal;
            existingItem.TotalPrice = existingItem.UnitPrice * requestedTotal;
        }
        else
        {
            var item = new TransactionItem
            {
                Id = Guid.NewGuid(),
                TransactionId = transaction.Id,
                ProductId = product.Id,
                ProductName = product.Name,
                ProductSku = product.Sku,
                Quantity = command.Quantity,
                UnitPrice = product.Price,
                TotalPrice = product.Price * command.Quantity
            };
            transaction.Items.Add(item);
        }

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
