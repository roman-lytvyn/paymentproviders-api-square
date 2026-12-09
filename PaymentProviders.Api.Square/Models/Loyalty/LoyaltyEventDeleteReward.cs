using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Provides metadata when the event <c>type</c> is <c>DELETE_REWARD</c>.</summary>
public class LoyaltyEventDeleteReward
{
    /// <summary>The ID of the loyalty program.</summary>
    [JsonProperty("loyalty_program_id")]
    public string? LoyaltyProgramId { get; set; }

    /// <summary>The ID of the deleted loyalty reward. This field is returned only if the event source is <c>LOYALTY_API</c>.</summary>
    [JsonProperty("reward_id")]
    public string? RewardId { get; set; }

    /// <summary>The number of points returned to the loyalty account.</summary>
    [JsonProperty("points")]
    public long? Points { get; set; }
}
