using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>A response that contains loyalty events that satisfy the search criteria, in order by the <c>created_at</c> date.</summary>
public class SearchLoyaltyEventsResponse
{
    /// <summary>Any errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>The loyalty events that satisfy the search criteria.</summary>
    [JsonProperty("events")]
    public List<LoyaltyEvent>? Events { get; set; }

    /// <summary>The pagination cursor to be used in a subsequent request. If empty, this is the final response. For more information, see Pagination.</summary>
    [JsonProperty("cursor")]
    public string? Cursor { get; set; }
}
