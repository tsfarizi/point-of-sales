namespace Pos.Web.Features.ProductCatalog.Flow;

public record UpdateProductCommand(Guid Id, string Name, string Sku, string Description, decimal Price, Guid CategoryId);
