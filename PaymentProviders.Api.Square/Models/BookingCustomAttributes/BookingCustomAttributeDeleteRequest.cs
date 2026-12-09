using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents an individual delete request in a BulkDeleteBookingCustomAttributes request. An individual request contains a booking ID, the custom attribute to delete, and an optional idempotency key.</summary>
public class BookingCustomAttributeDeleteRequest
{
    /// <summary>The ID of the target booking.</summary>
    [JsonProperty("booking_id")]
    public string? BookingId { get; set; }

    /// <summary>The key of the custom attribute to delete. This key must match the <c>key</c> of a custom attribute definition in the Square seller account. If the requesting application is not the definition owner, you must use the qualified key.</summary>
    [JsonProperty("key")]
    public string? Key { get; set; }
}
