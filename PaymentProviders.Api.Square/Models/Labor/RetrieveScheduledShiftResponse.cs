using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents a RetrieveScheduledShift response. Either <c>scheduled_shift</c> or <c>errors</c> is present in the response.</summary>
public class RetrieveScheduledShiftResponse
{
    /// <summary>The requested scheduled shift.</summary>
    [JsonProperty("scheduled_shift")]
    public ScheduledShift? ScheduledShift { get; set; }

    /// <summary>Any errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }
}
