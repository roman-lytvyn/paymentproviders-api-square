using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents an update request for a <c>TeamMember</c> object.</summary>
public class UpdateTeamMemberRequest
{
    /// <summary>The team member fields to add, change, or clear. Fields can be cleared using a null value. To update <c>wage_setting.job_assignments</c>, you must provide the complete list of job assignments. If needed, call ListJobs to get the required <c>job_id</c> values.</summary>
    [JsonProperty("team_member")]
    public TeamMember? TeamMember { get; set; }
}
