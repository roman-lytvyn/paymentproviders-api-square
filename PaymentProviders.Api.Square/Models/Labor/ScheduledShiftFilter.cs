using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Defines filter criteria for a SearchScheduledShifts request. Multiple filters in a query are combined as an <c>AND</c> operation.</summary>
public class ScheduledShiftFilter
{
    /// <summary>Return shifts for the specified locations. When omitted, shifts for all locations are returned. If needed, call ListLocations to get location IDs.</summary>
    [JsonProperty("location_ids")]
    public List<string>? LocationIds { get; set; }

    /// <summary>Return shifts whose <c>start_at</c> time is within the specified time range (inclusive).</summary>
    [JsonProperty("start")]
    public TimeRange? Start { get; set; }

    /// <summary>Return shifts whose <c>end_at</c> time is within the specified time range (inclusive).</summary>
    [JsonProperty("end")]
    public TimeRange? End { get; set; }

    /// <summary>Return shifts based on a workday date range.</summary>
    [JsonProperty("workday")]
    public ScheduledShiftWorkday? Workday { get; set; }

    /// <summary>Return shifts assigned to specified team members. If needed, call SearchTeamMembers to get team member IDs. To return only the shifts assigned to the specified team members, include the <c>assignment_status</c> filter in the query. Otherwise, all unassigned shifts are returned along with shifts assigned to the specified team members.</summary>
    [JsonProperty("team_member_ids")]
    public List<string>? TeamMemberIds { get; set; }

    /// <summary>Return shifts based on whether a team member is assigned. A shift is assigned if the <c>team_member_id</c> field is populated in the <c>draft_shift_details</c> or <c>published_shift details</c> field of the shift. To return only draft or published shifts, include the <c>scheduled_shift_statuses</c> filter in the query. See ScheduledShiftFilterAssignmentStatus for possible values</summary>
    /// <seealso cref="ScheduledShiftFilterAssignmentStatus"/>
    [JsonProperty("assignment_status")]
    public string? AssignmentStatus { get; set; }

    /// <summary>Return shifts based on the draft or published status of the shift. A shift is published if the <c>published_shift_details</c> field is present. Note that shifts with <c>draft_shift_details.is_deleted</c> set to <c>true</c> are ignored with the <c>DRAFT</c> filter. See ScheduledShiftFilterScheduledShiftStatus for possible values</summary>
    /// <seealso cref="ScheduledShiftFilterScheduledShiftStatus"/>
    [JsonProperty("scheduled_shift_statuses")]
    public List<string>? ScheduledShiftStatuses { get; set; }
}
