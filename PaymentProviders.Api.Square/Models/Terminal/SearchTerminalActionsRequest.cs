using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class SearchTerminalActionsRequest
{
    /// <summary>Queries terminal actions based on given conditions and sort order. Leaving this unset will return all actions with the default sort order.</summary>
    [JsonProperty("query")]
    public TerminalActionQuery? Query { get; set; }

    /// <summary>A pagination cursor returned by a previous call to this endpoint. Provide this to retrieve the next set of results for the original query. See Pagination for more information.</summary>
    [JsonProperty("cursor")]
    public string? Cursor { get; set; }

    /// <summary>Limit the number of results returned for a single request.</summary>
    [JsonProperty("limit")]
    public long? Limit { get; set; }
}
