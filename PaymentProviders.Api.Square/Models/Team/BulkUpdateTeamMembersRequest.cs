using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents a bulk update request for <c>TeamMember</c> objects.</summary>
public class BulkUpdateTeamMembersRequest
{
    /// <summary>The data used to update the <c>TeamMember</c> objects. Each key is the <c>team_member_id</c> that maps to the <c>UpdateTeamMemberRequest</c>. The maximum number of update objects is 25. For each team member, include the fields to add, change, or clear. Fields can be cleared using a null value. To update <c>wage_setting.job_assignments</c>, you must provide the complete list of job assignments. If needed, call ListJobs to get the required <c>job_id</c> values.</summary>
    [JsonProperty("team_members")]
    public Dictionary<string, UpdateTeamMemberRequest>? TeamMembers { get; set; }
}
