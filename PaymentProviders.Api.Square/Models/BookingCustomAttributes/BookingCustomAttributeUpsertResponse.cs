using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents a response for an individual upsert request in a BulkUpsertBookingCustomAttributes operation.</summary>
public class BookingCustomAttributeUpsertResponse
{
    /// <summary>The ID of the booking associated with the custom attribute.</summary>
    [JsonProperty("booking_id")]
    public string? BookingId { get; set; }

    /// <summary>The new or updated custom attribute.</summary>
    [JsonProperty("custom_attribute")]
    public CustomAttribute? CustomAttribute { get; set; }

    /// <summary>Any errors that occurred while processing the individual request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }
}
