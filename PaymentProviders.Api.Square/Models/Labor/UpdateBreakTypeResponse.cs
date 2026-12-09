using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>A response to a request to update a <c>BreakType</c>. The response contains the requested <c>BreakType</c> objects and might contain a set of <c>Error</c> objects if the request resulted in errors.</summary>
public class UpdateBreakTypeResponse
{
    /// <summary>The response object.</summary>
    [JsonProperty("break_type")]
    public BreakType? BreakType { get; set; }

    /// <summary>Any errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }
}
