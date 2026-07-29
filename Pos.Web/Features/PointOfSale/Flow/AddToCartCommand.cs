namespace Pos.Web.Features.PointOfSale.Flow;

public record AddToCartCommand(Guid TransactionId, Guid ProductId, int Quantity);
