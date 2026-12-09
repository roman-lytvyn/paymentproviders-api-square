using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents a BulkDeleteLocationCustomAttributes request.</summary>
public class BulkDeleteLocationCustomAttributesRequest
{
    /// <summary>The data used to update the <c>CustomAttribute</c> objects. The keys must be unique and are used to map to the corresponding response.</summary>
    [JsonProperty("values")]
    public Dictionary<string, BulkDeleteLocationCustomAttributesRequestLocationCustomAttributeDeleteRequest>? Values { get; set; }
}
