using System.Collections.Generic;
using PaymentProviders.Api.Square.Transport;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Optional query parameters of <c>Inventory.RetrieveCountAsync</c>.</summary>
public class InventoryRetrieveCountOptions
{
    /// <summary>The Location IDs to look up as a comma-separated list. An empty list queries all locations.</summary>
    public string? LocationIds { get; set; }

    /// <summary>A pagination cursor returned by a previous call to this endpoint. Provide this to retrieve the next set of results for the original query. See the Pagination guide for more information.</summary>
    public string? Cursor { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        SquareQuery.From(null)
            .Add("location_ids", LocationIds)
            .Add("cursor", Cursor)
            .Values;
}
