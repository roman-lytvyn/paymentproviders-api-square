using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>A response that includes the <c>LoyaltyEvent</c> published for redeeming the reward.</summary>
public class RedeemLoyaltyRewardResponse
{
    /// <summary>Any errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>The <c>LoyaltyEvent</c> for redeeming the reward.</summary>
    [JsonProperty("event")]
    public LoyaltyEvent? Event { get; set; }
}
