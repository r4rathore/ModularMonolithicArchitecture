using BuildingBlocks;
using Microsoft.EntityFrameworkCore;
using Modules.Subscription.Module;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .CreateLogger();

builder.Host.UseSerilog();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddCrossCuttingInfrastructure();
builder.Services.AddSubscriptionModule(builder.Configuration);
builder.Services.AddSingleton<IIdempotencyStore, InMemoryIdempotencyStore>();

var app = builder.Build();

app.UseGlobalExceptionHandling();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapSubscriptionEndpoints();

app.Run();

internal sealed class InMemoryIdempotencyStore : IIdempotencyStore
{
    private readonly HashSet<Guid> _requestIds = [];

    public Task<bool> ExistsAsync(Guid requestId, CancellationToken cancellationToken)
        => Task.FromResult(_requestIds.Contains(requestId));

    public Task SaveAsync(Guid requestId, CancellationToken cancellationToken)
    {
        _requestIds.Add(requestId);
        return Task.CompletedTask;
    }
}
