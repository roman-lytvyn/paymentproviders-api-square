using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents an individual delete request in a BulkDeleteMerchantCustomAttributes request. An individual request contains an optional ID of the associated custom attribute definition and optional key of the associated custom attribute definition.</summary>
public class BulkDeleteMerchantCustomAttributesRequestMerchantCustomAttributeDeleteRequest
{
    /// <summary>The key of the associated custom attribute definition. Represented as a qualified key if the requesting app is not the definition owner.</summary>
    [JsonProperty("key")]
    public string? Key { get; set; }

    /// <summary>The ID of the target merchant.</summary>
    [JsonProperty("merchant_id")]
    public string? MerchantId { get; set; }
}
