namespace Pos.Core.Shared;

public interface IMessageBus
{
    Task PublishAsync<T>(T @event, CancellationToken ct = default) where T : class;
}
