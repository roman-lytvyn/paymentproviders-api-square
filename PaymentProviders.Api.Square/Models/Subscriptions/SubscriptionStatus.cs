namespace PaymentProviders.Api.Square.Models;

/// <summary>Supported subscription statuses.</summary>
public static class SubscriptionStatus
{
    public const string Pending = "PENDING";

    public const string Active = "ACTIVE";

    public const string Canceled = "CANCELED";

    public const string Deactivated = "DEACTIVATED";

    public const string Paused = "PAUSED";

    public const string Completed = "COMPLETED";
}
