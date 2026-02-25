using SharedKernel;

namespace Orders.Domain;

public sealed class Order : Entity<Guid>
{
    private readonly List<IDomainEvent> _domainEvents = new();

    public Guid CustomerId { get; private set; }
    public decimal TotalAmount { get; private set; }
    public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

    private Order() { }

    public static Order Create(Guid customerId, decimal totalAmount)
    {
        if (totalAmount <= 0) throw new InvalidOperationException("Order total must be greater than zero.");

        var order = new Order
        {
            Id = Guid.NewGuid(),
            CustomerId = customerId,
            TotalAmount = totalAmount
        };

        order._domainEvents.Add(new OrderPlacedDomainEvent(order.Id, order.CustomerId, order.TotalAmount, DateTime.UtcNow));
        return order;
    }

    public void ClearDomainEvents() => _domainEvents.Clear();
}
