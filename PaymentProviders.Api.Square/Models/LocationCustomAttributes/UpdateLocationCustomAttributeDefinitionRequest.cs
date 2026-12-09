using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents an UpdateLocationCustomAttributeDefinition request.</summary>
public class UpdateLocationCustomAttributeDefinitionRequest
{
    /// <summary>The custom attribute definition that contains the fields to update. This endpoint supports sparse updates, so only new or changed fields need to be included in the request. Only the following fields can be updated: - <c>name</c> - <c>description</c> - <c>visibility</c> - <c>schema</c> for a <c>Selection</c> data type. Only changes to the named options or the maximum number of allowed selections are supported. For more information, see Update a location custom attribute definition. To enable optimistic concurrency control, specify the current version of the custom attribute definition. If this is not important for your application, <c>version</c> can be set to -1.</summary>
    [JsonProperty("custom_attribute_definition")]
    public CustomAttributeDefinition? CustomAttributeDefinition { get; set; }

    /// <summary>A unique identifier for this request, used to ensure idempotency. For more information, see Idempotency.</summary>
    [JsonProperty("idempotency_key")]
    public string? IdempotencyKey { get; set; }
}
