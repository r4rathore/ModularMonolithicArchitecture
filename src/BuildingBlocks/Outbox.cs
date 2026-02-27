using System.Text.Json;
using Microsoft.EntityFrameworkCore;

namespace BuildingBlocks;

public sealed class OutboxMessage
{
    public Guid Id { get; set; }
    public DateTime OccurredOnUtc { get; set; }
    public string Type { get; set; } = string.Empty;
    public string Payload { get; set; } = string.Empty;
    public DateTime? ProcessedOnUtc { get; set; }
}

public interface IOutboxWriter
{
    Task AddAsync(IDomainEvent domainEvent, CancellationToken cancellationToken);
}

internal sealed class EfOutboxWriter(DbContext dbContext) : IOutboxWriter
{
    public Task AddAsync(IDomainEvent domainEvent, CancellationToken cancellationToken)
    {
        dbContext.Set<OutboxMessage>().Add(new OutboxMessage
        {
            Id = Guid.NewGuid(),
            OccurredOnUtc = domainEvent.OccurredOnUtc,
            Type = domainEvent.GetType().AssemblyQualifiedName ?? domainEvent.GetType().Name,
            Payload = JsonSerializer.Serialize(domainEvent)
        });

        return Task.CompletedTask;
    }
}
