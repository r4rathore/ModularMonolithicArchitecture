using BuildingBlocks;
using MediatR;
using Modules.Subscription.Module.Application.Abstractions;
using Modules.Subscription.Module.Domain.ValueObjects;

namespace Modules.Subscription.Module.Application.Commands.UpgradeSubscription;

internal sealed class UpgradeSubscriptionCommandHandler(
    ISubscriptionRepository repository,
    IDomainEventPublisher domainEventPublisher) : IRequestHandler<UpgradeSubscriptionCommand>
{
    public async Task Handle(UpgradeSubscriptionCommand request, CancellationToken cancellationToken)
    {
        var subscription = await repository.GetAsync(request.SubscriptionId, cancellationToken)
            ?? throw new KeyNotFoundException("Subscription not found.");

        subscription.UpgradeTo(SubscriptionPlan.FromName(request.NewPlanName));
        await domainEventPublisher.PublishAsync(subscription.DequeueDomainEvents(), cancellationToken);
    }
}
