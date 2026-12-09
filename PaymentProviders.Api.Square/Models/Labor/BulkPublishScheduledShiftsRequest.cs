using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents a BulkPublishScheduledShifts request.</summary>
public class BulkPublishScheduledShiftsRequest
{
    /// <summary>A map of 1 to 100 key-value pairs that represent individual publish requests. - Each key is the ID of a scheduled shift you want to publish. - Each value is a <c>BulkPublishScheduledShiftsData</c> object that contains the <c>version</c> field or is an empty object.</summary>
    [JsonProperty("scheduled_shifts")]
    public Dictionary<string, BulkPublishScheduledShiftsData>? ScheduledShifts { get; set; }

    /// <summary>Indicates whether Square should send email notifications to team members and which team members should receive the notifications. This setting applies to all shifts specified in the bulk operation. The default value is <c>AFFECTED</c>. See ScheduledShiftNotificationAudience for possible values</summary>
    /// <seealso cref="ScheduledShiftNotificationAudience"/>
    [JsonProperty("scheduled_shift_notification_audience")]
    public string? ScheduledShiftNotificationAudience { get; set; }
}
