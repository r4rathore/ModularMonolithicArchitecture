namespace ECommerce.BuildingBlocks;

public interface IDomainEvent
{
    DateTime OccurredOnUtc { get; }
}

public interface IEventBus
{
    void Publish(IDomainEvent domainEvent);
    IReadOnlyCollection<IDomainEvent> GetAll();
}

public sealed class InMemoryEventBus : IEventBus
{
    private readonly List<IDomainEvent> _events = new();

    public void Publish(IDomainEvent domainEvent) => _events.Add(domainEvent);

    public IReadOnlyCollection<IDomainEvent> GetAll() => _events.AsReadOnly();
}

public sealed record Result(bool IsSuccess, string? Error)
{
    public static Result Success() => new(true, null);
    public static Result Failure(string error) => new(false, error);
}

public sealed record Result<T>(bool IsSuccess, T? Value, string? Error)
{
    public static Result<T> Success(T value) => new(true, value, null);
    public static Result<T> Failure(string error) => new(false, default, error);
}
