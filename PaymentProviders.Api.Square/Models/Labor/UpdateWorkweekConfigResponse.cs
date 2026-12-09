using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>The response to a request to update a <c>WorkweekConfig</c> object. The response contains the updated <c>WorkweekConfig</c> object and might contain a set of <c>Error</c> objects if the request resulted in errors.</summary>
public class UpdateWorkweekConfigResponse
{
    /// <summary>The response object.</summary>
    [JsonProperty("workweek_config")]
    public WorkweekConfig? WorkweekConfig { get; set; }

    /// <summary>Any errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }
}
