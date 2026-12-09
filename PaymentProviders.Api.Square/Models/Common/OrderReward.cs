using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents a reward that can be applied to an order if the necessary reward tier criteria are met. Rewards are created through the Loyalty API.</summary>
public class OrderReward
{
    /// <summary>The identifier of the reward.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>The identifier of the reward tier corresponding to this reward.</summary>
    [JsonProperty("reward_tier_id")]
    public string? RewardTierId { get; set; }
}
