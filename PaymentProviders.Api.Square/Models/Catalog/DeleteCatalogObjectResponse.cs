using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class DeleteCatalogObjectResponse
{
    /// <summary>Any errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>The IDs of all catalog objects deleted by this request. Multiple IDs may be returned when associated objects are also deleted, for example a catalog item variation will be deleted (and its ID included in this field) when its parent catalog item is deleted.</summary>
    [JsonProperty("deleted_object_ids")]
    public List<string>? DeletedObjectIds { get; set; }

    /// <summary>The database timestamp of this deletion in RFC 3339 format, e.g., <c>2016-09-04T23:59:33.123Z</c>.</summary>
    [JsonProperty("deleted_at")]
    public string? DeletedAt { get; set; }
}
