namespace Pos.Web.Features.StockManagement.Core;

public static class StockRules
{
    public static bool CanAdjustStock(int currentQuantity, int adjustmentQuantity)
    {
        return currentQuantity + adjustmentQuantity >= 0;
    }

    public static bool IsLowStock(int quantity, int minimumQuantity)
    {
        return quantity < minimumQuantity;
    }

    public static int CalculateNewQuantity(int current, int adjustment, MovementType type)
    {
        return type switch
        {
            MovementType.Adjustment => current + adjustment,
            MovementType.Sale => current - Math.Abs(adjustment),
            MovementType.Return => current + Math.Abs(adjustment),
            MovementType.Restock => current + Math.Abs(adjustment),
            _ => current
        };
    }

    public static bool IsValidAdjustmentQuantity(int quantity)
    {
        return quantity != 0 && quantity >= -1000 && quantity <= 1000;
    }
}
