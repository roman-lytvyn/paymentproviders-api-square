using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>The response object returned by the CreateLocation endpoint.</summary>
public class CreateLocationResponse
{
    /// <summary>Information about errors encountered during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>The newly created <c>Location</c> object.</summary>
    [JsonProperty("location")]
    public Location? Location { get; set; }
}
