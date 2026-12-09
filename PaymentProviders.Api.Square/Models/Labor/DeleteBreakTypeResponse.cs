using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>The response to a request to delete a <c>BreakType</c>. The response might contain a set of <c>Error</c> objects if the request resulted in errors.</summary>
public class DeleteBreakTypeResponse
{
    /// <summary>Any errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }
}
