using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents an individual delete response in a BulkDeleteMerchantCustomAttributes request.</summary>
public class BulkDeleteMerchantCustomAttributesResponseMerchantCustomAttributeDeleteResponse
{
    /// <summary>Errors that occurred while processing the individual MerchantCustomAttributeDeleteRequest request</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }
}
