using Pos.Web.Features.TransactionHistory.Core;

namespace Pos.Tests.Features.TransactionHistory.Unit;

[Trait("Category", "TransactionHistory")]
public class ReportRulesTests
{
    private static TransactionRecord CreateRecord(decimal totalAmount, DateTime date, string paymentMethod = "Cash", List<TransactionRecordItem>? items = null)
    {
        return new TransactionRecord
        {
            Id = Guid.NewGuid(),
            OriginalTransactionId = Guid.NewGuid(),
            TransactionNumber = $"TRX-{date:yyyyMMdd}-0001",
            TotalAmount = totalAmount,
            PaymentMethod = paymentMethod,
            ItemCount = items?.Count ?? 0,
            TransactionDate = date,
            Items = items ?? new List<TransactionRecordItem>()
        };
    }

    private static TransactionRecordItem CreateItem(string productName, int quantity, decimal unitPrice)
    {
        return new TransactionRecordItem
        {
            Id = Guid.NewGuid(),
            ProductName = productName,
            ProductSku = "SKU-001",
            Quantity = quantity,
            UnitPrice = unitPrice,
            TotalPrice = quantity * unitPrice
        };
    }

    [Fact]
    public void CalculateDailySales_SingleRecord_ReturnsTotalAmount()
    {
        var date = new DateTime(2025, 1, 15);
        var records = new List<TransactionRecord>
        {
            CreateRecord(100000m, date),
            CreateRecord(200000m, date)
        };

        var result = ReportRules.CalculateDailySales(records, date);

        Assert.Equal(300000m, result);
    }

    [Fact]
    public void CalculateDailySales_MixedDates_ReturnsOnlyMatchingDate()
    {
        var targetDate = new DateTime(2025, 1, 15);
        var otherDate = new DateTime(2025, 1, 16);
        var records = new List<TransactionRecord>
        {
            CreateRecord(100000m, targetDate),
            CreateRecord(200000m, otherDate)
        };

        var result = ReportRules.CalculateDailySales(records, targetDate);

        Assert.Equal(100000m, result);
    }

    [Fact]
    public void CalculateDailySales_EmptyRecords_ReturnsZero()
    {
        var records = new List<TransactionRecord>();
        var date = new DateTime(2025, 1, 15);

        var result = ReportRules.CalculateDailySales(records, date);

        Assert.Equal(0m, result);
    }

    [Fact]
    public void CalculateDailyTransactions_SingleDate_ReturnsCount()
    {
        var date = new DateTime(2025, 1, 15);
        var records = new List<TransactionRecord>
        {
            CreateRecord(100000m, date),
            CreateRecord(200000m, date),
            CreateRecord(300000m, date)
        };

        var result = ReportRules.CalculateDailyTransactions(records, date);

        Assert.Equal(3, result);
    }

    [Fact]
    public void CalculateDailyTransactions_MixedDates_ReturnsOnlyMatchingCount()
    {
        var targetDate = new DateTime(2025, 1, 15);
        var otherDate = new DateTime(2025, 1, 16);
        var records = new List<TransactionRecord>
        {
            CreateRecord(100000m, targetDate),
            CreateRecord(200000m, targetDate),
            CreateRecord(300000m, otherDate)
        };

        var result = ReportRules.CalculateDailyTransactions(records, targetDate);

        Assert.Equal(2, result);
    }

    [Fact]
    public void CalculateDailyTransactions_NoMatchingDate_ReturnsZero()
    {
        var records = new List<TransactionRecord>
        {
            CreateRecord(100000m, new DateTime(2025, 1, 15))
        };

        var result = ReportRules.CalculateDailyTransactions(records, new DateTime(2025, 2, 1));

        Assert.Equal(0, result);
    }

    [Fact]
    public void CalculateAverageTransactionValue_MultipleRecords_ReturnsAverage()
    {
        var date = new DateTime(2025, 1, 15);
        var records = new List<TransactionRecord>
        {
            CreateRecord(100000m, date),
            CreateRecord(200000m, date)
        };

        var result = ReportRules.CalculateAverageTransactionValue(records, date);

        Assert.Equal(150000m, result);
    }

    [Fact]
    public void CalculateAverageTransactionValue_SingleRecord_ReturnsThatAmount()
    {
        var date = new DateTime(2025, 1, 15);
        var records = new List<TransactionRecord>
        {
            CreateRecord(50000m, date)
        };

        var result = ReportRules.CalculateAverageTransactionValue(records, date);

        Assert.Equal(50000m, result);
    }

    [Fact]
    public void CalculateAverageTransactionValue_NoRecords_ReturnsZero()
    {
        var records = new List<TransactionRecord>();
        var date = new DateTime(2025, 1, 15);

        var result = ReportRules.CalculateAverageTransactionValue(records, date);

        Assert.Equal(0m, result);
    }

    [Fact]
    public void GetTopSellingProducts_MultipleProducts_ReturnsTopByQuantity()
    {
        var records = new List<TransactionRecord>
        {
            CreateRecord(100000m, DateTime.UtcNow, items: new List<TransactionRecordItem>
            {
                CreateItem("Product A", 5, 10000m),
                CreateItem("Product B", 3, 20000m)
            }),
            CreateRecord(200000m, DateTime.UtcNow, items: new List<TransactionRecordItem>
            {
                CreateItem("Product A", 2, 10000m),
                CreateItem("Product C", 10, 5000m)
            })
        };

        var result = ReportRules.GetTopSellingProducts(records, 5);

        Assert.Equal(3, result.Count);
        Assert.Equal("Product C", result[0].Name);
        Assert.Equal(10, result[0].Quantity);
        Assert.Equal("Product A", result[1].Name);
        Assert.Equal(7, result[1].Quantity);
        Assert.Equal("Product B", result[2].Name);
        Assert.Equal(3, result[2].Quantity);
    }

    [Fact]
    public void GetTopSellingProducts_RespectsCountParameter()
    {
        var records = new List<TransactionRecord>
        {
            CreateRecord(100000m, DateTime.UtcNow, items: new List<TransactionRecordItem>
            {
                CreateItem("Product A", 5, 10000m),
                CreateItem("Product B", 3, 20000m),
                CreateItem("Product C", 10, 5000m)
            })
        };

        var result = ReportRules.GetTopSellingProducts(records, 2);

        Assert.Equal(2, result.Count);
    }

    [Fact]
    public void GetTopSellingProducts_EmptyItems_ReturnsEmptyList()
    {
        var records = new List<TransactionRecord>
        {
            CreateRecord(100000m, DateTime.UtcNow)
        };

        var result = ReportRules.GetTopSellingProducts(records);

        Assert.Empty(result);
    }

    [Fact]
    public void GetPaymentMethodBreakdown_GroupsByMethodAndSumsAmount()
    {
        var records = new List<TransactionRecord>
        {
            CreateRecord(100000m, DateTime.UtcNow, "Cash"),
            CreateRecord(200000m, DateTime.UtcNow, "Cash"),
            CreateRecord(300000m, DateTime.UtcNow, "CreditCard")
        };

        var result = ReportRules.GetPaymentMethodBreakdown(records);

        Assert.Equal(2, result.Count);
        Assert.Equal(300000m, result["Cash"]);
        Assert.Equal(300000m, result["CreditCard"]);
    }

    [Fact]
    public void GetPaymentMethodBreakdown_EmptyRecords_ReturnsEmptyDictionary()
    {
        var records = new List<TransactionRecord>();

        var result = ReportRules.GetPaymentMethodBreakdown(records);

        Assert.Empty(result);
    }

    [Fact]
    public void GetPaymentMethodBreakdown_SingleMethod_ReturnsSingleEntry()
    {
        var records = new List<TransactionRecord>
        {
            CreateRecord(100000m, DateTime.UtcNow, "DigitalWallet"),
            CreateRecord(200000m, DateTime.UtcNow, "DigitalWallet")
        };

        var result = ReportRules.GetPaymentMethodBreakdown(records);

        Assert.Single(result);
        Assert.Equal(300000m, result["DigitalWallet"]);
    }
}
