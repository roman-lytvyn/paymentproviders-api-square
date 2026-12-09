using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>A Square API V1 identifier of an item, including the object ID and its associated location ID.</summary>
public class CatalogV1Id
{
    /// <summary>The ID for an object used in the Square API V1, if the object ID differs from the Square API V2 object ID.</summary>
    [JsonProperty("catalog_v1_id")]
    public string? CatalogV1IdValue { get; set; }

    /// <summary>The ID of the <c>Location</c> this Connect V1 ID is associated with.</summary>
    [JsonProperty("location_id")]
    public string? LocationId { get; set; }
}
