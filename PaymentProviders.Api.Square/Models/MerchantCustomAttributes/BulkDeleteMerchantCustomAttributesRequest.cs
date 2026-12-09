using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents a BulkDeleteMerchantCustomAttributes request.</summary>
public class BulkDeleteMerchantCustomAttributesRequest
{
    /// <summary>The data used to update the <c>CustomAttribute</c> objects. The keys must be unique and are used to map to the corresponding response.</summary>
    [JsonProperty("values")]
    public Dictionary<string, BulkDeleteMerchantCustomAttributesRequestMerchantCustomAttributeDeleteRequest>? Values { get; set; }
}
