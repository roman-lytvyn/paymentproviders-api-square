using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Searches Events for your application.</summary>
public class SearchEventsRequest
{
    /// <summary>A pagination cursor returned by a previous call to this endpoint. Provide this cursor to retrieve the next set of events for your original query. For more information, see Pagination.</summary>
    [JsonProperty("cursor")]
    public string? Cursor { get; set; }

    /// <summary>The maximum number of events to return in a single page. The response might contain fewer events. The default value is 100, which is also the maximum allowed value. For more information, see Pagination. Default: 100</summary>
    [JsonProperty("limit")]
    public long? Limit { get; set; }

    /// <summary>The filtering and sorting criteria for the search request. To retrieve additional pages using a cursor, you must use the original query.</summary>
    [JsonProperty("query")]
    public SearchEventsQuery? Query { get; set; }
}
