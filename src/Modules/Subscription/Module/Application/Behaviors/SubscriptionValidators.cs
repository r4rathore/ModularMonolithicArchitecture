using BuildingBlocks;
using Modules.Subscription.Module.Application.Commands.CreateSubscription;
using Modules.Subscription.Module.Application.Commands.UpgradeSubscription;

namespace Modules.Subscription.Module.Application.Behaviors;

internal sealed class CreateSubscriptionValidator : IRequestValidator<CreateSubscriptionCommand>
{
    public IReadOnlyCollection<string> Validate(CreateSubscriptionCommand request)
    {
        var errors = new List<string>();
        if (request.CustomerId == Guid.Empty) errors.Add("CustomerId is required.");
        if (string.IsNullOrWhiteSpace(request.PlanName)) errors.Add("PlanName is required.");
        return errors;
    }
}

internal sealed class UpgradeSubscriptionValidator : IRequestValidator<UpgradeSubscriptionCommand>
{
    public IReadOnlyCollection<string> Validate(UpgradeSubscriptionCommand request)
    {
        var errors = new List<string>();
        if (request.SubscriptionId == Guid.Empty) errors.Add("SubscriptionId is required.");
        if (string.IsNullOrWhiteSpace(request.NewPlanName)) errors.Add("NewPlanName is required.");
        return errors;
    }
}
