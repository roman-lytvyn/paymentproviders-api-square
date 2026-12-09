using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents the number of times a buyer can earn points during a loyalty promotion. If this field is not set, buyers can trigger the promotion an unlimited number of times to earn points during the time that the promotion is available. A purchase that is disqualified from earning points because of this limit might qualify for another active promotion.</summary>
public class LoyaltyPromotionTriggerLimit
{
    /// <summary>The maximum number of times a buyer can trigger the promotion during the specified <c>interval</c>.</summary>
    [JsonProperty("times")]
    public long? Times { get; set; }

    /// <summary>The time period the limit applies to. See LoyaltyPromotionTriggerLimitInterval for possible values</summary>
    /// <seealso cref="LoyaltyPromotionTriggerLimitInterval"/>
    [JsonProperty("interval")]
    public string? Interval { get; set; }
}
