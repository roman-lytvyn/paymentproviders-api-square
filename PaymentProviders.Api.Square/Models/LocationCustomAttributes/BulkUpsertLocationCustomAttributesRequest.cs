using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents a BulkUpsertLocationCustomAttributes request.</summary>
public class BulkUpsertLocationCustomAttributesRequest
{
    /// <summary>A map containing 1 to 25 individual upsert requests. For each request, provide an arbitrary ID that is unique for this <c>BulkUpsertLocationCustomAttributes</c> request and the information needed to create or update a custom attribute.</summary>
    [JsonProperty("values")]
    public Dictionary<string, BulkUpsertLocationCustomAttributesRequestLocationCustomAttributeUpsertRequest>? Values { get; set; }
}
