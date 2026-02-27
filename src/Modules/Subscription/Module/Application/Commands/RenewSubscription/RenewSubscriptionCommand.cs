using MediatR;

namespace Modules.Subscription.Module.Application.Commands.RenewSubscription;

public sealed record RenewSubscriptionCommand(Guid SubscriptionId) : IRequest;
