using Pos.Core.Shared;
using Pos.Web.Features.StockManagement.Core;
using Pos.Web.Features.StockManagement.Port;

namespace Pos.Web.Features.StockManagement.Flow;

public sealed class AdjustStockHandler
{
    private readonly IStockRepository _stockRepository;
    private readonly IStockMovementRepository _stockMovementRepository;
    private readonly IMessageBus _messageBus;

    public AdjustStockHandler(IStockRepository stockRepository, IStockMovementRepository stockMovementRepository, IMessageBus messageBus)
    {
        _stockRepository = stockRepository;
        _stockMovementRepository = stockMovementRepository;
        _messageBus = messageBus;
    }

    public async Task<Stock?> HandleAsync(AdjustStockCommand command, CancellationToken ct = default)
    {
        var errors = StockValidator.Validate(command);
        if (errors.Count > 0)
            return null;

        var stock = await _stockRepository.GetByIdAsync(command.StockId, ct);
        if (stock is null)
            return null;

        var newQuantity = StockRules.CalculateNewQuantity(stock.Quantity, command.Quantity, command.Type);

        if (newQuantity < 0)
            return null;

        stock.Quantity = newQuantity;
        stock.LastUpdated = DateTime.UtcNow;

        await _stockRepository.UpdateAsync(stock, ct);

        var movement = new StockMovement
        {
            Id = Guid.NewGuid(),
            StockId = stock.Id,
            Type = command.Type,
            Quantity = command.Quantity,
            Reason = command.Reason,
            CreatedAt = DateTime.UtcNow
        };

        await _stockMovementRepository.AddAsync(movement, ct);

        await _messageBus.PublishAsync(new StockAdjustedEvent(stock.Id, stock.ProductId, command.Type, command.Quantity, newQuantity), ct);

        if (StockRules.IsLowStock(newQuantity, stock.MinimumQuantity))
        {
            await _messageBus.PublishAsync(new StockDepletedEvent(stock.Id, stock.ProductId), ct);
        }

        return stock;
    }
}
