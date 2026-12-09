using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents an update request for an order custom attribute definition.</summary>
public class UpdateOrderCustomAttributeDefinitionRequest
{
    /// <summary>The custom attribute definition that contains the fields to update. This endpoint supports sparse updates, so only new or changed fields need to be included in the request. For more information, see Updatable definition fields. To enable optimistic concurrency control, include the optional <c>version</c> field and specify the current version of the custom attribute definition.</summary>
    [JsonProperty("custom_attribute_definition")]
    public CustomAttributeDefinition? CustomAttributeDefinition { get; set; }

    /// <summary>A unique identifier for this request, used to ensure idempotency. For more information, see Idempotency.</summary>
    [JsonProperty("idempotency_key")]
    public string? IdempotencyKey { get; set; }
}
