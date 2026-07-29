using Pos.Web.Features.ProductCatalog.Core;
using Pos.Web.Features.ProductCatalog.Port;

namespace Pos.Web.Features.ProductCatalog.Flow;

public sealed class GetProductsHandler
{
    private readonly IProductRepository _productRepository;

    public GetProductsHandler(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<List<Product>> HandleAsync(GetProductsQuery query, CancellationToken ct = default)
    {
        return await _productRepository.GetAllAsync(query.SearchTerm, query.CategoryId, ct);
    }
}
