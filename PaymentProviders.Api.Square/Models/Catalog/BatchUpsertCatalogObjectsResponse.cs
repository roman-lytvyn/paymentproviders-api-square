using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class BatchUpsertCatalogObjectsResponse
{
    /// <summary>Any errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>The created successfully created CatalogObjects.</summary>
    [JsonProperty("objects")]
    public List<CatalogObject>? Objects { get; set; }

    /// <summary>The database timestamp of this update in RFC 3339 format, e.g., "2016-09-04T23:59:33.123Z".</summary>
    [JsonProperty("updated_at")]
    public string? UpdatedAt { get; set; }

    /// <summary>The mapping between client and server IDs for this upsert.</summary>
    [JsonProperty("id_mappings")]
    public List<CatalogIdMapping>? IdMappings { get; set; }
}
