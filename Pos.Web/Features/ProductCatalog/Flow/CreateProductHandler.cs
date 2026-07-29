using Pos.Core.Shared;
using Pos.Web.Features.ProductCatalog.Core;
using Pos.Web.Features.ProductCatalog.Port;

namespace Pos.Web.Features.ProductCatalog.Flow;

public sealed class CreateProductHandler
{
    private readonly IProductRepository _productRepository;
    private readonly IMessageBus _messageBus;

    public CreateProductHandler(IProductRepository productRepository, IMessageBus messageBus)
    {
        _productRepository = productRepository;
        _messageBus = messageBus;
    }

    public async Task<Product?> HandleAsync(CreateProductCommand command, CancellationToken ct = default)
    {
        var errors = ProductValidator.Validate(command);
        if (errors.Count > 0)
            return null;

        if (await _productRepository.ExistsBySkuAsync(command.Sku, ct: ct))
            return null;

        var product = new Product
        {
            Id = Guid.NewGuid(),
            Name = command.Name,
            Sku = command.Sku,
            Description = command.Description,
            Price = command.Price,
            CategoryId = command.CategoryId,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        await _productRepository.AddAsync(product, ct);

        await _messageBus.PublishAsync(new ProductCreatedEvent
        {
            ProductId = product.Id,
            Name = product.Name,
            Sku = product.Sku,
            Price = product.Price
        }, ct);

        return product;
    }
}
