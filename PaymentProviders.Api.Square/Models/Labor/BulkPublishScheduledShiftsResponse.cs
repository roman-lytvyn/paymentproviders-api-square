using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents a BulkPublishScheduledShifts response. Either <c>scheduled_shifts</c> or <c>errors</c> is present in the response.</summary>
public class BulkPublishScheduledShiftsResponse
{
    /// <summary>A map of key-value pairs that represent responses for individual publish requests. The order of responses might differ from the order in which the requests were provided. - Each key is the scheduled shift ID that was specified for a publish request. - Each value is the corresponding response. If the request succeeds, the value is the published scheduled shift. If the request fails, the value is an <c>errors</c> array containing any errors that occurred while processing the request.</summary>
    [JsonProperty("responses")]
    public Dictionary<string, PublishScheduledShiftResponse>? Responses { get; set; }

    /// <summary>Any top-level errors that prevented the bulk operation from succeeding.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }
}
