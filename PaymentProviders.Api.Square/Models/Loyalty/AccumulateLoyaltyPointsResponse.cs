using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents an AccumulateLoyaltyPoints response.</summary>
public class AccumulateLoyaltyPointsResponse
{
    /// <summary>Any errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>The resulting loyalty event. Starting in Square version 2022-08-17, this field is no longer returned.</summary>
    [JsonProperty("event")]
    public LoyaltyEvent? Event { get; set; }

    /// <summary>The resulting loyalty events. If the purchase qualifies for points, the <c>ACCUMULATE_POINTS</c> event is always included. When using the Orders API, the <c>ACCUMULATE_PROMOTION_POINTS</c> event is included if the purchase also qualifies for a loyalty promotion.</summary>
    [JsonProperty("events")]
    public List<LoyaltyEvent>? Events { get; set; }
}
