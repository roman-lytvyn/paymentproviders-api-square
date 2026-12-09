namespace PaymentProviders.Api.Square.Models;

/// <summary>Indicates the reason for deactivating a gift card.</summary>
public static class GiftCardActivityDeactivateReason
{
    public const string SuspiciousActivity = "SUSPICIOUS_ACTIVITY";

    public const string UnknownReason = "UNKNOWN_REASON";

    public const string ChargebackDeactivate = "CHARGEBACK_DEACTIVATE";
}
