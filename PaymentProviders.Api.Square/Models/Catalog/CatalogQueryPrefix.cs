using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>The query filter to return the search result whose named attribute values are prefixed by the specified attribute value.</summary>
public class CatalogQueryPrefix
{
    /// <summary>The name of the attribute to be searched.</summary>
    [JsonProperty("attribute_name")]
    public string? AttributeName { get; set; }

    /// <summary>The desired prefix of the search attribute value.</summary>
    [JsonProperty("attribute_prefix")]
    public string? AttributePrefix { get; set; }
}
