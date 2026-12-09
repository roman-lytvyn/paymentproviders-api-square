using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Defines the fields that are included in the response body for requests to the <c>RetrieveCustomerSegment</c> endpoint. Either <c>errors</c> or <c>segment</c> is present in a given response (never both).</summary>
public class RetrieveCustomerSegmentResponse
{
    /// <summary>Any errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>The retrieved customer segment.</summary>
    [JsonProperty("segment")]
    public CustomerSegment? Segment { get; set; }
}
