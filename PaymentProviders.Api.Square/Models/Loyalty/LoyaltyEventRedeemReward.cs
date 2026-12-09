using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Provides metadata when the event <c>type</c> is <c>REDEEM_REWARD</c>.</summary>
public class LoyaltyEventRedeemReward
{
    /// <summary>The ID of the loyalty program.</summary>
    [JsonProperty("loyalty_program_id")]
    public string? LoyaltyProgramId { get; set; }

    /// <summary>The ID of the redeemed loyalty reward. This field is returned only if the event source is <c>LOYALTY_API</c>.</summary>
    [JsonProperty("reward_id")]
    public string? RewardId { get; set; }

    /// <summary>The ID of the order that redeemed the reward. This field is returned only if the Orders API is used to process orders.</summary>
    [JsonProperty("order_id")]
    public string? OrderId { get; set; }
}
