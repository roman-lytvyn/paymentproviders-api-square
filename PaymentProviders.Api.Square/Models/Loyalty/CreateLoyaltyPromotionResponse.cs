using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents a CreateLoyaltyPromotion response. Either <c>loyalty_promotion</c> or <c>errors</c> is present in the response.</summary>
public class CreateLoyaltyPromotionResponse
{
    /// <summary>Any errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>The new loyalty promotion.</summary>
    [JsonProperty("loyalty_promotion")]
    public LoyaltyPromotion? LoyaltyPromotion { get; set; }
}
