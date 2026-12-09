using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents the metadata for a <c>POINTS_MULTIPLIER</c> type of loyalty promotion incentive.</summary>
public class LoyaltyPromotionIncentivePointsMultiplierData
{
    /// <summary>The multiplier used to calculate the number of points earned each time the promotion is triggered. For example, suppose a purchase qualifies for 5 points from the base loyalty program. If the purchase also qualifies for a <c>POINTS_MULTIPLIER</c> promotion incentive with a <c>points_multiplier</c> of 3, the buyer earns a total of 15 points (5 program points x 3 promotion multiplier = 15 points). DEPRECATED at version 2023-08-16. Replaced by the <c>multiplier</c> field. One of the following is required when specifying a points multiplier: - (Recommended) The <c>multiplier</c> field. - This deprecated <c>points_multiplier</c> field. If provided in the request, Square also returns <c>multiplier</c> with the equivalent value.</summary>
    [JsonProperty("points_multiplier")]
    public long? PointsMultiplier { get; set; }

    /// <summary>The multiplier used to calculate the number of points earned each time the promotion is triggered, specified as a string representation of a decimal. Square supports multipliers up to 10x, with three point precision for decimal multipliers. For example, suppose a purchase qualifies for 4 points from the base loyalty program. If the purchase also qualifies for a <c>POINTS_MULTIPLIER</c> promotion incentive with a <c>multiplier</c> of "1.5", the buyer earns a total of 6 points (4 program points x 1.5 promotion multiplier = 6 points). Fractional points are dropped. One of the following is required when specifying a points multiplier: - (Recommended) This <c>multiplier</c> field. - The deprecated <c>points_multiplier</c> field. If provided in the request, Square also returns <c>multiplier</c> with the equivalent value.</summary>
    [JsonProperty("multiplier")]
    public string? Multiplier { get; set; }
}
