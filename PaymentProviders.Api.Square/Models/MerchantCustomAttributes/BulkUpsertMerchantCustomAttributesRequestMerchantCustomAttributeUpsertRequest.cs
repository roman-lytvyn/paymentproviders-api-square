using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents an individual upsert request in a BulkUpsertMerchantCustomAttributes request. An individual request contains a merchant ID, the custom attribute to create or update, and an optional idempotency key.</summary>
public class BulkUpsertMerchantCustomAttributesRequestMerchantCustomAttributeUpsertRequest
{
    /// <summary>The ID of the target merchant.</summary>
    [JsonProperty("merchant_id")]
    public string? MerchantId { get; set; }

    /// <summary>The custom attribute to create or update, with following fields: - <c>key</c>. This key must match the <c>key</c> of a custom attribute definition in the Square seller account. If the requesting application is not the definition owner, you must provide the qualified key. - <c>value</c>. This value must conform to the <c>schema</c> specified by the definition. For more information, see Supported data types. - The version field must match the current version of the custom attribute definition to enable optimistic concurrency If this is not important for your application, version can be set to -1. For any other values, the request fails with a BAD_REQUEST error.</summary>
    [JsonProperty("custom_attribute")]
    public CustomAttribute? CustomAttribute { get; set; }

    /// <summary>A unique identifier for this individual upsert request, used to ensure idempotency. For more information, see Idempotency.</summary>
    [JsonProperty("idempotency_key")]
    public string? IdempotencyKey { get; set; }
}
