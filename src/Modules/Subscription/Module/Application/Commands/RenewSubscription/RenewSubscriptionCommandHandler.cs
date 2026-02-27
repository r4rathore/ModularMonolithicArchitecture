using BuildingBlocks;
using MediatR;
using Modules.Subscription.Module.Application.Abstractions;

namespace Modules.Subscription.Module.Application.Commands.RenewSubscription;

internal sealed class RenewSubscriptionCommandHandler(
    ISubscriptionRepository repository,
    IDomainEventPublisher domainEventPublisher) : IRequestHandler<RenewSubscriptionCommand>
{
    public async Task Handle(RenewSubscriptionCommand request, CancellationToken cancellationToken)
    {
        var subscription = await repository.GetAsync(request.SubscriptionId, cancellationToken)
            ?? throw new KeyNotFoundException("Subscription not found.");

        subscription.Renew(DateTime.UtcNow);
        await domainEventPublisher.PublishAsync(subscription.DequeueDomainEvents(), cancellationToken);
    }
}
