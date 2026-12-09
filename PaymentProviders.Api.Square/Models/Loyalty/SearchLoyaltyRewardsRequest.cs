using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>A request to search for loyalty rewards.</summary>
public class SearchLoyaltyRewardsRequest
{
    /// <summary>The search criteria for the request. If empty, the endpoint retrieves all loyalty rewards in the loyalty program.</summary>
    [JsonProperty("query")]
    public SearchLoyaltyRewardsRequestLoyaltyRewardQuery? Query { get; set; }

    /// <summary>The maximum number of results to return in the response. The default value is 30.</summary>
    [JsonProperty("limit")]
    public long? Limit { get; set; }

    /// <summary>A pagination cursor returned by a previous call to this endpoint. Provide this to retrieve the next set of results for the original query. For more information, see Pagination.</summary>
    [JsonProperty("cursor")]
    public string? Cursor { get; set; }
}
