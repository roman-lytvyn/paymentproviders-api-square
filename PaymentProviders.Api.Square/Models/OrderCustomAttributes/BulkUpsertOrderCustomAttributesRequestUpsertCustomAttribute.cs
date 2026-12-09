using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents one upsert within the bulk operation.</summary>
public class BulkUpsertOrderCustomAttributesRequestUpsertCustomAttribute
{
    /// <summary>The custom attribute to create or update, with the following fields: - <c>value</c>. This value must conform to the <c>schema</c> specified by the definition. For more information, see Value data types. - <c>version</c>. To enable optimistic concurrency control, include this optional field and specify the current version of the custom attribute.</summary>
    [JsonProperty("custom_attribute")]
    public CustomAttribute? CustomAttribute { get; set; }

    /// <summary>A unique identifier for this request, used to ensure idempotency. For more information, see Idempotency.</summary>
    [JsonProperty("idempotency_key")]
    public string? IdempotencyKey { get; set; }

    /// <summary>The ID of the target order.</summary>
    [JsonProperty("order_id")]
    public string? OrderId { get; set; }
}
