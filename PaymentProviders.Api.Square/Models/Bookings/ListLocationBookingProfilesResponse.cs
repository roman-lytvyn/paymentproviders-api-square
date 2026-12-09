using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class ListLocationBookingProfilesResponse
{
    /// <summary>The list of a seller's location booking profiles.</summary>
    [JsonProperty("location_booking_profiles")]
    public List<LocationBookingProfile>? LocationBookingProfiles { get; set; }

    /// <summary>The pagination cursor to be used in the subsequent request to get the next page of the results. Stop retrieving the next page of the results when the cursor is not set.</summary>
    [JsonProperty("cursor")]
    public string? Cursor { get; set; }

    /// <summary>Errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }
}
