using BuildingBlocks.Application;

namespace BuildingBlocks.Infrastructure;

public sealed class InMemoryEventBus : IEventBus
{
    private readonly Dictionary<Type, List<Func<object, CancellationToken, Task>>> _subscriptions = new();

    public Task SubscribeAsync<TEvent>(Func<TEvent, CancellationToken, Task> handler)
    {
        var eventType = typeof(TEvent);
        if (!_subscriptions.ContainsKey(eventType))
            _subscriptions[eventType] = new();

        _subscriptions[eventType].Add((payload, ct) => handler((TEvent)payload, ct));
        return Task.CompletedTask;
    }

    public async Task PublishAsync<TEvent>(TEvent @event, CancellationToken cancellationToken = default)
    {
        if (!_subscriptions.TryGetValue(typeof(TEvent), out var handlers)) return;

        foreach (var handler in handlers)
            await handler(@event!, cancellationToken);
    }
}
