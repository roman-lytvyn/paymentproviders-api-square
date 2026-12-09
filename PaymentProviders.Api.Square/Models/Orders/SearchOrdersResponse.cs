using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Either the <c>order_entries</c> or <c>orders</c> field is set, depending on whether <c>return_entries</c> is set on the SearchOrdersRequest.</summary>
public class SearchOrdersResponse
{
    /// <summary>A list of OrderEntries that fit the query conditions. The list is populated only if <c>return_entries</c> is set to <c>true</c> in the request.</summary>
    [JsonProperty("order_entries")]
    public List<OrderEntry>? OrderEntries { get; set; }

    /// <summary>A list of Order objects that match the query conditions. The list is populated only if <c>return_entries</c> is set to <c>false</c> in the request.</summary>
    [JsonProperty("orders")]
    public List<Order>? Orders { get; set; }

    /// <summary>The pagination cursor to be used in a subsequent request. If unset, this is the final response. For more information, see Pagination.</summary>
    [JsonProperty("cursor")]
    public string? Cursor { get; set; }

    /// <summary>Errors encountered during the search.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }
}
