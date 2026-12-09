using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class SearchTerminalCheckoutsRequest
{
    /// <summary>Queries Terminal checkouts based on given conditions and the sort order. Leaving these unset returns all checkouts with the default sort order.</summary>
    [JsonProperty("query")]
    public TerminalCheckoutQuery? Query { get; set; }

    /// <summary>A pagination cursor returned by a previous call to this endpoint. Provide this cursor to retrieve the next set of results for the original query. See Pagination for more information.</summary>
    [JsonProperty("cursor")]
    public string? Cursor { get; set; }

    /// <summary>Limits the number of results returned for a single request.</summary>
    [JsonProperty("limit")]
    public long? Limit { get; set; }
}
