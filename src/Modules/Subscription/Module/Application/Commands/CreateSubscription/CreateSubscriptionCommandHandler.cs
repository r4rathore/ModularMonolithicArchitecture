using BuildingBlocks;
using MediatR;
using Modules.Subscription.Module.Application.Abstractions;
using Modules.Subscription.Module.Domain.Entities;
using Modules.Subscription.Module.Domain.ValueObjects;

namespace Modules.Subscription.Module.Application.Commands.CreateSubscription;

internal sealed class CreateSubscriptionCommandHandler(
    ISubscriptionRepository repository,
    IDomainEventPublisher domainEventPublisher) : IRequestHandler<CreateSubscriptionCommand, Guid>
{
    public async Task<Guid> Handle(CreateSubscriptionCommand request, CancellationToken cancellationToken)
    {
        var subscription = SubscriptionAggregate.Create(request.CustomerId, SubscriptionPlan.FromName(request.PlanName), DateTime.UtcNow);
        await repository.AddAsync(subscription, cancellationToken);
        await domainEventPublisher.PublishAsync(subscription.DequeueDomainEvents(), cancellationToken);
        return subscription.Id;
    }
}
