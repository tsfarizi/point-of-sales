using Pos.Web.Features.PointOfSale.Core;

namespace Pos.Web.Features.PointOfSale.Flow;

public record CompleteTransactionCommand(Guid TransactionId, PaymentMethod PaymentMethod, decimal AmountPaid);
