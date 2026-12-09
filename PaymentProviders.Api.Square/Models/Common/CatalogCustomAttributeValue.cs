using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>An instance of a custom attribute. Custom attributes can be defined and added to <c>ITEM</c> and <c>ITEM_VARIATION</c> type catalog objects. Read more about custom attributes.</summary>
public class CatalogCustomAttributeValue
{
    /// <summary>The name of the custom attribute.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>The string value of the custom attribute. Populated if <c>type</c> = <c>STRING</c>.</summary>
    [JsonProperty("string_value")]
    public string? StringValue { get; set; }

    /// <summary>The id of the CatalogCustomAttributeDefinition this value belongs to.</summary>
    [JsonProperty("custom_attribute_definition_id")]
    public string? CustomAttributeDefinitionId { get; set; }

    /// <summary>A copy of type from the associated <c>CatalogCustomAttributeDefinition</c>. See CatalogCustomAttributeDefinitionType for possible values</summary>
    /// <seealso cref="CatalogCustomAttributeDefinitionType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>Populated if <c>type</c> = <c>NUMBER</c>. Contains a string representation of a decimal number, using a <c>.</c> as the decimal separator.</summary>
    [JsonProperty("number_value")]
    public string? NumberValue { get; set; }

    /// <summary>A <c>true</c> or <c>false</c> value. Populated if <c>type</c> = <c>BOOLEAN</c>.</summary>
    [JsonProperty("boolean_value")]
    public bool? BooleanValue { get; set; }

    /// <summary>One or more choices from <c>allowed_selections</c>. Populated if <c>type</c> = <c>SELECTION</c>.</summary>
    [JsonProperty("selection_uid_values")]
    public List<string>? SelectionUidValues { get; set; }

    /// <summary>If the associated <c>CatalogCustomAttributeDefinition</c> object is defined by another application, this key is prefixed by the defining application ID. For example, if the CatalogCustomAttributeDefinition has a key attribute of "cocoa_brand" and the defining application ID is "abcd1234", this key is "abcd1234:cocoa_brand" when the application making the request is different from the application defining the custom attribute definition. Otherwise, the key is simply "cocoa_brand".</summary>
    [JsonProperty("key")]
    public string? Key { get; set; }
}
