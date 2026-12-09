using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Defines input parameters in a call to the BulkSwapPlan endpoint.</summary>
public class BulkSwapPlanRequest
{
    /// <summary>The ID of the new subscription plan variation. This field is required.</summary>
    [JsonProperty("new_plan_variation_id")]
    public string? NewPlanVariationId { get; set; }

    /// <summary>The ID of the plan variation whose subscriptions should be swapped. Active subscriptions using this plan variation will be subscribed to the new plan variation on their next billing day.</summary>
    [JsonProperty("old_plan_variation_id")]
    public string? OldPlanVariationId { get; set; }

    /// <summary>The ID of the location to associate with the swapped subscriptions.</summary>
    [JsonProperty("location_id")]
    public string? LocationId { get; set; }
}
