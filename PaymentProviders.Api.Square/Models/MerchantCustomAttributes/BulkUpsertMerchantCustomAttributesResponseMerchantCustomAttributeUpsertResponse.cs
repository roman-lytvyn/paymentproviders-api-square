using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents a response for an individual upsert request in a BulkUpsertMerchantCustomAttributes operation.</summary>
public class BulkUpsertMerchantCustomAttributesResponseMerchantCustomAttributeUpsertResponse
{
    /// <summary>The ID of the merchant associated with the custom attribute.</summary>
    [JsonProperty("merchant_id")]
    public string? MerchantId { get; set; }

    /// <summary>The new or updated custom attribute.</summary>
    [JsonProperty("custom_attribute")]
    public CustomAttribute? CustomAttribute { get; set; }

    /// <summary>Any errors that occurred while processing the individual request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }
}
