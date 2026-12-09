namespace PaymentProviders.Api.Square.Models;

/// <summary>Indicates the time period that the trigger limit applies to, which is used to determine the number of times a buyer can earn points for a loyalty promotion.</summary>
public static class LoyaltyPromotionTriggerLimitInterval
{
    public const string AllTime = "ALL_TIME";

    public const string Day = "DAY";
}
