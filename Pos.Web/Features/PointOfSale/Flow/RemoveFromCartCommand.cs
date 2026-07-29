namespace Pos.Web.Features.PointOfSale.Flow;

public record RemoveFromCartCommand(Guid TransactionId, Guid ProductId);
