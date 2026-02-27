using BuildingBlocks;
using Microsoft.EntityFrameworkCore;
using Modules.Subscription.Module.Domain.Entities;

namespace Modules.Subscription.Module.Infrastructure.Persistence;

internal sealed class SubscriptionDbContext(DbContextOptions<SubscriptionDbContext> options) : DbContext(options)
{
    internal DbSet<SubscriptionAggregate> Subscriptions => Set<SubscriptionAggregate>();
    internal DbSet<OutboxMessage> OutboxMessages => Set<OutboxMessage>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("subscription");
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(SubscriptionDbContext).Assembly);
    }
}
