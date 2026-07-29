using Pos.Web.Features.PointOfSale.Core;
using Pos.Web.Features.PointOfSale.Flow;
using Pos.Web.Features.PointOfSale.Port;

namespace Pos.Web.Api;

public static class TransactionApi
{
    public static void MapTransactionApi(this IEndpointRouteBuilder app)
    {
        app.MapPost("/api/transactions", async (
            CreateTransactionCommand command,
            CreateTransactionHandler handler) =>
        {
            var transaction = await handler.HandleAsync(command);
            if (transaction is null)
                return Results.BadRequest(new { error = "Failed to create transaction." });
            var response = MapToResponse(transaction);
            return Results.Created($"/api/transactions/{transaction.Id}", response);
        });

        app.MapGet("/api/transactions/{id:guid}", async (
            Guid id,
            GetCartHandler handler) =>
        {
            var query = new GetCartQuery(id);
            var transaction = await handler.HandleAsync(query);
            if (transaction is null)
                return Results.NotFound();
            var response = MapToResponse(transaction);
            return Results.Ok(response);
        });

        app.MapPost("/api/transactions/{id:guid}/items", async (
            Guid id,
            AddToCartRequest request,
            AddToCartHandler handler) =>
        {
            var command = new AddToCartCommand(id, request.ProductId, request.Quantity);
            var transaction = await handler.HandleAsync(command);
            if (transaction is null)
                return Results.BadRequest(new { error = "Failed to add item to cart. Check stock availability." });
            var response = MapToResponse(transaction);
            return Results.Ok(response);
        });

        app.MapDelete("/api/transactions/{id:guid}/items/{productId:guid}", async (
            Guid id,
            Guid productId,
            RemoveFromCartHandler handler) =>
        {
            var command = new RemoveFromCartCommand(id, productId);
            var transaction = await handler.HandleAsync(command);
            if (transaction is null)
                return Results.BadRequest(new { error = "Failed to remove item from cart." });
            var response = MapToResponse(transaction);
            return Results.Ok(response);
        });

        app.MapPost("/api/transactions/{id:guid}/complete", async (
            Guid id,
            CompleteTransactionRequest request,
            CompleteTransactionHandler handler) =>
        {
            var command = new CompleteTransactionCommand(
                id,
                request.PaymentMethod,
                request.AmountPaid);

            var transaction = await handler.HandleAsync(command);
            if (transaction is null)
                return Results.BadRequest(new { error = "Failed to complete transaction. Check payment amount." });
            var response = MapToResponse(transaction);
            return Results.Ok(response);
        });
    }

    private static TransactionResponse MapToResponse(Transaction t)
    {
        var items = t.Items.Select(i => new TransactionItemResponse(
            i.Id, i.ProductId, i.ProductName, i.ProductSku, i.Quantity, i.UnitPrice, i.TotalPrice));
        return new TransactionResponse(
            t.Id, t.TransactionNumber, t.UserId, t.SubTotal, t.TaxAmount, t.TotalAmount,
            t.PaymentMethod.ToString(), t.AmountPaid, t.ChangeAmount, t.Status.ToString(),
            items.ToList(), t.CreatedAt, t.CompletedAt);
    }
}

public record AddToCartRequest(Guid ProductId, int Quantity);
public record CompleteTransactionRequest(PaymentMethod PaymentMethod, decimal AmountPaid);

public record TransactionResponse(
    Guid Id, string TransactionNumber, Guid UserId,
    decimal SubTotal, decimal TaxAmount, decimal TotalAmount,
    string PaymentMethod, decimal AmountPaid, decimal ChangeAmount, string Status,
    List<TransactionItemResponse> Items, DateTime CreatedAt, DateTime? CompletedAt);

public record TransactionItemResponse(
    Guid Id, Guid ProductId, string ProductName, string ProductSku,
    int Quantity, decimal UnitPrice, decimal TotalPrice);
