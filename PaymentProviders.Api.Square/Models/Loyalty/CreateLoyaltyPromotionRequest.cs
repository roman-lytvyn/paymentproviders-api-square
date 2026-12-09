using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents a CreateLoyaltyPromotion request.</summary>
public class CreateLoyaltyPromotionRequest
{
    /// <summary>The loyalty promotion to create.</summary>
    [JsonProperty("loyalty_promotion")]
    public LoyaltyPromotion? LoyaltyPromotion { get; set; }

    /// <summary>A unique identifier for this request, which is used to ensure idempotency. For more information, see Idempotency.</summary>
    [JsonProperty("idempotency_key")]
    public string? IdempotencyKey { get; set; }
}
