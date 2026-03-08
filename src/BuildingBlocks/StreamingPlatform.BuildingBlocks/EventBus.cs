namespace StreamingPlatform.BuildingBlocks.EventBus;

public interface IIntegrationEvent
{
    Guid EventId { get; }
    DateTime OccurredOnUtc { get; }
}

public interface IEventBus
{
    Task PublishAsync<TEvent>(TEvent integrationEvent, CancellationToken cancellationToken = default)
        where TEvent : IIntegrationEvent;

    void Subscribe<TEvent>(Func<TEvent, CancellationToken, Task> handler)
        where TEvent : IIntegrationEvent;
}

public sealed class InMemoryEventBus : IEventBus
{
    private readonly Dictionary<Type, List<Func<IIntegrationEvent, CancellationToken, Task>>> _handlers = new();

    public Task PublishAsync<TEvent>(TEvent integrationEvent, CancellationToken cancellationToken = default) where TEvent : IIntegrationEvent
    {
        if (_handlers.TryGetValue(typeof(TEvent), out var handlers))
        {
            return Task.WhenAll(handlers.Select(handler => handler(integrationEvent, cancellationToken)));
        }

        return Task.CompletedTask;
    }

    public void Subscribe<TEvent>(Func<TEvent, CancellationToken, Task> handler) where TEvent : IIntegrationEvent
    {
        if (!_handlers.TryGetValue(typeof(TEvent), out var handlers))
        {
            handlers = [];
            _handlers.Add(typeof(TEvent), handlers);
        }

        handlers.Add((e, ct) => handler((TEvent)e, ct));
    }
}
