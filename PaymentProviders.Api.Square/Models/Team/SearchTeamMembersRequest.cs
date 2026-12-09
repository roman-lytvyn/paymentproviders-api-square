using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents a search request for a filtered list of <c>TeamMember</c> objects.</summary>
public class SearchTeamMembersRequest
{
    /// <summary>The query parameters.</summary>
    [JsonProperty("query")]
    public SearchTeamMembersQuery? Query { get; set; }

    /// <summary>The maximum number of <c>TeamMember</c> objects in a page (100 by default).</summary>
    [JsonProperty("limit")]
    public long? Limit { get; set; }

    /// <summary>The opaque cursor for fetching the next page. For more information, see pagination.</summary>
    [JsonProperty("cursor")]
    public string? Cursor { get; set; }
}
