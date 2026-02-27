using Modules.Subscription.Module.Domain.Entities;

namespace Modules.Subscription.Module.Application.Abstractions;

public interface ISubscriptionRepository
{
    Task AddAsync(SubscriptionAggregate subscription, CancellationToken cancellationToken);
    Task<SubscriptionAggregate?> GetAsync(Guid subscriptionId, CancellationToken cancellationToken);
}
