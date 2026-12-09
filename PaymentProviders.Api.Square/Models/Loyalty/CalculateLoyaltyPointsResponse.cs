using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents a CalculateLoyaltyPoints response.</summary>
public class CalculateLoyaltyPointsResponse
{
    /// <summary>Any errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>The number of points that the buyer can earn from the base loyalty program.</summary>
    [JsonProperty("points")]
    public long? Points { get; set; }

    /// <summary>The number of points that the buyer can earn from a loyalty promotion. To be eligible to earn promotion points, the purchase must first qualify for program points. When <c>order_id</c> is not provided in the request, this value is always 0.</summary>
    [JsonProperty("promotion_points")]
    public long? PromotionPoints { get; set; }
}
