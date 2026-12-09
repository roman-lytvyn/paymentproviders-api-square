using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>A request to create a new loyalty account.</summary>
public class CreateLoyaltyAccountRequest
{
    /// <summary>The loyalty account to create.</summary>
    [JsonProperty("loyalty_account")]
    public LoyaltyAccount? LoyaltyAccount { get; set; }

    /// <summary>A unique string that identifies this <c>CreateLoyaltyAccount</c> request. Keys can be any valid string, but must be unique for every request.</summary>
    [JsonProperty("idempotency_key")]
    public string? IdempotencyKey { get; set; }
}
