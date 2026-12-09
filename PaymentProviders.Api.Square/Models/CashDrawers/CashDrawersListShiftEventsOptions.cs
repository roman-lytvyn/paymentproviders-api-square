using System.Collections.Generic;
using PaymentProviders.Api.Square.Transport;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Optional query parameters of <c>CashDrawers.ListShiftEventsAsync</c>.</summary>
public class CashDrawersListShiftEventsOptions
{
    /// <summary>Number of resources to be returned in a page of results (200 by default, 1000 max).</summary>
    public long? Limit { get; set; }

    /// <summary>Opaque cursor for fetching the next page of results.</summary>
    public string? Cursor { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        SquareQuery.From(null)
            .Add("limit", Limit)
            .Add("cursor", Cursor)
            .Values;
}
