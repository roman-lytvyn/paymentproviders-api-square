using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents information about the overtime exemption status, job assignments, and compensation for a team member.</summary>
public class WageSetting
{
    /// <summary>The ID of the team member associated with the wage setting.</summary>
    [JsonProperty("team_member_id")]
    public string? TeamMemberId { get; set; }

    /// <summary>Required The ordered list of jobs that the team member is assigned to. The first job assignment is considered the team member's primary job.</summary>
    [JsonProperty("job_assignments")]
    public List<JobAssignment>? JobAssignments { get; set; }

    /// <summary>Whether the team member is exempt from the overtime rules of the seller's country.</summary>
    [JsonProperty("is_overtime_exempt")]
    public bool? IsOvertimeExempt { get; set; }

    /// <summary>Read only Used for resolving concurrency issues. The request fails if the version provided does not match the server version at the time of the request. If not provided, Square executes a blind write, potentially overwriting data from another write. For more information, see optimistic concurrency.</summary>
    [JsonProperty("version")]
    public long? Version { get; set; }

    /// <summary>The timestamp when the wage setting was created, in RFC 3339 format.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>The timestamp when the wage setting was last updated, in RFC 3339 format.</summary>
    [JsonProperty("updated_at")]
    public string? UpdatedAt { get; set; }
}
