using Pos.Core.Shared;

namespace Pos.Web.Features.StockManagement.Flow;

public record StockDepletedEvent(Guid StockId, Guid ProductId) : DomainEvent;
