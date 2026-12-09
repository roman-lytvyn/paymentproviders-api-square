using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>A response that includes the loyalty reward created.</summary>
public class CreateLoyaltyRewardResponse
{
    /// <summary>Any errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>The loyalty reward created.</summary>
    [JsonProperty("reward")]
    public LoyaltyReward? Reward { get; set; }
}
