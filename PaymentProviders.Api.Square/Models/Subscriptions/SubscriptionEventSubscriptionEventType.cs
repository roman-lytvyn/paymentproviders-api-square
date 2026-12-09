namespace PaymentProviders.Api.Square.Models;

/// <summary>Supported types of an event occurred to a subscription.</summary>
public static class SubscriptionEventSubscriptionEventType
{
    public const string StartSubscription = "START_SUBSCRIPTION";

    public const string PlanChange = "PLAN_CHANGE";

    public const string StopSubscription = "STOP_SUBSCRIPTION";

    public const string DeactivateSubscription = "DEACTIVATE_SUBSCRIPTION";

    public const string ResumeSubscription = "RESUME_SUBSCRIPTION";

    public const string PauseSubscription = "PAUSE_SUBSCRIPTION";

    public const string BillingAnchorDateChanged = "BILLING_ANCHOR_DATE_CHANGED";
}
