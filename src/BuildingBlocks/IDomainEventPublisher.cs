using MediatR;

namespace BuildingBlocks;

public interface IDomainEventPublisher
{
    Task PublishAsync(IEnumerable<IDomainEvent> events, CancellationToken cancellationToken);
}

internal sealed class MediatRDomainEventPublisher(IPublisher publisher) : IDomainEventPublisher
{
    public async Task PublishAsync(IEnumerable<IDomainEvent> events, CancellationToken cancellationToken)
    {
        foreach (var @event in events)
        {
            await publisher.Publish(@event, cancellationToken);
        }
    }
}
