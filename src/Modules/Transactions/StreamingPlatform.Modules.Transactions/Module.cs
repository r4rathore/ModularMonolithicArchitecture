using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Driver;
using StreamingPlatform.BuildingBlocks.EventBus;
using StreamingPlatform.BuildingBlocks.Events;

namespace StreamingPlatform.Modules.Transactions;

public static class TransactionsModule
{
    public static IServiceCollection AddTransactionsModule(this IServiceCollection services, IConfiguration configuration)
    {
        var conn = configuration["Transactions:MongoConnectionString"];
        services.AddSingleton(new MongoClient(conn));
        services.Configure<TransactionsOptions>(configuration.GetSection("Transactions"));
        services.AddSingleton<TransactionEventHandler>();
        return services;
    }

    public static IServiceProvider RegisterTransactionsEventHandlers(this IServiceProvider provider)
    {
        var bus = provider.GetRequiredService<IEventBus>();
        var handler = provider.GetRequiredService<TransactionEventHandler>();
        bus.Subscribe<PaymentProcessedEvent>(handler.HandleAsync);
        return provider;
    }
}

public sealed class TransactionsOptions
{
    public string MongoConnectionString { get; init; } = string.Empty;
    public string DatabaseName { get; init; } = "StreamingTransactions";
    public string CollectionName { get; init; } = "TransactionLogs";
}

public sealed class TransactionDocument
{
    [BsonId] public ObjectId Id { get; set; }
    public Guid TransactionId { get; set; }
    public Guid OrderId { get; set; }
    public Guid PaymentId { get; set; }
    public decimal Amount { get; set; }
    public DateTime CreatedOnUtc { get; set; }
}

internal sealed class TransactionEventHandler(IEventBus eventBus)
{
    public Task HandleAsync(PaymentProcessedEvent integrationEvent, CancellationToken ct)
    {
        if (!integrationEvent.Successful) return Task.CompletedTask;
        return eventBus.PublishAsync(
            new TransactionRecordedEvent(Guid.NewGuid(), integrationEvent.PaymentId, integrationEvent.OrderId, integrationEvent.Amount),
            ct);
    }
}
