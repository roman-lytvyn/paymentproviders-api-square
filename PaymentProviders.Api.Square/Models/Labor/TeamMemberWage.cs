using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Job and wage information for a team member. This convenience object provides details needed to specify the <c>wage</c> field for a timecard.</summary>
public class TeamMemberWage
{
    /// <summary>The UUID for this object.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>The <c>TeamMember</c> that this wage is assigned to.</summary>
    [JsonProperty("team_member_id")]
    public string? TeamMemberId { get; set; }

    /// <summary>The job title that this wage relates to.</summary>
    [JsonProperty("title")]
    public string? Title { get; set; }

    /// <summary>Can be a custom-set hourly wage or the calculated effective hourly wage based on the annual wage and hours worked per week.</summary>
    [JsonProperty("hourly_rate")]
    public Money? HourlyRate { get; set; }

    /// <summary>An identifier for the job that this wage relates to.</summary>
    [JsonProperty("job_id")]
    public string? JobId { get; set; }

    /// <summary>Whether team members are eligible for tips when working this job.</summary>
    [JsonProperty("tip_eligible")]
    public bool? TipEligible { get; set; }
}
