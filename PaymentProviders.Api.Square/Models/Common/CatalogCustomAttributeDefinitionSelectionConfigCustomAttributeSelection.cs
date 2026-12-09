using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>A named selection for this <c>SELECTION</c>-type custom attribute definition.</summary>
public class CatalogCustomAttributeDefinitionSelectionConfigCustomAttributeSelection
{
    /// <summary>Unique ID set by Square.</summary>
    [JsonProperty("uid")]
    public string? Uid { get; set; }

    /// <summary>Selection name, unique within <c>allowed_selections</c>.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }
}
