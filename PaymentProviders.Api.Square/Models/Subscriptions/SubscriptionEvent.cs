using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Describes changes to a subscription and the subscription status.</summary>
public class SubscriptionEvent
{
    /// <summary>The ID of the subscription event.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Type of the subscription event. See SubscriptionEventSubscriptionEventType for possible values</summary>
    /// <seealso cref="SubscriptionEventSubscriptionEventType"/>
    [JsonProperty("subscription_event_type")]
    public string? SubscriptionEventType { get; set; }

    /// <summary>The <c>YYYY-MM-DD</c>-formatted date (for example, 2013-01-15) when the subscription event occurred.</summary>
    [JsonProperty("effective_date")]
    public string? EffectiveDate { get; set; }

    /// <summary>The day-of-the-month the billing anchor date was changed to, if applicable.</summary>
    [JsonProperty("monthly_billing_anchor_date")]
    public long? MonthlyBillingAnchorDate { get; set; }

    /// <summary>Additional information about the subscription event.</summary>
    [JsonProperty("info")]
    public SubscriptionEventInfo? Info { get; set; }

    /// <summary>A list of Phases, to pass phase-specific information used in the swap.</summary>
    [JsonProperty("phases")]
    public List<Phase>? Phases { get; set; }

    /// <summary>The ID of the subscription plan variation associated with the subscription.</summary>
    [JsonProperty("plan_variation_id")]
    public string? PlanVariationId { get; set; }
}
