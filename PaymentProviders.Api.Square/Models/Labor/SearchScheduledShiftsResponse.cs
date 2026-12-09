using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents a SearchScheduledShifts response. Either <c>scheduled_shifts</c> or <c>errors</c> is present in the response.</summary>
public class SearchScheduledShiftsResponse
{
    /// <summary>A paginated list of scheduled shifts that match the query conditions.</summary>
    [JsonProperty("scheduled_shifts")]
    public List<ScheduledShift>? ScheduledShifts { get; set; }

    /// <summary>The pagination cursor used to retrieve the next page of results. This field is present only if additional results are available.</summary>
    [JsonProperty("cursor")]
    public string? Cursor { get; set; }

    /// <summary>Any errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }
}
