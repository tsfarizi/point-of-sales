using Moq;
using Pos.Core.Shared;
using Pos.Web.Features.PointOfSale.Core;
using Pos.Web.Features.PointOfSale.Flow;
using Pos.Web.Features.PointOfSale.Port;
using Pos.Web.Features.ProductCatalog.Core;
using Pos.Web.Features.ProductCatalog.Port;
using Pos.Web.Features.StockManagement.Core;
using Pos.Web.Features.StockManagement.Port;

namespace Pos.Tests.Features.PointOfSale.Integration;

public class TransactionHandlerTests
{
    private readonly Mock<ITransactionRepository> _transactionRepositoryMock;
    private readonly Mock<IProductRepository> _productRepositoryMock;
    private readonly Mock<IStockRepository> _stockRepositoryMock;
    private readonly Mock<IPaymentProcessor> _paymentProcessorMock;
    private readonly Mock<IMessageBus> _messageBusMock;
    private readonly CreateTransactionHandler _createHandler;
    private readonly AddToCartHandler _addToCartHandler;
    private readonly RemoveFromCartHandler _removeFromCartHandler;
    private readonly GetCartHandler _getCartHandler;
    private readonly CompleteTransactionHandler _completeHandler;

    public TransactionHandlerTests()
    {
        _transactionRepositoryMock = new Mock<ITransactionRepository>();
        _productRepositoryMock = new Mock<IProductRepository>();
        _stockRepositoryMock = new Mock<IStockRepository>();
        _paymentProcessorMock = new Mock<IPaymentProcessor>();
        _messageBusMock = new Mock<IMessageBus>();
        _createHandler = new CreateTransactionHandler(_transactionRepositoryMock.Object);
        _addToCartHandler = new AddToCartHandler(
            _transactionRepositoryMock.Object,
            _productRepositoryMock.Object,
            _stockRepositoryMock.Object);
        _removeFromCartHandler = new RemoveFromCartHandler(_transactionRepositoryMock.Object);
        _getCartHandler = new GetCartHandler(_transactionRepositoryMock.Object);
        _completeHandler = new CompleteTransactionHandler(
            _transactionRepositoryMock.Object,
            _stockRepositoryMock.Object,
            _paymentProcessorMock.Object,
            _messageBusMock.Object);
    }

    [Fact]
    public async Task CreateTransaction_ValidCommand_CreatesPendingTransaction()
    {
        var userId = Guid.NewGuid();
        var command = new CreateTransactionCommand(userId);

        var result = await _createHandler.HandleAsync(command);

        Assert.NotNull(result);
        Assert.Equal(TransactionStatus.Pending, result.Status);
        Assert.Equal(userId, result.UserId);
        Assert.StartsWith("TRX-", result.TransactionNumber);
        _transactionRepositoryMock.Verify(r => r.AddAsync(It.IsAny<Transaction>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task AddToCart_ProductExists_AddsItemToTransaction()
    {
        var transactionId = Guid.NewGuid();
        var productId = Guid.NewGuid();
        var transaction = CreatePendingTransaction(transactionId);
        var product = new Product { Id = productId, Name = "Test", Sku = "TST-001", Price = 15000, IsActive = true };
        var stock = new Stock { Id = Guid.NewGuid(), ProductId = productId, Quantity = 50 };

        SetupTransactionLookup(transactionId, transaction);
        _productRepositoryMock
            .Setup(r => r.GetByIdAsync(productId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(product);
        _stockRepositoryMock
            .Setup(r => r.GetByProductIdAsync(productId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(stock);

        var command = new AddToCartCommand(transactionId, productId, 2);
        var result = await _addToCartHandler.HandleAsync(command);

        Assert.NotNull(result);
        Assert.Single(result.Items);
        Assert.Equal(2, result.Items.First().Quantity);
        Assert.Equal(30000, result.Items.First().TotalPrice);
        Assert.Equal(30000, result.SubTotal);
    }

    [Fact]
    public async Task AddToCart_ProductNotFound_ReturnsNull()
    {
        var transactionId = Guid.NewGuid();
        var productId = Guid.NewGuid();
        var transaction = CreatePendingTransaction(transactionId);

        SetupTransactionLookup(transactionId, transaction);
        _productRepositoryMock
            .Setup(r => r.GetByIdAsync(productId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Product?)null);

        var command = new AddToCartCommand(transactionId, productId, 1);
        var result = await _addToCartHandler.HandleAsync(command);

        Assert.Null(result);
    }

    [Fact]
    public async Task AddToCart_InsufficientStock_ReturnsNull()
    {
        var transactionId = Guid.NewGuid();
        var productId = Guid.NewGuid();
        var transaction = CreatePendingTransaction(transactionId);
        var product = new Product { Id = productId, Name = "Test", Sku = "TST-001", Price = 15000, IsActive = true };
        var stock = new Stock { Id = Guid.NewGuid(), ProductId = productId, Quantity = 1 };

        SetupTransactionLookup(transactionId, transaction);
        _productRepositoryMock
            .Setup(r => r.GetByIdAsync(productId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(product);
        _stockRepositoryMock
            .Setup(r => r.GetByProductIdAsync(productId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(stock);

        var command = new AddToCartCommand(transactionId, productId, 5);
        var result = await _addToCartHandler.HandleAsync(command);

        Assert.Null(result);
    }

    [Fact]
    public async Task AddToCart_SameProductTwice_IncrementsQuantity()
    {
        var transactionId = Guid.NewGuid();
        var productId = Guid.NewGuid();
        var transaction = CreatePendingTransaction(transactionId);
        var product = new Product { Id = productId, Name = "Test", Sku = "TST-001", Price = 10000, IsActive = true };
        var stock = new Stock { Id = Guid.NewGuid(), ProductId = productId, Quantity = 100 };

        SetupTransactionLookup(transactionId, transaction);
        _productRepositoryMock
            .Setup(r => r.GetByIdAsync(productId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(product);
        _stockRepositoryMock
            .Setup(r => r.GetByProductIdAsync(productId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(stock);

        await _addToCartHandler.HandleAsync(new AddToCartCommand(transactionId, productId, 2));
        transaction = CreatePendingTransaction(transactionId);
        transaction.Items.Add(new TransactionItem
        {
            Id = Guid.NewGuid(),
            TransactionId = transactionId,
            ProductId = productId,
            ProductName = "Test",
            ProductSku = "TST-001",
            Quantity = 2,
            UnitPrice = 10000,
            TotalPrice = 20000
        });
        SetupTransactionLookup(transactionId, transaction);

        var result = await _addToCartHandler.HandleAsync(new AddToCartCommand(transactionId, productId, 3));

        Assert.NotNull(result);
        Assert.Single(result.Items);
        Assert.Equal(5, result.Items.First().Quantity);
    }

    [Fact]
    public async Task RemoveFromCart_ItemExists_RemovesItem()
    {
        var transactionId = Guid.NewGuid();
        var productId = Guid.NewGuid();
        var transaction = CreatePendingTransaction(transactionId);
        transaction.Items.Add(new TransactionItem
        {
            Id = Guid.NewGuid(),
            TransactionId = transactionId,
            ProductId = productId,
            ProductName = "Test",
            ProductSku = "TST-001",
            Quantity = 2,
            UnitPrice = 15000,
            TotalPrice = 30000
        });
        transaction.SubTotal = 30000;
        transaction.TaxAmount = 3300;
        transaction.TotalAmount = 33300;

        SetupTransactionLookup(transactionId, transaction);

        var command = new RemoveFromCartCommand(transactionId, productId);
        var result = await _removeFromCartHandler.HandleAsync(command);

        Assert.NotNull(result);
        Assert.Empty(result.Items);
        Assert.Equal(0, result.SubTotal);
    }

    [Fact]
    public async Task RemoveFromCart_ItemNotFound_ReturnsNull()
    {
        var transactionId = Guid.NewGuid();
        var transaction = CreatePendingTransaction(transactionId);

        SetupTransactionLookup(transactionId, transaction);

        var command = new RemoveFromCartCommand(transactionId, Guid.NewGuid());
        var result = await _removeFromCartHandler.HandleAsync(command);

        Assert.Null(result);
    }

    [Fact]
    public async Task CompleteTransaction_ValidPayment_CompletesTransaction()
    {
        var transactionId = Guid.NewGuid();
        var productId = Guid.NewGuid();
        var transaction = CreatePendingTransaction(transactionId);
        transaction.Items.Add(new TransactionItem
        {
            Id = Guid.NewGuid(),
            TransactionId = transactionId,
            ProductId = productId,
            ProductName = "Test",
            ProductSku = "TST-001",
            Quantity = 2,
            UnitPrice = 50000,
            TotalPrice = 100000
        });
        transaction.SubTotal = 100000;
        transaction.TaxAmount = 11000;
        transaction.TotalAmount = 111000;
        transaction.AmountPaid = 120000;

        var stock = new Stock { Id = Guid.NewGuid(), ProductId = productId, Quantity = 50 };
        SetupTransactionLookup(transactionId, transaction);
        _stockRepositoryMock
            .Setup(r => r.GetByProductIdAsync(productId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(stock);
        _paymentProcessorMock
            .Setup(p => p.ProcessAsync(PaymentMethod.Cash, 111000, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new PaymentResult(true, "CASH-REF-001"));

        var command = new CompleteTransactionCommand(transactionId, PaymentMethod.Cash, 120000);
        var result = await _completeHandler.HandleAsync(command);

        Assert.NotNull(result);
        Assert.Equal(TransactionStatus.Completed, result.Status);
        Assert.Equal(9000, result.ChangeAmount);
        Assert.NotNull(result.CompletedAt);
        _stockRepositoryMock.Verify(r => r.UpdateAsync(It.IsAny<Stock>(), It.IsAny<CancellationToken>()), Times.Once);
        _messageBusMock.Verify(
            m => m.PublishAsync(It.IsAny<TransactionCompletedEvent>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task CompleteTransaction_InsufficientStock_ReturnsNull()
    {
        var transactionId = Guid.NewGuid();
        var productId = Guid.NewGuid();
        var transaction = CreatePendingTransaction(transactionId);
        transaction.Items.Add(new TransactionItem
        {
            Id = Guid.NewGuid(),
            TransactionId = transactionId,
            ProductId = productId,
            ProductName = "Test",
            ProductSku = "TST-001",
            Quantity = 10,
            UnitPrice = 50000,
            TotalPrice = 500000
        });
        transaction.SubTotal = 500000;
        transaction.TaxAmount = 55000;
        transaction.TotalAmount = 555000;
        transaction.AmountPaid = 600000;

        var stock = new Stock { Id = Guid.NewGuid(), ProductId = productId, Quantity = 3 };
        SetupTransactionLookup(transactionId, transaction);
        _stockRepositoryMock
            .Setup(r => r.GetByProductIdAsync(productId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(stock);

        var command = new CompleteTransactionCommand(transactionId, PaymentMethod.Cash, 600000);
        var result = await _completeHandler.HandleAsync(command);

        Assert.Null(result);
    }

    [Fact]
    public async Task CompleteTransaction_PaymentFailed_ReturnsNull()
    {
        var transactionId = Guid.NewGuid();
        var productId = Guid.NewGuid();
        var transaction = CreatePendingTransaction(transactionId);
        transaction.Items.Add(new TransactionItem
        {
            Id = Guid.NewGuid(),
            TransactionId = transactionId,
            ProductId = productId,
            ProductName = "Test",
            ProductSku = "TST-001",
            Quantity = 1,
            UnitPrice = 50000,
            TotalPrice = 50000
        });
        transaction.SubTotal = 50000;
        transaction.TaxAmount = 5500;
        transaction.TotalAmount = 55500;
        transaction.AmountPaid = 60000;

        var stock = new Stock { Id = Guid.NewGuid(), ProductId = productId, Quantity = 50 };
        SetupTransactionLookup(transactionId, transaction);
        _stockRepositoryMock
            .Setup(r => r.GetByProductIdAsync(productId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(stock);
        _paymentProcessorMock
            .Setup(p => p.ProcessAsync(PaymentMethod.Cash, 55500, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new PaymentResult(false, string.Empty, "Payment declined"));

        var command = new CompleteTransactionCommand(transactionId, PaymentMethod.Cash, 60000);
        var result = await _completeHandler.HandleAsync(command);

        Assert.Null(result);
    }

    [Fact]
    public async Task GetCart_TransactionExists_ReturnsWithRecalculatedTotals()
    {
        var transactionId = Guid.NewGuid();
        var transaction = CreatePendingTransaction(transactionId);
        transaction.Items.Add(new TransactionItem
        {
            Id = Guid.NewGuid(),
            TransactionId = transactionId,
            ProductId = Guid.NewGuid(),
            ProductName = "Test",
            ProductSku = "TST-001",
            Quantity = 3,
            UnitPrice = 10000,
            TotalPrice = 30000
        });

        _transactionRepositoryMock
            .Setup(r => r.GetByIdAsync(transactionId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(transaction);

        var query = new GetCartQuery(transactionId);
        var result = await _getCartHandler.HandleAsync(query);

        Assert.NotNull(result);
        Assert.Equal(30000, result.SubTotal);
        Assert.Equal(3300, result.TaxAmount);
        Assert.Equal(33300, result.TotalAmount);
    }

    [Fact]
    public async Task GetCart_TransactionNotFound_ReturnsNull()
    {
        _transactionRepositoryMock
            .Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Transaction?)null);

        var query = new GetCartQuery(Guid.NewGuid());
        var result = await _getCartHandler.HandleAsync(query);

        Assert.Null(result);
    }

    private static Transaction CreatePendingTransaction(Guid transactionId)
    {
        return new Transaction
        {
            Id = transactionId,
            TransactionNumber = POSRules.GenerateTransactionNumber(),
            UserId = Guid.NewGuid(),
            Status = TransactionStatus.Pending,
            CreatedAt = DateTime.UtcNow
        };
    }

    private void SetupTransactionLookup(Guid transactionId, Transaction transaction)
    {
        _transactionRepositoryMock
            .Setup(r => r.GetByIdAsync(transactionId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(transaction);
    }
}
