using Microsoft.EntityFrameworkCore;
using Modules.Subscription.Module.Application.Abstractions;
using Modules.Subscription.Module.Domain.Entities;
using Modules.Subscription.Module.Infrastructure.Persistence;

namespace Modules.Subscription.Module.Infrastructure.Repositories;

internal sealed class SubscriptionRepository(SubscriptionDbContext dbContext) : ISubscriptionRepository
{
    public Task AddAsync(SubscriptionAggregate subscription, CancellationToken cancellationToken)
    {
        dbContext.Subscriptions.Add(subscription);
        return Task.CompletedTask;
    }

    public Task<SubscriptionAggregate?> GetAsync(Guid subscriptionId, CancellationToken cancellationToken)
    {
        return dbContext.Subscriptions.SingleOrDefaultAsync(x => x.Id == subscriptionId, cancellationToken);
    }
}
