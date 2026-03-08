namespace StreamingPlatform.BuildingBlocks.Events;

using StreamingPlatform.BuildingBlocks.EventBus;

public sealed record OrderCreatedEvent(Guid OrderId, Guid UserId, Guid PlanId, decimal Amount) : IIntegrationEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOnUtc { get; } = DateTime.UtcNow;
}

public sealed record PaymentProcessedEvent(Guid PaymentId, Guid OrderId, Guid UserId, Guid PlanId, decimal Amount, bool Successful) : IIntegrationEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOnUtc { get; } = DateTime.UtcNow;
}

public sealed record SubscriptionActivatedEvent(Guid SubscriptionId, Guid UserId, Guid PlanId) : IIntegrationEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOnUtc { get; } = DateTime.UtcNow;
}

public sealed record TransactionRecordedEvent(Guid TransactionId, Guid PaymentId, Guid OrderId, decimal Amount) : IIntegrationEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOnUtc { get; } = DateTime.UtcNow;
}
