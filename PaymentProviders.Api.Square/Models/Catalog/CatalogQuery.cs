using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>A query composed of one or more different types of filters to narrow the scope of targeted objects when calling the <c>SearchCatalogObjects</c> endpoint. Although a query can have multiple filters, only certain query types can be combined per call to SearchCatalogObjects. Any combination of the following types may be used together: - exact_query - prefix_query - range_query - sorted_attribute_query - text_query All other query types cannot be combined with any others. When a query filter is based on an attribute, the attribute must be searchable. Searchable attributes are listed as follows, along their parent types that can be searched for with applicable query filters. Searchable attribute and objects queryable by searchable attributes: - <c>name</c>: <c>CatalogItem</c>, <c>CatalogItemVariation</c>, <c>CatalogCategory</c>, <c>CatalogTax</c>, <c>CatalogDiscount</c>, <c>CatalogModifier</c>, <c>CatalogModifierList</c>, <c>CatalogItemOption</c>, <c>CatalogItemOptionValue</c> - <c>description</c>: <c>CatalogItem</c>, <c>CatalogItemOptionValue</c> - <c>abbreviation</c>: <c>CatalogItem</c> - <c>upc</c>: <c>CatalogItemVariation</c> - <c>sku</c>: <c>CatalogItemVariation</c> - <c>caption</c>: <c>CatalogImage</c> - <c>display_name</c>: <c>CatalogItemOption</c> For example, to search for CatalogItem objects by searchable attributes, you can use the <c>"name"</c>, <c>"description"</c>, or <c>"abbreviation"</c> attribute in an applicable query filter.</summary>
public class CatalogQuery
{
    /// <summary>A query expression to sort returned query result by the given attribute.</summary>
    [JsonProperty("sorted_attribute_query")]
    public CatalogQuerySortedAttribute? SortedAttributeQuery { get; set; }

    /// <summary>An exact query expression to return objects with attribute name and value matching the specified attribute name and value exactly. Value matching is case insensitive.</summary>
    [JsonProperty("exact_query")]
    public CatalogQueryExact? ExactQuery { get; set; }

    /// <summary>A set query expression to return objects with attribute name and value matching the specified attribute name and any of the specified attribute values exactly. Value matching is case insensitive.</summary>
    [JsonProperty("set_query")]
    public CatalogQuerySet? SetQuery { get; set; }

    /// <summary>A prefix query expression to return objects with attribute values that have a prefix matching the specified string value. Value matching is case insensitive.</summary>
    [JsonProperty("prefix_query")]
    public CatalogQueryPrefix? PrefixQuery { get; set; }

    /// <summary>A range query expression to return objects with numeric values that lie in the specified range.</summary>
    [JsonProperty("range_query")]
    public CatalogQueryRange? RangeQuery { get; set; }

    /// <summary>A text query expression to return objects whose searchable attributes contain all of the given keywords, irrespective of their order. For example, if a <c>CatalogItem</c> contains custom attribute values of <c>{"name": "t-shirt"}</c> and <c>{"description": "Small, Purple"}</c>, the query filter of <c>{"keywords": ["shirt", "sma", "purp"]}</c> returns this item.</summary>
    [JsonProperty("text_query")]
    public CatalogQueryText? TextQuery { get; set; }

    /// <summary>A query expression to return items that have any of the specified taxes (as identified by the corresponding <c>CatalogTax</c> object IDs) enabled.</summary>
    [JsonProperty("items_for_tax_query")]
    public CatalogQueryItemsForTax? ItemsForTaxQuery { get; set; }

    /// <summary>A query expression to return items that have any of the given modifier list (as identified by the corresponding <c>CatalogModifierList</c>s IDs) enabled.</summary>
    [JsonProperty("items_for_modifier_list_query")]
    public CatalogQueryItemsForModifierList? ItemsForModifierListQuery { get; set; }

    /// <summary>A query expression to return items that contains the specified item options (as identified the corresponding <c>CatalogItemOption</c> IDs).</summary>
    [JsonProperty("items_for_item_options_query")]
    public CatalogQueryItemsForItemOptions? ItemsForItemOptionsQuery { get; set; }

    /// <summary>A query expression to return item variations (of the CatalogItemVariation type) that contain all of the specified <c>CatalogItemOption</c> IDs.</summary>
    [JsonProperty("item_variations_for_item_option_values_query")]
    public CatalogQueryItemVariationsForItemOptionValues? ItemVariationsForItemOptionValuesQuery { get; set; }

    /// <summary>A query expression to return <c>CatalogModifier</c> objects that nest the specified modifier lists (via <c>child_modifier_list_ids</c>)</summary>
    [JsonProperty("modifiers_for_child_list_query")]
    public CatalogQueryModifiersForChildList? ModifiersForChildListQuery { get; set; }
}
