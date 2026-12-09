using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class ListBookingsResponse
{
    /// <summary>The list of targeted bookings.</summary>
    [JsonProperty("bookings")]
    public List<Booking>? Bookings { get; set; }

    /// <summary>The pagination cursor to be used in the subsequent request to get the next page of the results. Stop retrieving the next page of the results when the cursor is not set.</summary>
    [JsonProperty("cursor")]
    public string? Cursor { get; set; }

    /// <summary>Errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }
}
