using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class BatchRetrieveInventoryCountsRequest
{
    /// <summary>The filter to return results by <c>CatalogObject</c> ID. The filter is applicable only when set. The default is null.</summary>
    [JsonProperty("catalog_object_ids")]
    public List<string>? CatalogObjectIds { get; set; }

    /// <summary>The filter to return results by <c>Location</c> ID. This filter is applicable only when set. The default is null.</summary>
    [JsonProperty("location_ids")]
    public List<string>? LocationIds { get; set; }

    /// <summary>The filter to return results with their <c>calculated_at</c> value after the given time as specified in an RFC 3339 timestamp. The default value is the UNIX epoch of (<c>1970-01-01T00:00:00Z</c>).</summary>
    [JsonProperty("updated_after")]
    public string? UpdatedAfter { get; set; }

    /// <summary>A pagination cursor returned by a previous call to this endpoint. Provide this to retrieve the next set of results for the original query. See the Pagination guide for more information.</summary>
    [JsonProperty("cursor")]
    public string? Cursor { get; set; }

    /// <summary>The filter to return results by <c>InventoryState</c>. The filter is only applicable when set. Ignored are untracked states of <c>NONE</c>, <c>SOLD</c>, and <c>UNLINKED_RETURN</c>. The default is null.</summary>
    /// <seealso cref="InventoryState"/>
    [JsonProperty("states")]
    public List<string>? States { get; set; }

    /// <summary>The number of records to return.</summary>
    [JsonProperty("limit")]
    public long? Limit { get; set; }
}
