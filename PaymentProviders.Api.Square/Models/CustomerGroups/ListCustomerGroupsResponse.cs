using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Defines the fields that are included in the response body of a request to the ListCustomerGroups endpoint. Either <c>errors</c> or <c>groups</c> is present in a given response (never both).</summary>
public class ListCustomerGroupsResponse
{
    /// <summary>Any errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>A list of customer groups belonging to the current seller.</summary>
    [JsonProperty("groups")]
    public List<CustomerGroup>? Groups { get; set; }

    /// <summary>A pagination cursor to retrieve the next set of results for your original query to the endpoint. This value is present only if the request succeeded and additional results are available. For more information, see Pagination.</summary>
    [JsonProperty("cursor")]
    public string? Cursor { get; set; }
}
