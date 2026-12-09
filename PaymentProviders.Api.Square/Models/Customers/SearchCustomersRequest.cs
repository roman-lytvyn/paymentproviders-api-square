using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Defines the fields that are included in the request body of a request to the <c>SearchCustomers</c> endpoint.</summary>
public class SearchCustomersRequest
{
    /// <summary>Include the pagination cursor in subsequent calls to this endpoint to retrieve the next set of results associated with the original query. For more information, see Pagination.</summary>
    [JsonProperty("cursor")]
    public string? Cursor { get; set; }

    /// <summary>The maximum number of results to return in a single page. This limit is advisory. The response might contain more or fewer results. If the specified limit is invalid, Square returns a <c>400 VALUE_TOO_LOW</c> or <c>400 VALUE_TOO_HIGH</c> error. The default value is 100. For more information, see Pagination.</summary>
    [JsonProperty("limit")]
    public long? Limit { get; set; }

    /// <summary>The filtering and sorting criteria for the search request. If a query is not specified, Square returns all customer profiles ordered alphabetically by <c>given_name</c> and <c>family_name</c>.</summary>
    [JsonProperty("query")]
    public CustomerQuery? Query { get; set; }

    /// <summary>Indicates whether to return the total count of matching customers in the <c>count</c> field of the response. The default value is <c>false</c>.</summary>
    [JsonProperty("count")]
    public bool? Count { get; set; }
}
