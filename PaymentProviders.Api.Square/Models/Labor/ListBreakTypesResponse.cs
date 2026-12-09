using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>The response to a request for a set of <c>BreakType</c> objects. The response contains the requested <c>BreakType</c> objects and might contain a set of <c>Error</c> objects if the request resulted in errors.</summary>
public class ListBreakTypesResponse
{
    /// <summary>A page of <c>BreakType</c> results.</summary>
    [JsonProperty("break_types")]
    public List<BreakType>? BreakTypes { get; set; }

    /// <summary>The value supplied in the subsequent request to fetch the next page of <c>BreakType</c> results.</summary>
    [JsonProperty("cursor")]
    public string? Cursor { get; set; }

    /// <summary>Any errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }
}
