using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Provides metadata when the event <c>type</c> is <c>ACCUMULATE_POINTS</c>.</summary>
public class LoyaltyEventAccumulatePoints
{
    /// <summary>The ID of the loyalty program.</summary>
    [JsonProperty("loyalty_program_id")]
    public string? LoyaltyProgramId { get; set; }

    /// <summary>The number of points accumulated by the event.</summary>
    [JsonProperty("points")]
    public long? Points { get; set; }

    /// <summary>The ID of the order for which the buyer accumulated the points. This field is returned only if the Orders API is used to process orders.</summary>
    [JsonProperty("order_id")]
    public string? OrderId { get; set; }
}
