namespace Modules.Subscription.Module.Domain.ValueObjects;

public sealed record SubscriptionPlan
{
    public static readonly SubscriptionPlan Basic = new("Basic", 9.99m);
    public static readonly SubscriptionPlan Standard = new("Standard", 14.99m);
    public static readonly SubscriptionPlan Premium = new("Premium", 19.99m);

    public string Name { get; }
    public decimal MonthlyPrice { get; }

    private SubscriptionPlan(string name, decimal monthlyPrice)
    {
        Name = name;
        MonthlyPrice = monthlyPrice;
    }

    public static SubscriptionPlan FromName(string plan) => plan.Trim().ToLowerInvariant() switch
    {
        "basic" => Basic,
        "standard" => Standard,
        "premium" => Premium,
        _ => throw new ArgumentOutOfRangeException(nameof(plan), $"Unknown plan {plan}")
    };
}
