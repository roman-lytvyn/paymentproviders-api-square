using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>A reference to a Catalog object at a specific version. In general this is used as an entry point into a graph of catalog objects, where the objects exist at a specific version.</summary>
public class CatalogObjectReference
{
    /// <summary>The ID of the referenced object.</summary>
    [JsonProperty("object_id")]
    public string? ObjectId { get; set; }

    /// <summary>The version of the object.</summary>
    [JsonProperty("catalog_version")]
    public long? CatalogVersion { get; set; }
}
