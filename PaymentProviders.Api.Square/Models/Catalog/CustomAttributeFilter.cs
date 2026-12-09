using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Supported custom attribute query expressions for calling the SearchCatalogItems endpoint to search for items or item variations.</summary>
public class CustomAttributeFilter
{
    /// <summary>A query expression to filter items or item variations by matching their custom attributes' <c>custom_attribute_definition_id</c> property value against the the specified id. Exactly one of <c>custom_attribute_definition_id</c> or <c>key</c> must be specified.</summary>
    [JsonProperty("custom_attribute_definition_id")]
    public string? CustomAttributeDefinitionId { get; set; }

    /// <summary>A query expression to filter items or item variations by matching their custom attributes' <c>key</c> property value against the specified key. Exactly one of <c>custom_attribute_definition_id</c> or <c>key</c> must be specified.</summary>
    [JsonProperty("key")]
    public string? Key { get; set; }

    /// <summary>A query expression to filter items or item variations by matching their custom attributes' <c>string_value</c> property value against the specified text. Exactly one of <c>string_filter</c>, <c>number_filter</c>, <c>selection_uids_filter</c>, or <c>bool_filter</c> must be specified.</summary>
    [JsonProperty("string_filter")]
    public string? StringFilter { get; set; }

    /// <summary>A query expression to filter items or item variations with their custom attributes containing a number value within the specified range. Exactly one of <c>string_filter</c>, <c>number_filter</c>, <c>selection_uids_filter</c>, or <c>bool_filter</c> must be specified.</summary>
    [JsonProperty("number_filter")]
    public SquareRange? NumberFilter { get; set; }

    /// <summary>A query expression to filter items or item variations by matching their custom attributes' <c>selection_uid_values</c> values against the specified selection uids. Exactly one of <c>string_filter</c>, <c>number_filter</c>, <c>selection_uids_filter</c>, or <c>bool_filter</c> must be specified.</summary>
    [JsonProperty("selection_uids_filter")]
    public List<string>? SelectionUidsFilter { get; set; }

    /// <summary>A query expression to filter items or item variations by matching their custom attributes' <c>boolean_value</c> property values against the specified Boolean expression. Exactly one of <c>string_filter</c>, <c>number_filter</c>, <c>selection_uids_filter</c>, or <c>bool_filter</c> must be specified.</summary>
    [JsonProperty("bool_filter")]
    public bool? BoolFilter { get; set; }
}
