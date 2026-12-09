using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents a contract to redeem loyalty points for a reward tier discount. Loyalty rewards can be in an ISSUED, REDEEMED, or DELETED state. For more information, see Manage loyalty rewards.</summary>
public class LoyaltyReward
{
    /// <summary>The Square-assigned ID of the loyalty reward.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>The status of a loyalty reward. See LoyaltyRewardStatus for possible values</summary>
    /// <seealso cref="LoyaltyRewardStatus"/>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>The Square-assigned ID of the loyalty account to which the reward belongs.</summary>
    [JsonProperty("loyalty_account_id")]
    public string? LoyaltyAccountId { get; set; }

    /// <summary>The Square-assigned ID of the reward tier used to create the reward.</summary>
    [JsonProperty("reward_tier_id")]
    public string? RewardTierId { get; set; }

    /// <summary>The number of loyalty points used for the reward.</summary>
    [JsonProperty("points")]
    public long? Points { get; set; }

    /// <summary>The Square-assigned ID of the order to which the reward is attached.</summary>
    [JsonProperty("order_id")]
    public string? OrderId { get; set; }

    /// <summary>The timestamp when the reward was created, in RFC 3339 format.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>The timestamp when the reward was last updated, in RFC 3339 format.</summary>
    [JsonProperty("updated_at")]
    public string? UpdatedAt { get; set; }

    /// <summary>The timestamp when the reward was redeemed, in RFC 3339 format.</summary>
    [JsonProperty("redeemed_at")]
    public string? RedeemedAt { get; set; }
}
