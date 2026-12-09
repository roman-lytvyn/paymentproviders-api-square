using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>A request to search for loyalty accounts.</summary>
public class SearchLoyaltyAccountsRequest
{
    /// <summary>The search criteria for the request.</summary>
    [JsonProperty("query")]
    public SearchLoyaltyAccountsRequestLoyaltyAccountQuery? Query { get; set; }

    /// <summary>The maximum number of results to include in the response. The default value is 30.</summary>
    [JsonProperty("limit")]
    public long? Limit { get; set; }

    /// <summary>A pagination cursor returned by a previous call to this endpoint. Provide this to retrieve the next set of results for the original query. For more information, see Pagination.</summary>
    [JsonProperty("cursor")]
    public string? Cursor { get; set; }
}
