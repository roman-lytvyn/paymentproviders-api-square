using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents an AccumulateLoyaltyPoints request.</summary>
public class AccumulateLoyaltyPointsRequest
{
    /// <summary>The points to add to the account. If you are using the Orders API to manage orders, specify the order ID. Otherwise, specify the points to add.</summary>
    [JsonProperty("accumulate_points")]
    public LoyaltyEventAccumulatePoints? AccumulatePoints { get; set; }

    /// <summary>A unique string that identifies the <c>AccumulateLoyaltyPoints</c> request. Keys can be any valid string but must be unique for every request.</summary>
    [JsonProperty("idempotency_key")]
    public string? IdempotencyKey { get; set; }

    /// <summary>The location where the purchase was made.</summary>
    [JsonProperty("location_id")]
    public string? LocationId { get; set; }
}
