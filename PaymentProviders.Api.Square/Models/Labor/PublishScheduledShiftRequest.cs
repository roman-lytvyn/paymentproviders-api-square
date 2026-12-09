using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents a PublishScheduledShift request.</summary>
public class PublishScheduledShiftRequest
{
    /// <summary>A unique identifier for the <c>PublishScheduledShift</c> request, used to ensure the idempotency of the operation.</summary>
    [JsonProperty("idempotency_key")]
    public string? IdempotencyKey { get; set; }

    /// <summary>The current version of the scheduled shift, used to enable optimistic concurrency control. If the provided version doesn't match the server version, the request fails. If omitted, Square executes a blind write, potentially overwriting data from another publish request.</summary>
    [JsonProperty("version")]
    public long? Version { get; set; }

    /// <summary>Indicates whether Square should send an email notification to team members and which team members should receive the notification. The default value is <c>AFFECTED</c>. See ScheduledShiftNotificationAudience for possible values</summary>
    /// <seealso cref="ScheduledShiftNotificationAudience"/>
    [JsonProperty("scheduled_shift_notification_audience")]
    public string? ScheduledShiftNotificationAudience { get; set; }
}
