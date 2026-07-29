using System.Text.RegularExpressions;

namespace Pos.Web.Features.ProductCatalog.Core;

public static class ProductRules
{
    private static readonly Regex SkuRegex = new(@"^[A-Za-z]{3}-\d{3}$", RegexOptions.Compiled);

    public static bool IsValidSku(string sku)
    {
        if (string.IsNullOrWhiteSpace(sku))
            return false;

        return SkuRegex.IsMatch(sku);
    }

    public static bool IsValidPrice(decimal price)
    {
        if (price <= 0)
            return false;

        return price == Math.Round(price, 2);
    }

    public static bool IsValidProductName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            return false;

        return name.Length <= 200;
    }

    public static decimal CalculateDiscount(decimal price, decimal discountPercent)
    {
        if (price <= 0 || discountPercent < 0 || discountPercent > 100)
            return price;

        var discount = price * discountPercent / 100m;
        return Math.Round(price - discount, 2);
    }
}
