using BuildingBlocks.Contracts;

namespace Payments.Application;

public sealed class OrderPlacedEventHandler
{
    public Task HandleAsync(OrderPlacedEvent @event, CancellationToken cancellationToken)
    {
        // Placeholder for payment capture or reconciliation.
        return Task.CompletedTask;
    }
}
