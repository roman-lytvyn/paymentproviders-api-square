using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class BatchRetrieveInventoryChangesRequest
{
    /// <summary>The filter to return results by <c>CatalogObject</c> ID. The filter is only applicable when set. The default value is null.</summary>
    [JsonProperty("catalog_object_ids")]
    public List<string>? CatalogObjectIds { get; set; }

    /// <summary>The filter to return results by <c>Location</c> ID. The filter is only applicable when set. The default value is null.</summary>
    [JsonProperty("location_ids")]
    public List<string>? LocationIds { get; set; }

    /// <summary>The filter to return results by <c>InventoryChangeType</c> values other than <c>TRANSFER</c>. The default value is <c>[PHYSICAL_COUNT, ADJUSTMENT]</c>.</summary>
    /// <seealso cref="InventoryChangeType"/>
    [JsonProperty("types")]
    public List<string>? Types { get; set; }

    /// <summary>The filter to return <c>ADJUSTMENT</c> query results by <c>InventoryState</c>. This filter is only applied when set. The default value is null.</summary>
    /// <seealso cref="InventoryState"/>
    [JsonProperty("states")]
    public List<string>? States { get; set; }

    /// <summary>The filter to return results with their <c>calculated_at</c> value after the given time as specified in an RFC 3339 timestamp. The default value is the UNIX epoch of (<c>1970-01-01T00:00:00Z</c>).</summary>
    [JsonProperty("updated_after")]
    public string? UpdatedAfter { get; set; }

    /// <summary>The filter to return results with their <c>created_at</c> or <c>calculated_at</c> value strictly before the given time as specified in an RFC 3339 timestamp. The default value is the UNIX epoch of (<c>1970-01-01T00:00:00Z</c>).</summary>
    [JsonProperty("updated_before")]
    public string? UpdatedBefore { get; set; }

    /// <summary>A pagination cursor returned by a previous call to this endpoint. Provide this to retrieve the next set of results for the original query. See the Pagination guide for more information.</summary>
    [JsonProperty("cursor")]
    public string? Cursor { get; set; }

    /// <summary>The number of records to return.</summary>
    [JsonProperty("limit")]
    public long? Limit { get; set; }

    /// <summary>Specification of how returned inventory changes should be ordered. Currently, inventory changes can only be ordered by the occurred_at field. The default sort order for occurred_at is ASC (changes are returned oldest-first by default).</summary>
    [JsonProperty("sort")]
    public BatchRetrieveInventoryChangesSort? Sort { get; set; }

    /// <summary>The filter to return <c>ADJUSTMENT</c> query results by inventory adjustment reason. This filter is only applied when set. The request cannot include both <c>reason_ids</c> and <c>states</c>.</summary>
    [JsonProperty("reason_ids")]
    public List<InventoryAdjustmentReasonId>? ReasonIds { get; set; }
}
