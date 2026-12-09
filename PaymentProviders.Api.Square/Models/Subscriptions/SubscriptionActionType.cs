namespace PaymentProviders.Api.Square.Models;

/// <summary>Supported types of an action as a pending change to a subscription.</summary>
public static class SubscriptionActionType
{
    public const string Cancel = "CANCEL";

    public const string Pause = "PAUSE";

    public const string Resume = "RESUME";

    public const string SwapPlan = "SWAP_PLAN";

    public const string ChangeBillingAnchorDate = "CHANGE_BILLING_ANCHOR_DATE";

    public const string Complete = "COMPLETE";
}
