using Pos.Web.Features.ProductCatalog.Core;
using Pos.Web.Features.ProductCatalog.Flow;
using Pos.Web.Features.ProductCatalog.Port;

namespace Pos.Web.Api;

public static class ProductApi
{
    public static void MapProductApi(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/products", async (
            string? search,
            Guid? categoryId,
            GetProductsHandler handler) =>
        {
            var query = new GetProductsQuery(search, categoryId);
            var products = await handler.HandleAsync(query);
            var result = products.Select(p => new ProductResponse(
                p.Id, p.Name, p.Sku, p.Description, p.Price,
                p.CategoryId, p.Category?.Name, p.IsActive, p.CreatedAt, p.UpdatedAt));
            return Results.Ok(result);
        });

        app.MapGet("/api/products/{id:guid}", async (
            Guid id,
            IProductRepository repository) =>
        {
            var product = await repository.GetByIdAsync(id);
            if (product is null)
                return Results.NotFound();
            var response = new ProductResponse(
                product.Id, product.Name, product.Sku, product.Description, product.Price,
                product.CategoryId, product.Category?.Name, product.IsActive, product.CreatedAt, product.UpdatedAt);
            return Results.Ok(response);
        });

        app.MapPost("/api/products", async (
            CreateProductCommand command,
            CreateProductHandler handler) =>
        {
            var product = await handler.HandleAsync(command);
            if (product is null)
                return Results.BadRequest(new { error = "Failed to create product. Check validation rules." });
            var response = new ProductResponse(
                product.Id, product.Name, product.Sku, product.Description, product.Price,
                product.CategoryId, product.Category?.Name, product.IsActive, product.CreatedAt, product.UpdatedAt);
            return Results.Created($"/api/products/{product.Id}", response);
        });

        app.MapPut("/api/products/{id:guid}", async (
            Guid id,
            UpdateProductCommand command,
            UpdateProductHandler handler) =>
        {
            if (id != command.Id)
                return Results.BadRequest(new { error = "ID mismatch." });

            var product = await handler.HandleAsync(command);
            if (product is null)
                return Results.BadRequest(new { error = "Failed to update product. Check validation rules." });
            var response = new ProductResponse(
                product.Id, product.Name, product.Sku, product.Description, product.Price,
                product.CategoryId, product.Category?.Name, product.IsActive, product.CreatedAt, product.UpdatedAt);
            return Results.Ok(response);
        });

        app.MapDelete("/api/products/{id:guid}", async (
            Guid id,
            IProductRepository repository) =>
        {
            var product = await repository.GetByIdAsync(id);
            if (product is null)
                return Results.NotFound();

            product.IsActive = false;
            product.UpdatedAt = DateTime.UtcNow;
            await repository.UpdateAsync(product);

            return Results.Ok(new { message = "Product deactivated.", id });
        });

        app.MapGet("/api/categories", async (
            ICategoryRepository repository) =>
        {
            var categories = await repository.GetAllAsync();
            var result = categories.Select(c => new CategoryResponse(c.Id, c.Name, c.Description));
            return Results.Ok(result);
        });
    }
}

public record ProductResponse(
    Guid Id, string Name, string Sku, string Description, decimal Price,
    Guid CategoryId, string? CategoryName, bool IsActive, DateTime CreatedAt, DateTime? UpdatedAt);

public record CategoryResponse(Guid Id, string Name, string Description);
