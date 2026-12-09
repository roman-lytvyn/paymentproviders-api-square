using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents a response for an individual upsert request in a BulkDeleteBookingCustomAttributes operation.</summary>
public class BookingCustomAttributeDeleteResponse
{
    /// <summary>The ID of the booking associated with the custom attribute.</summary>
    [JsonProperty("booking_id")]
    public string? BookingId { get; set; }

    /// <summary>Any errors that occurred while processing the individual request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }
}
