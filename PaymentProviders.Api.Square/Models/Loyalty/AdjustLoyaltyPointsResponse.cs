using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents an AdjustLoyaltyPoints request.</summary>
public class AdjustLoyaltyPointsResponse
{
    /// <summary>Any errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>The resulting event data for the adjustment.</summary>
    [JsonProperty("event")]
    public LoyaltyEvent? Event { get; set; }
}
