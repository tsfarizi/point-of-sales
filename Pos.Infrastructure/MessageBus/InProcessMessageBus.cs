using Microsoft.Extensions.DependencyInjection;
using Pos.Core.Shared;

namespace Pos.Infrastructure.MessageBus;

public sealed class InProcessMessageBus : IMessageBus
{
    private readonly IServiceScopeFactory _scopeFactory;

    public InProcessMessageBus(IServiceScopeFactory scopeFactory)
    {
        _scopeFactory = scopeFactory;
    }

    public async Task PublishAsync<T>(T @event, CancellationToken ct = default) where T : class
    {
        using var scope = _scopeFactory.CreateScope();
        var handlers = scope.ServiceProvider.GetServices<IEventHandler<T>>();
        foreach (var handler in handlers)
        {
            await handler.HandleAsync(@event, ct);
        }
    }
}
