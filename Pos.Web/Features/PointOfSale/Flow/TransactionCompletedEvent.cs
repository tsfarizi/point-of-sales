using Pos.Core.Shared;
using Pos.Web.Features.PointOfSale.Core;

namespace Pos.Web.Features.PointOfSale.Flow;

public record TransactionCompletedEvent(
    Guid TransactionId,
    string TransactionNumber,
    decimal TotalAmount,
    decimal AmountPaid,
    decimal ChangeAmount,
    PaymentMethod PaymentMethod,
    int ItemCount
) : DomainEvent;
