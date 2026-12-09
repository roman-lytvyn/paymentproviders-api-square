using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Describes a subscription plan variation. A subscription plan variation represents how the subscription for a product or service is sold. For more information, see Subscription Plans and Variations.</summary>
public class CatalogSubscriptionPlanVariation
{
    /// <summary>The name of the plan variation.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>A list containing each SubscriptionPhase for this plan variation.</summary>
    [JsonProperty("phases")]
    public List<SubscriptionPhase>? Phases { get; set; }

    /// <summary>The id of the subscription plan, if there is one.</summary>
    [JsonProperty("subscription_plan_id")]
    public string? SubscriptionPlanId { get; set; }

    /// <summary>The day of the month the billing period starts.</summary>
    [JsonProperty("monthly_billing_anchor_date")]
    public long? MonthlyBillingAnchorDate { get; set; }

    /// <summary>Whether bills for this plan variation can be split for proration.</summary>
    [JsonProperty("can_prorate")]
    public bool? CanProrate { get; set; }

    /// <summary>The ID of a "successor" plan variation to this one. If the field is set, and this object is disabled at all locations, it indicates that this variation is deprecated and the object identified by the successor ID be used in its stead.</summary>
    [JsonProperty("successor_plan_variation_id")]
    public string? SuccessorPlanVariationId { get; set; }
}
