using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents a BulkDeleteLocationCustomAttributes response, which contains a map of responses that each corresponds to an individual delete request.</summary>
public class BulkDeleteLocationCustomAttributesResponse
{
    /// <summary>A map of responses that correspond to individual delete requests. Each response has the same key as the corresponding request.</summary>
    [JsonProperty("values")]
    public Dictionary<string, BulkDeleteLocationCustomAttributesResponseLocationCustomAttributeDeleteResponse>? Values { get; set; }

    /// <summary>Any errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }
}
