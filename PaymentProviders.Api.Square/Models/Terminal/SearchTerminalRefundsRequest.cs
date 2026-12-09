using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class SearchTerminalRefundsRequest
{
    /// <summary>Queries the Terminal refunds based on given conditions and the sort order. Calling <c>SearchTerminalRefunds</c> without an explicit query parameter returns all available refunds with the default sort order.</summary>
    [JsonProperty("query")]
    public TerminalRefundQuery? Query { get; set; }

    /// <summary>A pagination cursor returned by a previous call to this endpoint. Provide this cursor to retrieve the next set of results for the original query.</summary>
    [JsonProperty("cursor")]
    public string? Cursor { get; set; }

    /// <summary>Limits the number of results returned for a single request.</summary>
    [JsonProperty("limit")]
    public long? Limit { get; set; }
}
