using Moq;
using Pos.Web.Features.PointOfSale.Core;
using Pos.Web.Features.PointOfSale.Flow;
using Pos.Web.Features.TransactionHistory.Core;
using Pos.Web.Features.TransactionHistory.Flow;
using Pos.Web.Features.TransactionHistory.Port;

namespace Pos.Tests.Features.TransactionHistory.Integration;

[Trait("Category", "TransactionHistory")]
public class TransactionRecordHandlerTests
{
    private readonly Mock<ITransactionRecordRepository> _repositoryMock;

    public TransactionRecordHandlerTests()
    {
        _repositoryMock = new Mock<ITransactionRecordRepository>();
    }

    [Fact]
    public async Task HandleTransactionCompleted_CreatesRecordWithCorrectFields()
    {
        var handler = new HandleTransactionCompleted(_repositoryMock.Object);
        var eventId = Guid.NewGuid();
        var occurredAt = DateTime.UtcNow;

        var @event = new TransactionCompletedEvent(
            TransactionId: eventId,
            TransactionNumber: "TRX-20250115-0001",
            TotalAmount: 150000m,
            AmountPaid: 200000m,
            ChangeAmount: 50000m,
            PaymentMethod: PaymentMethod.Cash,
            ItemCount: 3
        )
        {
            OccurredAt = occurredAt
        };

        await handler.HandleAsync(@event);

        _repositoryMock.Verify(r => r.AddAsync(
            It.Is<TransactionRecord>(record =>
                record.OriginalTransactionId == eventId &&
                record.TransactionNumber == "TRX-20250115-0001" &&
                record.TotalAmount == 150000m &&
                record.AmountPaid == 200000m &&
                record.ChangeAmount == 50000m &&
                record.PaymentMethod == "Cash" &&
                record.ItemCount == 3 &&
                record.TransactionDate == occurredAt
            ),
            It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task HandleTransactionCompleted_PaymentMethodConvertedToString()
    {
        var handler = new HandleTransactionCompleted(_repositoryMock.Object);

        var @event = new TransactionCompletedEvent(
            TransactionId: Guid.NewGuid(),
            TransactionNumber: "TRX-20250115-0002",
            TotalAmount: 100000m,
            AmountPaid: 100000m,
            ChangeAmount: 0m,
            PaymentMethod: PaymentMethod.CreditCard,
            ItemCount: 1
        );

        await handler.HandleAsync(@event);

        _repositoryMock.Verify(r => r.AddAsync(
            It.Is<TransactionRecord>(record =>
                record.PaymentMethod == "CreditCard"
            ),
            It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task GetTransactionsHandler_ReturnsRecordsAndCount()
    {
        var records = new List<TransactionRecord>
        {
            new() { Id = Guid.NewGuid(), TransactionNumber = "TRX-001", TotalAmount = 100000m, TransactionDate = DateTime.UtcNow },
            new() { Id = Guid.NewGuid(), TransactionNumber = "TRX-002", TotalAmount = 200000m, TransactionDate = DateTime.UtcNow }
        };

        _repositoryMock
            .Setup(r => r.GetAllAsync(null, null, null, 1, 20, It.IsAny<CancellationToken>()))
            .ReturnsAsync(records);
        _repositoryMock
            .Setup(r => r.GetCountAsync(null, null, null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(2);

        var handler = new GetTransactionsHandler(_repositoryMock.Object);
        var (resultRecords, totalCount) = await handler.HandleAsync(new GetTransactionsQuery());

        Assert.Equal(2, resultRecords.Count);
        Assert.Equal(2, totalCount);
    }

    [Fact]
    public async Task GetTransactionsHandler_PassesFiltersToRepository()
    {
        var startDate = new DateTime(2025, 1, 1);
        var endDate = new DateTime(2025, 1, 31);

        _repositoryMock
            .Setup(r => r.GetAllAsync(startDate, endDate, "TRX", 2, 10, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<TransactionRecord>());
        _repositoryMock
            .Setup(r => r.GetCountAsync(startDate, endDate, "TRX", It.IsAny<CancellationToken>()))
            .ReturnsAsync(0);

        var handler = new GetTransactionsHandler(_repositoryMock.Object);
        await handler.HandleAsync(new GetTransactionsQuery(startDate, endDate, "TRX", 2, 10));

        _repositoryMock.Verify(r => r.GetAllAsync(startDate, endDate, "TRX", 2, 10, It.IsAny<CancellationToken>()), Times.Once);
        _repositoryMock.Verify(r => r.GetCountAsync(startDate, endDate, "TRX", It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task GetTransactionDetailHandler_ReturnsRecord()
    {
        var id = Guid.NewGuid();
        var record = new TransactionRecord { Id = id, TransactionNumber = "TRX-001" };

        _repositoryMock
            .Setup(r => r.GetByIdAsync(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(record);

        var handler = new GetTransactionDetailHandler(_repositoryMock.Object);
        var result = await handler.HandleAsync(new GetTransactionDetailQuery(id));

        Assert.NotNull(result);
        Assert.Equal(id, result.Id);
    }

    [Fact]
    public async Task GetTransactionDetailHandler_RecordNotFound_ReturnsNull()
    {
        _repositoryMock
            .Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((TransactionRecord?)null);

        var handler = new GetTransactionDetailHandler(_repositoryMock.Object);
        var result = await handler.HandleAsync(new GetTransactionDetailQuery(Guid.NewGuid()));

        Assert.Null(result);
    }

    [Fact]
    public async Task GetDailyReportHandler_CallsRepositoryForDateAndUsesReportRules()
    {
        var date = new DateTime(2025, 1, 15);
        var records = new List<TransactionRecord>
        {
            new() { Id = Guid.NewGuid(), TotalAmount = 100000m, PaymentMethod = "Cash", TransactionDate = date, Items = new List<TransactionRecordItem>() },
            new() { Id = Guid.NewGuid(), TotalAmount = 200000m, PaymentMethod = "Cash", TransactionDate = date, Items = new List<TransactionRecordItem>() }
        };

        _repositoryMock
            .Setup(r => r.GetByDateAsync(date, It.IsAny<CancellationToken>()))
            .ReturnsAsync(records);

        var handler = new GetDailyReportHandler(_repositoryMock.Object);
        var result = await handler.HandleAsync(new GetDailyReportQuery(date));

        Assert.Equal(date, result.Date);
        Assert.Equal(300000m, result.TotalSales);
        Assert.Equal(2, result.TotalTransactions);
        Assert.Equal(150000m, result.AverageTransactionValue);
        Assert.Single(result.PaymentMethodBreakdown);
        Assert.Equal(300000m, result.PaymentMethodBreakdown["Cash"]);
    }

    [Fact]
    public async Task GetDailyReportHandler_EmptyRecords_ReturnsZeroedReport()
    {
        var date = new DateTime(2025, 1, 15);

        _repositoryMock
            .Setup(r => r.GetByDateAsync(date, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<TransactionRecord>());

        var handler = new GetDailyReportHandler(_repositoryMock.Object);
        var result = await handler.HandleAsync(new GetDailyReportQuery(date));

        Assert.Equal(date, result.Date);
        Assert.Equal(0m, result.TotalSales);
        Assert.Equal(0, result.TotalTransactions);
        Assert.Equal(0m, result.AverageTransactionValue);
        Assert.Empty(result.TopProducts);
        Assert.Empty(result.PaymentMethodBreakdown);
    }
}
