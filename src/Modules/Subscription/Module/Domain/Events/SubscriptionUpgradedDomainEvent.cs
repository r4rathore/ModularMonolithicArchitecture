using BuildingBlocks;

namespace Modules.Subscription.Module.Domain.Events;

public sealed record SubscriptionUpgradedDomainEvent(Guid SubscriptionId, string NewPlanName) : DomainEventBase;
