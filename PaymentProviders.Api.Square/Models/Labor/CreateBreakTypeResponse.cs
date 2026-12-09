using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>The response to the request to create a <c>BreakType</c>. The response contains the created <c>BreakType</c> object and might contain a set of <c>Error</c> objects if the request resulted in errors.</summary>
public class CreateBreakTypeResponse
{
    /// <summary>The <c>BreakType</c> that was created by the request.</summary>
    [JsonProperty("break_type")]
    public BreakType? BreakType { get; set; }

    /// <summary>Any errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }
}
