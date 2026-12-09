using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents a bulk create request for <c>TeamMember</c> objects.</summary>
public class BulkCreateTeamMembersRequest
{
    /// <summary>The data used to create the <c>TeamMember</c> objects. Each key is the <c>idempotency_key</c> that maps to the <c>CreateTeamMemberRequest</c>. The maximum number of create objects is 25. If you include a team member's <c>wage_setting</c>, you must provide <c>job_id</c> for each job assignment. To get job IDs, call ListJobs.</summary>
    [JsonProperty("team_members")]
    public Dictionary<string, CreateTeamMemberRequest>? TeamMembers { get; set; }
}
