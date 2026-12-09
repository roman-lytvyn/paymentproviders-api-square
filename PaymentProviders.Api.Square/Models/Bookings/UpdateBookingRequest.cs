using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class UpdateBookingRequest
{
    /// <summary>A unique key to make this request an idempotent operation.</summary>
    [JsonProperty("idempotency_key")]
    public string? IdempotencyKey { get; set; }

    /// <summary>The booking to be updated. Individual attributes explicitly specified here override the corresponding values of the existing booking.</summary>
    [JsonProperty("booking")]
    public Booking? Booking { get; set; }
}
