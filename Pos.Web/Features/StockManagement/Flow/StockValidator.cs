using Pos.Web.Features.StockManagement.Core;

namespace Pos.Web.Features.StockManagement.Flow;

public static class StockValidator
{
    public static IReadOnlyList<string> Validate(AdjustStockCommand command)
    {
        var errors = new List<string>();

        if (command.Quantity == 0)
            errors.Add("Quantity must not be zero.");

        if (!StockRules.IsValidAdjustmentQuantity(command.Quantity))
            errors.Add("Quantity must be between -1000 and 1000.");

        if (string.IsNullOrWhiteSpace(command.Reason))
            errors.Add("Reason is required.");

        return errors;
    }
}
