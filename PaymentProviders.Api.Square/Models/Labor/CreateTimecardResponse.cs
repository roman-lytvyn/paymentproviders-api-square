using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>The response to a request to create a <c>Timecard</c>. The response contains the created <c>Timecard</c> object and might contain a set of <c>Error</c> objects if the request resulted in errors.</summary>
public class CreateTimecardResponse
{
    /// <summary>The <c>Timecard</c> that was created on the request.</summary>
    [JsonProperty("timecard")]
    public Timecard? Timecard { get; set; }

    /// <summary>Any errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }
}
