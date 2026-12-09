using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>A response that includes the loyalty rewards satisfying the search criteria.</summary>
public class SearchLoyaltyRewardsResponse
{
    /// <summary>Any errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>The loyalty rewards that satisfy the search criteria. These are returned in descending order by <c>updated_at</c>.</summary>
    [JsonProperty("rewards")]
    public List<LoyaltyReward>? Rewards { get; set; }

    /// <summary>The pagination cursor to be used in a subsequent request. If empty, this is the final response.</summary>
    [JsonProperty("cursor")]
    public string? Cursor { get; set; }
}
