using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Contains information defining a custom attribute. Custom attributes are intended to store additional information about a catalog object or to associate a catalog object with an entity in another system. Do not use custom attributes to store any sensitive information (personally identifiable information, card details, etc.). Read more about custom attributes</summary>
public class CatalogCustomAttributeDefinition
{
    /// <summary>The type of this custom attribute. Cannot be modified after creation. Required. See CatalogCustomAttributeDefinitionType for possible values</summary>
    /// <seealso cref="CatalogCustomAttributeDefinitionType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>The name of this definition for API and seller-facing UI purposes. The name must be unique within the (merchant, application) pair. Required. May not be empty and may not exceed 255 characters. Can be modified after creation.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>Seller-oriented description of the meaning of this Custom Attribute, any constraints that the seller should observe, etc. May be displayed as a tooltip in Square UIs.</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>__Read only.__ Contains information about the application that created this custom attribute definition.</summary>
    [JsonProperty("source_application")]
    public SourceApplication? SourceApplication { get; set; }

    /// <summary>The set of <c>CatalogObject</c> types that this custom atttribute may be applied to. Currently, only <c>ITEM</c>, <c>ITEM_VARIATION</c>, <c>MODIFIER</c>, <c>MODIFIER_LIST</c>, and <c>CATEGORY</c> are allowed. At least one type must be included. See CatalogObjectType for possible values</summary>
    /// <seealso cref="CatalogObjectType"/>
    [JsonProperty("allowed_object_types")]
    public List<string>? AllowedObjectTypes { get; set; }

    /// <summary>The visibility of a custom attribute in seller-facing UIs (including Square Point of Sale applications and Square Dashboard). May be modified. See CatalogCustomAttributeDefinitionSellerVisibility for possible values</summary>
    /// <seealso cref="CatalogCustomAttributeDefinitionSellerVisibility"/>
    [JsonProperty("seller_visibility")]
    public string? SellerVisibility { get; set; }

    /// <summary>The visibility of a custom attribute to applications other than the application that created the attribute. See CatalogCustomAttributeDefinitionAppVisibility for possible values</summary>
    /// <seealso cref="CatalogCustomAttributeDefinitionAppVisibility"/>
    [JsonProperty("app_visibility")]
    public string? AppVisibility { get; set; }

    /// <summary>Optionally, populated when <c>type</c> = <c>STRING</c>, unset otherwise.</summary>
    [JsonProperty("string_config")]
    public CatalogCustomAttributeDefinitionStringConfig? StringConfig { get; set; }

    /// <summary>Optionally, populated when <c>type</c> = <c>NUMBER</c>, unset otherwise.</summary>
    [JsonProperty("number_config")]
    public CatalogCustomAttributeDefinitionNumberConfig? NumberConfig { get; set; }

    /// <summary>Populated when <c>type</c> is set to <c>SELECTION</c>, unset otherwise.</summary>
    [JsonProperty("selection_config")]
    public CatalogCustomAttributeDefinitionSelectionConfig? SelectionConfig { get; set; }

    /// <summary>The number of custom attributes that reference this custom attribute definition. Set by the server in response to a ListCatalog request with <c>include_counts</c> set to <c>true</c>. If the actual count is greater than 100, <c>custom_attribute_usage_count</c> will be set to <c>100</c>.</summary>
    [JsonProperty("custom_attribute_usage_count")]
    public long? CustomAttributeUsageCount { get; set; }

    /// <summary>The name of the desired custom attribute key that can be used to access the custom attribute value on catalog objects. Cannot be modified after the custom attribute definition has been created. Must be between 1 and 60 characters, and may only contain the characters <c>[a-zA-Z0-9_-]</c>.</summary>
    [JsonProperty("key")]
    public string? Key { get; set; }
}
