using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents the metadata for a <c>POINTS_ADDITION</c> type of loyalty promotion incentive.</summary>
public class LoyaltyPromotionIncentivePointsAdditionData
{
    /// <summary>The number of additional points to earn each time the promotion is triggered. For example, suppose a purchase qualifies for 5 points from the base loyalty program. If the purchase also qualifies for a <c>POINTS_ADDITION</c> promotion incentive with a <c>points_addition</c> of 3, the buyer earns a total of 8 points (5 program points + 3 promotion points = 8 points).</summary>
    [JsonProperty("points_addition")]
    public long? PointsAddition { get; set; }
}
