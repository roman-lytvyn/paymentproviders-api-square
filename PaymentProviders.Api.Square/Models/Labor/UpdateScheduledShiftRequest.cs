using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class UpdateScheduledShiftRequest
{
    /// <summary>The scheduled shift with any updates in the <c>draft_shift_details</c> field. If needed, call ListLocations to get location IDs, ListJobs to get job IDs, and SearchTeamMembers to get team member IDs and current job assignments. Updates made to <c>published_shift_details</c> are ignored. If provided, the <c>start_at</c> and <c>end_at</c> timestamps must be in the time zone + offset of the shift location specified in <c>location_id</c>. Example for Pacific Standard Time: 2024-10-31T12:30:00-08:00 To enable optimistic concurrency control for the request, provide the current version of the shift in the <c>version</c> field. If the provided version doesn't match the server version, the request fails. If <c>version</c> is omitted, Square executes a blind write, potentially overwriting data from another publish request.</summary>
    [JsonProperty("scheduled_shift")]
    public ScheduledShift? ScheduledShift { get; set; }
}
