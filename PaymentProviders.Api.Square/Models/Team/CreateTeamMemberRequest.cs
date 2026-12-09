using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents a create request for a <c>TeamMember</c> object.</summary>
public class CreateTeamMemberRequest
{
    /// <summary>A unique string that identifies this <c>CreateTeamMember</c> request. Keys can be any valid string, but must be unique for every request. For more information, see Idempotency. The minimum length is 1 and the maximum length is 45.</summary>
    [JsonProperty("idempotency_key")]
    public string? IdempotencyKey { get; set; }

    /// <summary>Required The data used to create the <c>TeamMember</c> object. If you include <c>wage_setting</c>, you must provide <c>job_id</c> for each job assignment. To get job IDs, call ListJobs.</summary>
    [JsonProperty("team_member")]
    public TeamMember? TeamMember { get; set; }
}
