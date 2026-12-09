using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Request payload for bulk retrieval of bookings.</summary>
public class BulkRetrieveBookingsRequest
{
    /// <summary>A non-empty list of Booking IDs specifying bookings to retrieve.</summary>
    [JsonProperty("booking_ids")]
    public List<string>? BookingIds { get; set; }
}
