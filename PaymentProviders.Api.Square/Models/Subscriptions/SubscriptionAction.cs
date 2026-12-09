using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents an action as a pending change to a subscription.</summary>
public class SubscriptionAction
{
    /// <summary>The ID of an action scoped to a subscription.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>The type of the action. See SubscriptionActionType for possible values</summary>
    /// <seealso cref="SubscriptionActionType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>The <c>YYYY-MM-DD</c>-formatted date when the action occurs on the subscription.</summary>
    [JsonProperty("effective_date")]
    public string? EffectiveDate { get; set; }

    /// <summary>The new billing anchor day value, for a <c>CHANGE_BILLING_ANCHOR_DATE</c> action.</summary>
    [JsonProperty("monthly_billing_anchor_date")]
    public long? MonthlyBillingAnchorDate { get; set; }

    /// <summary>A list of Phases, to pass phase-specific information used in the swap.</summary>
    [JsonProperty("phases")]
    public List<Phase>? Phases { get; set; }

    /// <summary>The target subscription plan variation that a subscription switches to, for a <c>SWAP_PLAN</c> action.</summary>
    [JsonProperty("new_plan_variation_id")]
    public string? NewPlanVariationId { get; set; }
}
