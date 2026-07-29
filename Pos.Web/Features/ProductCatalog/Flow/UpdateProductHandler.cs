using Pos.Core.Shared;
using Pos.Web.Features.ProductCatalog.Core;
using Pos.Web.Features.ProductCatalog.Port;

namespace Pos.Web.Features.ProductCatalog.Flow;

public sealed class UpdateProductHandler
{
    private readonly IProductRepository _productRepository;
    private readonly IMessageBus _messageBus;

    public UpdateProductHandler(IProductRepository productRepository, IMessageBus messageBus)
    {
        _productRepository = productRepository;
        _messageBus = messageBus;
    }

    public async Task<Product?> HandleAsync(UpdateProductCommand command, CancellationToken ct = default)
    {
        var errors = ProductValidator.Validate(command);
        if (errors.Count > 0)
            return null;

        var product = await _productRepository.GetByIdAsync(command.Id, ct);
        if (product is null)
            return null;

        if (await _productRepository.ExistsBySkuAsync(command.Sku, command.Id, ct))
            return null;

        product.Name = command.Name;
        product.Sku = command.Sku;
        product.Description = command.Description;
        product.Price = command.Price;
        product.CategoryId = command.CategoryId;
        product.UpdatedAt = DateTime.UtcNow;

        await _productRepository.UpdateAsync(product, ct);

        await _messageBus.PublishAsync(new ProductUpdatedEvent
        {
            ProductId = product.Id,
            Name = product.Name,
            Sku = product.Sku,
            Price = product.Price
        }, ct);

        return product;
    }
}
