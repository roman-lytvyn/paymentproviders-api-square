using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class CreateBookingResponse
{
    /// <summary>The booking that was created.</summary>
    [JsonProperty("booking")]
    public Booking? Booking { get; set; }

    /// <summary>Errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }
}
