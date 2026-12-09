using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents how points for a loyalty promotion are calculated, either by multiplying the points earned from the base program or by adding a specified number of points to the points earned from the base program.</summary>
public class LoyaltyPromotionIncentive
{
    /// <summary>The type of points incentive. See LoyaltyPromotionIncentiveType for possible values</summary>
    /// <seealso cref="LoyaltyPromotionIncentiveType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>Additional data for a <c>POINTS_MULTIPLIER</c> incentive type.</summary>
    [JsonProperty("points_multiplier_data")]
    public LoyaltyPromotionIncentivePointsMultiplierData? PointsMultiplierData { get; set; }

    /// <summary>Additional data for a <c>POINTS_ADDITION</c> incentive type.</summary>
    [JsonProperty("points_addition_data")]
    public LoyaltyPromotionIncentivePointsAdditionData? PointsAdditionData { get; set; }
}
