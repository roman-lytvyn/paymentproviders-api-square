using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class BatchDeleteCatalogObjectsResponse
{
    /// <summary>Any errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>The IDs of all CatalogObjects deleted by this request.</summary>
    [JsonProperty("deleted_object_ids")]
    public List<string>? DeletedObjectIds { get; set; }

    /// <summary>The database timestamp of this deletion in RFC 3339 format, e.g., "2016-09-04T23:59:33.123Z".</summary>
    [JsonProperty("deleted_at")]
    public string? DeletedAt { get; set; }
}
