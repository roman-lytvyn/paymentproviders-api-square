using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents a filter used in a search for <c>TeamMember</c> objects. <c>AND</c> logic is applied between the individual fields, and <c>OR</c> logic is applied within list-based fields. For example, setting this filter value: returns only active team members assigned to either location "A" or "B".</summary>
public class SearchTeamMembersFilter
{
    /// <summary>When present, filters by team members assigned to the specified locations. When empty, includes team members assigned to any location.</summary>
    [JsonProperty("location_ids")]
    public List<string>? LocationIds { get; set; }

    /// <summary>When present, filters by team members who match the given status. When empty, includes team members of all statuses. See TeamMemberStatus for possible values</summary>
    /// <seealso cref="TeamMemberStatus"/>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>When present and set to true, returns the team member who is the owner of the Square account.</summary>
    [JsonProperty("is_owner")]
    public bool? IsOwner { get; set; }
}
