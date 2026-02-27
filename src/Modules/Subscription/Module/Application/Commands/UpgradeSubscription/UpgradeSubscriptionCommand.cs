using MediatR;

namespace Modules.Subscription.Module.Application.Commands.UpgradeSubscription;

public sealed record UpgradeSubscriptionCommand(Guid SubscriptionId, string NewPlanName) : IRequest;
