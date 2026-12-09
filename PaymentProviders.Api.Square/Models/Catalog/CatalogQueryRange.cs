using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>The query filter to return the search result whose named attribute values fall between the specified range.</summary>
public class CatalogQueryRange
{
    /// <summary>The name of the attribute to be searched.</summary>
    [JsonProperty("attribute_name")]
    public string? AttributeName { get; set; }

    /// <summary>The desired minimum value for the search attribute (inclusive).</summary>
    [JsonProperty("attribute_min_value")]
    public long? AttributeMinValue { get; set; }

    /// <summary>The desired maximum value for the search attribute (inclusive).</summary>
    [JsonProperty("attribute_max_value")]
    public long? AttributeMaxValue { get; set; }
}
