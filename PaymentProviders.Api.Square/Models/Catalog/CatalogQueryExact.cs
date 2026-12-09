using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>The query filter to return the search result by exact match of the specified attribute name and value.</summary>
public class CatalogQueryExact
{
    /// <summary>The name of the attribute to be searched. Matching of the attribute name is exact.</summary>
    [JsonProperty("attribute_name")]
    public string? AttributeName { get; set; }

    /// <summary>The desired value of the search attribute. Matching of the attribute value is case insensitive and can be partial. For example, if a specified value of "sma", objects with the named attribute value of "Small", "small" are both matched.</summary>
    [JsonProperty("attribute_value")]
    public string? AttributeValue { get; set; }
}
