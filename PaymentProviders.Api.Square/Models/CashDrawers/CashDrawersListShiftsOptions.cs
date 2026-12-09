using System.Collections.Generic;
using PaymentProviders.Api.Square.Transport;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Optional query parameters of <c>CashDrawers.ListShiftsAsync</c>.</summary>
public class CashDrawersListShiftsOptions
{
    /// <summary>The order in which cash drawer shifts are listed in the response, based on their opened_at field. Default value: ASC</summary>
    /// <seealso cref="SortOrder"/>
    public string? SortOrder { get; set; }

    /// <summary>The inclusive start time of the query on opened_at, in ISO 8601 format.</summary>
    public string? BeginTime { get; set; }

    /// <summary>The exclusive end date of the query on opened_at, in ISO 8601 format.</summary>
    public string? EndTime { get; set; }

    /// <summary>Number of cash drawer shift events in a page of results (200 by default, 1000 max).</summary>
    public long? Limit { get; set; }

    /// <summary>Opaque cursor for fetching the next page of results.</summary>
    public string? Cursor { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        SquareQuery.From(null)
            .Add("sort_order", SortOrder)
            .Add("begin_time", BeginTime)
            .Add("end_time", EndTime)
            .Add("limit", Limit)
            .Add("cursor", Cursor)
            .Values;
}
