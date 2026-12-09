using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Provides metadata when the event <c>type</c> is <c>ADJUST_POINTS</c>.</summary>
public class LoyaltyEventAdjustPoints
{
    /// <summary>The Square-assigned ID of the loyalty program.</summary>
    [JsonProperty("loyalty_program_id")]
    public string? LoyaltyProgramId { get; set; }

    /// <summary>The number of points added or removed.</summary>
    [JsonProperty("points")]
    public long? Points { get; set; }

    /// <summary>The reason for the adjustment of points.</summary>
    [JsonProperty("reason")]
    public string? Reason { get; set; }
}
