using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents a create request for an order custom attribute definition.</summary>
public class CreateOrderCustomAttributeDefinitionRequest
{
    /// <summary>The custom attribute definition to create. Note the following: - With the exception of the <c>Selection</c> data type, the <c>schema</c> is specified as a simple URL to the JSON schema definition hosted on the Square CDN. For more information, including supported values and constraints, see Specifying the schema. - If provided, <c>name</c> must be unique (case-sensitive) across all visible customer-related custom attribute definitions for the seller. - All custom attributes are visible in exported customer data, including those set to <c>VISIBILITY_HIDDEN</c>.</summary>
    [JsonProperty("custom_attribute_definition")]
    public CustomAttributeDefinition? CustomAttributeDefinition { get; set; }

    /// <summary>A unique identifier for this request, used to ensure idempotency. For more information, see Idempotency.</summary>
    [JsonProperty("idempotency_key")]
    public string? IdempotencyKey { get; set; }
}
