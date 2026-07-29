using Pos.Web.Features.ProductCatalog.Core;

namespace Pos.Web.Features.ProductCatalog.Flow;

public static class ProductValidator
{
    public static IReadOnlyList<string> Validate(CreateProductCommand command)
    {
        var errors = new List<string>();

        if (!ProductRules.IsValidProductName(command.Name))
            errors.Add("Product name is required and must be at most 200 characters.");

        if (!ProductRules.IsValidSku(command.Sku))
            errors.Add("SKU must follow the format XXX-000 (3 letters, dash, 3 digits).");

        if (!ProductRules.IsValidPrice(command.Price))
            errors.Add("Price must be a positive number with at most 2 decimal places.");

        if (command.CategoryId == Guid.Empty)
            errors.Add("Category is required.");

        return errors;
    }

    public static IReadOnlyList<string> Validate(UpdateProductCommand command)
    {
        var errors = new List<string>();

        if (command.Id == Guid.Empty)
            errors.Add("Product ID is required.");

        if (!ProductRules.IsValidProductName(command.Name))
            errors.Add("Product name is required and must be at most 200 characters.");

        if (!ProductRules.IsValidSku(command.Sku))
            errors.Add("SKU must follow the format XXX-000 (3 letters, dash, 3 digits).");

        if (!ProductRules.IsValidPrice(command.Price))
            errors.Add("Price must be a positive number with at most 2 decimal places.");

        if (command.CategoryId == Guid.Empty)
            errors.Add("Category is required.");

        return errors;
    }
}
