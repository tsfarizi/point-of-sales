namespace Pos.Web.Features.ProductCatalog.Flow;

public record GetProductsQuery(string? SearchTerm = null, Guid? CategoryId = null);
