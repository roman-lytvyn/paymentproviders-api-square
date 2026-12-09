using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents a RetrieveLoyaltyPromotionPromotions response.</summary>
public class RetrieveLoyaltyPromotionResponse
{
    /// <summary>Any errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>The retrieved loyalty promotion.</summary>
    [JsonProperty("loyalty_promotion")]
    public LoyaltyPromotion? LoyaltyPromotion { get; set; }
}
