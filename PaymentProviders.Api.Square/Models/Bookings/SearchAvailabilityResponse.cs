using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class SearchAvailabilityResponse
{
    /// <summary>List of appointment slots available for booking.</summary>
    [JsonProperty("availabilities")]
    public List<Availability>? Availabilities { get; set; }

    /// <summary>Errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }
}
