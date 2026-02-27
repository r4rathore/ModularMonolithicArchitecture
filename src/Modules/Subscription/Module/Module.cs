using BuildingBlocks;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Modules.Subscription.Module.Application.Abstractions;
using Modules.Subscription.Module.Application.Commands.CancelSubscription;
using Modules.Subscription.Module.Application.Commands.CreateSubscription;
using Modules.Subscription.Module.Application.Commands.RenewSubscription;
using Modules.Subscription.Module.Application.Commands.UpgradeSubscription;
using Modules.Subscription.Module.Infrastructure.Persistence;
using Modules.Subscription.Module.Infrastructure.Repositories;

namespace Modules.Subscription.Module;

public static class Module
{
    public static IServiceCollection AddSubscriptionModule(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<SubscriptionDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

        services.AddScoped<DbContext>(sp => sp.GetRequiredService<SubscriptionDbContext>());
        services.AddScoped<ISubscriptionRepository, SubscriptionRepository>();
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(Module).Assembly));

        return services;
    }

    public static IEndpointRouteBuilder MapSubscriptionEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapPost("/api/subscriptions", async (CreateSubscriptionCommand command, ISender sender) =>
        {
            var id = await sender.Send(command);
            return Results.Created($"/api/subscriptions/{id}", new { subscriptionId = id });
        });

        endpoints.MapPut("/api/subscriptions/{id:guid}/upgrade", async (Guid id, UpgradeSubscriptionRequest request, ISender sender) =>
        {
            await sender.Send(new UpgradeSubscriptionCommand(id, request.NewPlanName));
            return Results.NoContent();
        });

        endpoints.MapPut("/api/subscriptions/{id:guid}/cancel", async (Guid id, ISender sender) =>
        {
            await sender.Send(new CancelSubscriptionCommand(id));
            return Results.NoContent();
        });

        endpoints.MapPut("/api/subscriptions/{id:guid}/renew", async (Guid id, ISender sender) =>
        {
            await sender.Send(new RenewSubscriptionCommand(id));
            return Results.NoContent();
        });

        return endpoints;
    }

    public sealed record UpgradeSubscriptionRequest(string NewPlanName);
}
