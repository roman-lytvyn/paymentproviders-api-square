using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents a definition for custom attribute values. A custom attribute definition specifies the key, visibility, schema, and other properties for a custom attribute.</summary>
public class CustomAttributeDefinition
{
    /// <summary>The identifier of the custom attribute definition and its corresponding custom attributes. This value can be a simple key, which is the key that is provided when the custom attribute definition is created, or a qualified key, if the requesting application is not the definition owner. The qualified key consists of the application ID of the custom attribute definition owner followed by the simple key that was provided when the definition was created. It has the format application_id:simple key. The value for a simple key can contain up to 60 alphanumeric characters, periods (.), underscores (_), and hyphens (-). This field can not be changed after the custom attribute definition is created. This field is required when creating a definition and must be unique per application, seller, and resource type.</summary>
    [JsonProperty("key")]
    public string? Key { get; set; }

    /// <summary>The JSON schema for the custom attribute definition, which determines the data type of the corresponding custom attributes. For more information, see Custom Attributes Overview. This field is required when creating a definition.</summary>
    [JsonProperty("schema")]
    public Dictionary<string, dynamic>? Schema { get; set; }

    /// <summary>The name of the custom attribute definition for API and seller-facing UI purposes. The name must be unique within the seller and application pair. This field is required if the <c>visibility</c> field is <c>VISIBILITY_READ_ONLY</c> or <c>VISIBILITY_READ_WRITE_VALUES</c>.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>Seller-oriented description of the custom attribute definition, including any constraints that the seller should observe. May be displayed as a tooltip in Square UIs. This field is required if the <c>visibility</c> field is <c>VISIBILITY_READ_ONLY</c> or <c>VISIBILITY_READ_WRITE_VALUES</c>.</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>Specifies how the custom attribute definition and its values should be shared with the seller and other applications. If no value is specified, the value defaults to <c>VISIBILITY_HIDDEN</c>. See Visibility for possible values</summary>
    /// <seealso cref="CustomAttributeDefinitionVisibility"/>
    [JsonProperty("visibility")]
    public string? Visibility { get; set; }

    /// <summary>Read only. The current version of the custom attribute definition. The value is incremented each time the custom attribute definition is updated. When updating a custom attribute definition, you can provide this field and specify the current version of the custom attribute definition to enable optimistic concurrency. On writes, this field must be set to the latest version. Stale writes are rejected. This field can also be used to enforce strong consistency for reads. For more information about strong consistency for reads, see Custom Attributes Overview.</summary>
    [JsonProperty("version")]
    public long? Version { get; set; }

    /// <summary>The timestamp that indicates when the custom attribute definition was created or most recently updated, in RFC 3339 format.</summary>
    [JsonProperty("updated_at")]
    public string? UpdatedAt { get; set; }

    /// <summary>The timestamp that indicates when the custom attribute definition was created, in RFC 3339 format.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }
}
