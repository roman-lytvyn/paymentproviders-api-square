using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>A request to redeem a loyalty reward.</summary>
public class RedeemLoyaltyRewardRequest
{
    /// <summary>A unique string that identifies this <c>RedeemLoyaltyReward</c> request. Keys can be any valid string, but must be unique for every request.</summary>
    [JsonProperty("idempotency_key")]
    public string? IdempotencyKey { get; set; }

    /// <summary>The ID of the location where the reward is redeemed.</summary>
    [JsonProperty("location_id")]
    public string? LocationId { get; set; }
}
