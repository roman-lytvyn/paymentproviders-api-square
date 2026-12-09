using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class RetrieveLocationBookingProfileResponse
{
    /// <summary>The requested location booking profile.</summary>
    [JsonProperty("location_booking_profile")]
    public LocationBookingProfile? LocationBookingProfile { get; set; }

    /// <summary>Errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }
}
