using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>A request for a filtered and sorted set of <c>Timecard</c> objects.</summary>
public class SearchTimecardsRequest
{
    /// <summary>Query filters.</summary>
    [JsonProperty("query")]
    public TimecardQuery? Query { get; set; }

    /// <summary>The number of resources in a page (200 by default).</summary>
    [JsonProperty("limit")]
    public long? Limit { get; set; }

    /// <summary>An opaque cursor for fetching the next page.</summary>
    [JsonProperty("cursor")]
    public string? Cursor { get; set; }
}
