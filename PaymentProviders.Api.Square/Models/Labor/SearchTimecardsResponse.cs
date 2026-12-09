using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>The response to a request for <c>Timecard</c> objects. The response contains the requested <c>Timecard</c> objects and might contain a set of <c>Error</c> objects if the request resulted in errors.</summary>
public class SearchTimecardsResponse
{
    /// <summary>Timecards.</summary>
    [JsonProperty("timecards")]
    public List<Timecard>? Timecards { get; set; }

    /// <summary>An opaque cursor for fetching the next page.</summary>
    [JsonProperty("cursor")]
    public string? Cursor { get; set; }

    /// <summary>Any errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }
}
