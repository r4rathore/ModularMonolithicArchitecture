using MediatR;

namespace Modules.Subscription.Module.Application.Commands.CreateSubscription;

public sealed record CreateSubscriptionCommand(Guid CustomerId, string PlanName) : IRequest<Guid>;
