using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents an UpdateScheduledShift response. Either <c>scheduled_shift</c> or <c>errors</c> is present in the response.</summary>
public class UpdateScheduledShiftResponse
{
    /// <summary>The updated scheduled shift. To make the changes public, call PublishScheduledShift or BulkPublishScheduledShifts.</summary>
    [JsonProperty("scheduled_shift")]
    public ScheduledShift? ScheduledShift { get; set; }

    /// <summary>Any errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }
}
