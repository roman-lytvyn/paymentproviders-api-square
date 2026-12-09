namespace PaymentProviders.Api.Square.Models;

/// <summary>Indicates the status of a loyalty promotion.</summary>
public static class LoyaltyPromotionStatus
{
    public const string Active = "ACTIVE";

    public const string Ended = "ENDED";

    public const string Canceled = "CANCELED";

    public const string Scheduled = "SCHEDULED";
}
