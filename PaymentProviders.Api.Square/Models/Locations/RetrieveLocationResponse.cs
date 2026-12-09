using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Defines the fields that the RetrieveLocation endpoint returns in a response.</summary>
public class RetrieveLocationResponse
{
    /// <summary>Information about errors encountered during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>The requested location.</summary>
    [JsonProperty("location")]
    public Location? Location { get; set; }
}
