using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>An object that represents a team member's assignment to locations.</summary>
public class TeamMemberAssignedLocations
{
    /// <summary>The current assignment type of the team member. See TeamMemberAssignedLocationsAssignmentType for possible values</summary>
    /// <seealso cref="TeamMemberAssignedLocationsAssignmentType"/>
    [JsonProperty("assignment_type")]
    public string? AssignmentType { get; set; }

    /// <summary>The explicit locations that the team member is assigned to.</summary>
    [JsonProperty("location_ids")]
    public List<string>? LocationIds { get; set; }
}
