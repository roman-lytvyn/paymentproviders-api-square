using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>A response to a request to get a <c>Timecard</c>. The response contains the requested <c>Timecard</c> object and might contain a set of <c>Error</c> objects if the request resulted in errors.</summary>
public class RetrieveTimecardResponse
{
    /// <summary>The requested <c>Timecard</c>.</summary>
    [JsonProperty("timecard")]
    public Timecard? Timecard { get; set; }

    /// <summary>Any errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }
}
