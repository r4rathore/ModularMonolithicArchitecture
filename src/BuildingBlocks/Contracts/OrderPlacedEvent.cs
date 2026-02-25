namespace BuildingBlocks.Contracts;

public sealed record OrderPlacedEvent(Guid OrderId, Guid CustomerId, decimal TotalAmount, DateTime OccurredOnUtc);
