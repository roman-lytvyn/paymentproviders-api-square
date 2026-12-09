using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents a response from a search request containing a filtered list of <c>TeamMember</c> objects.</summary>
public class SearchTeamMembersResponse
{
    /// <summary>The filtered list of <c>TeamMember</c> objects.</summary>
    [JsonProperty("team_members")]
    public List<TeamMember>? TeamMembers { get; set; }

    /// <summary>The opaque cursor for fetching the next page. For more information, see pagination.</summary>
    [JsonProperty("cursor")]
    public string? Cursor { get; set; }

    /// <summary>The errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }
}
