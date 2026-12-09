using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>The response object returned by the UpdateLocation endpoint.</summary>
public class UpdateLocationResponse
{
    /// <summary>Information about errors encountered during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>The updated <c>Location</c> object.</summary>
    [JsonProperty("location")]
    public Location? Location { get; set; }
}
