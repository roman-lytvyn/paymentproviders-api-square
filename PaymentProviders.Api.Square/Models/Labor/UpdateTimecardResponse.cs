using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>The response to a request to update a <c>Timecard</c>. The response contains the updated <c>Timecard</c> object and might contain a set of <c>Error</c> objects if the request resulted in errors.</summary>
public class UpdateTimecardResponse
{
    /// <summary>The updated <c>Timecard</c>.</summary>
    [JsonProperty("timecard")]
    public Timecard? Timecard { get; set; }

    /// <summary>Any errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }
}
