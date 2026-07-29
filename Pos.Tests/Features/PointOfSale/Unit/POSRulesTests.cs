using Pos.Web.Features.PointOfSale.Core;

namespace Pos.Tests.Features.PointOfSale.Unit;

public class POSRulesTests
{
    [Fact]
    public void CalculateSubTotal_EmptyList_ReturnsZero()
    {
        var items = new List<TransactionItem>();

        var result = POSRules.CalculateSubTotal(items);

        Assert.Equal(0, result);
    }

    [Fact]
    public void CalculateSubTotal_MultipleItems_ReturnsSum()
    {
        var items = new List<TransactionItem>
        {
            new() { Quantity = 2, UnitPrice = 10000, TotalPrice = 20000 },
            new() { Quantity = 1, UnitPrice = 25000, TotalPrice = 25000 }
        };

        var result = POSRules.CalculateSubTotal(items);

        Assert.Equal(45000, result);
    }

    [Fact]
    public void CalculateTax_DefaultRate_ReturnsElevenPercent()
    {
        var result = POSRules.CalculateTax(100000);

        Assert.Equal(11000, result);
    }

    [Fact]
    public void CalculateTax_CustomRate_ReturnsCorrectAmount()
    {
        var result = POSRules.CalculateTax(100000, 0.10m);

        Assert.Equal(10000, result);
    }

    [Fact]
    public void CalculateTax_ZeroSubTotal_ReturnsZero()
    {
        var result = POSRules.CalculateTax(0);

        Assert.Equal(0, result);
    }

    [Fact]
    public void CalculateTotal_SubTotalPlusTax_ReturnsCorrectTotal()
    {
        var result = POSRules.CalculateTotal(100000, 11000);

        Assert.Equal(111000, result);
    }

    [Fact]
    public void CalculateChange_AmountPaidExceedsTotal_ReturnsDifference()
    {
        var result = POSRules.CalculateChange(120000, 111000);

        Assert.Equal(9000, result);
    }

    [Fact]
    public void CalculateChange_AmountPaidEqualsTotal_ReturnsZero()
    {
        var result = POSRules.CalculateChange(111000, 111000);

        Assert.Equal(0, result);
    }

    [Fact]
    public void CalculateChange_AmountPaidLessThanTotal_ReturnsZero()
    {
        var result = POSRules.CalculateChange(50000, 111000);

        Assert.Equal(0, result);
    }

    [Fact]
    public void IsValidPayment_AmountPaidGreater_ReturnsTrue()
    {
        var result = POSRules.IsValidPayment(120000, 111000);

        Assert.True(result);
    }

    [Fact]
    public void IsValidPayment_AmountPaidEqual_ReturnsTrue()
    {
        var result = POSRules.IsValidPayment(111000, 111000);

        Assert.True(result);
    }

    [Fact]
    public void IsValidPayment_AmountPaidLess_ReturnsFalse()
    {
        var result = POSRules.IsValidPayment(50000, 111000);

        Assert.False(result);
    }

    [Fact]
    public void GenerateTransactionNumber_MatchesFormat()
    {
        var result = POSRules.GenerateTransactionNumber();

        Assert.StartsWith("TRX-", result);
        Assert.Contains("-", result);
    }

    [Fact]
    public void IsValidQuantity_Zero_ReturnsFalse()
    {
        var result = POSRules.IsValidQuantity(0);

        Assert.False(result);
    }

    [Fact]
    public void IsValidQuantity_Negative_ReturnsFalse()
    {
        var result = POSRules.IsValidQuantity(-1);

        Assert.False(result);
    }

    [Fact]
    public void IsValidQuantity_One_ReturnsTrue()
    {
        var result = POSRules.IsValidQuantity(1);

        Assert.True(result);
    }

    [Fact]
    public void IsValidQuantity_MaxBoundary_ReturnsTrue()
    {
        var result = POSRules.IsValidQuantity(999);

        Assert.True(result);
    }

    [Fact]
    public void IsValidQuantity_ExceedsMax_ReturnsFalse()
    {
        var result = POSRules.IsValidQuantity(1000);

        Assert.False(result);
    }

    [Fact]
    public void CanCompleteTransaction_HasItemsPendingValidPayment_ReturnsTrue()
    {
        var transaction = new Transaction
        {
            Status = TransactionStatus.Pending,
            AmountPaid = 111000,
            TotalAmount = 111000,
            Items = { new TransactionItem() }
        };

        var result = POSRules.CanCompleteTransaction(transaction);

        Assert.True(result);
    }

    [Fact]
    public void CanCompleteTransaction_EmptyItems_ReturnsFalse()
    {
        var transaction = new Transaction
        {
            Status = TransactionStatus.Pending,
            AmountPaid = 111000,
            TotalAmount = 111000
        };

        var result = POSRules.CanCompleteTransaction(transaction);

        Assert.False(result);
    }

    [Fact]
    public void CanCompleteTransaction_NotPending_ReturnsFalse()
    {
        var transaction = new Transaction
        {
            Status = TransactionStatus.Completed,
            AmountPaid = 111000,
            TotalAmount = 111000,
            Items = { new TransactionItem() }
        };

        var result = POSRules.CanCompleteTransaction(transaction);

        Assert.False(result);
    }

    [Fact]
    public void CanCompleteTransaction_InsufficientPayment_ReturnsFalse()
    {
        var transaction = new Transaction
        {
            Status = TransactionStatus.Pending,
            AmountPaid = 50000,
            TotalAmount = 111000,
            Items = { new TransactionItem() }
        };

        var result = POSRules.CanCompleteTransaction(transaction);

        Assert.False(result);
    }
}
