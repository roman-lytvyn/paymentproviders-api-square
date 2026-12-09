using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class CancelBookingRequest
{
    /// <summary>A unique key to make this request an idempotent operation.</summary>
    [JsonProperty("idempotency_key")]
    public string? IdempotencyKey { get; set; }

    /// <summary>The revision number for the booking used for optimistic concurrency.</summary>
    [JsonProperty("booking_version")]
    public long? BookingVersion { get; set; }
}
