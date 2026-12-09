using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class BatchDeleteCatalogObjectsRequest
{
    /// <summary>The IDs of the CatalogObjects to be deleted. When an object is deleted, other objects in the graph that depend on that object will be deleted as well (for example, deleting a CatalogItem will delete its CatalogItemVariation.</summary>
    [JsonProperty("object_ids")]
    public List<string>? ObjectIds { get; set; }
}
