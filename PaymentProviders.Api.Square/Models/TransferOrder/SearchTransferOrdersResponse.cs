using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Response for searching transfer orders</summary>
public class SearchTransferOrdersResponse
{
    /// <summary>List of transfer orders matching the search criteria</summary>
    [JsonProperty("transfer_orders")]
    public List<TransferOrder>? TransferOrders { get; set; }

    /// <summary>Pagination cursor for fetching the next page of results</summary>
    [JsonProperty("cursor")]
    public string? Cursor { get; set; }

    /// <summary>Any errors that occurred during the request</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }
}
