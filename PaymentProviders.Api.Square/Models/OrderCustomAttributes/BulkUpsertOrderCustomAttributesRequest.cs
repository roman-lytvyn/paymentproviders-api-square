using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents a bulk upsert request for one or more order custom attributes.</summary>
public class BulkUpsertOrderCustomAttributesRequest
{
    /// <summary>A map of requests that correspond to individual upsert operations for custom attributes.</summary>
    [JsonProperty("values")]
    public Dictionary<string, BulkUpsertOrderCustomAttributesRequestUpsertCustomAttribute>? Values { get; set; }
}
