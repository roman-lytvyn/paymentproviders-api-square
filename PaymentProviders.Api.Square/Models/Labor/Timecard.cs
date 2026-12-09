using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>A record of the hourly rate, start time, and end time of a single timecard (shift) for a team member. This might include a record of the start and end times of breaks taken during the shift.</summary>
public class Timecard
{
    /// <summary>Read only The Square-issued UUID for this object.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>The ID of the location for this timecard. The location should be based on where the team member clocked in.</summary>
    [JsonProperty("location_id")]
    public string? LocationId { get; set; }

    /// <summary>Read only The time zone calculated from the location based on the <c>location_id</c>, provided as a convenience value. Format: the IANA time zone database identifier for the location time zone.</summary>
    [JsonProperty("timezone")]
    public string? Timezone { get; set; }

    /// <summary>The start time of the timecard, in RFC 3339 format and shifted to the location timezone + offset. Precision up to the minute is respected; seconds are truncated.</summary>
    [JsonProperty("start_at")]
    public string? StartAt { get; set; }

    /// <summary>The end time of the timecard, in RFC 3339 format and shifted to the location timezone + offset. Precision up to the minute is respected; seconds are truncated.</summary>
    [JsonProperty("end_at")]
    public string? EndAt { get; set; }

    /// <summary>Job and pay related information. If the wage is not set on create, it defaults to a wage of zero. If the title is not set on create, it defaults to the name of the role the team member is assigned to, if any.</summary>
    [JsonProperty("wage")]
    public TimecardWage? Wage { get; set; }

    /// <summary>A list of all the paid or unpaid breaks that were taken during this timecard.</summary>
    [JsonProperty("breaks")]
    public List<Break>? Breaks { get; set; }

    /// <summary>Describes the working state of the timecard. See TimecardStatus for possible values</summary>
    /// <seealso cref="TimecardStatus"/>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>Read only The current version of the timecard, which is incremented with each update. This field is used for optimistic concurrency control to ensure that requests don't overwrite data from another request.</summary>
    [JsonProperty("version")]
    public long? Version { get; set; }

    /// <summary>The timestamp of when the timecard was created, in RFC 3339 format presented as UTC.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>The timestamp of when the timecard was last updated, in RFC 3339 format presented as UTC.</summary>
    [JsonProperty("updated_at")]
    public string? UpdatedAt { get; set; }

    /// <summary>The ID of the team member this timecard belongs to.</summary>
    [JsonProperty("team_member_id")]
    public string? TeamMemberId { get; set; }

    /// <summary>The cash tips declared by the team member for this timecard.</summary>
    [JsonProperty("declared_cash_tip_money")]
    public Money? DeclaredCashTipMoney { get; set; }
}
