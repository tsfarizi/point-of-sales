using Moq;
using Pos.Core.Shared;
using Pos.Web.Features.StockManagement.Core;
using Pos.Web.Features.StockManagement.Flow;
using Pos.Web.Features.StockManagement.Port;

namespace Pos.Tests.Features.StockManagement.Integration;

public class StockHandlerTests
{
    private readonly Mock<IStockRepository> _stockRepositoryMock;
    private readonly Mock<IStockMovementRepository> _stockMovementRepositoryMock;
    private readonly Mock<IMessageBus> _messageBusMock;
    private readonly AdjustStockHandler _adjustHandler;

    public StockHandlerTests()
    {
        _stockRepositoryMock = new Mock<IStockRepository>();
        _stockMovementRepositoryMock = new Mock<IStockMovementRepository>();
        _messageBusMock = new Mock<IMessageBus>();
        _adjustHandler = new AdjustStockHandler(_stockRepositoryMock.Object, _stockMovementRepositoryMock.Object, _messageBusMock.Object);
    }

    [Fact]
    public async Task HandleAsync_ValidAdjustment_UpdatesStockAndPublishesEvent()
    {
        var stockId = Guid.NewGuid();
        var productId = Guid.NewGuid();
        var stock = new Stock
        {
            Id = stockId,
            ProductId = productId,
            Quantity = 10,
            MinimumQuantity = 5,
            LastUpdated = DateTime.UtcNow
        };

        _stockRepositoryMock
            .Setup(r => r.GetByIdAsync(stockId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(stock);

        var command = new AdjustStockCommand(stockId, MovementType.Restock, 5, "New shipment");

        var result = await _adjustHandler.HandleAsync(command);

        Assert.NotNull(result);
        Assert.Equal(15, result.Quantity);
        _stockRepositoryMock.Verify(r => r.UpdateAsync(It.IsAny<Stock>(), It.IsAny<CancellationToken>()), Times.Once);
        _stockMovementRepositoryMock.Verify(r => r.AddAsync(It.IsAny<StockMovement>(), It.IsAny<CancellationToken>()), Times.Once);
        _messageBusMock.Verify(
            m => m.PublishAsync(It.IsAny<StockAdjustedEvent>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task HandleAsync_AdjustmentWouldGoNegative_ReturnsNull()
    {
        var stockId = Guid.NewGuid();
        var stock = new Stock
        {
            Id = stockId,
            ProductId = Guid.NewGuid(),
            Quantity = 3,
            MinimumQuantity = 0,
            LastUpdated = DateTime.UtcNow
        };

        _stockRepositoryMock
            .Setup(r => r.GetByIdAsync(stockId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(stock);

        var command = new AdjustStockCommand(stockId, MovementType.Sale, 5, "Oversold");

        var result = await _adjustHandler.HandleAsync(command);

        Assert.Null(result);
        _stockRepositoryMock.Verify(r => r.UpdateAsync(It.IsAny<Stock>(), It.IsAny<CancellationToken>()), Times.Never);
        _messageBusMock.Verify(
            m => m.PublishAsync(It.IsAny<StockAdjustedEvent>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task HandleAsync_StockNotFound_ReturnsNull()
    {
        _stockRepositoryMock
            .Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Stock?)null);

        var command = new AdjustStockCommand(Guid.NewGuid(), MovementType.Adjustment, 5, "Adjust");

        var result = await _adjustHandler.HandleAsync(command);

        Assert.Null(result);
    }

    [Fact]
    public async Task HandleAsync_SaleDecrementCorrectly()
    {
        var stockId = Guid.NewGuid();
        var stock = new Stock
        {
            Id = stockId,
            ProductId = Guid.NewGuid(),
            Quantity = 20,
            MinimumQuantity = 5,
            LastUpdated = DateTime.UtcNow
        };

        _stockRepositoryMock
            .Setup(r => r.GetByIdAsync(stockId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(stock);

        var command = new AdjustStockCommand(stockId, MovementType.Sale, 7, "Customer purchase");

        var result = await _adjustHandler.HandleAsync(command);

        Assert.NotNull(result);
        Assert.Equal(13, result.Quantity);
    }

    [Fact]
    public async Task HandleAsync_AdjustmentBelowMinimum_PublishesDepletedEvent()
    {
        var stockId = Guid.NewGuid();
        var productId = Guid.NewGuid();
        var stock = new Stock
        {
            Id = stockId,
            ProductId = productId,
            Quantity = 5,
            MinimumQuantity = 5,
            LastUpdated = DateTime.UtcNow
        };

        _stockRepositoryMock
            .Setup(r => r.GetByIdAsync(stockId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(stock);

        var command = new AdjustStockCommand(stockId, MovementType.Sale, 2, "Sale");

        var result = await _adjustHandler.HandleAsync(command);

        Assert.NotNull(result);
        Assert.Equal(3, result.Quantity);
        Assert.True(result.Quantity < result.MinimumQuantity);
        _messageBusMock.Verify(
            m => m.PublishAsync(It.IsAny<StockDepletedEvent>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task HandleAsync_InvalidQuantityZero_ReturnsNull()
    {
        var command = new AdjustStockCommand(Guid.NewGuid(), MovementType.Adjustment, 0, "Zero");

        var result = await _adjustHandler.HandleAsync(command);

        Assert.Null(result);
        _stockRepositoryMock.Verify(
            r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }
}
