using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents a response from a bulk create request containing the created <c>TeamMember</c> objects or error messages.</summary>
public class BulkCreateTeamMembersResponse
{
    /// <summary>The successfully created <c>TeamMember</c> objects. Each key is the <c>idempotency_key</c> that maps to the <c>CreateTeamMemberRequest</c>.</summary>
    [JsonProperty("team_members")]
    public Dictionary<string, CreateTeamMemberResponse>? TeamMembers { get; set; }

    /// <summary>The errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }
}
