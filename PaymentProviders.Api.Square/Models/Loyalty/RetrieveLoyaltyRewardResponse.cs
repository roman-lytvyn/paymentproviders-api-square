using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>A response that includes the loyalty reward.</summary>
public class RetrieveLoyaltyRewardResponse
{
    /// <summary>Any errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>The loyalty reward retrieved.</summary>
    [JsonProperty("reward")]
    public LoyaltyReward? Reward { get; set; }
}
