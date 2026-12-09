namespace PaymentProviders.Api.Square.Models;

/// <summary>Defines valid values for the <c>assignment_status</c> filter in a SearchScheduledShifts request. Assignment status is based on the <c>draft_shift_details.team_member_id</c> and <c>published_shift_details.team_member_id</c> fields of the scheduled shift.</summary>
public static class ScheduledShiftFilterAssignmentStatus
{
    public const string Assigned = "ASSIGNED";

    public const string Unassigned = "UNASSIGNED";
}
