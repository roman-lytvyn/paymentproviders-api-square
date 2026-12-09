using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class SearchOrdersRequest
{
    /// <summary>The location IDs for the orders to query. All locations must belong to the same merchant. Max: 10 location IDs.</summary>
    [JsonProperty("location_ids")]
    public List<string>? LocationIds { get; set; }

    /// <summary>A pagination cursor returned by a previous call to this endpoint. Provide this cursor to retrieve the next set of results for your original query. For more information, see Pagination.</summary>
    [JsonProperty("cursor")]
    public string? Cursor { get; set; }

    /// <summary>Query conditions used to filter or sort the results. Note that when retrieving additional pages using a cursor, you must use the original query.</summary>
    [JsonProperty("query")]
    public SearchOrdersQuery? Query { get; set; }

    /// <summary>The maximum number of results to be returned in a single page. Default: <c>500</c> Max: <c>1000</c></summary>
    [JsonProperty("limit")]
    public long? Limit { get; set; }

    /// <summary>A Boolean that controls the format of the search results. If <c>true</c>, <c>SearchOrders</c> returns OrderEntry objects. If <c>false</c>, <c>SearchOrders</c> returns complete order objects. Default: <c>false</c>.</summary>
    [JsonProperty("return_entries")]
    public bool? ReturnEntries { get; set; }
}
