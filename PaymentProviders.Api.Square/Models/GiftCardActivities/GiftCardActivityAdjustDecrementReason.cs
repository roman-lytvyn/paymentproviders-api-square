namespace PaymentProviders.Api.Square.Models;

/// <summary>Indicates the reason for deducting money from a gift card.</summary>
public static class GiftCardActivityAdjustDecrementReason
{
    public const string SuspiciousActivity = "SUSPICIOUS_ACTIVITY";

    public const string BalanceAccidentallyIncreased = "BALANCE_ACCIDENTALLY_INCREASED";

    public const string SupportIssue = "SUPPORT_ISSUE";

    public const string PurchaseWasRefunded = "PURCHASE_WAS_REFUNDED";
}
