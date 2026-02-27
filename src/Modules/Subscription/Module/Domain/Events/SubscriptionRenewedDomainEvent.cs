using BuildingBlocks;

namespace Modules.Subscription.Module.Domain.Events;

public sealed record SubscriptionRenewedDomainEvent(Guid SubscriptionId, DateTime NewRenewalDateUtc) : DomainEventBase;
