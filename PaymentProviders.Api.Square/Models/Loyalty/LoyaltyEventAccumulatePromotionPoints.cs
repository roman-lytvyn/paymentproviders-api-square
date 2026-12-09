using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Provides metadata when the event <c>type</c> is <c>ACCUMULATE_PROMOTION_POINTS</c>.</summary>
public class LoyaltyEventAccumulatePromotionPoints
{
    /// <summary>The Square-assigned ID of the loyalty program.</summary>
    [JsonProperty("loyalty_program_id")]
    public string? LoyaltyProgramId { get; set; }

    /// <summary>The Square-assigned ID of the loyalty promotion.</summary>
    [JsonProperty("loyalty_promotion_id")]
    public string? LoyaltyPromotionId { get; set; }

    /// <summary>The number of points earned by the event.</summary>
    [JsonProperty("points")]
    public long? Points { get; set; }

    /// <summary>The ID of the order for which the buyer earned the promotion points. Only applications that use the Orders API to process orders can trigger this event.</summary>
    [JsonProperty("order_id")]
    public string? OrderId { get; set; }
}
