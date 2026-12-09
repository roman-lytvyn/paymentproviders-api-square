using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents a response from a bulk upsert of order custom attributes.</summary>
public class BulkUpsertOrderCustomAttributesResponse
{
    /// <summary>Any errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>A map of responses that correspond to individual upsert operations for custom attributes.</summary>
    [JsonProperty("values")]
    public Dictionary<string, UpsertOrderCustomAttributeResponse>? Values { get; set; }
}
