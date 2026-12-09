using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class CreateTerminalCheckoutRequest
{
    /// <summary>A unique string that identifies this <c>CreateCheckout</c> request. Keys can be any valid string but must be unique for every <c>CreateCheckout</c> request. See Idempotency keys for more information.</summary>
    [JsonProperty("idempotency_key")]
    public string? IdempotencyKey { get; set; }

    /// <summary>The checkout to create.</summary>
    [JsonProperty("checkout")]
    public TerminalCheckout? Checkout { get; set; }
}
