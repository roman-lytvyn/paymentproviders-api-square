using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>The query expression to specify the key to sort search results.</summary>
public class CatalogQuerySortedAttribute
{
    /// <summary>The attribute whose value is used as the sort key.</summary>
    [JsonProperty("attribute_name")]
    public string? AttributeName { get; set; }

    /// <summary>The first attribute value to be returned by the query. Ascending sorts will return only objects with this value or greater, while descending sorts will return only objects with this value or less. If unset, start at the beginning (for ascending sorts) or end (for descending sorts).</summary>
    [JsonProperty("initial_attribute_value")]
    public string? InitialAttributeValue { get; set; }

    /// <summary>The desired sort order, <c>"ASC"</c> (ascending) or <c>"DESC"</c> (descending). See SortOrder for possible values</summary>
    /// <seealso cref="SortOrder"/>
    [JsonProperty("sort_order")]
    public string? SortOrder { get; set; }
}
