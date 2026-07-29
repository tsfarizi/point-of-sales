using Pos.Web.Features.ProductCatalog.Core;

namespace Pos.Tests.Features.ProductCatalog.Unit;

[Trait("Category", "ProductCatalog")]
public class ProductRulesTests
{
    [Theory]
    [InlineData("", false)]
    [InlineData("   ", false)]
    [InlineData("AB-123", false)]
    [InlineData("ABCD-123", false)]
    [InlineData("ABC-12", false)]
    [InlineData("ABC-1234", false)]
    [InlineData("abc-123", true)]
    [InlineData("ABC-123", true)]
    [InlineData("XYZ-999", true)]
    public void IsValidSku_ValidatesFormat(string sku, bool expected)
    {
        var result = ProductRules.IsValidSku(sku);
        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData(-1, false)]
    [InlineData(0, false)]
    [InlineData(0.001, false)]
    [InlineData(1.00, true)]
    [InlineData(99.99, true)]
    [InlineData(100, true)]
    [InlineData(99.999, false)]
    public void IsValidPrice_Validation(decimal price, bool expected)
    {
        var result = ProductRules.IsValidPrice(price);
        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData("", false)]
    [InlineData("   ", false)]
    public void IsValidProductName_EmptyReturnsFalse(string name, bool expected)
    {
        var result = ProductRules.IsValidProductName(name);
        Assert.Equal(expected, result);
    }

    [Fact]
    public void IsValidProductName_MaxLength200()
    {
        var validName = new string('A', 200);
        var invalidName = new string('A', 201);

        Assert.True(ProductRules.IsValidProductName(validName));
        Assert.False(ProductRules.IsValidProductName(invalidName));
    }

    [Fact]
    public void IsValidProductName_ValidName()
    {
        Assert.True(ProductRules.IsValidProductName("Widget"));
    }

    [Theory]
    [InlineData(100, 10, 90.00)]
    [InlineData(50, 25, 37.50)]
    [InlineData(200, 50, 100.00)]
    [InlineData(0, 10, 0)]
    [InlineData(100, 0, 100)]
    [InlineData(100, 100, 0)]
    [InlineData(100, 110, 100)]
    public void CalculateDiscount_ReturnsCorrectPrice(decimal price, decimal discount, decimal expected)
    {
        var result = ProductRules.CalculateDiscount(price, discount);
        Assert.Equal(expected, result);
    }
}
