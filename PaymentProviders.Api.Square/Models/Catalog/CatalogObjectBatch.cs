using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>A batch of catalog objects.</summary>
public class CatalogObjectBatch
{
    /// <summary>A list of CatalogObjects belonging to this batch.</summary>
    [JsonProperty("objects")]
    public List<CatalogObject>? Objects { get; set; }
}
