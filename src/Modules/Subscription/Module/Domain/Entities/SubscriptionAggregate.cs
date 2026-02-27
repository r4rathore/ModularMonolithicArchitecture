using BuildingBlocks;
using Modules.Subscription.Module.Domain.Events;
using Modules.Subscription.Module.Domain.ValueObjects;

namespace Modules.Subscription.Module.Domain.Entities;

public sealed class SubscriptionAggregate : AggregateRoot
{
    public Guid Id { get; private set; }
    public Guid CustomerId { get; private set; }
    public string PlanName { get; private set; } = string.Empty;
    public decimal Price { get; private set; }
    public DateTime StartedOnUtc { get; private set; }
    public DateTime NextRenewalOnUtc { get; private set; }
    public DateTime? CancelledOnUtc { get; private set; }
    public bool IsCancelled => CancelledOnUtc.HasValue;

    private SubscriptionAggregate() { }

    public static SubscriptionAggregate Create(Guid customerId, SubscriptionPlan plan, DateTime now)
    {
        var aggregate = new SubscriptionAggregate
        {
            Id = Guid.NewGuid(),
            CustomerId = customerId,
            PlanName = plan.Name,
            Price = plan.MonthlyPrice,
            StartedOnUtc = now,
            NextRenewalOnUtc = now.AddMonths(1)
        };

        aggregate.Raise(new SubscriptionCreatedDomainEvent(aggregate.Id, customerId, plan.Name));
        return aggregate;
    }

    public void UpgradeTo(SubscriptionPlan newPlan)
    {
        if (IsCancelled)
        {
            throw new InvalidOperationException("Cancelled subscriptions cannot be upgraded.");
        }

        if (PlanName == newPlan.Name)
        {
            throw new InvalidOperationException("Subscription already on requested plan.");
        }

        PlanName = newPlan.Name;
        Price = newPlan.MonthlyPrice;
        Raise(new SubscriptionUpgradedDomainEvent(Id, PlanName));
    }

    public void Cancel(DateTime now)
    {
        if (IsCancelled)
        {
            throw new InvalidOperationException("Subscription already cancelled.");
        }

        CancelledOnUtc = now;
        Raise(new SubscriptionCancelledDomainEvent(Id, now));
    }

    public void Renew(DateTime now)
    {
        if (IsCancelled)
        {
            throw new InvalidOperationException("Cancelled subscriptions cannot renew.");
        }

        if (now < NextRenewalOnUtc)
        {
            throw new InvalidOperationException("Renewal is not due yet.");
        }

        NextRenewalOnUtc = NextRenewalOnUtc.AddMonths(1);
        Raise(new SubscriptionRenewedDomainEvent(Id, NextRenewalOnUtc));
    }
}
