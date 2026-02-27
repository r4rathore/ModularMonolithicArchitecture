using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Modules.Subscription.Module.Domain.Entities;

namespace Modules.Subscription.Module.Infrastructure.Persistence;

internal sealed class SubscriptionConfiguration : IEntityTypeConfiguration<SubscriptionAggregate>
{
    public void Configure(EntityTypeBuilder<SubscriptionAggregate> builder)
    {
        builder.ToTable("subscriptions");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.PlanName).HasMaxLength(50).IsRequired();
        builder.Property(x => x.Price).HasPrecision(10, 2);
        builder.HasIndex(x => new { x.CustomerId, x.IsCancelled });
        builder.Ignore(x => x.DomainEvents);
        builder.Property(x => x.IsCancelled);
    }
}
