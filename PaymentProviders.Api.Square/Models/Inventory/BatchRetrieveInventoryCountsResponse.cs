using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class BatchRetrieveInventoryCountsResponse
{
    /// <summary>Any errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>The current calculated inventory counts for the requested objects and locations.</summary>
    [JsonProperty("counts")]
    public List<InventoryCount>? Counts { get; set; }

    /// <summary>The pagination cursor to be used in a subsequent request. If unset, this is the final response. See the Pagination guide for more information.</summary>
    [JsonProperty("cursor")]
    public string? Cursor { get; set; }
}
