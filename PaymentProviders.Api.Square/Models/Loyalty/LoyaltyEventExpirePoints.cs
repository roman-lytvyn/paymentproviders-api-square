using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Provides metadata when the event <c>type</c> is <c>EXPIRE_POINTS</c>.</summary>
public class LoyaltyEventExpirePoints
{
    /// <summary>The Square-assigned ID of the loyalty program.</summary>
    [JsonProperty("loyalty_program_id")]
    public string? LoyaltyProgramId { get; set; }

    /// <summary>The number of points expired.</summary>
    [JsonProperty("points")]
    public long? Points { get; set; }
}
