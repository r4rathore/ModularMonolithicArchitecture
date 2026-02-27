using MediatR;

namespace Modules.Subscription.Module.Application.Commands.CancelSubscription;

public sealed record CancelSubscriptionCommand(Guid SubscriptionId) : IRequest;
