using BuildingBlocks;
using MediatR;
using Modules.Subscription.Module.Application.Abstractions;

namespace Modules.Subscription.Module.Application.Commands.CancelSubscription;

internal sealed class CancelSubscriptionCommandHandler(
    ISubscriptionRepository repository,
    IDomainEventPublisher domainEventPublisher) : IRequestHandler<CancelSubscriptionCommand>
{
    public async Task Handle(CancelSubscriptionCommand request, CancellationToken cancellationToken)
    {
        var subscription = await repository.GetAsync(request.SubscriptionId, cancellationToken)
            ?? throw new KeyNotFoundException("Subscription not found.");

        subscription.Cancel(DateTime.UtcNow);
        await domainEventPublisher.PublishAsync(subscription.DequeueDomainEvents(), cancellationToken);
    }
}
