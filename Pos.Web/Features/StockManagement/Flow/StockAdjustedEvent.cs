using Pos.Core.Shared;
using Pos.Web.Features.StockManagement.Core;

namespace Pos.Web.Features.StockManagement.Flow;

public record StockAdjustedEvent(Guid StockId, Guid ProductId, MovementType Type, int Quantity, int NewQuantity) : DomainEvent;
