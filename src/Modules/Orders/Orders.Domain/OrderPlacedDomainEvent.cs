using SharedKernel;

namespace Orders.Domain;

public sealed record OrderPlacedDomainEvent(Guid OrderId, Guid CustomerId, decimal TotalAmount, DateTime OccurredOnUtc) : IDomainEvent;
