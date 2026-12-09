using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class CreateBookingRequest
{
    /// <summary>A unique key to make this request an idempotent operation.</summary>
    [JsonProperty("idempotency_key")]
    public string? IdempotencyKey { get; set; }

    /// <summary>The details of the booking to be created.</summary>
    [JsonProperty("booking")]
    public Booking? Booking { get; set; }
}
