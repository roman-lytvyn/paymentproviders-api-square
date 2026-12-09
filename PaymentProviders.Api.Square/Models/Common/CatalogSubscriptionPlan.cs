using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Describes a subscription plan. A subscription plan represents what you want to sell in a subscription model, and includes references to each of the associated subscription plan variations. For more information, see Subscription Plans and Variations.</summary>
public class CatalogSubscriptionPlan
{
    /// <summary>The name of the plan.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>A list of SubscriptionPhase containing the SubscriptionPhase for this plan. This field it required. Not including this field will throw a REQUIRED_FIELD_MISSING error</summary>
    [JsonProperty("phases")]
    public List<SubscriptionPhase>? Phases { get; set; }

    /// <summary>The list of subscription plan variations available for this product</summary>
    [JsonProperty("subscription_plan_variations")]
    public List<CatalogObject>? SubscriptionPlanVariations { get; set; }

    /// <summary>The list of IDs of <c>CatalogItems</c> that are eligible for subscription by this SubscriptionPlan's variations.</summary>
    [JsonProperty("eligible_item_ids")]
    public List<string>? EligibleItemIds { get; set; }

    /// <summary>The list of IDs of <c>CatalogCategory</c> that are eligible for subscription by this SubscriptionPlan's variations.</summary>
    [JsonProperty("eligible_category_ids")]
    public List<string>? EligibleCategoryIds { get; set; }

    /// <summary>If true, all items in the merchant's catalog are subscribable by this SubscriptionPlan.</summary>
    [JsonProperty("all_items")]
    public bool? AllItems { get; set; }
}
