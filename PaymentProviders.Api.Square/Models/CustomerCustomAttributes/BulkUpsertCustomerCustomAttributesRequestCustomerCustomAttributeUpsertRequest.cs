using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents an individual upsert request in a BulkUpsertCustomerCustomAttributes request. An individual request contains a customer ID, the custom attribute to create or update, and an optional idempotency key.</summary>
public class BulkUpsertCustomerCustomAttributesRequestCustomerCustomAttributeUpsertRequest
{
    /// <summary>The ID of the target customer profile.</summary>
    [JsonProperty("customer_id")]
    public string? CustomerId { get; set; }

    /// <summary>The custom attribute to create or update, with following fields: - <c>key</c>. This key must match the <c>key</c> of a custom attribute definition in the Square seller account. If the requesting application is not the definition owner, you must provide the qualified key. - <c>value</c>. This value must conform to the <c>schema</c> specified by the definition. For more information, see Value data types. - <c>version</c>. To enable optimistic concurrency control for update operations, include this optional field in the request and set the value to the current version of the custom attribute.</summary>
    [JsonProperty("custom_attribute")]
    public CustomAttribute? CustomAttribute { get; set; }

    /// <summary>A unique identifier for this individual upsert request, used to ensure idempotency. For more information, see Idempotency.</summary>
    [JsonProperty("idempotency_key")]
    public string? IdempotencyKey { get; set; }
}
