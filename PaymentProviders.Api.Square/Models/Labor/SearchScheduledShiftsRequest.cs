using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents a SearchScheduledShift request.</summary>
public class SearchScheduledShiftsRequest
{
    /// <summary>Query conditions used to filter and sort the results.</summary>
    [JsonProperty("query")]
    public ScheduledShiftQuery? Query { get; set; }

    /// <summary>The maximum number of results to return in a single response page. The default value is 50.</summary>
    [JsonProperty("limit")]
    public long? Limit { get; set; }

    /// <summary>The pagination cursor returned by the previous call to this endpoint. Provide this cursor to retrieve the next page of results for your original request. For more information, see Pagination.</summary>
    [JsonProperty("cursor")]
    public string? Cursor { get; set; }
}
