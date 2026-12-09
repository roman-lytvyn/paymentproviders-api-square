using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents an UpsertLocationCustomAttribute request.</summary>
public class UpsertLocationCustomAttributeRequest
{
    /// <summary>The custom attribute to create or update, with the following fields: - <c>value</c>. This value must conform to the <c>schema</c> specified by the definition. For more information, see Supported data types. - <c>version</c>. To enable optimistic concurrency control for an update operation, include the current version of the custom attribute. If this is not important for your application, version can be set to -1.</summary>
    [JsonProperty("custom_attribute")]
    public CustomAttribute? CustomAttribute { get; set; }

    /// <summary>A unique identifier for this request, used to ensure idempotency. For more information, see Idempotency.</summary>
    [JsonProperty("idempotency_key")]
    public string? IdempotencyKey { get; set; }
}
