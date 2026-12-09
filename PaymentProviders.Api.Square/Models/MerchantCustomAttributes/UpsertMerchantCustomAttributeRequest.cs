using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents an UpsertMerchantCustomAttribute request.</summary>
public class UpsertMerchantCustomAttributeRequest
{
    /// <summary>The custom attribute to create or update, with the following fields: - <c>value</c>. This value must conform to the <c>schema</c> specified by the definition. For more information, see Supported data types. - The version field must match the current version of the custom attribute definition to enable optimistic concurrency If this is not important for your application, version can be set to -1. For any other values, the request fails with a BAD_REQUEST error.</summary>
    [JsonProperty("custom_attribute")]
    public CustomAttribute? CustomAttribute { get; set; }

    /// <summary>A unique identifier for this request, used to ensure idempotency. For more information, see Idempotency.</summary>
    [JsonProperty("idempotency_key")]
    public string? IdempotencyKey { get; set; }
}
