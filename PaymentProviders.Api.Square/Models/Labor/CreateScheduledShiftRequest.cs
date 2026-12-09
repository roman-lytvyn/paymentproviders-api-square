using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents a CreateScheduledShift request.</summary>
public class CreateScheduledShiftRequest
{
    /// <summary>A unique identifier for the <c>CreateScheduledShift</c> request, used to ensure the idempotency of the operation.</summary>
    [JsonProperty("idempotency_key")]
    public string? IdempotencyKey { get; set; }

    /// <summary>The scheduled shift with <c>draft_shift_details</c>. If needed, call ListLocations to get location IDs, ListJobs to get job IDs, and SearchTeamMembers to get team member IDs and current job assignments. The <c>start_at</c> and <c>end_at</c> timestamps must be provided in the time zone + offset of the shift location specified in <c>location_id</c>. Example for Pacific Standard Time: 2024-10-31T12:30:00-08:00</summary>
    [JsonProperty("scheduled_shift")]
    public ScheduledShift? ScheduledShift { get; set; }
}
