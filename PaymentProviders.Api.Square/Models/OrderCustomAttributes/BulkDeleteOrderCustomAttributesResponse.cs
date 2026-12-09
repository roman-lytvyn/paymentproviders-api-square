using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents a response from deleting one or more order custom attributes.</summary>
public class BulkDeleteOrderCustomAttributesResponse
{
    /// <summary>Any errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>A map of responses that correspond to individual delete requests. Each response has the same ID as the corresponding request and contains either a <c>custom_attribute</c> or an <c>errors</c> field.</summary>
    [JsonProperty("values")]
    public Dictionary<string, DeleteOrderCustomAttributeResponse>? Values { get; set; }
}
