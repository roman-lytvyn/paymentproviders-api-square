using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Provides metadata when the event <c>type</c> is <c>CREATE_REWARD</c>.</summary>
public class LoyaltyEventCreateReward
{
    /// <summary>The ID of the loyalty program.</summary>
    [JsonProperty("loyalty_program_id")]
    public string? LoyaltyProgramId { get; set; }

    /// <summary>The Square-assigned ID of the created loyalty reward. This field is returned only if the event source is <c>LOYALTY_API</c>.</summary>
    [JsonProperty("reward_id")]
    public string? RewardId { get; set; }

    /// <summary>The loyalty points used to create the reward.</summary>
    [JsonProperty("points")]
    public long? Points { get; set; }
}
