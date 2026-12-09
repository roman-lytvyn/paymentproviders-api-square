using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents a Square loyalty program. Loyalty programs define how buyers can earn points and redeem points for rewards. Square sellers can have only one loyalty program, which is created and managed from the Seller Dashboard. For more information, see Loyalty Program Overview.</summary>
public class LoyaltyProgram
{
    /// <summary>The Square-assigned ID of the loyalty program. Updates to the loyalty program do not modify the identifier.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Whether the program is currently active. See LoyaltyProgramStatus for possible values</summary>
    /// <seealso cref="LoyaltyProgramStatus"/>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>The list of rewards for buyers, sorted by ascending points.</summary>
    [JsonProperty("reward_tiers")]
    public List<LoyaltyProgramRewardTier>? RewardTiers { get; set; }

    /// <summary>If present, details for how points expire.</summary>
    [JsonProperty("expiration_policy")]
    public LoyaltyProgramExpirationPolicy? ExpirationPolicy { get; set; }

    /// <summary>A cosmetic name for the “points” currency.</summary>
    [JsonProperty("terminology")]
    public LoyaltyProgramTerminology? Terminology { get; set; }

    /// <summary>The locations at which the program is active.</summary>
    [JsonProperty("location_ids")]
    public List<string>? LocationIds { get; set; }

    /// <summary>The timestamp when the program was created, in RFC 3339 format.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>The timestamp when the reward was last updated, in RFC 3339 format.</summary>
    [JsonProperty("updated_at")]
    public string? UpdatedAt { get; set; }

    /// <summary>Defines how buyers can earn loyalty points from the base loyalty program. To check for associated loyalty promotions that enable buyers to earn extra points, call ListLoyaltyPromotions.</summary>
    [JsonProperty("accrual_rules")]
    public List<LoyaltyProgramAccrualRule>? AccrualRules { get; set; }
}
