using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>The set of search requirements.</summary>
public class SearchLoyaltyRewardsRequestLoyaltyRewardQuery
{
    /// <summary>The ID of the loyalty account to which the loyalty reward belongs.</summary>
    [JsonProperty("loyalty_account_id")]
    public string? LoyaltyAccountId { get; set; }

    /// <summary>The status of the loyalty reward. See LoyaltyRewardStatus for possible values</summary>
    /// <seealso cref="LoyaltyRewardStatus"/>
    [JsonProperty("status")]
    public string? Status { get; set; }
}
