using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class RetrieveBusinessBookingProfileResponse
{
    /// <summary>The seller's booking profile.</summary>
    [JsonProperty("business_booking_profile")]
    public BusinessBookingProfile? BusinessBookingProfile { get; set; }

    /// <summary>Errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }
}
