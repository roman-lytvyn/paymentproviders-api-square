using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class UpsertCatalogObjectResponse
{
    /// <summary>Any errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>The successfully created or updated CatalogObject.</summary>
    [JsonProperty("catalog_object")]
    public CatalogObject? CatalogObject { get; set; }

    /// <summary>The mapping between client and server IDs for this upsert.</summary>
    [JsonProperty("id_mappings")]
    public List<CatalogIdMapping>? IdMappings { get; set; }
}
