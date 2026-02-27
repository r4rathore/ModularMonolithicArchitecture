using BuildingBlocks;

namespace Modules.Subscription.Module.Domain.Events;

public sealed record SubscriptionCreatedDomainEvent(Guid SubscriptionId, Guid CustomerId, string PlanName) : DomainEventBase;
