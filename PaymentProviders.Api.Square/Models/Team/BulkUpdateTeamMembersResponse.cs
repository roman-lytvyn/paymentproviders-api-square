using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents a response from a bulk update request containing the updated <c>TeamMember</c> objects or error messages.</summary>
public class BulkUpdateTeamMembersResponse
{
    /// <summary>The successfully updated <c>TeamMember</c> objects. Each key is the <c>team_member_id</c> that maps to the <c>UpdateTeamMemberRequest</c>.</summary>
    [JsonProperty("team_members")]
    public Dictionary<string, UpdateTeamMemberResponse>? TeamMembers { get; set; }

    /// <summary>The errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }
}
