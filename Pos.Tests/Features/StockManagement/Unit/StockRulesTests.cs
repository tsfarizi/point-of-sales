using Pos.Web.Features.StockManagement.Core;

namespace Pos.Tests.Features.StockManagement.Unit;

public class StockRulesTests
{
    [Fact]
    public void CanAdjustStock_ResultIsNonNegative_ReturnsTrue()
    {
        var result = StockRules.CanAdjustStock(10, -5);

        Assert.True(result);
    }

    [Fact]
    public void CanAdjustStock_ResultWouldBeNegative_ReturnsFalse()
    {
        var result = StockRules.CanAdjustStock(5, -10);

        Assert.False(result);
    }

    [Fact]
    public void CanAdjustStock_ResultIsZero_ReturnsTrue()
    {
        var result = StockRules.CanAdjustStock(5, -5);

        Assert.True(result);
    }

    [Fact]
    public void CanAdjustStock_PositiveAdjustment_ReturnsTrue()
    {
        var result = StockRules.CanAdjustStock(10, 5);

        Assert.True(result);
    }

    [Fact]
    public void CanAdjustStock_StartingAtZeroWithNegativeAdjustment_ReturnsFalse()
    {
        var result = StockRules.CanAdjustStock(0, -1);

        Assert.False(result);
    }

    [Fact]
    public void IsLowStock_BelowMinimum_ReturnsTrue()
    {
        var result = StockRules.IsLowStock(3, 5);

        Assert.True(result);
    }

    [Fact]
    public void IsLowStock_AtMinimum_ReturnsFalse()
    {
        var result = StockRules.IsLowStock(5, 5);

        Assert.False(result);
    }

    [Fact]
    public void IsLowStock_AboveMinimum_ReturnsFalse()
    {
        var result = StockRules.IsLowStock(10, 5);

        Assert.False(result);
    }

    [Fact]
    public void IsLowStock_ZeroQuantityWithMinimum_ReturnsTrue()
    {
        var result = StockRules.IsLowStock(0, 5);

        Assert.True(result);
    }

    [Fact]
    public void CalculateNewQuantity_Adjustment_IncreasesQuantity()
    {
        var result = StockRules.CalculateNewQuantity(10, 5, MovementType.Adjustment);

        Assert.Equal(15, result);
    }

    [Fact]
    public void CalculateNewQuantity_Adjustment_DecreasesQuantity()
    {
        var result = StockRules.CalculateNewQuantity(10, -5, MovementType.Adjustment);

        Assert.Equal(5, result);
    }

    [Fact]
    public void CalculateNewQuantity_Sale_DecreasesQuantity()
    {
        var result = StockRules.CalculateNewQuantity(10, 3, MovementType.Sale);

        Assert.Equal(7, result);
    }

    [Fact]
    public void CalculateNewQuantity_Return_IncreasesQuantity()
    {
        var result = StockRules.CalculateNewQuantity(10, 2, MovementType.Return);

        Assert.Equal(12, result);
    }

    [Fact]
    public void CalculateNewQuantity_Restock_IncreasesQuantity()
    {
        var result = StockRules.CalculateNewQuantity(10, 8, MovementType.Restock);

        Assert.Equal(18, result);
    }

    [Fact]
    public void IsValidAdjustmentQuantity_Zero_ReturnsFalse()
    {
        var result = StockRules.IsValidAdjustmentQuantity(0);

        Assert.False(result);
    }

    [Fact]
    public void IsValidAdjustmentQuantity_PositiveWithinRange_ReturnsTrue()
    {
        var result = StockRules.IsValidAdjustmentQuantity(500);

        Assert.True(result);
    }

    [Fact]
    public void IsValidAdjustmentQuantity_NegativeWithinRange_ReturnsTrue()
    {
        var result = StockRules.IsValidAdjustmentQuantity(-500);

        Assert.True(result);
    }

    [Fact]
    public void IsValidAdjustmentQuantity_ExceedsMax_ReturnsFalse()
    {
        var result = StockRules.IsValidAdjustmentQuantity(1001);

        Assert.False(result);
    }

    [Fact]
    public void IsValidAdjustmentQuantity_BelowMin_ReturnsFalse()
    {
        var result = StockRules.IsValidAdjustmentQuantity(-1001);

        Assert.False(result);
    }

    [Fact]
    public void IsValidAdjustmentQuantity_AtMaxBoundary_ReturnsTrue()
    {
        var result = StockRules.IsValidAdjustmentQuantity(1000);

        Assert.True(result);
    }

    [Fact]
    public void IsValidAdjustmentQuantity_AtMinBoundary_ReturnsTrue()
    {
        var result = StockRules.IsValidAdjustmentQuantity(-1000);

        Assert.True(result);
    }
}
