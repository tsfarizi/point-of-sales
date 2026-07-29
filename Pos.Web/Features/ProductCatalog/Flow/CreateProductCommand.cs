namespace Pos.Web.Features.ProductCatalog.Flow;

public record CreateProductCommand(string Name, string Sku, string Description, decimal Price, Guid CategoryId);
