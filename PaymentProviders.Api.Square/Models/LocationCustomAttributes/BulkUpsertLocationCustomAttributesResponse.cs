using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents a BulkUpsertLocationCustomAttributes response, which contains a map of responses that each corresponds to an individual upsert request.</summary>
public class BulkUpsertLocationCustomAttributesResponse
{
    /// <summary>A map of responses that correspond to individual upsert requests. Each response has the same ID as the corresponding request and contains either a <c>location_id</c> and <c>custom_attribute</c> or an <c>errors</c> field.</summary>
    [JsonProperty("values")]
    public Dictionary<string, BulkUpsertLocationCustomAttributesResponseLocationCustomAttributeUpsertResponse>? Values { get; set; }

    /// <summary>Any errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }
}
