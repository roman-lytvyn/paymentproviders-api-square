using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>A request to search for loyalty events.</summary>
public class SearchLoyaltyEventsRequest
{
    /// <summary>A set of one or more predefined query filters to apply when searching for loyalty events. The endpoint performs a logical AND to evaluate multiple filters and performs a logical OR on arrays that specifies multiple field values.</summary>
    [JsonProperty("query")]
    public LoyaltyEventQuery? Query { get; set; }

    /// <summary>The maximum number of results to include in the response. The last page might contain fewer events. The default is 30 events.</summary>
    [JsonProperty("limit")]
    public long? Limit { get; set; }

    /// <summary>A pagination cursor returned by a previous call to this endpoint. Provide this to retrieve the next set of results for your original query. For more information, see Pagination.</summary>
    [JsonProperty("cursor")]
    public string? Cursor { get; set; }
}
