using BuildingBlocks;

namespace Modules.Subscription.Module.Domain.Events;

public sealed record SubscriptionCancelledDomainEvent(Guid SubscriptionId, DateTime CancelledOnUtc) : DomainEventBase;
