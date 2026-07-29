using Pos.Web.Features.PointOfSale.Core;

namespace Pos.Web.Features.PointOfSale.Flow;

public static class TransactionValidator
{
    public static IReadOnlyList<string> Validate(AddToCartCommand command)
    {
        var errors = new List<string>();

        if (command.TransactionId == Guid.Empty)
            errors.Add("Transaction ID is required.");

        if (command.ProductId == Guid.Empty)
            errors.Add("Product ID is required.");

        if (!POSRules.IsValidQuantity(command.Quantity))
            errors.Add("Quantity must be between 1 and 999.");

        return errors;
    }

    public static IReadOnlyList<string> Validate(RemoveFromCartCommand command)
    {
        var errors = new List<string>();

        if (command.TransactionId == Guid.Empty)
            errors.Add("Transaction ID is required.");

        if (command.ProductId == Guid.Empty)
            errors.Add("Product ID is required.");

        return errors;
    }

    public static IReadOnlyList<string> Validate(CompleteTransactionCommand command)
    {
        var errors = new List<string>();

        if (command.TransactionId == Guid.Empty)
            errors.Add("Transaction ID is required.");

        if (command.AmountPaid <= 0)
            errors.Add("Amount paid must be greater than zero.");

        return errors;
    }
}
