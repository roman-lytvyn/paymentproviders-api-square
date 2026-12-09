using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Response payload for bulk retrieval of bookings.</summary>
public class BulkRetrieveBookingsResponse
{
    /// <summary>Requested bookings returned as a map containing <c>booking_id</c> as the key and <c>RetrieveBookingResponse</c> as the value.</summary>
    [JsonProperty("bookings")]
    public Dictionary<string, RetrieveBookingResponse>? Bookings { get; set; }

    /// <summary>Errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }
}
