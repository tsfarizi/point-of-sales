using Pos.Web.Features.StockManagement.Core;
using Pos.Web.Features.StockManagement.Flow;
using Pos.Web.Features.StockManagement.Port;

namespace Pos.Web.Api;

public static class StockApi
{
    public static void MapStockApi(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/stock", async (
            bool? lowStockOnly,
            GetStockHandler handler) =>
        {
            var query = new GetStockQuery(lowStockOnly ?? false);
            var stocks = await handler.HandleAsync(query);
            var result = stocks.Select(s => new StockResponse(
                s.Id, s.ProductId, s.Quantity, s.MinimumQuantity, s.LastUpdated));
            return Results.Ok(result);
        });

        app.MapGet("/api/stock/{id:guid}", async (
            Guid id,
            IStockRepository repository) =>
        {
            var stock = await repository.GetByIdAsync(id);
            if (stock is null)
                return Results.NotFound();
            var response = new StockResponse(
                stock.Id, stock.ProductId, stock.Quantity, stock.MinimumQuantity, stock.LastUpdated);
            return Results.Ok(response);
        });

        app.MapPost("/api/stock/adjust", async (
            AdjustStockCommand command,
            AdjustStockHandler handler) =>
        {
            var stock = await handler.HandleAsync(command);
            if (stock is null)
                return Results.BadRequest(new { error = "Failed to adjust stock. Check validation rules." });
            var response = new StockResponse(
                stock.Id, stock.ProductId, stock.Quantity, stock.MinimumQuantity, stock.LastUpdated);
            return Results.Ok(response);
        });

        app.MapGet("/api/stock/{id:guid}/history", async (
            Guid id,
            GetStockHistoryHandler handler) =>
        {
            var query = new GetStockHistoryQuery(id);
            var movements = await handler.HandleAsync(query);
            var result = movements.Select(m => new StockMovementResponse(
                m.Id, m.StockId, m.Type.ToString(), m.Quantity, m.Reason, m.CreatedAt));
            return Results.Ok(result);
        });
    }
}

public record StockResponse(Guid Id, Guid ProductId, int Quantity, int MinimumQuantity, DateTime LastUpdated);
public record StockMovementResponse(Guid Id, Guid StockId, string Type, int Quantity, string Reason, DateTime CreatedAt);
