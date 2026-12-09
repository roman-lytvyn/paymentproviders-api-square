using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents shift details for draft and published versions of a scheduled shift, such as job ID, team member assignment, and start and end times.</summary>
public class ScheduledShiftDetails
{
    /// <summary>The ID of the team member scheduled for the shift.</summary>
    [JsonProperty("team_member_id")]
    public string? TeamMemberId { get; set; }

    /// <summary>The ID of the location the shift is scheduled for.</summary>
    [JsonProperty("location_id")]
    public string? LocationId { get; set; }

    /// <summary>The ID of the job the shift is scheduled for.</summary>
    [JsonProperty("job_id")]
    public string? JobId { get; set; }

    /// <summary>The start time of the shift, in RFC 3339 format in the time zone &amp;plus; offset of the shift location specified in <c>location_id</c>. Precision up to the minute is respected; seconds are truncated.</summary>
    [JsonProperty("start_at")]
    public string? StartAt { get; set; }

    /// <summary>The end time for the shift, in RFC 3339 format in the time zone &amp;plus; offset of the shift location specified in <c>location_id</c>. Precision up to the minute is respected; seconds are truncated.</summary>
    [JsonProperty("end_at")]
    public string? EndAt { get; set; }

    /// <summary>Optional notes for the shift.</summary>
    [JsonProperty("notes")]
    public string? Notes { get; set; }

    /// <summary>Indicates whether the draft shift version is deleted. If set to <c>true</c> when the shift is published, the entire scheduled shift (including the published shift) is deleted and cannot be accessed using any endpoint.</summary>
    [JsonProperty("is_deleted")]
    public bool? IsDeleted { get; set; }

    /// <summary>The time zone of the shift location, calculated based on the <c>location_id</c>. This field is provided for convenience.</summary>
    [JsonProperty("timezone")]
    public string? Timezone { get; set; }
}
