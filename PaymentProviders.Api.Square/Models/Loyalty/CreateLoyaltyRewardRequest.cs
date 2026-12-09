using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>A request to create a loyalty reward.</summary>
public class CreateLoyaltyRewardRequest
{
    /// <summary>The reward to create.</summary>
    [JsonProperty("reward")]
    public LoyaltyReward? Reward { get; set; }

    /// <summary>A unique string that identifies this <c>CreateLoyaltyReward</c> request. Keys can be any valid string, but must be unique for every request.</summary>
    [JsonProperty("idempotency_key")]
    public string? IdempotencyKey { get; set; }
}
