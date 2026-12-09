using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class UpdateBookingResponse
{
    /// <summary>The booking that was updated.</summary>
    [JsonProperty("booking")]
    public Booking? Booking { get; set; }

    /// <summary>Errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }
}
