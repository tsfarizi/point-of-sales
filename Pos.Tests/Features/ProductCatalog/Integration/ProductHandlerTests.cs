using Moq;
using Pos.Core.Shared;
using Pos.Web.Features.ProductCatalog.Core;
using Pos.Web.Features.ProductCatalog.Flow;
using Pos.Web.Features.ProductCatalog.Port;

namespace Pos.Tests.Features.ProductCatalog.Integration;

[Trait("Category", "ProductCatalog")]
public class ProductHandlerTests
{
    private readonly Mock<IProductRepository> _productRepositoryMock;
    private readonly Mock<IMessageBus> _messageBusMock;

    public ProductHandlerTests()
    {
        _productRepositoryMock = new Mock<IProductRepository>();
        _messageBusMock = new Mock<IMessageBus>();
    }

    [Fact]
    public async Task CreateProduct_ValidCommand_ReturnsProduct()
    {
        _productRepositoryMock
            .Setup(r => r.ExistsBySkuAsync(It.IsAny<string>(), It.IsAny<Guid?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        _productRepositoryMock
            .Setup(r => r.AddAsync(It.IsAny<Product>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _messageBusMock
            .Setup(b => b.PublishAsync(It.IsAny<ProductCreatedEvent>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var handler = new CreateProductHandler(_productRepositoryMock.Object, _messageBusMock.Object);
        var command = new CreateProductCommand("Widget", "WID-001", "A test widget", 29.99m, Guid.NewGuid());

        var result = await handler.HandleAsync(command);

        Assert.NotNull(result);
        Assert.Equal("Widget", result.Name);
        Assert.Equal("WID-001", result.Sku);
        Assert.Equal(29.99m, result.Price);
        Assert.True(result.IsActive);

        _productRepositoryMock.Verify(r => r.AddAsync(It.IsAny<Product>(), It.IsAny<CancellationToken>()), Times.Once);
        _messageBusMock.Verify(b => b.PublishAsync(It.IsAny<ProductCreatedEvent>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CreateProduct_InvalidCommand_ReturnsNull()
    {
        var handler = new CreateProductHandler(_productRepositoryMock.Object, _messageBusMock.Object);
        var command = new CreateProductCommand("", "", "", -1m, Guid.Empty);

        var result = await handler.HandleAsync(command);

        Assert.Null(result);
        _productRepositoryMock.Verify(r => r.AddAsync(It.IsAny<Product>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task CreateProduct_DuplicateSku_ReturnsNull()
    {
        _productRepositoryMock
            .Setup(r => r.ExistsBySkuAsync("WID-001", null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var handler = new CreateProductHandler(_productRepositoryMock.Object, _messageBusMock.Object);
        var command = new CreateProductCommand("Widget", "WID-001", "A test widget", 29.99m, Guid.NewGuid());

        var result = await handler.HandleAsync(command);

        Assert.Null(result);
        _productRepositoryMock.Verify(r => r.AddAsync(It.IsAny<Product>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task UpdateProduct_ValidCommand_ReturnsUpdatedProduct()
    {
        var productId = Guid.NewGuid();
        var existingProduct = new Product
        {
            Id = productId,
            Name = "Old Widget",
            Sku = "OLD-001",
            Description = "Old description",
            Price = 19.99m,
            CategoryId = Guid.NewGuid(),
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        _productRepositoryMock
            .Setup(r => r.GetByIdAsync(productId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingProduct);

        _productRepositoryMock
            .Setup(r => r.ExistsBySkuAsync("NEW-001", productId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        _productRepositoryMock
            .Setup(r => r.UpdateAsync(It.IsAny<Product>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _messageBusMock
            .Setup(b => b.PublishAsync(It.IsAny<ProductUpdatedEvent>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var handler = new UpdateProductHandler(_productRepositoryMock.Object, _messageBusMock.Object);
        var command = new UpdateProductCommand(productId, "New Widget", "NEW-001", "New description", 39.99m, Guid.NewGuid());

        var result = await handler.HandleAsync(command);

        Assert.NotNull(result);
        Assert.Equal("New Widget", result.Name);
        Assert.Equal("NEW-001", result.Sku);
        Assert.Equal(39.99m, result.Price);
        Assert.NotNull(result.UpdatedAt);

        _productRepositoryMock.Verify(r => r.UpdateAsync(It.IsAny<Product>(), It.IsAny<CancellationToken>()), Times.Once);
        _messageBusMock.Verify(b => b.PublishAsync(It.IsAny<ProductUpdatedEvent>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task UpdateProduct_NotFound_ReturnsNull()
    {
        _productRepositoryMock
            .Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Product?)null);

        var handler = new UpdateProductHandler(_productRepositoryMock.Object, _messageBusMock.Object);
        var command = new UpdateProductCommand(Guid.NewGuid(), "Widget", "WID-001", "Description", 29.99m, Guid.NewGuid());

        var result = await handler.HandleAsync(command);

        Assert.Null(result);
        _productRepositoryMock.Verify(r => r.UpdateAsync(It.IsAny<Product>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task GetProducts_ReturnsFilteredResults()
    {
        var categoryId = Guid.NewGuid();
        var products = new List<Product>
        {
            new() { Id = Guid.NewGuid(), Name = "Widget", Sku = "WID-001", Price = 29.99m, CategoryId = categoryId }
        };

        _productRepositoryMock
            .Setup(r => r.GetAllAsync("Widget", categoryId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(products);

        var handler = new GetProductsHandler(_productRepositoryMock.Object);
        var query = new GetProductsQuery("Widget", categoryId);

        var result = await handler.HandleAsync(query);

        Assert.Single(result);
        Assert.Equal("Widget", result[0].Name);

        _productRepositoryMock.Verify(r => r.GetAllAsync("Widget", categoryId, It.IsAny<CancellationToken>()), Times.Once);
    }
}
