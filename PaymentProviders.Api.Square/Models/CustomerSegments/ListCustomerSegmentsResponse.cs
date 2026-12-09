using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Defines the fields that are included in the response body for requests to the <c>ListCustomerSegments</c> endpoint. Either <c>errors</c> or <c>segments</c> is present in a given response (never both).</summary>
public class ListCustomerSegmentsResponse
{
    /// <summary>Any errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>The list of customer segments belonging to the associated Square account.</summary>
    [JsonProperty("segments")]
    public List<CustomerSegment>? Segments { get; set; }

    /// <summary>A pagination cursor to be used in subsequent calls to <c>ListCustomerSegments</c> to retrieve the next set of query results. The cursor is only present if the request succeeded and additional results are available. For more information, see Pagination.</summary>
    [JsonProperty("cursor")]
    public string? Cursor { get; set; }
}
