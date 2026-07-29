using Pos.Core.Shared;

namespace Pos.Web.Features.ProductCatalog.Flow;

public sealed record ProductCreatedEvent : DomainEvent
{
    public Guid ProductId { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Sku { get; init; } = string.Empty;
    public decimal Price { get; init; }
}
