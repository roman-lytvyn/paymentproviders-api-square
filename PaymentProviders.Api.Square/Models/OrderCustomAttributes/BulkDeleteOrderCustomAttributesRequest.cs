using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents a bulk delete request for one or more order custom attributes.</summary>
public class BulkDeleteOrderCustomAttributesRequest
{
    /// <summary>A map of requests that correspond to individual delete operations for custom attributes.</summary>
    [JsonProperty("values")]
    public Dictionary<string, BulkDeleteOrderCustomAttributesRequestDeleteCustomAttribute>? Values { get; set; }
}
