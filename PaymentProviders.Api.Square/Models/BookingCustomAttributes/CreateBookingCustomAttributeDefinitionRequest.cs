using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents a CreateBookingCustomAttributeDefinition request.</summary>
public class CreateBookingCustomAttributeDefinitionRequest
{
    /// <summary>The custom attribute definition to create, with the following fields: - <c>key</c> - <c>name</c>. If provided, <c>name</c> must be unique (case-sensitive) across all visible booking-related custom attribute definitions for the seller. - <c>description</c> - <c>visibility</c>. Note that all custom attributes are visible in exported booking data, including those set to <c>VISIBILITY_HIDDEN</c>. - <c>schema</c>. With the exception of the <c>Selection</c> data type, the <c>schema</c> is specified as a simple URL to the JSON schema definition hosted on the Square CDN. For more information, see Specifying the schema.</summary>
    [JsonProperty("custom_attribute_definition")]
    public CustomAttributeDefinition? CustomAttributeDefinition { get; set; }

    /// <summary>A unique identifier for this request, used to ensure idempotency. For more information, see Idempotency.</summary>
    [JsonProperty("idempotency_key")]
    public string? IdempotencyKey { get; set; }
}
