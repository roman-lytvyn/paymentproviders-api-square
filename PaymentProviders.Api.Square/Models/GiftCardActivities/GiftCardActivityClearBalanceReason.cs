namespace PaymentProviders.Api.Square.Models;

/// <summary>Indicates the reason for clearing the balance of a gift card.</summary>
public static class GiftCardActivityClearBalanceReason
{
    public const string SuspiciousActivity = "SUSPICIOUS_ACTIVITY";

    public const string ReuseGiftcard = "REUSE_GIFTCARD";

    public const string UnknownReason = "UNKNOWN_REASON";
}
