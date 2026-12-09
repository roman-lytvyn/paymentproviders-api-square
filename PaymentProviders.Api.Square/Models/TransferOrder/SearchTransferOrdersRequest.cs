using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Request to search transfer orders</summary>
public class SearchTransferOrdersRequest
{
    /// <summary>The search query</summary>
    [JsonProperty("query")]
    public TransferOrderQuery? Query { get; set; }

    /// <summary>Pagination cursor from a previous search response</summary>
    [JsonProperty("cursor")]
    public string? Cursor { get; set; }

    /// <summary>Maximum number of results to return (1-100)</summary>
    [JsonProperty("limit")]
    public long? Limit { get; set; }
}
