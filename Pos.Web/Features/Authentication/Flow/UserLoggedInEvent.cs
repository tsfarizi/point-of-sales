using Pos.Core.Shared;

namespace Pos.Web.Features.Authentication.Flow;

public sealed record UserLoggedInEvent : DomainEvent
{
    public Guid UserId { get; init; }
    public string Username { get; init; } = string.Empty;
}
