namespace Pos.Core.Shared;

public interface IEventHandler<in T> where T : class
{
    Task HandleAsync(T @event, CancellationToken ct = default);
}
